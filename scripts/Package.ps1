param(
    [ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version='1.0.0',
    [string]$MSBuildPath='msbuild'
)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
$artifactRoot=Join-Path $projectRoot 'artifacts'
$packageName="Chatbot-v$Version-Windows-x64"
$packagePath=Join-Path $artifactRoot $packageName
$zipPath=Join-Path $artifactRoot "$packageName.zip"
if((Test-Path -LiteralPath $packagePath) -or (Test-Path -LiteralPath $zipPath)){throw 'Bu sürümün paketi zaten var. Yeni sürüm veya temiz bir klon kullanın.'}
& $MSBuildPath (Join-Path $projectRoot 'Chatbot.csproj') /restore /p:Configuration=Release /p:RestoreLockedMode=true /verbosity:minimal
if($LASTEXITCODE -ne 0){throw 'Release derlemesi başarısız.'}
New-Item -ItemType Directory -Path $packagePath -Force | Out-Null
Get-ChildItem -LiteralPath (Join-Path $projectRoot 'bin/Release') -File |
    Where-Object {$_.Extension -in @('.exe','.dll','.config')} |
    ForEach-Object {Copy-Item -LiteralPath $_.FullName -Destination $packagePath}
Copy-Item -LiteralPath (Join-Path $projectRoot 'ThirdParty') -Destination $packagePath -Recurse
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Start-Ollama.ps1') -Destination $packagePath
$instructions=@"
MTK Chatbot v$Version
Mehmet Talha Kaya - 250542009
https://github.com/mehmettalhakaya/YMH219-Chatbot
https://mtkaya.me

Gereksinim: 64 bit Windows, .NET Framework 4.7.2 veya ustu,
ayri kurulan Ollama ve indirilmis yerel bir sohbet modeli.

1. Ollama'yi https://ollama.com/download/windows adresinden kurun.
2. Terminalde ollama pull qwen3.5:4b komutuyla modeli indirin.
   Daha az bellek icin qwen2.5:1.5b de denenebilir.
3. Ollama'yi acin veya ollama serve komutunu calistirin.
4. ZIP'in tamamini cikarin. DLL dosyalarini yaninda tutarak Chatbot.exe'yi acin.
5. Modelleri Yenile'ye basin, model secin, mesaj yazip Gonder / Ctrl+Enter kullanin.

Ollama API adresi: http://127.0.0.1:11434/
Ilk model yuklemesi uzun surebilir. Iptal / Esc istegi iptal eder.
Sohbet kaydetme/acma JSON dosyasi kullanir. Otomatik kayit yapilmaz.
Model ve sistem talimati yeni sohbette degistirilebilir.

Ollama ve model dosyalari bu ZIP'e dahil degildir. Ilk kurulum ve model
indirmesi internet gerektirir. Yerel model hazirken sohbet icin bulut anahtari
gerekmez. Kucuk modeller hata yapabilir; yanitlari kontrol edin.

Son 12 tamamlanmis mesaj cifti, 14000 karakter siniri icinde baglama eklenir.
Eski turlar bu sinirlar gerektiginde cikarilir. Tek mesaj en fazla 2000 karakterdir.

Kaynak kod, kurulum ayrintilari ve kontroller icin GitHub README dosyasina bakin.
"@
[IO.File]::WriteAllText((Join-Path $packagePath 'NASIL-KULLANILIR.txt'),$instructions,[Text.UTF8Encoding]::new($false))
Compress-Archive -LiteralPath $packagePath -DestinationPath $zipPath -CompressionLevel Optimal
$hash=(Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText((Join-Path $artifactRoot 'SHA256SUMS.txt'),"$hash  $packageName.zip`n",[Text.Encoding]::ASCII)
Write-Output "Paket: $zipPath"
Write-Output "SHA256: $hash"
