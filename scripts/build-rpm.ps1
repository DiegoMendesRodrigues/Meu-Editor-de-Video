# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
<#
.SYNOPSIS
  Gera o pacote .rpm do Meu Editor de Vídeos para Fedora (x86_64). Também serve para outras distribuições com rpm/dnf.

.DESCRIPTION
  1. dotnet publish do aplicativo (Release, linux-x64, self-contained) em artifacts\publish-linux-x64, ou usa -PublishDir
     com -SkipPublish (a mesma publicação do .deb).
  2. Monta a árvore de arquivos igual à do .deb (scripts/lib/arvore-linux.ps1).
  3. Gera o .rpm com `rpmbuild -bb` (pacote `rpm` / `rpm-build`): spec próprio, sem dependências automáticas (as
     bibliotecas nativas vão na própria publicação; só as do sistema entram em Requires), sem debuginfo e sem strip.
  4. Grava SHA256SUMS.txt ao lado dos pacotes (artifacts\linux).

  Só roda no Linux (precisa de rpmbuild). O pacote não é assinado.

.EXAMPLE
  pwsh -File scripts/build-rpm.ps1 -Packager "Nome <email>"
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [ValidateSet('linux-x64')]
    [string]$Rid = 'linux-x64',
    [switch]$SkipPublish,
    [string]$PublishDir,
    [string]$OutDir,
    # Campo Packager ("Nome <email>"). Sem o parâmetro, usa a variável de ambiente MED_DEB_MAINTAINER (a mesma do .deb).
    [string]$Packager = $env:MED_DEB_MAINTAINER
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'lib/arvore-linux.ps1')
if (-not $IsLinux) { throw 'build-rpm.ps1 só roda no Linux.' }
if (-not (Get-Command rpmbuild -ErrorAction SilentlyContinue)) { throw 'rpmbuild não encontrado (instale o pacote rpm ou rpm-build).' }
$artifacts = Join-Path $root 'artifacts'
if (-not $PublishDir) { $PublishDir = Join-Path $artifacts "publish-$Rid" }
if (-not $OutDir) { $OutDir = Join-Path $artifacts 'linux' }
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
if (-not $Packager) { throw 'Informe o responsável pelo pacote: -Packager "Nome <email>" ou a variável MED_DEB_MAINTAINER.' }
if ($Packager -notmatch '^[^<>]+ <[^<>\s]+@[^<>\s]+>$') { throw "Responsável inválido: '$Packager' (formato: Nome <email>)." }
$Version = Get-VersaoDoPrograma $root
$RpmVersion = $Version -replace '-', '~'
Write-Host "Meu Editor de Vídeos $Version ($Rid) - rpm"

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

$work = Join-Path ([IO.Path]::GetTempPath()) "med-rpm-$([guid]::NewGuid().ToString('N'))"
try {
    $stage = Join-Path $work 'arvore'
    New-ArvoreLinux -PublishDir $PublishDir -Stage $stage -Root $root -Contato $Packager
    foreach ($d in 'BUILD', 'RPMS', 'SOURCES', 'SPECS', 'SRPMS', 'BUILDROOT') { New-Item -ItemType Directory -Force -Path (Join-Path $work $d) | Out-Null }

    # Bibliotecas do sistema (nomes dos pacotes do Fedora). A lista autoritativa é a de documentation/DEPENDENCIAS.md;
    # reconcilie ao mudar. As bibliotecas do FFmpeg, ONNX Runtime, OpenCV, Skia e SDL vêm dentro de /opt.
    $requires = @(
        'glibc >= 2.35', 'libstdc++', 'zlib-ng-compat', 'libicu', 'openssl-libs', 'fontconfig', 'freetype',
        'libX11', 'libICE', 'libSM', 'libXext', 'libXrandr', 'libXi', 'libXcursor', 'mesa-libGL', 'alsa-lib',
        'pulseaudio-libs', 'libva', 'gtk3', 'libxkbcommon', 'libXtst', 'libXt', 'libinput', 'systemd-libs',
        'libwayland-client', 'libdrm', 'libgomp', 'libatomic'
    )
    $recommends = @('espeak-ng', 'xdg-utils')
    $data = (Get-Date).ToUniversalTime().ToString('ddd MMM dd yyyy', [Globalization.CultureInfo]::InvariantCulture)
    $install = $script:PastaDeInstalacao
    $pkg = $script:NomeDoPacote
    $spec = @"
%global debug_package %{nil}
%global _build_id_links none
%global __strip /bin/true
%global __os_install_post %{nil}
%global __brp_mangle_shebangs /bin/true
%global _binaries_in_noarch_packages_terminate_build 0
AutoReqProv: no

Name:           $pkg
Version:        $RpmVersion
Release:        1
Summary:        Editor de vídeo não linear com IA 100% local
License:        GPL-3.0-or-later
URL:            $($script:PaginaInicial)
Packager:       $Packager
BuildArch:      x86_64
$(($requires | ForEach-Object { "Requires:       $_" }) -join "`n")
$(($recommends | ForEach-Object { "Recommends:     $_" }) -join "`n")

%description
Meu Editor de Vídeos é um editor de vídeo não linear com linha do tempo, efeitos, transições, texto, mixagem de áudio,
legendas automáticas e recursos de inteligência artificial que rodam inteiramente neste computador.
O programa não envia seus vídeos para a internet.

%prep

%build

%install
mkdir -p %{buildroot}
cp -a $stage/. %{buildroot}/

%post
$($script:AtualizaBancos)

%postun
$($script:AtualizaBancos)

%files
%defattr(-,root,root,-)
$install
/usr/bin/$pkg
/usr/share/applications/$pkg.desktop
/usr/share/mime/packages/$pkg.xml
/usr/share/icons/hicolor/256x256/apps/$pkg.png
/usr/share/icons/hicolor/256x256/mimetypes/application-x-meu-editor-de-video.png
/usr/share/icons/hicolor/64x64/apps/$pkg.png
/usr/share/icons/hicolor/64x64/mimetypes/application-x-meu-editor-de-video.png
/usr/share/doc/$pkg/copyright

%changelog
* $data $Packager - $RpmVersion-1
- Pacote $RpmVersion.
"@
    $specFile = Join-Path $work "SPECS/$pkg.spec"
    [IO.File]::WriteAllText($specFile, $spec.Replace("`r`n", "`n"), [Text.UTF8Encoding]::new($false))
    Invoke-Checked rpmbuild @('-bb', '--quiet', '--define', "_topdir $work", '--define', '_binary_payload w10.zstdio', $specFile)
    $rpm = Get-ChildItem -Path (Join-Path $work 'RPMS') -Filter '*.rpm' -Recurse | Select-Object -First 1
    if (-not $rpm) { throw 'O rpmbuild não gerou o .rpm.' }
    $final = Join-Path $OutDir $rpm.Name
    Copy-Item -LiteralPath $rpm.FullName -Destination $final -Force
    Invoke-Checked rpm @('-qpi', $final)
} finally {
    if (Test-Path $work) { Remove-Item -Recurse -Force $work }
}

$sums = Get-ChildItem -LiteralPath $OutDir -File | Where-Object { $_.Extension -in '.deb', '.rpm', '.zst', '.zip' } | Sort-Object Name |
    ForEach-Object { '{0}  {1}' -f (Get-FileHash -Algorithm SHA256 -LiteralPath $_.FullName).Hash.ToLowerInvariant(), $_.Name }
[IO.File]::WriteAllText((Join-Path $OutDir 'SHA256SUMS.txt'), (($sums -join "`n") + "`n"), [Text.UTF8Encoding]::new($false))
Write-Host "Pacote: $final ($([Math]::Round((Get-Item $final).Length / 1MB, 1)) MB)"
