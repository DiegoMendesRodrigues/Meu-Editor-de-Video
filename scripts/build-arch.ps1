# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
<#
.SYNOPSIS
  Gera o pacote do Pacman (.pkg.tar.zst) do Meu Editor de Vídeos para Arch Linux, Manjaro e EndeavourOS (x86_64).

.DESCRIPTION
  1. dotnet publish do aplicativo (Release, linux-x64, self-contained) em artifacts\publish-linux-x64, ou usa -PublishDir
     com -SkipPublish (a mesma publicação do .deb).
  2. Monta a árvore de arquivos igual à do .deb (scripts/lib/arvore-linux.ps1).
  3. Escreve .PKGINFO (dependências com os nomes dos pacotes do Arch) e .INSTALL (atualiza menus, tipos de arquivo e ícones)
     e empacota tudo com `tar` + `zstd`, dono root:root. Não usa o makepkg: a árvore já está pronta e o pacote é instalado
     com `pacman -U`.
  4. Grava SHA256SUMS.txt ao lado dos pacotes (artifacts\linux).

  Só roda no Linux (precisa de tar e zstd). O pacote não é assinado.

.EXAMPLE
  pwsh -File scripts/build-arch.ps1 -Packager "Nome <email>"
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [ValidateSet('linux-x64')]
    [string]$Rid = 'linux-x64',
    [switch]$SkipPublish,
    [string]$PublishDir,
    [string]$OutDir,
    [string]$Packager = $env:MED_DEB_MAINTAINER
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'lib/arvore-linux.ps1')
if (-not $IsLinux) { throw 'build-arch.ps1 só roda no Linux.' }
foreach ($ferramenta in 'tar', 'zstd') {
    if (-not (Get-Command $ferramenta -ErrorAction SilentlyContinue)) { throw "$ferramenta não encontrado." }
}
$artifacts = Join-Path $root 'artifacts'
if (-not $PublishDir) { $PublishDir = Join-Path $artifacts "publish-$Rid" }
if (-not $OutDir) { $OutDir = Join-Path $artifacts 'linux' }
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
if (-not $Packager) { throw 'Informe o responsável pelo pacote: -Packager "Nome <email>" ou a variável MED_DEB_MAINTAINER.' }
if ($Packager -notmatch '^[^<>]+ <[^<>\s]+@[^<>\s]+>$') { throw "Responsável inválido: '$Packager' (formato: Nome <email>)." }
$Version = Get-VersaoDoPrograma $root
$PkgVer = ($Version -replace '-', '_') + '-1'
Write-Host "Meu Editor de Vídeos $Version ($Rid) - Arch"

function Invoke-Checked([string]$exe, [string[]]$arguments) {
    & $exe @arguments
    if ($LASTEXITCODE -ne 0) { throw "$exe terminou com código $LASTEXITCODE." }
}

if (-not $SkipPublish) {
    if (Test-Path $PublishDir) { Remove-Item -Recurse -Force $PublishDir }
    Invoke-Checked dotnet @('publish', (Join-Path $root 'src/MeuEditorDeVideo.Desktop/MeuEditorDeVideo.Desktop.csproj'),
        '-c', $Configuration, '-r', $Rid, '--self-contained', 'true', '-p:MedPlataforma=linux', '-o', $PublishDir, '-nologo', '-v', 'q')
}
$PublishDir = (Resolve-Path $PublishDir).Path

$work = Join-Path ([IO.Path]::GetTempPath()) "med-arch-$([guid]::NewGuid().ToString('N'))"
try {
    $stage = Join-Path $work 'pkg'
    New-ArvoreLinux -PublishDir $PublishDir -Stage $stage -Root $root -Contato $Packager

    # Bibliotecas do sistema (nomes dos pacotes do Arch). A lista autoritativa é a de documentation/DEPENDENCIAS.md;
    # reconcilie ao mudar. O gcc-libs traz libstdc++, libgomp e libatomic.
    $depends = @(
        'glibc', 'gcc-libs', 'zlib', 'icu', 'openssl', 'fontconfig', 'freetype2', 'libx11', 'libice', 'libsm', 'libxext',
        'libxrandr', 'libxi', 'libxcursor', 'libglvnd', 'alsa-lib', 'libpulse', 'libva', 'gtk3', 'libxkbcommon', 'libxtst',
        'libxt', 'libinput', 'systemd-libs', 'wayland', 'libdrm'
    )
    $bytes = 0L
    Get-ChildItem -LiteralPath $stage -Recurse -File -Force | ForEach-Object { $bytes += $_.Length }
    $epoca = if ($env:SOURCE_DATE_EPOCH) { [long]$env:SOURCE_DATE_EPOCH } else { [DateTimeOffset]::UtcNow.ToUnixTimeSeconds() }
    $pkg = $script:NomeDoPacote
    $info = @"
# Gerado por scripts/build-arch.ps1
pkgname = $pkg
pkgbase = $pkg
pkgver = $PkgVer
pkgdesc = Editor de vídeo não linear com IA 100% local
url = $($script:PaginaInicial)
builddate = $epoca
packager = $Packager
size = $bytes
arch = x86_64
license = GPL-3.0-or-later
$(($depends | ForEach-Object { "depend = $_" }) -join "`n")
optdepend = espeak-ng: voz para as narrações
optdepend = xdg-utils: abrir links e arquivos
"@
    [IO.File]::WriteAllText((Join-Path $stage '.PKGINFO'), $info.Replace("`r`n", "`n") + "`n", [Text.UTF8Encoding]::new($false))
    $install = @"
post_install() {
$($script:AtualizaBancos)
}
post_upgrade() {
    post_install
}
post_remove() {
    post_install
}
"@
    [IO.File]::WriteAllText((Join-Path $stage '.INSTALL'), $install.Replace("`r`n", "`n") + "`n", [Text.UTF8Encoding]::new($false))

    $final = Join-Path $OutDir "$pkg-$PkgVer-x86_64.pkg.tar.zst"
    if (Test-Path $final) { Remove-Item -Force $final }
    # .PKGINFO e .INSTALL primeiro (o pacman os procura no começo do arquivo); dono root:root; ordem estável.
    Invoke-Checked tar @('--owner=0', '--group=0', '--numeric-owner', '--sort=name', "--mtime=@$epoca", '-C', $stage, '-I', 'zstd -T0 -10',
        '-cf', $final, '.PKGINFO', '.INSTALL', 'opt', 'usr')
} finally {
    if (Test-Path $work) { Remove-Item -Recurse -Force $work }
}

$sums = Get-ChildItem -LiteralPath $OutDir -File | Where-Object { $_.Extension -in '.deb', '.rpm', '.zst', '.zip' } | Sort-Object Name |
    ForEach-Object { '{0}  {1}' -f (Get-FileHash -Algorithm SHA256 -LiteralPath $_.FullName).Hash.ToLowerInvariant(), $_.Name }
[IO.File]::WriteAllText((Join-Path $OutDir 'SHA256SUMS.txt'), (($sums -join "`n") + "`n"), [Text.UTF8Encoding]::new($false))
Write-Host "Pacote: $final ($([Math]::Round((Get-Item $final).Length / 1MB, 1)) MB)"
