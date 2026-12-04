// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;

namespace MeuEditorDeVideo.UnitTests.AI;

/// <summary>Lista "Idioma da fala" das legendas automáticas (Whisper) e o idioma inicial pela interface.</summary>
[Collection("Translator")] // lê SupportedLanguages.All, que os testes de pacotes de idioma alteram
public sealed class SpeechLanguageTests
{
    [Fact]
    public void Lista_tem_os_idiomas_da_interface_e_a_deteccao_por_ultimo()
    {
        var codes = AiInspectorViewModel.SpeechLanguages.Select(l => l.Value).ToList();

        Assert.Equal(["pt", "en", "es", "fr", "de", "auto"], codes);
        Assert.Equal("Francês", AiInspectorViewModel.SpeechLanguages.Single(l => l.Value == "fr").Label);
        Assert.Equal("Alemão", AiInspectorViewModel.SpeechLanguages.Single(l => l.Value == "de").Label);
    }

    [Fact]
    public void Todo_idioma_da_interface_tem_idioma_da_fala()
    {
        foreach (var (code, _) in SupportedLanguages.All)
            Assert.Equal(code.Split('-')[0], AiInspectorViewModel.DefaultSpeechLanguage(code).Value);
    }

    [Theory]
    [InlineData("pt-BR", "pt")]
    [InlineData("pt-PT", "pt")]
    [InlineData("en", "en")]
    [InlineData("es", "es")]
    [InlineData("fr", "fr")]
    [InlineData("de", "de")]
    [InlineData("FR", "fr")]
    [InlineData("it", "pt")]
    [InlineData("auto", "pt")]
    [InlineData("", "pt")]
    [InlineData(null, "pt")]
    public void Idioma_inicial_segue_a_interface(string? ui, string expected) =>
        Assert.Equal(expected, AiInspectorViewModel.DefaultSpeechLanguage(ui).Value);

    [Fact]
    public void Idioma_inicial_e_um_item_da_lista()
    {
        // O ComboBox seleciona por referência: o padrão tem de ser a mesma instância da lista.
        Assert.Contains(AiInspectorViewModel.DefaultSpeechLanguage("fr"), AiInspectorViewModel.SpeechLanguages);
        Assert.Same(AiInspectorViewModel.SpeechLanguages[0], AiInspectorViewModel.DefaultSpeechLanguage("xx"));
    }
}
