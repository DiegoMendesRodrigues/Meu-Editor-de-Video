// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Domain.Effects;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Pose do rosto num ponto de âncora (antes dos ajustes do usuário): posição do ponto em pixels, medida de referência
/// (px) e inclinação da cabeça em graus (sentido horário na imagem, y para baixo).
/// </summary>
public readonly record struct AccessoryPose(double X, double Y, double Measure, double RollDegrees, double FaceHeight);

/// <summary>Posição final do desenho: ponto de pivô em pixels, largura do desenho em pixels e giro em graus.</summary>
public readonly record struct AccessoryPlacement(double X, double Y, double Width, double RotationDegrees);

/// <summary>
/// Geometria dos acessórios sobre os 478 pontos do Face Mesh (índices do MediaPipe; "direito" = lado direito da pessoa,
/// à esquerda da imagem). Sem tocar em imagem: pontos entram, posição, escala e giro saem.
/// </summary>
public static class AccessoryAnchors
{
    private const int MinPoints = 468;

    /// <summary>Pose do rosto para a âncora do acessório, ou null se os pontos não bastam (menos de 468) ou o rosto é minúsculo.</summary>
    public static AccessoryPose? Pose(FaceLandmarks f, AccessoryAnchor anchor)
    {
        if (f.Count < MinPoints) return null;
        (double X, double Y) P(int i) => (f.X[i], f.Y[i]);
        double Dist(int a, int b) => Math.Sqrt(Math.Pow(f.X[a] - f.X[b], 2) + Math.Pow(f.Y[a] - f.Y[b], 2));
        (double X, double Y) Mid(int a, int b) => ((f.X[a] + f.X[b]) / 2.0, (f.Y[a] + f.Y[b]) / 2.0);
        (double X, double Y) Lerp(int a, int b, double t) => (f.X[a] + (f.X[b] - f.X[a]) * t, f.Y[a] + (f.Y[b] - f.Y[a]) * t);

        var faceW = Dist(234, 454);
        var faceH = Dist(10, 152);
        if (faceW < 12 || faceH < 12) return null;

        // Linha dos olhos (canto externo direito → canto externo esquerdo): dá a inclinação da cabeça.
        var (rx, ry) = P(33);
        var (lx, ly) = P(263);
        var eyeDist = Dist(33, 263);
        var roll = Math.Atan2(ly - ry, lx - rx) * 180 / Math.PI;
        var (ux, uy) = (Math.Cos(roll * Math.PI / 180), Math.Sin(roll * Math.PI / 180));
        var (vx, vy) = (-uy, ux); // "para baixo" no rosto

        (double X, double Y) point;
        double measure;
        switch (anchor)
        {
            case AccessoryAnchor.Eyes or AccessoryAnchor.EyeMask:
                point = ((f.X[33] + f.X[133] + f.X[263] + f.X[362]) / 4.0, (f.Y[33] + f.Y[133] + f.Y[263] + f.Y[362]) / 4.0);
                measure = eyeDist;
                break;
            case AccessoryAnchor.Crown:
                // Topo da testa, um pouco para dentro (o chapéu "senta" sobre a testa).
                var top = P(10);
                point = (top.X + vx * faceH * 0.06, top.Y + vy * faceH * 0.06);
                measure = faceW;
                break;
            case AccessoryAnchor.Forehead:
                point = Lerp(10, 9, 0.5);
                measure = faceW;
                break;
            case AccessoryAnchor.Mustache:
                point = Lerp(2, 0, 0.55);
                measure = Dist(61, 291);
                break;
            case AccessoryAnchor.Beard:
                point = Mid(13, 14);
                measure = faceW;
                break;
            case AccessoryAnchor.Nose:
                point = P(1);
                measure = Dist(98, 327);
                break;
            default:
                return null;
        }
        return measure < 4 ? null : new AccessoryPose(point.X, point.Y, measure, roll, faceH);
    }

    /// <summary>Aplica o acessório (fator de largura e pivô) e os ajustes do usuário à pose.</summary>
    /// <param name="scale">1 = 100%.</param>
    /// <param name="offsetX">Deslocamento na horizontal do rosto, em frações da largura do desenho.</param>
    /// <param name="offsetY">Deslocamento na vertical do rosto (positivo = para baixo), em frações da largura do desenho.</param>
    /// <param name="extraRotation">Giro extra em graus.</param>
    /// <param name="followTilt">Segue a inclinação da cabeça; se falso, o desenho fica sempre na vertical da imagem.</param>
    public static AccessoryPlacement Place(AccessoryPose pose, AccessoryDefinition def, double scale, double offsetX, double offsetY,
        double extraRotation, bool followTilt)
    {
        var width = pose.Measure * def.WidthFactor * scale;
        var roll = followTilt ? pose.RollDegrees : 0;
        var rad = roll * Math.PI / 180;
        var (ux, uy) = (Math.Cos(rad), Math.Sin(rad));
        var (vx, vy) = (-uy, ux);
        var x = pose.X + (ux * offsetX + vx * offsetY) * width;
        var y = pose.Y + (uy * offsetX + vy * offsetY) * width;
        return new AccessoryPlacement(x, y, width, roll + extraRotation);
    }

    /// <summary>Pose + ajustes do usuário em um passo; null sem pontos suficientes.</summary>
    public static AccessoryPlacement? Compute(FaceLandmarks? face, AccessoryDefinition def, double scale, double offsetX, double offsetY,
        double extraRotation, bool followTilt) =>
        face is not null && Pose(face, def.Anchor) is { } pose ? Place(pose, def, scale, offsetX, offsetY, extraRotation, followTilt) : null;
}

/// <summary>
/// Suavização temporal da pose do acessório (sem tremor): média exponencial que segue rápido os movimentos grandes e
/// segura os pequenos. Reinicia quando o tempo salta (corte, volta no tempo, quadro muito distante).
/// </summary>
public sealed class AccessorySmoother
{
    private const double MaxGapSeconds = 0.3;
    private const int MaxKeys = 16;

    private readonly Lock _gate = new();
    private readonly Dictionary<(Guid, Guid), (double Time, AccessoryPose Pose)> _state = [];

    public AccessoryPose Smooth(Guid effectId, Guid assetId, double timeSeconds, AccessoryPose raw)
    {
        lock (_gate)
        {
            var key = (effectId, assetId);
            if (_state.TryGetValue(key, out var last))
            {
                var dt = timeSeconds - last.Time;
                // Mesmo quadro (repintura com outro ajuste): devolve a pose já suavizada, sem acumular.
                if (Math.Abs(dt) < 1e-6) return last.Pose;
                if (dt > 0 && dt <= MaxGapSeconds)
                {
                    var p = Blend(last.Pose, raw);
                    _state[key] = (timeSeconds, p);
                    return p;
                }
            }
            if (_state.Count >= MaxKeys && !_state.ContainsKey(key)) _state.Clear();
            _state[key] = (timeSeconds, raw);
            return raw;
        }
    }

    internal static AccessoryPose Blend(AccessoryPose prev, AccessoryPose next)
    {
        var move = Math.Sqrt(Math.Pow(next.X - prev.X, 2) + Math.Pow(next.Y - prev.Y, 2)) / Math.Max(1, prev.Measure);
        // Parado: 35% do novo valor por quadro (filtra o tremor); movimento largo (≥ 0,1 do tamanho): segue quase sem atraso.
        var a = Math.Clamp(0.35 + move * 6.5, 0.35, 1);
        var dRoll = ((next.RollDegrees - prev.RollDegrees + 540) % 360) - 180;
        return new AccessoryPose(
            prev.X + (next.X - prev.X) * a,
            prev.Y + (next.Y - prev.Y) * a,
            prev.Measure + (next.Measure - prev.Measure) * a,
            prev.RollDegrees + dRoll * a,
            prev.FaceHeight + (next.FaceHeight - prev.FaceHeight) * a);
    }
}
