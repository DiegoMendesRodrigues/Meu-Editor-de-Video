// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text.Json.Nodes;

namespace MeuEditorDeVideo.ProjectEngine.Format;

/// <summary>
/// Migração entre versões do formato (§9.5). Opera sobre o JSON bruto, antes da desserialização,
/// para não depender das classes atuais do domínio.
/// </summary>
public interface IMedMigration
{
    MedVersion From { get; }
    MedVersion To { get; }

    void Migrate(JsonObject project);
}

public readonly record struct MedVersion(int Major, int Minor) : IComparable<MedVersion>
{
    public static MedVersion Parse(string? text)
    {
        var parts = (text ?? "").Split('.');
        if (parts.Length != 2
            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var major)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var minor))
            throw new FormatException($"Versão de formato inválida: '{text}'.");
        return new MedVersion(major, minor);
    }

    public int CompareTo(MedVersion other) => (Major, Minor).CompareTo((other.Major, other.Minor));

    public static bool operator <(MedVersion a, MedVersion b) => a.CompareTo(b) < 0;
    public static bool operator >(MedVersion a, MedVersion b) => a.CompareTo(b) > 0;

    public override string ToString() => MedJson.FormatVersion(Major, Minor);
}

/// <summary>Cadeia de migrações registradas. Versões futuras acrescentam itens aqui.</summary>
public sealed class MedMigrator(IEnumerable<IMedMigration> migrations)
{
    /// <summary>Versão gravada por este aplicativo.</summary>
    public static readonly MedVersion Current = new(1, 9);

    public static MedMigrator Default { get; } = new([new Migration1_0To1_1(), new Migration1_1To1_2(), new Migration1_2To1_3(), new Migration1_3To1_4(), new Migration1_4To1_5(), new Migration1_5To1_6(), new Migration1_6To1_7(), new Migration1_7To1_8(), new Migration1_8To1_9()]);

    private readonly IReadOnlyList<IMedMigration> _migrations = migrations.OrderBy(m => m.From).ToList();

    /// <summary>
    /// Aplica migrações em sequência até <see cref="Current"/>. Retorna true se alguma foi aplicada.
    /// Versão de major superior → não suportada (lança). Minor superior → lida com aviso (campos novos são ignorados).
    /// </summary>
    public bool Migrate(JsonObject project, MedVersion fileVersion, out IReadOnlyList<string> warnings)
    {
        var w = new List<string>();
        warnings = w;

        if (fileVersion.Major > Current.Major) throw new NotSupportedException();
        if (fileVersion > Current)
        {
            w.Add($"O projeto usa o formato {fileVersion}, mais novo que o desta versão ({Current}). " +
                  "Recursos desconhecidos serão ignorados e podem ser perdidos ao salvar.");
            return false;
        }

        var version = fileVersion;
        var migrated = false;
        while (version < Current)
        {
            var step = _migrations.FirstOrDefault(m => m.From == version)
                       ?? throw new InvalidOperationException($"Não há migração registrada a partir do formato {version}.");
            step.Migrate(project);
            version = step.To;
            migrated = true;
        }

        if (migrated) w.Add($"O projeto foi convertido do formato {fileVersion} para {Current}. Uma cópia de segurança do original foi criada ao salvar.");
        return migrated;
    }
}

/// <summary>
/// 1.0 → 1.1 (F6): clipes ganham efeitos, modo de mistura, keyframes, congelamento, fades e mistura de quadros;
/// trilhas ganham transições. Todos os campos são opcionais com padrão neutro, então nada precisa ser reescrito.
/// </summary>
public sealed class Migration1_0To1_1 : IMedMigration
{
    public MedVersion From => new(1, 0);
    public MedVersion To => new(1, 1);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.1 → 1.2 (F7): volume/panorâmica/solo da trilha, preservação de tom e efeitos de áudio.
/// Campos novos têm padrão neutro (volume 1, pan 0, sem solo); nada a converter.
/// </summary>
public sealed class Migration1_1To1_2 : IMedMigration
{
    public MedVersion From => new(1, 1);
    public MedVersion To => new(1, 2);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.2 → 1.3: clipes ganham cor de identificação (<c>labelColor</c>). Ausente = cor automática; nada a converter.
/// </summary>
public sealed class Migration1_2To1_3 : IMedMigration
{
    public MedVersion From => new(1, 2);
    public MedVersion To => new(1, 3);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.3 → 1.4: clipes ganham "reproduzir ao contrário" (<c>reverse</c>), curva de velocidade (<c>speedRamp</c>), desfoque de
/// movimento (<c>motionBlur</c>) e interpolação de quadros (<c>opticalFlow</c>); máscaras ganham <c>effectsOnly</c> (máscara de
/// cor) e mídias ganham etiquetas (<c>tags</c>). Ausentes = valores neutros; nada a converter.
/// </summary>
public sealed class Migration1_3To1_4 : IMedMigration
{
    public MedVersion From => new(1, 3);
    public MedVersion To => new(1, 4);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.4 → 1.5: mídias geradas pela IA na nuvem ganham <c>origin</c> (provedor, modelo, endpoint, tarefa, data e, se o usuário
/// escolher, o texto do pedido). Ausente = mídia do próprio usuário; nada a converter.
/// </summary>
public sealed class Migration1_4To1_5 : IMedMigration
{
    public MedVersion From => new(1, 4);
    public MedVersion To => new(1, 5);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.5 → 1.6: efeitos ganham <c>keyframes</c> (animação dos parâmetros numéricos, offsets relativos ao início do clipe).
/// Ausente = efeito sem animação; nada a converter. Um arquivo 1.6 aberto numa versão anterior perde só a animação.
/// </summary>
public sealed class Migration1_5To1_6 : IMedMigration
{
    public MedVersion From => new(1, 5);
    public MedVersion To => new(1, 6);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.6 → 1.7: clipes ganham <c>speedRampSmooth</c> (curva de velocidade com interpolação suave, "Time Warp"). Ausente = falso
/// (interpolação linear de sempre); nada a converter.
/// </summary>
public sealed class Migration1_6To1_7 : IMedMigration
{
    public MedVersion From => new(1, 6);
    public MedVersion To => new(1, 7);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.7 → 1.8: clipes ganham <c>faceTrack</c> (rosto por quadro, no clipe de vídeo) e <c>faceLink</c> (âncora de um elemento a um ponto do
/// rosto). Ausentes = sem âncora; nada a converter. Um arquivo 1.8 aberto numa versão anterior perde só a âncora ao rosto.
/// </summary>
public sealed class Migration1_7To1_8 : IMedMigration
{
    public MedVersion From => new(1, 7);
    public MedVersion To => new(1, 8);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}

/// <summary>
/// 1.8 → 1.9: clipes ganham <c>speedRampSlice</c> (pedaço de uma curva de velocidade maior, guardado ao dividir ou aparar um clipe com
/// "Time Warp"). Ausente = a curva cobre o clipe inteiro; nada a converter. Clipes com curva dos formatos anteriores continuam iguais.
/// </summary>
public sealed class Migration1_8To1_9 : IMedMigration
{
    public MedVersion From => new(1, 8);
    public MedVersion To => new(1, 9);

    public void Migrate(JsonObject project)
    {
        // Sem alterações estruturais.
    }
}
