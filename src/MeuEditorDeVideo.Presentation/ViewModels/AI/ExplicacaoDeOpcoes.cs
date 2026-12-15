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
        var (text, args) = Resolve(parameter, value);
        if (text.Length == 0) return "";
        return args.Length > 0 ? Translator.F(text, args) : Translator.T(text);
    }

    /// <summary>Explicação em pt-BR (a língua de origem, antes de traduzir).</summary>
    internal static string Lookup(string parameter, string value) => Resolve(parameter, value).Text;

    /// <summary>Texto-modelo em pt-BR e os valores que entram nos "{0}" dele (duração, taxa de amostragem, idioma, nome da voz).</summary>
    private static (string Text, object[] Args) Resolve(string parameter, string value)
    {
        if (string.IsNullOrWhiteSpace(parameter) || string.IsNullOrWhiteSpace(value)) return ("", []);
        var v = value.Trim();
        var p = parameter.Trim();
        // Parâmetros aninhados da Runware ("settings.mode", "inputs.video"): vale o último nome.
        var dot = p.LastIndexOf('.');
        if (dot >= 0 && dot < p.Length - 1) p = p[(dot + 1)..];

        if (Cmp.Equals(p, "aspect_ratio") || Cmp.Equals(p, "ratio")) return (Ratio(v), []);
        if (Cmp.Equals(p, "duration")) return Duration(v);
        if (Cmp.Equals(p, "resolution") || Cmp.Equals(p, "target_resolution")) return (Resolution(v), []);
        if (Cmp.Equals(p, "output_format") || Cmp.Equals(p, "outputFormat") || Cmp.Equals(p, "format")) return Format(v);
        if (Cmp.Equals(p, "sample_rate")) return SampleRate(v);
        if (Cmp.Equals(p, "language") || Cmp.Equals(p, "language_code")) return Language(v);
        if (Cmp.Equals(p, "voice")) return Voice(v);

        var key = p.ToLowerInvariant() switch
        {
            "reasoning_effort" or "reasoning_level" or "thinking_level" or "thinkinglevel" => "reasoning",
            "magicprompt" => "magic_prompt",
            "editregion" => "edit_region",
            _ => p.ToLowerInvariant(),
        };
        return (Tables.TryGetValue(key, out var table) && table.TryGetValue(v, out var text) ? text : "", []);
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
        ["1:3"] = "Vertical bem alto (um terço da largura). Serve para cartazes e banners verticais.",
        ["1:4"] = "Faixa vertical estreita. Serve para banners laterais e rolagens longas.",
        ["1:8"] = "Faixa vertical extrema. Uso raro: banners muito altos e estreitos.",
        ["2:1"] = "Horizontal panorâmico (o dobro da largura). Serve para capas e cabeçalhos de página.",
        ["2:3"] = "Vertical de retrato. Serve para retratos, pôsteres e cartazes.",
        ["3:2"] = "Horizontal de fotografia, a proporção das câmeras fotográficas. Serve para fotos de paisagem e de eventos.",
        ["3:4"] = "Vertical clássico. Serve para retratos e pôsteres.",
        ["3:1"] = "Horizontal bem largo (o triplo da largura). Serve para banners e cabeçalhos.",
        ["5:2"] = "Panorâmico largo. Serve para capas, faixas e cabeçalhos de página.",
        ["4:1"] = "Faixa horizontal larga. Serve para banners e cabeçalhos.",
        ["4:3"] = "Horizontal clássico, como as TVs antigas e os tablets. Serve para apresentações e vídeos tradicionais.",
        ["4:5"] = "Vertical para feed. Serve para publicações de Instagram e redes sociais.",
        ["5:4"] = "Quase quadrado, um pouco mais largo que alto. Serve para fotos impressas e publicações de feed.",
        ["5:7"] = "Vertical um pouco mais alto que 3:4. Serve para retratos e capas de revista.",
        ["7:5"] = "Horizontal um pouco mais baixo que 3:2. Serve para fotos e cartões.",
        ["8:1"] = "Faixa horizontal extrema. Uso raro: banners muito largos e baixos.",
        ["9:16"] = "Vertical de celular. Serve para Reels, Stories, Shorts e TikTok.",
        ["9:21"] = "Vertical muito alto, como um celular alongado em pé. Serve para vídeos de celular em tela cheia.",
        ["9:20"] = "Vertical alto, como a tela de um celular moderno em pé. Serve para vídeos de celular.",
        ["16:9"] = "Horizontal de TV, YouTube e computador. É a proporção padrão de vídeo.",
        ["20:9"] = "Horizontal bem largo, como um celular moderno deitado. Serve para vídeos de celular na horizontal.",
        ["21:9"] = "Ultrapanorâmico, a proporção do cinema. Serve para cenas amplas e aparência de filme.",
    };

    // ------------------------------------------------------------------ duração

    private static (string Text, object[] Args) Duration(string value)
    {
        if (Cmp.Equals(value, "auto")) return ("O modelo escolhe a duração do vídeo conforme o seu pedido.", []);
        var digits = value.TrimEnd('s', 'S');
        return int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0
            ? ("Vídeo de {0} segundos. O custo cresce com a duração.", [n])
            : ("", []);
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
        "2.5k" => "Cerca de 2500 pixels no lado maior (por volta de 8 megapixels). Muito detalhe, com custo maior.",
        "3.5k" => "Cerca de 3500 pixels no lado maior (por volta de 12 megapixels). Detalhe de impressão, com custo e tempo maiores.",
        "auto" => "O modelo escolhe o tamanho conforme o seu pedido.",
        "3k" => "Cerca de 3000 pixels no lado maior (por volta de 8 megapixels). Muito detalhe, com custo e tempo maiores.",
        "4k" => "Cerca de 4000 pixels no lado maior. Serve para impressão e cortes de detalhe; é a mais cara e a mais lenta.",
        "8k" => "Cerca de 8000 pixels no lado maior. O máximo de detalhe, para impressão grande e recortes; é o mais caro e o mais lento.",
        _ => "",
    };

    // ------------------------------------------------------------------ formato de saída

    private static (string Text, object[] Args) Format(string value)
    {
        var v = value.ToLowerInvariant();
        // mp3_<taxa em Hz>_<kbps>: o ElevenLabs lista cada combinação.
        var parts = v.Split('_');
        if (parts is ["mp3", var hz, var kbps] && int.TryParse(hz, NumberStyles.None, CultureInfo.InvariantCulture, out var rate)
            && int.TryParse(kbps, NumberStyles.None, CultureInfo.InvariantCulture, out var bitrate) && !Fixed.ContainsKey(v))
            return ("MP3 de {0} kHz a {1} kbps. Quanto maior a taxa, melhor a qualidade e maior o arquivo.",
                [(rate / 1000.0).ToString("0.##", CultureInfo.CurrentCulture), bitrate]);
        return (Fixed.TryGetValue(v, out var text) ? text : "", []);
    }

    private static readonly Dictionary<string, string> Fixed = new(StringComparer.Ordinal)
    {
            ["png"] = "Imagem sem perda de qualidade e com suporte a transparência. Serve para edição e para logotipos; o arquivo é maior.",
            ["jpg"] = "Imagem comprimida, com arquivo pequeno. Serve para fotos e uso na internet; não guarda transparência.",
            ["jpeg"] = "Imagem comprimida, com arquivo pequeno. Serve para fotos e uso na internet; não guarda transparência.",
            ["svg"] = "Imagem vetorial SVG: não perde nitidez ao ampliar. Serve para logotipos e ilustrações simples.",
            ["webp"] = "Imagem moderna, pequena e de boa qualidade, com transparência. Serve para a internet; alguns programas antigos não abrem.",
            ["mp4"] = "Vídeo MP4, aberto por quase todos os programas e aparelhos. É a escolha mais segura para vídeo.",
            ["mov"] = "Vídeo MOV (QuickTime). Serve para edição profissional, principalmente em programas da Apple.",
            ["webm"] = "Vídeo WebM, leve e feito para a internet. Alguns editores não abrem.",
            ["mp3_22050_32"] = "MP3 de 22,05 kHz a 32 kbps. Arquivo bem pequeno e qualidade simples; serve para rascunhos de voz.",
            ["mp3_44100_64"] = "MP3 de 44,1 kHz a 64 kbps. Arquivo pequeno e qualidade boa para voz falada.",
            ["mp3_44100_96"] = "MP3 de 44,1 kHz a 96 kbps. Qualidade boa para voz e trilhas simples, com arquivo moderado.",
            ["mp3_44100_128"] = "MP3 de 44,1 kHz a 128 kbps. Qualidade alta e padrão da maioria dos serviços de áudio.",
            ["wav_24000"] = "WAV sem compressão a 24 kHz. Qualidade fiel da voz, com arquivo grande; serve para edição.",
            ["wav_48000"] = "WAV sem compressão a 48 kHz. Qualidade de estúdio e padrão de vídeo profissional; é o arquivo maior.",
        ["auto"] = "O provedor escolhe o formato do arquivo conforme o pedido.",
        ["gif"] = "Imagem animada GIF, leve e aberta em qualquer lugar; tem poucas cores e não serve para vídeo de qualidade.",
        ["matte"] = "Só a máscara do recorte, em preto e branco (matte), em vez da imagem com o fundo removido. Serve para compor em um editor.",
        ["mp3"] = "Áudio MP3 comprimido, aberto por quase todos os programas e aparelhos.",
        ["wav"] = "Áudio WAV sem compressão: qualidade fiel e arquivo grande; serve para edição.",
        ["flac"] = "Áudio FLAC comprimido sem perda de qualidade: fiel como o WAV, com arquivo menor.",
        ["ogg_opus"] = "Áudio OGG Opus comprimido, de boa qualidade com arquivo pequeno; aberto pela maioria dos programas atuais.",
    };

    private static (string Text, object[] Args) SampleRate(string value) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var hz) && hz > 0
            ? ("Taxa de amostragem de {0} kHz. Valores maiores dão som mais fiel e arquivos maiores.", [(hz / 1000.0).ToString("0.##", CultureInfo.CurrentCulture)])
            : ("", []);

    private static readonly Dictionary<string, string> LanguageNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ar"] = "العربية", ["ar-AE"] = "العربية (الإمارات)", ["ar-EG"] = "العربية (مصر)", ["ar-SA"] = "العربية (السعودية)", ["bn"] = "বাংলা",
        ["de"] = "Deutsch", ["en"] = "English", ["es"] = "Español", ["es-ES"] = "Español (España)", ["es-MX"] = "Español (México)",
        ["fr"] = "Français", ["hi"] = "हिन्दी", ["id"] = "Bahasa Indonesia", ["it"] = "Italiano", ["ja"] = "日本語", ["ko"] = "한국어",
        ["nl"] = "Nederlands", ["pl"] = "Polski", ["pt"] = "Português", ["pt-BR"] = "Português (Brasil)", ["pt-PT"] = "Português (Portugal)",
        ["ru"] = "Русский", ["sv"] = "Svenska", ["th"] = "ไทย", ["tr"] = "Türkçe", ["uk"] = "Українська", ["vi"] = "Tiếng Việt", ["zh"] = "中文",
        ["be"] = "Беларуская", ["bg"] = "Български", ["ca"] = "Català", ["cs"] = "Čeština", ["da"] = "Dansk", ["el"] = "Ελληνικά", ["fa"] = "فارسی",
        ["fi"] = "Suomi", ["he"] = "עברית", ["hr"] = "Hrvatski", ["hu"] = "Magyar", ["mk"] = "Македонски", ["ms"] = "Bahasa Melayu", ["ro"] = "Română",
        ["sk"] = "Slovenčina", ["sl"] = "Slovenščina", ["sr"] = "Српски", ["ta"] = "தமிழ்", ["tl"] = "Tagalog",
    };

    private static (string Text, object[] Args) Language(string value)
    {
        if (Cmp.Equals(value, "auto")) return ("O provedor detecta o idioma pelo texto.", []);
        return LanguageNames.TryGetValue(value, out var name) ? ("A fala é em {0}. Escolha o idioma do texto para a pronúncia sair correta.", [name]) : ("", []);
    }

    /// <summary>Vozes prontas da biblioteca padrão da ElevenLabs, que o catálogo identifica só pelo código.</summary>
    private static readonly Dictionary<string, string> ElevenLabsVoices = new(StringComparer.Ordinal)
    {
        ["CwhRBWXzGAHq8TQ4Fs17"] = "Roger", ["EXAVITQu4vr4xnSDxMaL"] = "Sarah", ["FGY2WhTYpPnrIDTdsKH5"] = "Laura", ["IKne3meq5aSn9XLyUdCD"] = "Charlie",
        ["JBFqnCBsd6RMkjVDRZzb"] = "George", ["N2lVS1w4EtoT3dr4eOWO"] = "Callum", ["SAz9YHcvj6GT2YYXdXww"] = "River", ["SOYHLrjzK2X1ezoPC6cr"] = "Harry",
        ["TX3LPaxmHKxFdv7VOQHJ"] = "Liam", ["Xb7hH8MSUJpSbSDYk0k2"] = "Alice", ["XrExE9yKIg1WjnnlVkGX"] = "Matilda", ["bIHbv24MWmeRgasZH58o"] = "Will",
        ["cgSgspJ2msm6clMCkdW9"] = "Jessica", ["cjVigY5qzO86Huf0OWal"] = "Eric", ["iP95p4xoKVk53GoZ742B"] = "Chris", ["nPczCjzI2devNBz1zQrb"] = "Brian",
        ["onwK4e9ZLuTAKqWW03F9"] = "Daniel", ["pFZP5JQG7iQjIQuC4Bku"] = "Lily", ["pNInz6obpgDQGcFmaJgB"] = "Adam", ["pqHfZKP75CvOlQylNhV4"] = "Bill",
    };

    private static (string Text, object[] Args) Voice(string value) =>
        ElevenLabsVoices.TryGetValue(value, out var name)
            ? ("Voz \"{0}\" da biblioteca padrão da ElevenLabs (o catálogo a identifica só pelo código). Ouça as amostras no site da ElevenLabs para escolher.", [name])
            : value.Length <= 24 && value.All(char.IsAsciiLetterOrDigit)
                ? ("Voz pronta \"{0}\" do provedor. O catálogo não descreve cada voz: experimente algumas para escolher a que combina com o seu vídeo.", [value])
                : ("", []);

    // ------------------------------------------------------------------ demais listas

    private static readonly Dictionary<string, Dictionary<string, string>> Tables = new(Cmp)
    {
        ["region"] = new(Cmp)
        {
            ["sg"] = "Singapura (código ap-southeast-1): região internacional do Alibaba, a mais usada fora da China, com o maior número de modelos Wan.",
            ["us"] = "Virgínia, EUA (código us-east-1): região dos Estados Unidos. Escolha-a se os dados precisam ficar nos EUA.",
            ["fra"] = "Frankfurt, Alemanha (código eu-central-1): região da Europa. Escolha-a se os dados precisam ficar na Europa.",
            ["tyo"] = "Tóquio, Japão (código ap-northeast-1): região do Japão, que exige um Workspace criado nela.",
            ["hk"] = "Hong Kong (código cn-hongkong): região de Hong Kong, que exige um Workspace criado nela.",
            ["bj"] = "Pequim, China continental (código cn-beijing): conta, chave e Workspace separados das regiões internacionais.",
        },
        ["shot_type"] = new(Cmp)
        {
            ["single"] = "Um único plano contínuo, sem cortes.",
            ["multi"] = "Vários planos (cortes de câmera) no mesmo vídeo. Só vale com a expansão do prompt ligada.",
        },
        ["grounding"] = new(Cmp)
        {
            ["auto"] = "O modelo decide sozinho se precisa buscar informações na web para a imagem.",
            ["force"] = "Sempre busca informações na web antes de gerar. Serve para temas atuais ou fatos que precisam estar certos.",
            ["off"] = "Não busca nada na web: usa só o que o modelo já sabe. É o mais rápido e barato.",
        },
        ["task"] = new(Cmp)
        {
            ["upscale"] = "Aumenta a resolução da imagem de referência, sem criar uma imagem nova. Não usa texto de pedido.",
        },
        ["magic_prompt"] = new(Cmp)
        {
            ["auto"] = "O modelo decide se reescreve o seu texto, conforme o conteúdo.",
            ["on"] = "Sempre melhora e detalha o seu texto antes de gerar. Bom para pedidos curtos.",
            ["off"] = "Usa o seu texto exatamente como foi escrito, sem acrescentar nada.",
        },
        ["operation"] = new(Cmp)
        {
            ["edit"] = "Altera o vídeo de origem conforme o seu pedido, mantendo o resto.",
            ["extend"] = "Continua o vídeo de origem além do último quadro, com um trecho novo.",
            ["reference"] = "Cria um vídeo novo guiado pelas imagens, vídeos e áudios de referência.",
        },
        ["edit_region"] = new(Cmp)
        {
            ["auto"] = "O modelo encontra sozinho a região da imagem que a edição deve alterar.",
            ["none"] = "Considera a imagem inteira, sem limitar a edição a uma região.",
        },
        ["acceleration"] = new(Cmp)
        {
            ["none"] = "Sem aceleração: a máxima fidelidade ao pedido, com geração mais lenta e cara.",
            ["regular"] = "Aceleração padrão: equilíbrio entre velocidade e qualidade.",
            ["high"] = "Aceleração alta: gera mais rápido, podendo perder um pouco de qualidade.",
        },
        ["complexity"] = new(Cmp)
        {
            ["low"] = "Planeja pouco antes de desenhar: mais rápido, bom para pedidos simples.",
            ["medium"] = "Planeja um pouco mais: melhora o layout de pedidos com vários elementos.",
            ["high"] = "Planeja bastante: melhora o layout de pedidos muito detalhados, com um pouco mais de espera.",
        },
        ["dynamic_range"] = new(Cmp)
        {
            ["sdr"] = "SDR: faixa dinâmica comum, que toca em qualquer tela.",
            ["hdr"] = "HDR: mais brilho e contraste, só aparece bem em telas compatíveis; exige resolução alta e custa mais.",
        },
        ["emotion"] = new(Cmp)
        {
            ["neutral"] = "Tom neutro, sem carga emocional.",
            ["happy"] = "Fala alegre e animada.",
            ["sad"] = "Fala triste e abatida.",
            ["angry"] = "Fala irritada, com mais força.",
            ["fearful"] = "Fala com medo, trêmula e tensa.",
            ["disgusted"] = "Fala de nojo ou desprezo.",
            ["surprised"] = "Fala de surpresa, com mais variação de tom.",
        },
        ["guidance_type"] = new(Cmp)
        {
            ["apg"] = "APG: orientação adaptativa, que costuma dar bom resultado na maioria dos casos.",
            ["cfg"] = "CFG: orientação clássica pelo texto, mais simples.",
            ["cfg_star"] = "CFG*: variação da orientação clássica, que pode seguir o texto de outro jeito. Para usuários avançados.",
        },
        ["mode"] = new(Cmp)
        {
            ["quality"] = "Prioriza a qualidade: o melhor resultado, mais lento e mais caro.",
            ["fast"] = "Prioriza a velocidade: mais rápido e barato, bom para rascunhos.",
            ["std"] = "Qualidade padrão (720p): mais rápida e barata.",
            ["pro"] = "Qualidade profissional (1080p): mais detalhe, mais lenta e mais cara.",
            ["4K"] = "Qualidade 4K (2160p): o máximo de detalhe, a mais lenta e a mais cara.",
            ["fun"] = "Movimento mais criativo e brincalhão.",
            ["normal"] = "Movimento equilibrado, o ajuste geral.",
            ["spicy"] = "Movimento mais intenso e dinâmico.",
            ["speed"] = "Modo rápido: processa mais depressa e custa menos; bom para a maioria dos vídeos.",
            ["precision"] = "Modo preciso: mais fiel e com acabamento melhor, mas demora mais e custa mais.",
            ["text_to_video"] = "Cria o vídeo só a partir do texto do pedido.",
            ["image_to_video"] = "Anima uma imagem de partida: o vídeo começa nela e segue o texto do pedido.",
            ["reference_to_video"] = "Cria um vídeo novo guiado por imagens, vídeos e áudios de referência (personagens, estilo, voz).",
        },
        ["omni_reference_task_type"] = new(Cmp)
        {
            ["auto"] = "O modelo decide como usar as referências, conforme o pedido.",
            ["reference"] = "Cria um vídeo novo guiado pelas referências (personagens, estilo, voz).",
            ["edit"] = "Edita o vídeo de referência conforme o pedido.",
            ["extend"] = "Prolonga o vídeo de referência com um novo trecho.",
        },
        ["operating_resolution"] = new(Cmp)
        {
            ["1024x1024"] = "Resolução interna de 1024×1024: a mais rápida; boa para imagens pequenas.",
            ["2048x2048"] = "Resolução interna de 2048×2048: bordas mais precisas em imagens grandes, mais lenta.",
            ["2304x2304"] = "Resolução interna de 2304×2304: a mais precisa, só vale com a variante \"General Use (Dynamic)\".",
        },
        ["prompt_optimization_mode"] = new(Cmp)
        {
            ["standard"] = "Reescreve o seu texto por completo antes de gerar: segue melhor pedidos longos e complexos.",
            ["fast"] = "Reescreve o seu texto de forma leve: gera bem mais rápido e segue menos os pedidos complexos.",
        },
        ["scheduler"] = new(Cmp)
        {
            ["euler"] = "Método Euler: mais rápido.",
            ["heun"] = "Método Heun: pode dar mais qualidade, com mais espera.",
        },
        ["upscale_factor"] = new(Cmp)
        {
            ["1"] = "1x: melhora a qualidade sem aumentar o tamanho da imagem.",
            ["2"] = "2x: dobra a largura e a altura da imagem.",
            ["4"] = "4x: quadruplica a largura e a altura; é o mais caro e o mais lento.",
        },
        ["upscale_mode"] = new(Cmp)
        {
            ["factor"] = "Multiplica o tamanho da imagem pelo fator escolhido.",
            ["target"] = "Amplia a imagem até a resolução-alvo escolhida.",
        },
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
            ["General Use (Light)"] = "Uso geral, versão leve: recorte rápido para a maioria das imagens.",
            ["General Use (Light 2K)"] = "Uso geral, versão leve para imagens grandes (até 2K).",
            ["General Use (Heavy)"] = "Uso geral, versão pesada: recorte mais preciso e mais lento.",
            ["General Use (Dynamic)"] = "Uso geral dinâmico: aceita a maior resolução interna (2304×2304) e adapta o recorte à imagem.",
            ["Matting"] = "Recorte de bordas finas, como cabelo e pelos, com transição suave.",
            ["Portrait"] = "Recorte pensado para pessoas e retratos.",
            ["heygen-voice-1"] = "Modelo de voz padrão da HeyGen: fala natural, com cobrança por uso.",
            ["heygen-voice-1-turbo"] = "Versão turbo da voz da HeyGen: gera mais depressa, para textos longos ou muitos pedidos.",
            ["heygen-voice-1-turbo-free"] = "Versão turbo gratuita da voz da HeyGen: só as 3 primeiras gerações de cada conta são grátis; depois exige uma das versões pagas.",
            ["clip"] = "Versão rápida: gera trechos curtos de música em pouco tempo.",
            ["pro"] = "Versão profissional: mais fiel ao pedido, com mais qualidade, e demora mais.",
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
            ["very_low"] = "Qualidade muito baixa: a mais barata e rápida. Serve só para testar ideias.",
            ["low"] = "Qualidade baixa: mais rápida e mais barata. Serve para testes e rascunhos.",
            ["medium"] = "Qualidade média: bom equilíbrio entre custo, velocidade e detalhe.",
            ["high"] = "Qualidade alta: mais detalhe e mais nitidez, com custo e tempo maiores.",
            ["xhigh"] = "Qualidade muito alta: o máximo de detalhe, mais caro e mais lento.",
            ["max"] = "Qualidade máxima: o melhor resultado possível, com o maior custo e a maior espera.",
        },
        ["prompt_enhancement"] = new(Cmp)
        {
            ["disabled"] = "Usa o seu texto exatamente como foi escrito.",
            ["turbo"] = "Melhora o texto de forma rápida e leve; permite vídeos longos (acima de 15 s).",
            ["quality"] = "Melhora o texto com mais cuidado, para um resultado melhor; é o ajuste padrão e permite vídeos longos.",
            ["ultraquality"] = "Reescreve o texto ao máximo para buscar a melhor qualidade; demora mais e limita o vídeo a 15 s.",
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
            ["1280*720"] = "Vídeo horizontal 16:9 em 720P (1280×720). Bom equilíbrio entre qualidade e custo.",
            ["720*1280"] = "Vídeo vertical 9:16 em 720P (720×1280). Serve para Reels, Stories e Shorts.",
            ["960*960"] = "Vídeo quadrado 1:1 em 720P (960×960). Serve para feeds de redes sociais.",
            ["1088*832"] = "Vídeo horizontal 4:3 em 720P (1088×832).",
            ["832*1088"] = "Vídeo vertical 3:4 em 720P (832×1088).",
            ["1920*1080"] = "Vídeo horizontal 16:9 em 1080P Full HD (1920×1080). Mais nítido, demora mais e custa mais.",
            ["1080*1920"] = "Vídeo vertical 9:16 em 1080P (1080×1920). Mais nítido, demora mais e custa mais.",
            ["1440*1440"] = "Vídeo quadrado 1:1 em 1080P (1440×1440). Mais nítido, demora mais e custa mais.",
            ["1632*1248"] = "Vídeo horizontal 4:3 em 1080P (1632×1248). Mais nítido, demora mais e custa mais.",
            ["1248*1632"] = "Vídeo vertical 3:4 em 1080P (1248×1632). Mais nítido, demora mais e custa mais.",
            ["auto"] = "O modelo escolhe o tamanho da imagem conforme o seu pedido.",
            ["1k"] = "Imagem de cerca de 1000 pixels no lado maior: a mais barata e rápida.",
            ["1.5k"] = "Imagem de cerca de 1500 pixels no lado maior: mais detalhe, com custo intermediário.",
            ["2k"] = "Imagem de cerca de 2000 pixels no lado maior: mais detalhe e custo maior.",
            ["3k"] = "Imagem de cerca de 3000 pixels no lado maior (por volta de 8 megapixels): muito detalhe, com custo e tempo maiores.",
            ["4k"] = "Imagem de cerca de 4000 pixels no lado maior: o máximo de detalhe, com o maior custo e tempo.",
            ["1024x1024"] = "Quadrado de 1024×1024. Serve para ícones, avatares e publicações de feed.",
            ["1024x1536"] = "Vertical de 1024×1536 (2:3). Serve para retratos, pôsteres e Stories.",
            ["1536x1024"] = "Horizontal de 1536×1024 (3:2). Serve para fotos de paisagem e capas.",
            ["1280*720"] = "Horizontal HD de 1280×720 (16:9). Serve para vídeos de TV e YouTube.",
            ["720*1280"] = "Vertical HD de 720×1280 (9:16). Serve para vídeos de celular, Reels e Stories.",
        },
        ["movement_amplitude"] = new(Cmp)
        {
            ["auto"] = "O modelo decide quanto movimento dar aos elementos da cena.",
            ["small"] = "Movimento discreto: cena mais calma e estável.",
            ["medium"] = "Movimento moderado: equilíbrio entre calma e ação.",
            ["large"] = "Movimento intenso: ação ampla; pode distorcer mais os detalhes.",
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
