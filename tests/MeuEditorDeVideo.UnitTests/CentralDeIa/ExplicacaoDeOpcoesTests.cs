using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.UnitTests.CentralDeIa;

public sealed class ExplicacaoDeOpcoesTests
{
    [Theory]
    [InlineData("aspect_ratio", "16:9")]
    [InlineData("aspect_ratio", "widescreen_16_9")]
    [InlineData("aspect_ratio", "social_story_9_16")]
    [InlineData("aspect_ratio", "smartphone_horizontal_20_9")]
    [InlineData("aspect_ratio", "auto")]
    [InlineData("resolution", "1080P")]
    [InlineData("resolution", "2k")]
    [InlineData("duration", "7")]
    [InlineData("output_format", "PNG")]
    [InlineData("output_format", "mp3_44100_128")]
    [InlineData("outputFormat", "WEBM")]
    [InlineData("quality", "xhigh")]
    [InlineData("thinking_level", "minimal")]
    [InlineData("camera_motion", "jib_up")]
    public void Opcoes_conhecidas_tem_explicacao(string parametro, string valor) =>
        Assert.False(string.IsNullOrWhiteSpace(ExplicacaoDeOpcoes.For(parametro, valor)), $"{parametro} = {valor}");

    [Theory]
    [InlineData("aspect_ratio", "99:1")]
    [InlineData("campo_desconhecido", "x")]
    [InlineData("quality", "")]
    public void Opcao_desconhecida_devolve_texto_vazio(string parametro, string valor) =>
        Assert.Equal("", ExplicacaoDeOpcoes.For(parametro, valor));

    [Fact]
    public void Duracao_cita_os_segundos() => Assert.Contains("12", ExplicacaoDeOpcoes.For("duration", "12"));

    [Fact]
    public void Apelido_de_proporcao_tem_o_mesmo_texto_da_proporcao() =>
        Assert.Equal(ExplicacaoDeOpcoes.For("aspect_ratio", "9:16"), ExplicacaoDeOpcoes.For("aspect_ratio", "social_story_9_16"));
}
