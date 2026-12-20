# Kontroller

Developer PowerShell for Visual Studio içinde depo kökünden:

```powershell
msbuild Checks\Checks.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\Checks\bin\Release\Chatbot.Checks.exe Reports\service-checks.md
```

34 kontrol; girdi ve bağlam sınırları, mesaj sırası, geçmişin POST gövdesine eklenmesi, yerel model listesi, JSON hataları, HTTP/model hataları, zaman aşımı, iptal ve JSON dosyasını geri açmayı kapsar. HTTP hataları kontrollü `HttpMessageHandler` ile üretilir; ağ ayarları değiştirilmez.

Ollama ve en az bir yerel sohbet modeli hazırsa komuta `--live` eklemek iki gerçek LLM isteği yapar. İlk mesajda verilen örnek kodun ikinci yanıtta hatırlanması kontrol edilir. Bu bir bağlam iletimi denemesidir; modelin bütün konulardaki doğruluğunu ölçmez.

## Uygulama içi form demosu ve PNG üretimi

Ollama ve yerel sohbet modeli hazırken:

```powershell
$demoOutput = Join-Path $env:TEMP ('Chatbot-demo-' + [guid]::NewGuid().ToString('N'))
Start-Process .\bin\Release\Chatbot.exe -ArgumentList @('--demo', $demoOutput) -Wait
Get-Content (Join-Path $demoOutput 'demo-result.json')
```

Çıktı klasörü boş olmalıdır. Bu mod uygulamanın aynı formunda gerçek servisle iki mesaj gönderir; bağlamı, JSON kaydetme/açmayı, iptal olayını ve kontrollerin durumunu denetler. Normal açılışta çalışmaz; yalnız `--demo` seçeneğiyle başlatılır.

PNG kareleri, programın **kendi kontrollerinin çizimi** ile üretilir. RichTextBox metni kendi RTF yazdırma yoluyla aktarılır. Masaüstü ve fare imleci yakalanmaz. `demo-result.json`, gerçek mesajları, sekiz deneme sonucunu ve kare sürelerini içerir. Bu, programlı bir form denemesidir; elle fare/klavye kullanıldığı iddia edilmez.
