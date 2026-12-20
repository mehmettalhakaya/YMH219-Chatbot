# Kontroller

Developer PowerShell for Visual Studio içinde depo kökünden:

```powershell
msbuild Checks\Checks.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\Checks\bin\Release\Chatbot.Checks.exe Reports\service-checks.md
```

34 kontrol; girdi ve bağlam sınırları, mesaj sırası, geçmişin POST gövdesine eklenmesi, yerel model listesi, JSON hataları, HTTP/model hataları, zaman aşımı, iptal ve JSON dosyasını geri açmayı kapsar. HTTP hataları kontrollü `HttpMessageHandler` ile üretilir; ağ ayarları değiştirilmez.

Ollama ve en az bir yerel sohbet modeli hazırsa komuta `--live` eklemek iki gerçek LLM isteği yapar. İlk mesajda verilen örnek kodun ikinci yanıtta hatırlanması kontrol edilir. Bu bir bağlam iletimi denemesidir; modelin bütün konulardaki doğruluğunu ölçmez.
