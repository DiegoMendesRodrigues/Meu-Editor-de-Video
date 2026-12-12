// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.RenderingEngine;

/// <summary>
/// Track Matte: multiplica o alfa da camada pela máscara da fonte fosca. Alfa: vale a opacidade da fonte. Luma: vale a luminância
/// (Rec. 709) da fonte vezes a opacidade dela — claro aparece, escuro some. Sem fonte (nenhum clipe dela no instante) a máscara é vazia.
/// </summary>
public static class TrackMatteMath
{
    public static BgraImage Apply(BgraImage target, BgraImage? matte, TrackMatteMode mode, bool invert)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (matte is not null && (matte.Width != target.Width || matte.Height != target.Height)) matte = null;
        var result = new byte[target.Pixels.Length];
        Buffer.BlockCopy(target.Pixels, 0, result, 0, result.Length);
        for (var i = 0; i < result.Length; i += 4)
        {
            double mask = 0;
            if (matte is not null)
            {
                var a = matte.Pixels[i + 3] / 255.0;
                mask = mode == TrackMatteMode.Alpha
                    ? a
                    : (0.2126 * matte.Pixels[i + 2] + 0.7152 * matte.Pixels[i + 1] + 0.0722 * matte.Pixels[i]) / 255.0 * a;
            }
            if (invert) mask = 1 - mask;
            result[i + 3] = (byte)Math.Round(result[i + 3] * Math.Clamp(mask, 0, 1));
        }
        return new BgraImage(target.Width, target.Height, result);
    }
}
