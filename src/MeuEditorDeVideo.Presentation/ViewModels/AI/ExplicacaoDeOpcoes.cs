using System.Globalization;
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>
/// Explicação, em português, da finalidade de cada opção das listas do formulário de um endpoint (proporção, resolução, formato,
/// qualidade…). O catálogo só traz os valores técnicos (<c>16:9</c>, <c>xhigh</c>, <c>magnific_sparkle</c>); aqui eles ganham uma frase
/// que diz para que serve a opção. O texto é traduzido com <see cref="Translator"/>; um valor sem explicação devolve texto vazio.
/// </summary>
public static class ExplicacaoDeOpcoes
{
    private static readonly StringComparer Cmp = StringComparer.OrdinalIgnoreCase;

    /// <summary>Explicação traduzida da opção <paramref name="value"/> do campo <paramref name="parameter"/>; vazia se não houver.</summary>
    public static string For(string parameter, string value)
    {
        var text = Lookup(parameter, value);
        if (text.Length == 0) return "";
        // A duração é o único texto com número: "{0}" leva os segundos depois de traduzido.
        return text.Contains("{0}") && int.TryParse(value.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            ? Translator.F(text, seconds)
            : Translator.T(text);
    }

    /// <summary>Explicação em pt-BR (a língua de origem, antes de traduzir).</summary>
    internal static string Lookup(string parameter, string value)
    {
        if (string.IsNullOrWhiteSpace(parameter) || string.IsNullOrWhiteSpace(value)) return "";
        var v = value.Trim();
        var p = parameter.Trim();

        if (Cmp.Equals(p, "aspect_ratio")) return Ratio(v);
        if (Cmp.Equals(p, "duration")) return Duration(v);
        if (Cmp.Equals(p, "resolution")) return Resolution(v);
        if (Cmp.Equals(p, "output_format") || Cmp.Equals(p, "outputFormat")) return Format(v);

        var key = p switch
        {
            "reasoning_effort" or "reasoning_level" or "thinking_level" => "reasoning",
            _ => p.ToLowerInvariant(),
        };
        return Tables.TryGetValue(key, out var table) && table.TryGetValue(v, out var text) ? text : "";
    }

    // ------------------------------------------------------------------ proporção

    private static string Ratio(string value)
    {
        if (Cmp.Equals(value, "auto") || Cmp.Equals(value, "adaptive"))
            return "O modelo escolhe a proporção sozinho, a partir do seu pedido (ou da imagem enviada).";
        // "16:9", "widescreen_16_9", "social_story_9_16": a proporção são os dois últimos números, separados por ":" ou "_".
        var parts = value.Split(':', '_');
        if (parts.Length < 2) return "";
        return Ratios.TryGetValue($"{parts[^2]}:{parts[^1]}", out var text) ? text : "";
    }

    private static readonly Dictionary<string, string> Ratios = new()
    {
        ["1:1"] = "Quadrado. Serve para fotos de perfil, ícones, capas de álbum e publicações de feed.",
        ["1:2"] = "Vertical bem alto (metade da largura). Serve para cartazes e faixas verticais.",
        ["1:4"] = "Faixa vertical estreita. Serve para banners laterais e rolagens longas.",
        ["1:8"] = "Faixa vertical extrema. Uso raro: banners muito altos e estreitos.",
        ["2:1"] = "Horizontal panorâmico (o dobro da largura). Serve para capas e cabeçalhos de página.",
        ["2:3"] = "Vertical de retrato. Serve para retratos, pôsteres e cartazes.",
        ["3:2"] = "Horizontal de fotografia, a proporção das câmeras fotográficas. Serve para fotos de paisagem e de eventos.",
        ["3:4"] = "Vertical clássico. Serve para retratos e pôsteres.",
        ["4:1"] = "Faixa horizontal larga. Serve para banners e cabeçalhos.",
        ["4:3"] = "Horizontal clássico, como as TVs antigas e os tablets. Serve para apresentações e vídeos tradicionais.",
        ["4:5"] = "Vertical para feed. Serve para publicações de Instagram e redes sociais.",
        ["5:4"] = "Quase quadrado, um pouco mais largo que alto. Serve para fotos impressas e publicações de feed.",
        ["5:7"] = "Vertical um pouco mais alto que 3:4. Serve para retratos e capas de revista.",
        ["7:5"] = "Horizontal um pouco mais baixo que 3:2. Serve para fotos e cartões.",
        ["8:1"] = "Faixa horizontal extrema. Uso raro: banners muito largos e baixos.",
        ["9:16"] = "Vertical de celular. Serve para Reels, Stories, Shorts e TikTok.",
        ["9:20"] = "Vertical alto, como a tela de um celular moderno em pé. Serve para vídeos de celular.",
        ["16:9"] = "Horizontal de TV, YouTube e computador. É a proporção padrão de vídeo.",
        ["20:9"] = "Horizontal bem largo, como um celular moderno deitado. Serve para vídeos de celular na horizontal.",
        ["21:9"] = "Ultrapanorâmico, a proporção do cinema. Serve para cenas amplas e aparência de filme.",
    };

    // ------------------------------------------------------------------ duração

    private static string Duration(string value)
    {
        if (Cmp.Equals(value, "auto")) return "O modelo escolhe a duração do vídeo conforme o seu pedido.";
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0
            ? "Vídeo de {0} segundos. O custo cresce com a duração."
            : "";
    }

    // ------------------------------------------------------------------ resolução

    private static string Resolution(string value) => value.ToLowerInvariant() switch
    {
        "360p" => "Qualidade básica (640×360). Serve para testes rápidos; é a mais barata.",
        "480p" => "Qualidade padrão baixa (854×480). Serve para rascunhos e testes com custo menor.",
        "540p" => "Qualidade intermediária baixa (960×540). Serve para rascunhos mais nítidos.",
        "720p" => "HD (1280×720). Bom equilíbrio entre qualidade e custo para a maioria dos usos.",
        "768p" => "Qualidade próxima do HD (1366×768 no formato horizontal). Bom equilíbrio entre qualidade e custo.",
        "768sq" => "Quadrado de 768×768. Serve para vídeos no formato quadrado.",
        "1080p" => "Full HD (1920×1080). Serve para entrega final e telas grandes; custa mais.",
        "1440p" => "Quad HD (2560×1440). Mais nitidez que o Full HD; custa mais e demora mais.",
        "2160p" => "4K (3840×2160). A maior qualidade de vídeo; é a mais cara e a mais lenta.",
        "1k" => "Cerca de 1000 pixels no lado maior. Boa para uso na tela e na internet; é a mais barata.",
        "1.5k" => "Cerca de 1500 pixels no lado maior. Mais detalhe que 1K, com custo intermediário.",
        "2k" => "Cerca de 2000 pixels no lado maior. Serve para telas grandes e impressões pequenas; custa mais.",
        "4k" => "Cerca de 4000 pixels no lado maior. Serve para impressão e cortes de detalhe; é a mais cara e a mais lenta.",
        _ => "",
    };

    // ------------------------------------------------------------------ formato de saída

    private static string Format(string value)
    {
        var v = value.ToLowerInvariant();
        return v switch
        {
            "png" => "Imagem sem perda de qualidade e com suporte a transparência. Serve para edição e para logotipos; o arquivo é maior.",
            "jpg" or "jpeg" => "Imagem comprimida, com arquivo pequeno. Serve para fotos e uso na internet; não guarda transparência.",
            "webp" => "Imagem moderna, pequena e de boa qualidade, com transparência. Serve para a internet; alguns programas antigos não abrem.",
            "mp4" => "Vídeo MP4, aberto por quase todos os programas e aparelhos. É a escolha mais segura para vídeo.",
            "mov" => "Vídeo MOV (QuickTime). Serve para edição profissional, principalmente em programas da Apple.",
            "webm" => "Vídeo WebM, leve e feito para a internet. Alguns editores não abrem.",
            "mp3_22050_32" => "MP3 de 22,05 kHz a 32 kbps. Arquivo bem pequeno e qualidade simples; serve para rascunhos de voz.",
            "mp3_44100_64" => "MP3 de 44,1 kHz a 64 kbps. Arquivo pequeno e qualidade boa para voz falada.",
            "mp3_44100_96" => "MP3 de 44,1 kHz a 96 kbps. Qualidade boa para voz e trilhas simples, com arquivo moderado.",
            "mp3_44100_128" => "MP3 de 44,1 kHz a 128 kbps. Qualidade alta e padrão da maioria dos serviços de áudio.",
            "wav_24000" => "WAV sem compressão a 24 kHz. Qualidade fiel da voz, com arquivo grande; serve para edição.",
            "wav_48000" => "WAV sem compressão a 48 kHz. Qualidade de estúdio e padrão de vídeo profissional; é o arquivo maior.",
            _ => "",
        };
    }

    // ------------------------------------------------------------------ demais listas

    private static readonly Dictionary<string, Dictionary<string, string>> Tables = new(Cmp)
    {
        ["apply_text_normalization"] = new(Cmp)
        {
            ["auto"] = "O provedor decide se escreve por extenso números, datas e siglas antes de falar.",
            ["on"] = "Sempre escreve por extenso antes de falar: \"12\" vira \"doze\". Evita erros de leitura de números e siglas.",
            ["off"] = "Lê o texto exatamente como foi escrito. Use quando você já escreveu números e siglas por extenso.",
        },
        ["background"] = new(Cmp)
        {
            ["auto"] = "O modelo decide o fundo mais adequado ao pedido.",
            ["opaque"] = "Fundo sólido, sem transparência. É o normal para fotos e cenas completas.",
            ["transparent"] = "Fundo transparente. Serve para logotipos, ícones e recortes que serão postos sobre outra imagem.",
        },
        ["bitrate_mode"] = new(Cmp)
        {
            ["standard"] = "Taxa de dados padrão. Arquivo menor e qualidade boa para a maioria dos usos.",
            ["high"] = "Taxa de dados alta. Mais qualidade de imagem e arquivo maior.",
        },
        ["camera_motion"] = new(Cmp)
        {
            ["static"] = "Câmera parada: o movimento fica só na cena.",
            ["dolly_in"] = "A câmera avança em direção ao assunto, aproximando a cena.",
            ["dolly_out"] = "A câmera recua, afastando-se do assunto e mostrando mais da cena.",
            ["dolly_left"] = "A câmera desliza para a esquerda, acompanhando a cena de lado.",
            ["dolly_right"] = "A câmera desliza para a direita, acompanhando a cena de lado.",
            ["jib_up"] = "A câmera sobe, como num guindaste, revelando a cena de cima.",
            ["jib_down"] = "A câmera desce, como num guindaste, aproximando-se do nível do chão.",
            ["focus_shift"] = "O foco passa de um elemento da cena para outro, sem mover a câmera.",
        },
        ["codec"] = new(Cmp)
        {
            ["auto"] = "O provedor escolhe o codec de vídeo mais adequado.",
            ["h264"] = "H.264: abre em quase todos os programas e aparelhos. É a escolha mais compatível.",
            ["h265"] = "H.265 (HEVC): arquivo menor para a mesma qualidade, mas alguns aparelhos e programas antigos não abrem.",
        },
        ["engine"] = new(Cmp)
        {
            ["automatic"] = "O Magnific escolhe o motor mais adequado à imagem.",
            ["magnific_illusio"] = "Motor Illusio: resultado mais suave, indicado para ilustrações, paisagens e retratos.",
            ["magnific_sharpy"] = "Motor Sharpy: resultado mais nítido e detalhado, indicado para fotografias realistas e produtos.",
            ["magnific_sparkle"] = "Motor Sparkle: equilíbrio entre nitidez e suavidade, com mais brilho e detalhe. Serve para uso geral.",
        },
        ["enhance_prompt_mode"] = new(Cmp)
        {
            ["standard"] = "Melhora o seu texto com mais detalhes antes de gerar. Resultado mais rico, com um pouco mais de espera.",
            ["fast"] = "Melhora o seu texto de forma rápida e simples. Gasta menos tempo.",
        },
        ["image_size"] = new(Cmp)
        {
            ["auto"] = "O modelo escolhe o tamanho da imagem conforme o seu pedido.",
            ["auto_1k"] = "O modelo escolhe a proporção e a imagem tem cerca de 1000 pixels no lado maior. É a opção mais barata.",
            ["auto_1.5k"] = "O modelo escolhe a proporção e a imagem tem cerca de 1500 pixels no lado maior. Custo intermediário.",
            ["auto_2k"] = "O modelo escolhe a proporção e a imagem tem cerca de 2000 pixels no lado maior. Mais detalhe e custo maior.",
            ["square"] = "Quadrado em tamanho padrão. Serve para ícones, avatares e publicações de feed.",
            ["square_hd"] = "Quadrado em alta definição. Mais detalhe que o quadrado padrão, com custo um pouco maior.",
            ["landscape_4_3"] = "Horizontal 4:3, como as TVs antigas e os tablets. Serve para apresentações.",
            ["landscape_16_9"] = "Horizontal 16:9, de TV e YouTube. Serve para capas de vídeo e telas de computador.",
            ["portrait_4_3"] = "Vertical 3:4. Serve para retratos e pôsteres.",
            ["portrait_16_9"] = "Vertical 9:16, de celular. Serve para Stories, Reels e Shorts.",
        },
        ["model"] = new(Cmp)
        {
            ["realism"] = "Aparência de fotografia natural, com texturas e luz realistas.",
            ["super_real"] = "Realismo ainda mais forte, com muito detalhe de pele, tecido e materiais.",
            ["fluid"] = "Segue bem o texto do pedido e é rápido. Serve para ideias e variações.",
            ["zen"] = "Imagens limpas e suaves, com menos detalhe e menos ruído visual.",
            ["flexible"] = "Estilo mais livre e artístico. Serve para ilustrações e composições criativas.",
            ["editorial_portraits"] = "Retratos com aparência de revista e de ensaio fotográfico profissional.",
        },
        ["optimized_for"] = new(Cmp)
        {
            ["standard"] = "Ajuste geral, bom para qualquer tipo de imagem.",
            ["soft_portraits"] = "Retratos suaves, com pele natural e pouca aspereza.",
            ["hard_portraits"] = "Retratos marcantes, com mais contraste e textura.",
            ["films_n_photography"] = "Cenas de filme e fotografia, com aparência de câmera e luz natural.",
            ["nature_n_landscapes"] = "Paisagens e natureza, com realce de folhagem, céu e água.",
            ["art_n_illustration"] = "Arte e ilustração, preservando traços e cores desenhados.",
            ["3d_renders"] = "Imagens feitas em 3D, com superfícies limpas e luz de render.",
            ["science_fiction_n_horror"] = "Ficção científica e terror, com atmosfera escura e detalhes marcantes.",
            ["videogame_assets"] = "Elementos de jogo, como personagens, itens e cenários estilizados.",
        },
        ["prompt_expansion_mode"] = new(Cmp)
        {
            ["disabled"] = "Usa o seu texto exatamente como foi escrito, sem acrescentar nada.",
            ["balanced"] = "Acrescenta detalhes ao seu texto de forma moderada, mantendo o rumo do pedido.",
            ["quality"] = "Reescreve o seu texto com mais detalhes para buscar o melhor resultado. Demora um pouco mais.",
        },
        ["quality"] = new(Cmp)
        {
            ["auto"] = "O modelo escolhe a qualidade conforme o pedido.",
            ["low"] = "Qualidade baixa: mais rápida e mais barata. Serve para testes e rascunhos.",
            ["medium"] = "Qualidade média: bom equilíbrio entre custo, velocidade e detalhe.",
            ["high"] = "Qualidade alta: mais detalhe e mais nitidez, com custo e tempo maiores.",
            ["xhigh"] = "Qualidade muito alta: o máximo de detalhe, mais caro e mais lento.",
            ["max"] = "Qualidade máxima: o melhor resultado possível, com o maior custo e a maior espera.",
        },
        ["reasoning"] = new(Cmp)
        {
            ["minimal"] = "Raciocínio mínimo: resposta bem rápida, com pouca análise. Serve para pedidos simples.",
            ["low"] = "Raciocínio baixo: pensa pouco antes de responder; é mais rápido e mais barato.",
            ["medium"] = "Raciocínio médio: equilíbrio entre qualidade da análise, tempo e custo.",
            ["high"] = "Raciocínio alto: analisa mais antes de responder, para pedidos complexos; demora mais e custa mais.",
        },
        ["safety_tolerance"] = new(Cmp)
        {
            ["1"] = "Nível 1: o filtro de segurança é o mais rígido e bloqueia mais conteúdo.",
            ["2"] = "Nível 2: filtro rígido. É o ajuste recomendado para a maioria dos usos.",
            ["3"] = "Nível 3: filtro um pouco mais permissivo.",
            ["4"] = "Nível 4: filtro intermediário, que bloqueia menos conteúdo.",
            ["5"] = "Nível 5: filtro permissivo, que bloqueia pouco conteúdo.",
            ["6"] = "Nível 6: o filtro de segurança é o mais permissivo e bloqueia menos conteúdo.",
        },
        ["scale_factor"] = new(Cmp)
        {
            ["2x"] = "Dobra a largura e a altura da imagem (4 vezes mais pixels). Ampliação mais segura e rápida.",
            ["4x"] = "Quadruplica a largura e a altura. Serve para imagens pequenas que serão impressas ou mostradas em tela grande.",
            ["8x"] = "Multiplica por 8 a largura e a altura. Pode inventar detalhes; use em imagens bem pequenas.",
            ["16x"] = "Multiplica por 16 a largura e a altura. Ampliação extrema: o modelo inventa muito detalhe, e o custo é alto.",
        },
        ["size"] = new(Cmp)
        {
            ["auto"] = "O modelo escolhe o tamanho da imagem conforme o seu pedido.",
            ["1024x1024"] = "Quadrado de 1024×1024. Serve para ícones, avatares e publicações de feed.",
            ["1024x1536"] = "Vertical de 1024×1536 (2:3). Serve para retratos, pôsteres e Stories.",
            ["1536x1024"] = "Horizontal de 1536×1024 (3:2). Serve para fotos de paisagem e capas.",
            ["1280*720"] = "Horizontal HD de 1280×720 (16:9). Serve para vídeos de TV e YouTube.",
            ["720*1280"] = "Vertical HD de 720×1280 (9:16). Serve para vídeos de celular, Reels e Stories.",
        },
        ["style"] = new(Cmp)
        {
            ["anime"] = "Estilo de animação japonesa: contornos marcados, olhos grandes e cores vivas.",
            ["3d_animation"] = "Estilo de filme de animação em 3D, com personagens arredondados e luz de estúdio.",
            ["clay"] = "Estilo de massinha, como animação em stop motion com bonecos de argila.",
            ["comic"] = "Estilo de história em quadrinhos, com traços fortes e cores chapadas.",
            ["cyberpunk"] = "Estilo cyberpunk: cidade futurista, luzes de neon e clima noturno.",
        },
        ["thinking_type"] = new(Cmp)
        {
            ["auto"] = "O modelo decide se precisa pensar antes de responder.",
            ["enabled"] = "O modelo sempre pensa antes de responder. Melhora pedidos complexos, mas demora mais e custa mais.",
            ["disabled"] = "O modelo responde direto, sem pensar antes. É mais rápido e mais barato.",
        },
        ["timestamps_granularity"] = new(Cmp)
        {
            ["none"] = "Não marca o tempo: devolve só o texto transcrito.",
            ["word"] = "Marca o tempo de início e de fim de cada palavra. Serve para legendas sincronizadas.",
            ["character"] = "Marca o tempo de cada letra. Serve para animação de texto e sincronização muito precisa.",
        },
    };
}
