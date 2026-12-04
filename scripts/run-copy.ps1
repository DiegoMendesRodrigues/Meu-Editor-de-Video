# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
#Requires -Version 7.0
<#
.SYNOPSIS
  Roda o aplicativo a partir de uma cópia da saída do build, para o bin\ nunca ficar travado.

.DESCRIPTION
  Com o programa aberto direto de src/MeuEditorDeVideo.Desktop/bin, o Windows trava as DLLs e "dotnet build" falha com
  MSB3027. Este script copia a saída para uma pasta temporária e executa de lá: o build continua livre enquanto o
  programa está aberto. Compile antes (dotnet build). A cópia fica em %TEMP%\med-run\<hora> e é apagada ao fechar o programa.

.PARAMETER Configuration
  Debug (padrão) ou Release.

.EXAMPLE
  pwsh scripts/run-copy.ps1
#>
[CmdletBinding()]
param([ValidateSet('Debug', 'Release')][string]$Configuration = 'Debug')

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$exeName = if ($IsWindows) { 'MeuEditorDeVideo.exe' } else { 'MeuEditorDeVideo' }
$source = Join-Path $root "src/MeuEditorDeVideo.Desktop/bin/$Configuration/net10.0"
if (-not (Test-Path -LiteralPath (Join-Path $source $exeName))) { throw "Compile antes: $source não tem $exeName (dotnet build)." }

$copy = Join-Path ([IO.Path]::GetTempPath()) ("med-run/" + (Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Force $copy | Out-Null
Copy-Item -Path (Join-Path $source '*') -Destination $copy -Recurse -Force
Write-Host "Executando a cópia em $copy"
try {
    $p = Start-Process -FilePath (Join-Path $copy $exeName) -PassThru
    $p.WaitForExit()
}
finally {
    Remove-Item -LiteralPath $copy -Recurse -Force -ErrorAction SilentlyContinue
}
