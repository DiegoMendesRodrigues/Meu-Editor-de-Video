// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.RegularExpressions;
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>
/// Unidade de cobrança do catálogo escrita depois de uma quantidade ("10 segundos de vídeo 480p"). O catálogo guarda a unidade no
/// singular e em português; o plural em português é montado aqui e traduzido inteiro, porque cada idioma tem a sua regra.
/// <c>scripts/extract-strings.py</c> (função <c>plural_da_unidade</c>) repete estas regras para gerar as chaves de tradução: mude os dois
/// juntos (<c>UnidadeDeCobrancaTests</c> confere).
/// </summary>
public static partial class UnidadeDeCobranca
{
    /// <summary>"10 segundos de vídeo", "1 imagem"; unidades que já têm número usam o sinal de vezes: "10 × 5 segundos de vídeo".</summary>
    public static string WithQuantity(decimal quantity, string unit) => $"{CentralDeIaTexto.Quantity(quantity)} {AfterQuantity(quantity, unit)}";

    /// <summary>Só a unidade, para mostrar ao lado do campo da quantidade.</summary>
    public static string AfterQuantity(decimal quantity, string unit)
    {
        var source = unit switch
        {
            "second" => "segundo",
            "image" => "imagem",
            "1k-tokens" => "mil tokens",
            "1k-characters" => "mil caracteres",
            "job" => "tarefa",
            _ => unit,
        };
        if (source.Length > 0 && char.IsDigit(source[0])) return "× " + Translator.T(source);
        return Translator.T(IsSingular(quantity, Translator.Language) ? source : Plural(source));
    }

    /// <summary>Português e francês usam o singular até antes de 2 ("1,5 segundo"); os demais idiomas, só em 1.</summary>
    public static bool IsSingular(decimal quantity, string language) =>
        language == "fr" || language.StartsWith("pt", StringComparison.Ordinal) ? Math.Abs(quantity) < 2 : quantity == 1;

    /// <summary>Plural em português da unidade do catálogo (a própria unidade, quando não muda: "mil tokens").</summary>
    public static string Plural(string unit)
    {
        var match = Head().Match(unit);
        if (!match.Success) return unit;
        var plural = match.Value switch
        {
            "imagem ampliada" => "imagens ampliadas",
            "imagem" => "imagens",
            "milhão" => "milhões",
            "megapixel (arredondado" => "megapixels (arredondados",
            "minuto iniciado" => "minutos iniciados",
            var word => word + "s",
        };
        return plural + unit[match.Length..];
    }

    [GeneratedRegex(@"^(imagem ampliada|imagem|milhão|megapixel \(arredondado|megapixel|minuto iniciado|minuto|segundo|hora|faixa|crédito|tarefa|vídeo|áudio)\b")]
    private static partial Regex Head();
}
