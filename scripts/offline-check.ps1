# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
<#
.SYNOPSIS
  Bateria offline (F12, CA015, CA016, RNF003): executa o Meu Editor de Vídeo e verifica que o processo não abre nenhuma
  conexão de rede (TCP ou UDP, exceto loopback) enquanto é usado.

.DESCRIPTION
  Inicia o executável (ou se conecta a um processo já aberto com -ProcessId), amostra as conexões TCP e os pontos UDP do
  processo a cada -IntervalMs milissegundos durante -Seconds segundos e, se informado, roda ao mesmo tempo um roteiro de
  automação de interface (-FlowScript, por exemplo um fluxo UIA que importa mídia, aplica IA e exporta).
  Termina com código 1 se alguma conexão externa aparecer.

  Funciona no Windows e no Linux. A amostragem usa Get-NetTCPConnection/Get-NetUDPEndpoint no Windows e
  `ss -tunap` filtrado pelo PID no Linux. Sem -ExePath, usa o executável do build
  de desenvolvimento (src/MeuEditorDeVideo.Desktop/bin/Debug/net10.0/MeuEditorDeVideo, com .exe no Windows).

  Complementa os testes estáticos de privacidade (tests\MeuEditorDeVideo.UnitTests\Architecture\PrivacyTests.cs), que
  garantem que só os assemblies MeuEditorDeVideo.ModelDownloads (somente quando o usuário clica em Instalar na ferramenta
  "Baixar modelos de IA") e MeuEditorDeVideo.CloudAIEngine (IA na nuvem: desligada por padrão e só com consentimento a cada
  envio) usam rede. Nenhum dos dois é exercitado por esta bateria: com a nuvem desligada (o padrão), qualquer conexão
  externa que aparecer aqui é falha.

.EXAMPLE
  pwsh -File scripts\offline-check.ps1 -Seconds 60
  pwsh -File scripts\offline-check.ps1 -ExePath "$env:LOCALAPPDATA\Apps\Meu Editor de Vídeo\MeuEditorDeVideo.exe" -FlowScript .\fluxo.ps1
  pwsh -File scripts/offline-check.ps1 -ExePath /opt/meu-editor-de-video/MeuEditorDeVideo
#>
[CmdletBinding()]
param(
    [string]$ExePath,
    [int]$ProcessId,
    [int]$Seconds = 45,
    [int]$IntervalMs = 250,
    [string]$FlowScript,
    [switch]$KeepOpen
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$onWindows = $PSVersionTable.PSEdition -eq 'Desktop' -or [bool](Get-Variable IsWindows -ValueOnly -ErrorAction SilentlyContinue)
$onLinux = [bool](Get-Variable IsLinux -ValueOnly -ErrorAction SilentlyContinue)
if (-not $ExePath) {
    $exeName = if ($onWindows) { 'MeuEditorDeVideo.exe' } else { 'MeuEditorDeVideo' }
    $ExePath = Join-Path $root (Join-Path 'src' (Join-Path 'MeuEditorDeVideo.Desktop' (Join-Path 'bin' (Join-Path 'Debug' (Join-Path 'net10.0' $exeName)))))
}

if ($ProcessId) {
    $proc = Get-Process -Id $ProcessId
} else {
    if (-not (Test-Path $ExePath)) { throw "Executável não encontrado: $ExePath" }
    $proc = Start-Process -FilePath $ExePath -PassThru
}
Write-Host "Monitorando o processo $($proc.Id) por $Seconds s…"

function Test-Loopback([string]$address) {
    $address = $address.Trim('[', ']')
    # Endereço com escopo (fe80::1%lo0) e IPv4 mapeado em IPv6 (::ffff:127.0.0.1).
    $address = ($address -split '%')[0] -replace '^::ffff:', ''
    $address -in @('127.0.0.1', '::1', '0.0.0.0', '::', '*', '') -or $address.StartsWith('127.')
}

# Separa "endereço:porta" de ss, inclusive IPv6 entre colchetes ("[::1]:8080") e "*:5353".
function Split-HostPort([string]$endpoint) {
    $i = $endpoint.LastIndexOf(':')
    if ($i -lt 0) { return @($endpoint, '') }
    return @($endpoint.Substring(0, $i), $endpoint.Substring($i + 1))
}

# Conexões TCP e pontos UDP do processo, no mesmo formato nos três sistemas.
function Get-ProcessSockets([int]$procId) {
    $found = [System.Collections.Generic.List[object]]::new()
    if ($onWindows) {
        foreach ($c in @(Get-NetTCPConnection -OwningProcess $procId -ErrorAction SilentlyContinue)) {
            $found.Add([pscustomobject]@{ Proto = 'TCP'; LocalAddr = $c.LocalAddress; LocalPort = $c.LocalPort; RemoteAddr = $c.RemoteAddress; RemotePort = $c.RemotePort; State = $c.State })
        }
        foreach ($u in @(Get-NetUDPEndpoint -OwningProcess $procId -ErrorAction SilentlyContinue)) {
            $found.Add([pscustomobject]@{ Proto = 'UDP'; LocalAddr = $u.LocalAddress; LocalPort = $u.LocalPort; RemoteAddr = ''; RemotePort = ''; State = '' })
        }
    } elseif ($onLinux) {
        # ss -H -tunap: Netid State Recv-Q Send-Q Local:Port Peer:Port Process (users:(("nome",pid=123,fd=4))).
        foreach ($line in @(& ss -H -tunap 2>$null)) {
            if ($line -notmatch "pid=$procId[,)]") { continue }
            $f = $line.Trim() -split '\s+'
            if ($f.Count -lt 6) { continue }
            $local = Split-HostPort $f[4]
            $peer = Split-HostPort $f[5]
            $found.Add([pscustomobject]@{ Proto = $f[0].ToUpperInvariant(); LocalAddr = $local[0]; LocalPort = $local[1]; RemoteAddr = $peer[0]; RemotePort = $peer[1]; State = $f[1] })
        }
    } else {
        throw 'Sistema operacional não suportado por offline-check.ps1.'
    }
    return $found
}

$flow = $null
if ($FlowScript) { $flow = Start-Process pwsh -ArgumentList @('-NoProfile', '-File', $FlowScript) -PassThru -WindowStyle Hidden }

$violations = [System.Collections.Generic.List[string]]::new()
$samples = 0
$deadline = (Get-Date).AddSeconds($Seconds)
while ((Get-Date) -lt $deadline -and -not $proc.HasExited) {
    $samples++
    foreach ($c in Get-ProcessSockets $proc.Id) {
        if ($c.Proto -like 'UDP*') {
            # UDP não tem conexão: um ponto local que não seja loopback, ou um destino externo, é violação.
            if (-not (Test-Loopback $c.LocalAddr) -or ($c.RemoteAddr -and -not (Test-Loopback $c.RemoteAddr))) {
                $violations.Add(('{0:HH:mm:ss.fff} UDP {1}:{2} -> {3}:{4}' -f (Get-Date), $c.LocalAddr, $c.LocalPort, $c.RemoteAddr, $c.RemotePort))
            }
        } elseif (-not (Test-Loopback $c.RemoteAddr)) {
            $violations.Add(('{0:HH:mm:ss.fff} TCP {1}:{2} -> {3}:{4} ({5})' -f (Get-Date), $c.LocalAddr, $c.LocalPort, $c.RemoteAddr, $c.RemotePort, $c.State))
        }
    }
    Start-Sleep -Milliseconds $IntervalMs
}

if ($flow -and -not $flow.HasExited) { $flow.WaitForExit(30000) | Out-Null }
if (-not $KeepOpen -and -not $ProcessId -and -not $proc.HasExited) { $proc.CloseMainWindow() | Out-Null; if (-not $proc.WaitForExit(10000)) { $proc.Kill() } }

$unique = $violations | Sort-Object -Unique
Write-Host "Amostras: $samples"
if ($unique.Count -gt 0) {
    Write-Host "FALHA: o aplicativo usou a rede:" -ForegroundColor Red
    $unique | ForEach-Object { Write-Host "  $_" }
    exit 1
}
Write-Host 'OK: nenhuma conexão de rede externa (TCP/UDP) durante a execução.' -ForegroundColor Green
exit 0
