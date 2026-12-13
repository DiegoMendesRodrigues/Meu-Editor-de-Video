// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
// Gerado a partir de rótulos e textos fixos do assistente virtual sobre as IAs (pt-BR, en, es, fr, de).
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Application.Help;

/// <summary>Rótulos e textos fixos do conhecimento do assistente sobre as IAs, nos idiomas do programa (o pt-PT usa o pt-BR; os demais, o inglês).</summary>
internal sealed class AiHelpLabels(Dictionary<string, string> t, string[] capabilityNames)
{
    public string ChapterCloud => t["chapterCloud"];
    public string ChapterLocal => t["chapterLocal"];
    public string OverviewTitle => t["overviewTitle"];
    public string CompareTitle => t["compareTitle"];
    public string LocalListTitle => t["localListTitle"];
    public string LocalPrefix => t["localPrefix"];
    public string TopicCloud => t["topicCloud"];
    public string TopicLocal => t["topicLocal"];
    public string CloudIntro => t["cloudIntro"];
    public string CloudOverviewTitle => t["cloudOverviewTitle"];
    public string Providers => t["providers"];
    public string Manufacturers => t["manufacturers"];
    public string Models => t["models"];
    public string Accesses => t["accesses"];
    public string CatalogDate => t["catalogDate"];
    public string Provider => t["provider"];
    public string NeedsApi => t["needsApi"];
    public string NoApiBilling => t["noApiBilling"];
    public string Docs => t["docs"];
    public string Privacy => t["privacy"];
    public string ModelsOffered => t["modelsOffered"];
    public string Price => t["price"];
    public string NoPrice => t["noPrice"];
    public string Model => t["model"];
    public string Manufacturer => t["manufacturer"];
    public string Categories => t["categories"];
    public string WhatItDoes => t["whatItDoes"];
    public string WhereToUse => t["whereToUse"];
    public string RequiredFields => t["requiredFields"];
    public string CompareModelsFor => t["compareModelsFor"];
    public string OverviewText => t["overviewText"];
    public string CompareText => t["compareText"];
    public string LocalAis => t["localAis"];
    public string CloudModels => t["cloudModels"];
    public string LocalIntro => t["localIntro"];
    public string Enables => t["enables"];
    public string Download => t["download"];
    public string Memory => t["memory"];
    public string License => t["license"];
    public string GpuYes => t["gpuYes"];
    public string GpuNo => t["gpuNo"];
    public string DependsOn => t["dependsOn"];
    public string LocalHow => t["localHow"];
    public string Avail => t["avail"];
    public string Eval => t["eval"];
    public string Disc => t["disc"];
    public string Unavail => t["unavail"];

    public string Availability(CloudAvailability a) => a switch
    {
        CloudAvailability.Available => t["avail"],
        CloudAvailability.UnderEvaluation => t["eval"],
        CloudAvailability.Discontinued => t["disc"],
        _ => t["unavail"],
    };

    public string Capability(string id)
    {
        var i = Array.IndexOf(AiHelpKnowledge.CapabilityIds, id);
        return i >= 0 && i < capabilityNames.Length ? capabilityNames[i] : id;
    }

    public static AiHelpLabels For(string language) => Table[language switch
    {
        "pt-BR" or "pt-PT" or "" => "pt",
        "es" => "es",
        "fr" => "fr",
        "de" => "de",
        _ when language?.StartsWith("pt", StringComparison.OrdinalIgnoreCase) == true => "pt",
        _ => "en",
    }];

    public static readonly Dictionary<string, AiHelpLabels> Table = new()
    {
        ["pt"] = new(new Dictionary<string, string>
        {
            ["chapterCloud"] = "IAs do editor: Central de IA (nuvem)",
            ["chapterLocal"] = "IAs do editor: IAs locais e comparação",
            ["overviewTitle"] = "Visão geral das IAs do editor: locais e na nuvem",
            ["compareTitle"] = "Comparação entre IA local e IA na nuvem: qual escolher",
            ["localListTitle"] = "IAs locais: o que cada modelo faz",
            ["localPrefix"] = "IA local",
            ["topicCloud"] = "Central de IA (IA na nuvem)",
            ["topicLocal"] = "Inteligência artificial",
            ["cloudIntro"] = "A Central de IA conecta o editor a provedores externos de IA (nuvem) com a sua própria chave de API. É opcional, vem desligada e só envia algo depois que você confirma cada envio.",
            ["cloudOverviewTitle"] = "Central de IA (nuvem): provedores, fabricantes e modelos disponíveis",
            ["providers"] = "Provedores",
            ["manufacturers"] = "Fabricantes",
            ["models"] = "Modelos",
            ["accesses"] = "Acessos (modelo em um provedor)",
            ["catalogDate"] = "Catálogo atualizado em",
            ["provider"] = "Provedor",
            ["needsApi"] = "Cobra pela API, separada de assinaturas de produtos de consumo: é preciso uma chave de API e saldo na conta do provedor.",
            ["noApiBilling"] = "Não exige cobrança de API separada.",
            ["docs"] = "Documentação",
            ["privacy"] = "Privacidade",
            ["modelsOffered"] = "Modelos oferecidos no editor",
            ["price"] = "Preço",
            ["noPrice"] = "preço não informado no catálogo",
            ["model"] = "Modelo",
            ["manufacturer"] = "fabricante",
            ["categories"] = "Categorias",
            ["whatItDoes"] = "O que faz",
            ["whereToUse"] = "Onde usar (provedor, disponibilidade, preço)",
            ["requiredFields"] = "Campos obrigatórios",
            ["compareModelsFor"] = "Comparação de modelos para",
            ["overviewText"] = "O editor tem dois tipos de IA. As IAs locais rodam no seu computador (placa de vídeo ou processador), sem internet depois de instaladas, gratuitas e privadas: remover fundo, legendas, isolar voz e reduzir ruído, detectar cenas, melhorar imagem, ampliar vídeo 4×, retocar rosto, seleção inteligente de objetos (pincel inteligente) e o assistente virtual. As IAs na nuvem (Central de IA) geram vídeo, imagem, voz, música e texto em provedores externos, pagos por uso, só com a sua chave e o seu consentimento a cada envio.",
            ["compareText"] = "Comparação: IA local x IA na nuvem. Privacidade: a local não envia nada; a nuvem envia o conteúdo escolhido ao provedor, com consentimento. Custo: a local é gratuita (usa o seu computador); a nuvem cobra por uso (por segundo de vídeo, imagem, token ou caractere) na conta do provedor. Qualidade e recursos: a nuvem gera conteúdo novo (texto para vídeo, imagem para vídeo, vozes, música), que as locais não fazem; a local edita o seu material (recortar, limpar, ampliar). Velocidade: a local depende da sua placa de vídeo e memória; a nuvem depende da internet e da fila do provedor. Internet: a local funciona offline depois de instalada; a nuvem exige conexão. Para comparar preços de modelos, veja a seção de comparação do tipo de tarefa (por exemplo, texto para vídeo) ou o Comparador e o Simulador de custos da Central de IA.",
            ["localAis"] = "IAs locais no catálogo",
            ["cloudModels"] = "Modelos na nuvem",
            ["localIntro"] = "IAs locais instaláveis (rodam neste computador, sem enviar nada para a internet):",
            ["enables"] = "Habilita",
            ["download"] = "Download",
            ["memory"] = "Memória",
            ["license"] = "Licença",
            ["gpuYes"] = "usa a placa de vídeo quando disponível, com processador como alternativa",
            ["gpuNo"] = "roda no processador",
            ["dependsOn"] = "Depende de",
            ["localHow"] = "Como usar: instale o modelo em Ferramentas › Modelos de IAs Locais (ou pelo botão Instalar na aba do recurso) e use o recurso na aba IA Local ou Composição.",
            ["avail"] = "disponível",
            ["eval"] = "em avaliação",
            ["disc"] = "descontinuado",
            ["unavail"] = "indisponível",
        }, [
            "Isolamento de áudio",
            "Geração de avatar",
            "Remoção de fundo",
            "Imagem para imagem",
            "Imagem para vídeo",
            "Sincronia labial",
            "Geração de música",
            "Geração de prompt",
            "Efeitos sonoros",
            "Fala para texto",
            "Geração de texto",
            "Texto para imagem",
            "Texto para fala",
            "Texto para vídeo",
            "Ampliação (upscale)",
            "Vídeo para vídeo",
            "Tradução de vídeo",
            "Conversão de voz",
        ]),
        ["en"] = new(new Dictionary<string, string>
        {
            ["chapterCloud"] = "Editor AIs: AI Center (cloud)",
            ["chapterLocal"] = "Editor AIs: local AIs and comparison",
            ["overviewTitle"] = "Overview of the editor AIs: local and cloud",
            ["compareTitle"] = "Local AI vs cloud AI comparison: which to choose",
            ["localListTitle"] = "Local AIs: what each model does",
            ["localPrefix"] = "Local AI",
            ["topicCloud"] = "AI Center (cloud AI)",
            ["topicLocal"] = "Artificial intelligence",
            ["cloudIntro"] = "The AI Center connects the editor to external AI providers (cloud) using your own API key. It is optional, off by default and sends nothing until you confirm each upload.",
            ["cloudOverviewTitle"] = "AI Center (cloud): available providers, manufacturers and models",
            ["providers"] = "Providers",
            ["manufacturers"] = "Manufacturers",
            ["models"] = "Models",
            ["accesses"] = "Accesses (model at a provider)",
            ["catalogDate"] = "Catalog updated on",
            ["provider"] = "Provider",
            ["needsApi"] = "Billed through its API, separate from consumer subscriptions: you need an API key and a balance on the provider account.",
            ["noApiBilling"] = "No separate API billing required.",
            ["docs"] = "Documentation",
            ["privacy"] = "Privacy",
            ["modelsOffered"] = "Models offered in the editor",
            ["price"] = "Price",
            ["noPrice"] = "price not listed in the catalog",
            ["model"] = "Model",
            ["manufacturer"] = "manufacturer",
            ["categories"] = "Categories",
            ["whatItDoes"] = "What it does",
            ["whereToUse"] = "Where to use it (provider, availability, price)",
            ["requiredFields"] = "Required fields",
            ["compareModelsFor"] = "Model comparison for",
            ["overviewText"] = "The editor has two kinds of AI. Local AIs run on your computer (graphics card or processor), work offline once installed, are free and private: background removal, subtitles, voice isolation and noise reduction, scene detection, image enhancement, 4× video upscaling, face retouching, smart object selection (smart brush) and the virtual assistant. Cloud AIs (AI Center) generate video, images, voice, music and text on external providers, paid per use, only with your key and your consent on every upload.",
            ["compareText"] = "Comparison: local AI vs cloud AI. Privacy: local sends nothing; cloud sends the content you choose to the provider, with your consent. Cost: local is free (it uses your computer); cloud charges per use (per second of video, image, token or character) on the provider account. Quality and features: cloud generates new content (text to video, image to video, voices, music), which local models do not; local edits your own footage (cutting out, cleaning, enlarging). Speed: local depends on your graphics card and memory; cloud depends on the internet and the provider queue. Internet: local works offline once installed; cloud needs a connection. To compare model prices, see the comparison section for the task type (for example text to video) or the AI Center Price comparer and Cost simulator.",
            ["localAis"] = "Local AIs in the catalog",
            ["cloudModels"] = "Cloud models",
            ["localIntro"] = "Installable local AIs (they run on this computer and send nothing to the internet):",
            ["enables"] = "Enables",
            ["download"] = "Download",
            ["memory"] = "Memory",
            ["license"] = "License",
            ["gpuYes"] = "uses the graphics card when available, with the processor as a fallback",
            ["gpuNo"] = "runs on the processor",
            ["dependsOn"] = "Depends on",
            ["localHow"] = "How to use: install the model in Tools › Local AI models (or with the Install button in the feature tab) and use the feature in the Local AI or Composition tab.",
            ["avail"] = "available",
            ["eval"] = "under evaluation",
            ["disc"] = "discontinued",
            ["unavail"] = "unavailable",
        }, [
            "Audio isolation",
            "Avatar generation",
            "Background removal",
            "Image to image",
            "Image to video",
            "Lip sync",
            "Music generation",
            "Prompt generation",
            "Sound effects",
            "Speech to text",
            "Text generation",
            "Text to image",
            "Text to speech",
            "Text to video",
            "Upscale",
            "Video to video",
            "Video translation",
            "Voice conversion",
        ]),
        ["es"] = new(new Dictionary<string, string>
        {
            ["chapterCloud"] = "IAs del editor: Central de IA (nube)",
            ["chapterLocal"] = "IAs del editor: IAs locales y comparación",
            ["overviewTitle"] = "Resumen de las IAs del editor: locales y en la nube",
            ["compareTitle"] = "Comparación entre IA local e IA en la nube: cuál elegir",
            ["localListTitle"] = "IAs locales: qué hace cada modelo",
            ["localPrefix"] = "IA local",
            ["topicCloud"] = "Central de IA (IA en la nube)",
            ["topicLocal"] = "Inteligencia artificial",
            ["cloudIntro"] = "La Central de IA conecta el editor con proveedores externos de IA (nube) con su propia clave de API. Es opcional, viene desactivada y no envía nada hasta que usted confirma cada envío.",
            ["cloudOverviewTitle"] = "Central de IA (nube): proveedores, fabricantes y modelos disponibles",
            ["providers"] = "Proveedores",
            ["manufacturers"] = "Fabricantes",
            ["models"] = "Modelos",
            ["accesses"] = "Accesos (modelo en un proveedor)",
            ["catalogDate"] = "Catálogo actualizado el",
            ["provider"] = "Proveedor",
            ["needsApi"] = "Se cobra por la API, aparte de las suscripciones de consumo: hace falta una clave de API y saldo en la cuenta del proveedor.",
            ["noApiBilling"] = "No exige facturación de API aparte.",
            ["docs"] = "Documentación",
            ["privacy"] = "Privacidad",
            ["modelsOffered"] = "Modelos ofrecidos en el editor",
            ["price"] = "Precio",
            ["noPrice"] = "precio no indicado en el catálogo",
            ["model"] = "Modelo",
            ["manufacturer"] = "fabricante",
            ["categories"] = "Categorías",
            ["whatItDoes"] = "Qué hace",
            ["whereToUse"] = "Dónde usarlo (proveedor, disponibilidad, precio)",
            ["requiredFields"] = "Campos obligatorios",
            ["compareModelsFor"] = "Comparación de modelos para",
            ["overviewText"] = "El editor tiene dos tipos de IA. Las IAs locales se ejecutan en su equipo (tarjeta gráfica o procesador), funcionan sin internet una vez instaladas, son gratuitas y privadas: quitar fondo, subtítulos, aislar voz y reducir ruido, detectar escenas, mejorar imagen, ampliar vídeo 4×, retocar rostros, selección inteligente de objetos (pincel inteligente) y el asistente virtual. Las IAs en la nube (Central de IA) generan vídeo, imagen, voz, música y texto en proveedores externos, de pago por uso, solo con su clave y su consentimiento en cada envío.",
            ["compareText"] = "Comparación: IA local frente a IA en la nube. Privacidad: la local no envía nada; la nube envía el contenido elegido al proveedor, con su consentimiento. Coste: la local es gratuita (usa su equipo); la nube cobra por uso (por segundo de vídeo, imagen, token o carácter) en la cuenta del proveedor. Calidad y funciones: la nube genera contenido nuevo (texto a vídeo, imagen a vídeo, voces, música), que las locales no hacen; la local edita su material (recortar, limpiar, ampliar). Velocidad: la local depende de su tarjeta gráfica y memoria; la nube depende de internet y de la cola del proveedor. Internet: la local funciona sin conexión una vez instalada; la nube la exige. Para comparar precios de modelos, vea la sección de comparación del tipo de tarea (por ejemplo, texto a vídeo) o el Comparador de precios y el Simulador de costes de la Central de IA.",
            ["localAis"] = "IAs locales en el catálogo",
            ["cloudModels"] = "Modelos en la nube",
            ["localIntro"] = "IAs locales instalables (se ejecutan en este equipo y no envían nada a internet):",
            ["enables"] = "Habilita",
            ["download"] = "Descarga",
            ["memory"] = "Memoria",
            ["license"] = "Licencia",
            ["gpuYes"] = "usa la tarjeta gráfica si está disponible, con el procesador como alternativa",
            ["gpuNo"] = "se ejecuta en el procesador",
            ["dependsOn"] = "Depende de",
            ["localHow"] = "Cómo usarlo: instale el modelo en Herramientas › Modelos de IAs locales (o con el botón Instalar de la pestaña de la función) y use la función en la pestaña IA local o Composición.",
            ["avail"] = "disponible",
            ["eval"] = "en evaluación",
            ["disc"] = "descontinuado",
            ["unavail"] = "no disponible",
        }, [
            "Aislamiento de audio",
            "Generación de avatar",
            "Eliminación de fondo",
            "Imagen a imagen",
            "Imagen a vídeo",
            "Sincronización labial",
            "Generación de música",
            "Generación de prompts",
            "Efectos de sonido",
            "Voz a texto",
            "Generación de texto",
            "Texto a imagen",
            "Texto a voz",
            "Texto a vídeo",
            "Ampliación (upscale)",
            "Vídeo a vídeo",
            "Traducción de vídeo",
            "Conversión de voz",
        ]),
        ["fr"] = new(new Dictionary<string, string>
        {
            ["chapterCloud"] = "IA de l'éditeur : Centre d'IA (cloud)",
            ["chapterLocal"] = "IA de l'éditeur : IA locales et comparaison",
            ["overviewTitle"] = "Vue d'ensemble des IA de l'éditeur : locales et cloud",
            ["compareTitle"] = "Comparaison IA locale et IA cloud : laquelle choisir",
            ["localListTitle"] = "IA locales : ce que fait chaque modèle",
            ["localPrefix"] = "IA locale",
            ["topicCloud"] = "Centre d'IA (IA cloud)",
            ["topicLocal"] = "Intelligence artificielle",
            ["cloudIntro"] = "Le Centre d'IA relie l'éditeur à des fournisseurs d'IA externes (cloud) avec votre propre clé d'API. Il est facultatif, désactivé par défaut et n'envoie rien tant que vous ne confirmez pas chaque envoi.",
            ["cloudOverviewTitle"] = "Centre d'IA (cloud) : fournisseurs, fabricants et modèles disponibles",
            ["providers"] = "Fournisseurs",
            ["manufacturers"] = "Fabricants",
            ["models"] = "Modèles",
            ["accesses"] = "Accès (modèle chez un fournisseur)",
            ["catalogDate"] = "Catalogue mis à jour le",
            ["provider"] = "Fournisseur",
            ["needsApi"] = "Facturé via son API, séparément des abonnements grand public : il faut une clé d'API et un solde sur le compte du fournisseur.",
            ["noApiBilling"] = "Pas de facturation d'API séparée.",
            ["docs"] = "Documentation",
            ["privacy"] = "Confidentialité",
            ["modelsOffered"] = "Modèles proposés dans l'éditeur",
            ["price"] = "Prix",
            ["noPrice"] = "prix non indiqué dans le catalogue",
            ["model"] = "Modèle",
            ["manufacturer"] = "fabricant",
            ["categories"] = "Catégories",
            ["whatItDoes"] = "Ce qu'il fait",
            ["whereToUse"] = "Où l'utiliser (fournisseur, disponibilité, prix)",
            ["requiredFields"] = "Champs obligatoires",
            ["compareModelsFor"] = "Comparaison de modèles pour",
            ["overviewText"] = "L'éditeur a deux types d'IA. Les IA locales s'exécutent sur votre ordinateur (carte graphique ou processeur), fonctionnent hors ligne une fois installées, sont gratuites et privées : suppression de l'arrière-plan, sous-titres, isolation de la voix et réduction du bruit, détection de scènes, amélioration d'image, agrandissement vidéo 4×, retouche du visage, sélection intelligente d'objets (pinceau intelligent) et assistant virtuel. Les IA cloud (Centre d'IA) génèrent vidéo, image, voix, musique et texte chez des fournisseurs externes, payants à l'usage, uniquement avec votre clé et votre accord à chaque envoi.",
            ["compareText"] = "Comparaison : IA locale et IA cloud. Confidentialité : la locale n'envoie rien ; le cloud envoie le contenu choisi au fournisseur, avec votre accord. Coût : la locale est gratuite (elle utilise votre ordinateur) ; le cloud facture à l'usage (par seconde de vidéo, image, jeton ou caractère) sur le compte du fournisseur. Qualité et fonctions : le cloud génère du contenu nouveau (texte vers vidéo, image vers vidéo, voix, musique), ce que les locales ne font pas ; la locale retouche vos propres images (détourer, nettoyer, agrandir). Vitesse : la locale dépend de votre carte graphique et de votre mémoire ; le cloud dépend d'internet et de la file du fournisseur. Internet : la locale fonctionne hors ligne une fois installée ; le cloud exige une connexion. Pour comparer les prix des modèles, voyez la section de comparaison du type de tâche (par exemple texte vers vidéo) ou le Comparateur de prix et le Simulateur de coûts du Centre d'IA.",
            ["localAis"] = "IA locales dans le catalogue",
            ["cloudModels"] = "Modèles cloud",
            ["localIntro"] = "IA locales installables (elles s'exécutent sur cet ordinateur et n'envoient rien sur internet) :",
            ["enables"] = "Active",
            ["download"] = "Téléchargement",
            ["memory"] = "Mémoire",
            ["license"] = "Licence",
            ["gpuYes"] = "utilise la carte graphique si disponible, avec le processeur en secours",
            ["gpuNo"] = "s'exécute sur le processeur",
            ["dependsOn"] = "Dépend de",
            ["localHow"] = "Comment l'utiliser : installez le modèle dans Outils › Modèles d'IA locales (ou avec le bouton Installer de l'onglet de la fonction) et utilisez la fonction dans l'onglet IA locale ou Composition.",
            ["avail"] = "disponible",
            ["eval"] = "en évaluation",
            ["disc"] = "abandonné",
            ["unavail"] = "indisponible",
        }, [
            "Isolation audio",
            "Génération d'avatar",
            "Suppression de l'arrière-plan",
            "Image vers image",
            "Image vers vidéo",
            "Synchronisation labiale",
            "Génération de musique",
            "Génération de prompt",
            "Effets sonores",
            "Parole vers texte",
            "Génération de texte",
            "Texte vers image",
            "Texte vers parole",
            "Texte vers vidéo",
            "Agrandissement (upscale)",
            "Vidéo vers vidéo",
            "Traduction vidéo",
            "Conversion de voix",
        ]),
        ["de"] = new(new Dictionary<string, string>
        {
            ["chapterCloud"] = "KI des Editors: KI-Zentrale (Cloud)",
            ["chapterLocal"] = "KI des Editors: lokale KI und Vergleich",
            ["overviewTitle"] = "Überblick über die KI des Editors: lokal und Cloud",
            ["compareTitle"] = "Vergleich lokale KI und Cloud-KI: was wählen",
            ["localListTitle"] = "Lokale KI: was jedes Modell kann",
            ["localPrefix"] = "Lokale KI",
            ["topicCloud"] = "KI-Zentrale (Cloud-KI)",
            ["topicLocal"] = "Künstliche Intelligenz",
            ["cloudIntro"] = "Die KI-Zentrale verbindet den Editor mit externen KI-Anbietern (Cloud) mit Ihrem eigenen API-Schlüssel. Sie ist optional, standardmäßig aus und sendet nichts, bevor Sie jeden Upload bestätigen.",
            ["cloudOverviewTitle"] = "KI-Zentrale (Cloud): verfügbare Anbieter, Hersteller und Modelle",
            ["providers"] = "Anbieter",
            ["manufacturers"] = "Hersteller",
            ["models"] = "Modelle",
            ["accesses"] = "Zugänge (Modell bei einem Anbieter)",
            ["catalogDate"] = "Katalog aktualisiert am",
            ["provider"] = "Anbieter",
            ["needsApi"] = "Abrechnung über die API, getrennt von Verbraucher-Abos: Sie brauchen einen API-Schlüssel und Guthaben beim Anbieter.",
            ["noApiBilling"] = "Keine getrennte API-Abrechnung nötig.",
            ["docs"] = "Dokumentation",
            ["privacy"] = "Datenschutz",
            ["modelsOffered"] = "Im Editor angebotene Modelle",
            ["price"] = "Preis",
            ["noPrice"] = "Preis nicht im Katalog angegeben",
            ["model"] = "Modell",
            ["manufacturer"] = "Hersteller",
            ["categories"] = "Kategorien",
            ["whatItDoes"] = "Was es kann",
            ["whereToUse"] = "Wo nutzbar (Anbieter, Verfügbarkeit, Preis)",
            ["requiredFields"] = "Pflichtfelder",
            ["compareModelsFor"] = "Modellvergleich für",
            ["overviewText"] = "Der Editor hat zwei Arten von KI. Lokale KI läuft auf Ihrem Computer (Grafikkarte oder Prozessor), funktioniert nach der Installation offline, ist kostenlos und privat: Hintergrund entfernen, Untertitel, Stimme isolieren und Rauschen reduzieren, Szenen erkennen, Bild verbessern, Video 4× hochskalieren, Gesicht retuschieren, intelligente Objektauswahl (intelligenter Pinsel) und der virtuelle Assistent. Cloud-KI (KI-Zentrale) erzeugt Video, Bild, Stimme, Musik und Text bei externen Anbietern, bezahlt nach Nutzung, nur mit Ihrem Schlüssel und Ihrer Zustimmung bei jedem Upload.",
            ["compareText"] = "Vergleich: lokale KI und Cloud-KI. Datenschutz: lokal sendet nichts; die Cloud sendet den gewählten Inhalt mit Ihrer Zustimmung an den Anbieter. Kosten: lokal ist kostenlos (nutzt Ihren Computer); die Cloud berechnet die Nutzung (pro Sekunde Video, Bild, Token oder Zeichen) auf dem Konto des Anbieters. Qualität und Funktionen: die Cloud erzeugt neue Inhalte (Text zu Video, Bild zu Video, Stimmen, Musik), was lokale Modelle nicht können; lokal bearbeitet Ihr eigenes Material (freistellen, säubern, vergrößern). Geschwindigkeit: lokal hängt von Grafikkarte und Speicher ab; die Cloud von Internet und Warteschlange des Anbieters. Internet: lokal funktioniert nach der Installation offline; die Cloud braucht eine Verbindung. Zum Preisvergleich siehe den Vergleichsabschnitt der Aufgabenart (zum Beispiel Text zu Video) oder den Preisvergleich und den Kostensimulator der KI-Zentrale.",
            ["localAis"] = "Lokale KI im Katalog",
            ["cloudModels"] = "Cloud-Modelle",
            ["localIntro"] = "Installierbare lokale KI (läuft auf diesem Computer und sendet nichts ins Internet):",
            ["enables"] = "Ermöglicht",
            ["download"] = "Download",
            ["memory"] = "Speicher",
            ["license"] = "Lizenz",
            ["gpuYes"] = "nutzt die Grafikkarte, wenn verfügbar, sonst den Prozessor",
            ["gpuNo"] = "läuft auf dem Prozessor",
            ["dependsOn"] = "Benötigt",
            ["localHow"] = "So nutzen Sie es: Installieren Sie das Modell unter Extras › Modelle lokaler KI (oder mit der Schaltfläche Installieren im Funktionsreiter) und nutzen Sie die Funktion im Reiter Lokale KI oder Komposition.",
            ["avail"] = "verfügbar",
            ["eval"] = "in Prüfung",
            ["disc"] = "eingestellt",
            ["unavail"] = "nicht verfügbar",
        }, [
            "Audio-Isolierung",
            "Avatar-Erzeugung",
            "Hintergrund entfernen",
            "Bild zu Bild",
            "Bild zu Video",
            "Lippensynchronisation",
            "Musikerzeugung",
            "Prompt-Erzeugung",
            "Soundeffekte",
            "Sprache zu Text",
            "Texterzeugung",
            "Text zu Bild",
            "Text zu Sprache",
            "Text zu Video",
            "Hochskalierung (Upscale)",
            "Video zu Video",
            "Videoübersetzung",
            "Stimmumwandlung",
        ]),
    };
}
