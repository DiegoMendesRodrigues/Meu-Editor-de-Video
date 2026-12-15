# Pacotes de idioma

O programa traz seis idiomas de fábrica (português do Brasil e de Portugal, inglês, espanhol, francês e alemão). Outros
idiomas chegam por **pacotes de idioma**: o usuário abre **Configurações › Geral › Instalar um novo idioma**, escolhe um
idioma publicado no site e o programa o baixa, confere e já passa a usá-lo (reinicia no novo idioma e reabre o projeto
salvo), com o manual no mesmo idioma.

## Onde ficam

- **No site:** `https://meueditordevideos.aplicativoia.online/languages/`, com o `index.json` e um `.zip` por idioma
  (pasta `languages/` do site, em `website/languages/`).
- **No computador do usuário:** `%LOCALAPPDATA%\MeuEditorDeVideo\idiomas\<código>\` no Windows e
  `~/.local/share/MeuEditorDeVideo/idiomas/<código>/` no Linux, com o conteúdo do pacote. Remover o idioma apaga a pasta.
- **No repositório:** o texto-fonte de cada idioma em `resources/languages/<código>/` e o gerador em
  `scripts/build-language-pack.py`.

## `index.json`

```json
{
  "format": 1,
  "packs": [
    {
      "code": "it-IT",
      "name": "Italiano",
      "englishName": "Italian",
      "version": "1.0.0",
      "appVersion": "1.4.1",
      "file": "meu-editor-de-videos-idioma-it-IT-1.0.0.zip",
      "size": 80171,
      "sha256": "9d20ec46…",
      "coverage": 100
    }
  ]
}
```

- `code`: código da cultura (`it-IT`, `nl`, `zh-Hans-CN`): letras, números e hífen. É o valor gravado no registro
  (`Language`) e o nome da pasta do idioma. Não pode ser um dos seis idiomas de fábrica.
- `name`: nome no próprio idioma (aparece na lista de idiomas e na janela de instalação); `englishName`: usado na ordem da lista.
- `version`: versão do pacote (1.0.0, 1.1.0…). Um pacote só é oferecido de novo se a versão do site for maior que a instalada.
- `appVersion`: versão do programa para a qual o pacote foi gerado (informativo).
- `file`: nome do `.zip` na mesma pasta do índice (só letras, números, `.`, `_` e `-`, sem barras).
- `size` e `sha256`: tamanho em bytes e SHA-256 do `.zip`. O programa só instala se os dois conferirem.
- `coverage`: porcentagem dos textos traduzidos (informativo).

Entradas inválidas são ignoradas; um `format` diferente de 1 faz o programa pedir que o usuário atualize.

## O `.zip`

```text
manifest.json
strings.tsv
manual/MANUAL_DO_USUARIO.md
manual/imagens/…            (opcional: capturas de tela do idioma)
```

- `manifest.json`: `format` (1), `code`, `name`, `englishName`, `version`, `appVersion`, `coverage` e `files`, o SHA-256 de
  **cada** arquivo do pacote (menos o próprio manifesto). Nada pode faltar nem sobrar em relação ao zip.
- `strings.tsv`: as traduções da interface, no mesmo formato de `resources/i18n/<idioma>.tsv`: uma linha `id⇥tradução` por
  texto, em que `id` são os 8 primeiros hexadecimais do SHA-256 do texto em português do Brasil (os textos de origem estão em
  `resources/i18n/origem.json`). Mantenha os marcadores `{0}`, `{1}`… e use `\n`, `\t` e `\\` para quebra de linha, tabulação e barra.
  Texto sem linha continua em português do Brasil.
- `manual/MANUAL_DO_USUARIO.md`: o manual traduzido, com a **mesma estrutura** do original (mesmos títulos, listas e tabelas).
  As capturas de tela são `![descrição](imagens/en/arquivo.jpg)`: sem uma pasta `manual/imagens` no pacote, o programa as
  procura em `ajuda/imagens/` (as do inglês acompanham o programa). Um pacote pode trazer as suas, em `manual/imagens/`.

Regras de segurança que o programa aplica ao instalar: só `manifest.json`, `strings.tsv` e arquivos de `manual/` (`.md`,
`.json`, `.tsv`, `.jpg`, `.png`, `.webp`); nada de `..`, caminhos absolutos ou pastas ocultas; até 400 arquivos e 64 MB;
o código do manifesto precisa ser o do índice; e todo SHA-256 precisa conferir. A instalação é feita numa pasta
temporária e só então troca a pasta do idioma (se algo falhar, o idioma anterior continua).

## Criar ou atualizar um idioma

1. Crie `resources/languages/<código>/` com:
   - `language.json`: `{ "code": "it-IT", "name": "Italiano", "englishName": "Italian", "version": "1.0.0" }`;
   - `strings.tsv`: as traduções (parta de `resources/i18n/en.tsv` ou `origem.json`);
   - `MANUAL_DO_USUARIO.md`: o manual traduzido (parta de `documentation/MANUAL_DO_USUARIO.md`).
     Sempre que o manual em português mudar, atualize também o de cada pacote (o teste só confere a quantidade de títulos, então o manual
     envelhece sem aviso): mantenha o mesmo layout de linhas do original, traduza o que mudou e suba a `version` do pacote. Em 15/12/2026 os
     seis manuais dos pacotes foram refeitos a partir do manual atual (versão 1.1.89).
2. Gere o pacote e o índice:

   ```powershell
   python scripts/build-language-pack.py it-IT      # ou --all
   ```

   A saída vai para `artifacts/languages/` (`meu-editor-de-videos-idioma-<código>-<versão>.zip` e `index.json`, que mantém
   as entradas dos outros idiomas). O script calcula a cobertura e os SHA-256 e gera zips reproduzíveis.
3. Envie o `.zip` e o `index.json` para a pasta `languages/` do site.
4. Para testar sem rede, rode o teste do pipeline real (catálogo, downloader e instalador, com o site simulado) sobre a
   pasta gerada:

   ```powershell
   $env:MED_PACOTES_IDIOMA = "artifacts\languages"
   dotnet test tests/MeuEditorDeVideo.UnitTests --filter "FullyQualifiedName~Pacotes_gerados_pelo_script"
   ```

Depois de mudar ou acrescentar textos na interface (`scripts/extract-strings.py`), os pacotes existentes ficam com os textos
novos em português do Brasil até serem atualizados: traduza o que faltar em `strings.tsv`, aumente a `version` em
`language.json` e gere o pacote de novo.

## No código

- `Core/Languages`: contratos (`LanguagePackInfo`, `ILanguageCatalog`) e `LanguageEndpoints` (endereços e validação de código e arquivo).
  `SupportedLanguages` (Core) junta os seis idiomas de fábrica aos instalados (`SetInstalled`).
- `ModelDownloads/HttpLanguageCatalog.cs`: lê o `index.json` (só HTTPS, só o host do site, sem redirecionamentos, até 256 KB, sem
  enviar nenhum dado). O `.zip` é baixado pelo `IModelDownloader` (tamanho e SHA-256 do índice); o host do site entra na lista de
  hosts permitidos em `EditorComposition`. É o único assembly com acesso à rede (`PrivacyTests`).
- `Application/Languages`: `LanguagePackStore` (idiomas instalados, caminhos do `strings.tsv` e do manual; `Register` ao abrir o
  programa, em `App.StartAsync`, antes de ler o idioma salvo) e `LanguagePackInstaller` (extrai, valida e instala).
- `Presentation`: `Translator.Load(idioma, pasta, strings)` usa o `strings.tsv` do pacote; `EditorStartup.ApplyLanguage` escolhe a
  fonte; `LanguagePacksViewModel` é a janela. `HelpWindow` e `ManualKnowledgeBase` leem o manual do pacote.
- `Desktop`: `Views/Dialogs/LanguagePacksWindow` e o botão em `SettingsWindow`. Ao instalar, `SettingsViewModel.ApplyInstalledLanguageAsync`
  escolhe o idioma e salva as configurações, o que reinicia o programa no idioma novo (`SettingsWindow.ShowFor`).
- Testes: `UnitTests/Application/LanguagePackTests.cs` e `DesktopTests/DialogsTests.Idiomas.cs`.
