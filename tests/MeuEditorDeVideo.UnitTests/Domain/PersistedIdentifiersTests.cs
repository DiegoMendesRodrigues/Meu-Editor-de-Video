// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO;
using System.Reflection;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Services;

namespace MeuEditorDeVideo.UnitTests.Domain;

/// <summary>
/// Trava os identificadores que ficam gravados em arquivos do usuário: tipos e parâmetros de efeito e valores de enum
/// (no .med) e ids de atalho (no settings.json). Renomear ou remover um deles abre projetos antigos com o efeito
/// perdido ou com valores zerados, sem aviso. O teste compara com <c>identificadores-persistidos.txt</c>: acrescentar
/// é permitido; renomear ou remover só com uma migração (MedMigrations.cs) e a atualização consciente do arquivo
/// (MED_ATUALIZAR_IDENTIFICADORES=1 regrava a lista atual).
/// </summary>
public sealed class PersistedIdentifiersTests
{
    private static readonly Type[] PersistedEnums =
    [
        typeof(MaskKind), typeof(MaskMode), typeof(ShapeKind), typeof(MediaKind), typeof(StorageMode), typeof(ColorProfile),
        typeof(TextKind), typeof(TextAlign), typeof(TextAnchor), typeof(TextAnimationKind), typeof(TrackKind), typeof(BlendMode),
        typeof(Easing), typeof(TransitionKind), typeof(FaceAnchorPoint),
    ];

    private static string GoldenPath => Path.Combine(FindRepository(), "tests", "MeuEditorDeVideo.UnitTests", "Domain", "identificadores-persistidos.txt");

    private static string FindRepository()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) return dir.FullName;
        throw new InvalidOperationException("Raiz do repositório não encontrada.");
    }

    private static List<string> Current()
    {
        var lines = new List<string>();
        foreach (var f in typeof(EffectCatalog).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                     .Where(f => f.IsLiteral && f.FieldType == typeof(string)))
            lines.Add("efeito " + f.GetRawConstantValue());
        foreach (var d in EffectCatalog.All)
        {
            lines.Add("efeito " + d.Type);
            foreach (var p in d.Parameters) lines.Add($"parametro {d.Type} {p.Key}");
        }
        foreach (var t in PersistedEnums)
            foreach (var name in Enum.GetNames(t)) lines.Add($"enum {t.Name} {name}");
        foreach (var a in ShortcutCatalog.All) lines.Add("atalho " + a.Id);
        return [.. lines.Distinct().Order(StringComparer.Ordinal)];
    }

    [Fact]
    public void Identificadores_persistidos_nao_foram_renomeados_nem_removidos()
    {
        var current = Current();
        if (Environment.GetEnvironmentVariable("MED_ATUALIZAR_IDENTIFICADORES") == "1")
        {
            File.WriteAllText(GoldenPath, string.Join("\n", current) + "\n");
            return;
        }

        var golden = File.ReadAllLines(GoldenPath).Where(l => l.Length > 0 && !l.StartsWith('#')).ToList();
        var missing = golden.Except(current).ToList();
        Assert.True(missing.Count == 0,
            "Identificadores persistidos removidos ou renomeados (projetos e configurações antigos deixariam de funcionar). " +
            "Mantenha o identificador ou crie uma migração em MedMigrations.cs e só então atualize identificadores-persistidos.txt:\n"
            + string.Join("\n", missing));
    }

    [Fact]
    public void A_lista_travada_cobre_efeitos_enums_e_atalhos()
    {
        var golden = File.ReadAllLines(GoldenPath);
        Assert.Contains("efeito color.adjust", golden);
        Assert.Contains("enum TransitionKind Dissolve", golden);
        Assert.Contains("atalho projeto.novo", golden);
        Assert.Contains(golden, l => l.StartsWith("parametro ", StringComparison.Ordinal));
    }
}
