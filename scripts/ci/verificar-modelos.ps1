# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
#Requires -Version 7.0
<#
.SYNOPSIS
  Confere se os endereços fixados em resources/ai-models/modelos.json (e seus endereços alternativos) ainda respondem
  com o tamanho esperado e, com -Hash, se o SHA-256 do conteúdo ainda é o do catálogo.

.DESCRIPTION
  Roda no GitHub Actions (verificar-modelos.yml), não no aplicativo (que só acessa a rede quando o usuário instala um modelo).
  Sem -Hash pede só o primeiro byte (Range) e lê o tamanho total no cabeçalho Content-Range: rápido e leve.
  Com -Hash baixa cada arquivo por inteiro (vários GB no total): use na verificação mensal.
  Termina com código 1 se algum arquivo sumiu, mudou de tamanho ou (com -Hash) de conteúdo.

.EXAMPLE
  pwsh scripts/ci/verificar-modelos.ps1
  pwsh scripts/ci/verificar-modelos.ps1 -Hash
#>
[CmdletBinding()]
param([switch]$Hash)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$catalog = Get-Content (Join-Path $root 'resources/ai-models/modelos.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$problems = [System.Collections.Generic.List[string]]::new()

function Get-RemoteSize([string]$url) {
    $r = Invoke-WebRequest -Uri $url -Headers @{ Range = 'bytes=0-0' } -MaximumRedirection 8 -SkipHttpErrorCheck -TimeoutSec 60
    if ([int]$r.StatusCode -notin 200, 206) { throw "HTTP $([int]$r.StatusCode)" }
    $range = [string]($r.Headers['Content-Range'] | Select-Object -First 1)
    if ($range -match '/(\d+)$') { return [long]$Matches[1] }
    return [long]([string]($r.Headers['Content-Length'] | Select-Object -First 1))
}

function Test-File([string]$id, [string]$file, [string]$url, [long]$size, [string]$sha256, [string]$label) {
    try {
        $actual = Get-RemoteSize $url
        if ($actual -ne $size) { $problems.Add("${id}/${file} ($label): tamanho $actual, esperado $size ($url)"); return }
        Write-Host "ok  $id/$file ($label) $size bytes"
        if ($Hash) {
            $tmp = Join-Path ([IO.Path]::GetTempPath()) ("med-modelo-" + [guid]::NewGuid().ToString('N'))
            try {
                Invoke-WebRequest -Uri $url -OutFile $tmp -MaximumRedirection 8 -TimeoutSec 3600
                $h = (Get-FileHash $tmp -Algorithm SHA256).Hash.ToLowerInvariant()
                if ($h -ne $sha256.ToLowerInvariant()) { $problems.Add("${id}/${file} ($label): SHA-256 $h, esperado $sha256 ($url)") }
                else { Write-Host "ok  $id/$file ($label) SHA-256 confere" }
            }
            finally { Remove-Item $tmp -Force -ErrorAction SilentlyContinue }
        }
    }
    catch { $problems.Add("${id}/${file} ($label): $($_.Exception.Message) ($url)") }
}

foreach ($m in $catalog) {
    Test-File $m.id $m.file $m.url $m.sizeBytes $m.sha256 'origem'
    foreach ($mirror in @($m.mirrors)) { if ($mirror) { Test-File $m.id $m.file $mirror $m.sizeBytes $m.sha256 'alternativo' } }
    foreach ($f in @($m.extraFiles)) {
        if (-not $f) { continue }
        Test-File $m.id $f.file $f.url $f.sizeBytes $f.sha256 'origem'
        foreach ($mirror in @($f.mirrors)) { if ($mirror) { Test-File $m.id $f.file $mirror $f.sizeBytes $f.sha256 'alternativo' } }
    }
}

if ($problems.Count) {
    $problems | ForEach-Object { Write-Host "::error::$_" }
    Write-Host "Problemas encontrados: $($problems.Count)"
    exit 1
}
Write-Host 'Todos os endereços do catálogo de modelos conferem.'
