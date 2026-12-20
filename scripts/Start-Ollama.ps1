$ErrorActionPreference = 'Stop'
try {
    $null = Invoke-RestMethod 'http://127.0.0.1:11434/api/tags' -TimeoutSec 2
    Write-Output 'Ollama zaten çalışıyor.'
    exit 0
} catch { }
$command = Get-Command ollama -ErrorAction SilentlyContinue
$ollamaPath = if ($command) { $command.Source } else { Join-Path $env:LOCALAPPDATA 'Programs/Ollama/ollama.exe' }
if (-not (Test-Path -LiteralPath $ollamaPath)) {
    throw 'Ollama bulunamadı. https://ollama.com/download/windows adresinden kurup tekrar deneyin.'
}
# Yalnız bu işlem ve başlatılan sunucu için uygulanır; sistem ayarı değiştirilmez.
$env:OLLAMA_HOST = '127.0.0.1:11434'
Start-Process -FilePath $ollamaPath -ArgumentList 'serve' -WindowStyle Hidden
Write-Output 'Ollama başlatıldı. Uygulamada Modelleri Yenile düğmesine basın.'
