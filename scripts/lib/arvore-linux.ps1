# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
<#
.SYNOPSIS
  Monta, em disco, a árvore de arquivos que os pacotes .rpm e Arch (.pkg.tar.zst) instalam. Só roda no Linux.

.DESCRIPTION
  É a mesma disposição do .deb (scripts/build-deb.ps1), para o programa se comportar igual em qualquer distribuição:
       /opt/meu-editor-de-video/                          pasta inteira da publicação (executável, ffmpeg/, i18n/, ajuda/...)
       /usr/bin/meu-editor-de-video                       script de inicialização
       /usr/share/applications/meu-editor-de-video.desktop
       /usr/share/mime/packages/meu-editor-de-video.xml   tipo de arquivo *.med (contêiner ZIP)
       /usr/share/icons/hicolor/{256x256,64x64}/{apps,mimetypes}/...
       /usr/share/doc/meu-editor-de-video/copyright
  Uso (dot-source): . "$PSScriptRoot/lib/arvore-linux.ps1"; New-ArvoreLinux -PublishDir ... -Stage ... -Root ...
#>

$script:NomeDoPacote = 'meu-editor-de-video'
$script:PastaDeInstalacao = '/opt/meu-editor-de-video'
$script:NomeDoExecutavel = 'MeuEditorDeVideo'
$script:PaginaInicial = 'https://meueditordevideos.aplicativoia.online/'

function Get-VersaoDoPrograma([string]$root) {
    [xml]$props = Get-Content -Raw -Encoding UTF8 (Join-Path $root 'Directory.Build.props')
    $v = (@($props.Project.PropertyGroup) | ForEach-Object { $_.Version } | Where-Object { $_ } | Select-Object -First 1)
    if (-not $v) { throw 'Versão não encontrada em Directory.Build.props.' }
    return $v
}

function Test-Elf([string]$file) {
    $fs = [IO.File]::OpenRead($file)
    try {
        $b = [byte[]]::new(4)
        return ($fs.Read($b, 0, 4) -eq 4 -and $b[0] -eq 0x7F -and $b[1] -eq 0x45 -and $b[2] -eq 0x4C -and $b[3] -eq 0x46)
    } finally { $fs.Dispose() }
}

function Write-ArquivoDaArvore([string]$stage, [string]$rel, [string]$texto, [int]$modo) {
    $alvo = Join-Path $stage $rel
    New-Item -ItemType Directory -Force -Path (Split-Path $alvo -Parent) | Out-Null
    [IO.File]::WriteAllBytes($alvo, [Text.UTF8Encoding]::new($false).GetBytes($texto.Replace("`r`n", "`n")))
    [IO.File]::SetUnixFileMode($alvo, [IO.UnixFileMode]$modo)
}

function New-ArvoreLinux([string]$PublishDir, [string]$Stage, [string]$Root, [string]$Contato) {
    if (-not $IsLinux) { throw 'A árvore dos pacotes .rpm e Arch só é montada no Linux (modos e donos de arquivo).' }
    $m755 = [Convert]::ToInt32('755', 8)
    $m644 = [Convert]::ToInt32('644', 8)
    $pkg = $script:NomeDoPacote
    $install = $script:PastaDeInstalacao
    $exe = $script:NomeDoExecutavel
    if (-not (Test-Path (Join-Path $PublishDir $exe))) { throw "Publicação não encontrada em $PublishDir (falta $exe)." }
    if (Test-Path $Stage) { Remove-Item -Recurse -Force $Stage }
    New-Item -ItemType Directory -Force -Path $Stage | Out-Null

    # Publicação inteira em /opt/meu-editor-de-video, com modos de execução nos ELF.
    $dest = Join-Path $Stage $install.TrimStart('/')
    New-Item -ItemType Directory -Force -Path (Split-Path $dest -Parent) | Out-Null
    Copy-Item -LiteralPath $PublishDir -Destination $dest -Recurse -Force
    Get-ChildItem -LiteralPath $dest -Recurse -Force | ForEach-Object {
        if ($_.PSIsContainer) { [IO.File]::SetUnixFileMode($_.FullName, [IO.UnixFileMode]$m755); return }
        $rel = $_.FullName.Substring($dest.Length).TrimStart('/')
        $exec = $_.Name -eq $exe -or $rel -eq 'ffmpeg/ffmpeg' -or $_.Name -like '*.so*' -or ($_.Extension -eq '' -and (Test-Elf $_.FullName))
        [IO.File]::SetUnixFileMode($_.FullName, [IO.UnixFileMode]$(if ($exec) { $m755 } else { $m644 }))
    }
    [IO.File]::SetUnixFileMode($dest, [IO.UnixFileMode]$m755)

    # Script de inicialização em /usr/bin (o exec mantém o PID).
    Write-ArquivoDaArvore $Stage "usr/bin/$pkg" "#!/bin/sh`n# Inicia o Meu Editor de Vídeos (instalado em $install).`nexec `"$install/$exe`" `"`$@`"`n" $m755

    # Entrada de menu, com nome e descrição localizados.
    $localized = [ordered]@{
        'en' = 'Video editor with local AI'; 'es' = 'Editor de vídeo con IA local'; 'fr' = 'Éditeur vidéo avec IA locale'
        'de' = 'Videoeditor mit lokaler KI'; 'pt_PT' = 'Editor de vídeo com IA local'; 'pt_BR' = 'Editor de vídeo com IA local'
    }
    $d = [System.Text.StringBuilder]::new()
    [void]$d.Append("[Desktop Entry]`nType=Application`nVersion=1.0`nName=Meu Editor de Vídeo`nGenericName=Video Editor`nComment=Editor de vídeo com IA local`n")
    foreach ($k in $localized.Keys) { [void]$d.Append("Name[$k]=Meu Editor de Vídeo`nComment[$k]=$($localized[$k])`n") }
    [void]$d.Append("Exec=$pkg %f`nIcon=$pkg`nTerminal=false`nCategories=AudioVideo;Video;AudioVideoEditing;`nMimeType=application/x-meu-editor-de-video;`nStartupWMClass=$exe`nKeywords=video;editor;timeline;vídeo;`n")
    Write-ArquivoDaArvore $Stage "usr/share/applications/$pkg.desktop" $d.ToString() $m644

    # Tipo de arquivo do projeto (.med é um contêiner ZIP com manifest.json e project.json).
    Write-ArquivoDaArvore $Stage "usr/share/mime/packages/$pkg.xml" @'
<?xml version="1.0" encoding="UTF-8"?>
<mime-info xmlns="http://www.freedesktop.org/standards/shared-mime-info">
  <mime-type type="application/x-meu-editor-de-video">
    <comment>Projeto do Meu Editor de Vídeo</comment>
    <comment xml:lang="en">Meu Editor de Vídeo project</comment>
    <comment xml:lang="es">Proyecto de Meu Editor de Vídeo</comment>
    <comment xml:lang="fr">Projet Meu Editor de Vídeo</comment>
    <comment xml:lang="de">Meu-Editor-de-Vídeo-Projekt</comment>
    <comment xml:lang="pt">Projeto do Meu Editor de Vídeo</comment>
    <comment xml:lang="pt_BR">Projeto do Meu Editor de Vídeo</comment>
    <sub-class-of type="application/zip"/>
    <icon name="application-x-meu-editor-de-video"/>
    <glob pattern="*.med"/>
  </mime-type>
</mime-info>
'@ $m644

    # Ícones (o mesmo desenho para o aplicativo e para o tipo de arquivo).
    $assets = Join-Path $Root 'src/MeuEditorDeVideo.Desktop/Assets'
    foreach ($size in 256, 64) {
        $png = Join-Path $assets "logo-$size.png"
        if (-not (Test-Path $png)) { throw "Ícone não encontrado: $png" }
        foreach ($sub in "apps/$pkg.png", 'mimetypes/application-x-meu-editor-de-video.png') {
            $alvo = Join-Path $Stage "usr/share/icons/hicolor/${size}x${size}/$sub"
            New-Item -ItemType Directory -Force -Path (Split-Path $alvo -Parent) | Out-Null
            Copy-Item -LiteralPath $png -Destination $alvo
            [IO.File]::SetUnixFileMode($alvo, [IO.UnixFileMode]$m644)
        }
    }

    # Direitos autorais (a GPL-3.0 completa fica em /opt/.../LICENSE.txt e nos avisos de terceiros).
    $year = (Get-Date).Year
    Write-ArquivoDaArvore $Stage "usr/share/doc/$pkg/copyright" @"
Upstream-Name: Meu Editor de Vídeos
Upstream-Contact: $Contato
Source: $($script:PaginaInicial)

Copyright: $year Diego Mendes Rodrigues
License: GPL-3.0-or-later

Este programa é software livre: você pode redistribuí-lo e/ou modificá-lo sob os termos da Licença Pública Geral GNU,
conforme publicada pela Free Software Foundation, na versão 3 da Licença ou (a seu critério) qualquer versão posterior.
Este programa é distribuído na esperança de que seja útil, mas SEM NENHUMA GARANTIA.
O texto completo da licença está em $install/LICENSE.txt. Os avisos e licenças dos componentes de terceiros
(FFmpeg, ONNX Runtime, OpenCV, Avalonia e outros) estão em $install/THIRD-PARTY-NOTICES.txt.
"@ $m644
    foreach ($dir in Get-ChildItem -LiteralPath $Stage -Directory -Recurse -Force) {
        if (-not $dir.FullName.StartsWith($dest)) { [IO.File]::SetUnixFileMode($dir.FullName, [IO.UnixFileMode]$m755) }
    }
}

# Script de pós-instalação comum (atualiza menus, tipos de arquivo e ícones; ausência das ferramentas não impede a instalação).
$script:AtualizaBancos = @'
command -v update-desktop-database >/dev/null 2>&1 && update-desktop-database -q /usr/share/applications || true
command -v update-mime-database >/dev/null 2>&1 && update-mime-database /usr/share/mime >/dev/null 2>&1 || true
command -v gtk-update-icon-cache >/dev/null 2>&1 && gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor >/dev/null 2>&1 || true
'@
