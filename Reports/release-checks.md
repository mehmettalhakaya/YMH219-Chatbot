# v1.0.0 dağıtım kontrolleri

- PASS: GitHub'dan temiz klon alınıp Release / x64 ve kilitli NuGet geri yüklemesiyle derlendi.
- PASS: Temiz klonda 34 kontrollü davranış testi geçti.
- PASS: [GitHub Actions Windows 2022 çalışması](https://github.com/mehmettalhakaya/YMH219-Chatbot/actions/runs/50662620061) son kodu bağımsız ortamda derleyip 34 testi başarıyla tamamladı.
- PASS: ZIP bütünlük kontrolünden geçti; çıkarılan 28 dosyanın içerikleri kaynak paket klasörüyle karşılaştırıldı.
- PASS: Son ZIP ayrı klasöre çıkarılıp **paketteki Chatbot.exe --demo** çalıştırıldı. Gerçek qwen3.5:4b modeliyle iki mesajlık bağlam, JSON kaydetme/açma ve iptal dahil 8 form kontrolü geçti; 8 PNG kare üretildi.
- PASS: PNG'ler ve 9.7 saniyelik GIF gözle kontrol edildi. Üretim yöntemi README'de açıklandı.
- PASS: Kaynak depoda bin/obj/.vs, model ağırlığı veya kullanıcı sohbeti izlenmiyor.

Paket: `Chatbot-v1.0.0-Windows-x64.zip` (797936 bayt)

SHA-256: `b3916d9d6e8bcf83c2dbe50b2852012b725fdc9cf4e061b6bfdc1da980bd40ef`

Yerel model ve Ollama ayrı kurulur; ZIP'e dahil değildir. Son form kontrolleri ve PNG'ler uygulama içi programlı demo üzerinden hazırlanmıştır; elle masaüstü denemesi olarak sunulmaz. Farklı fiziksel bilgisayarda etkileşimli deneme ve Classroom teslimi bu kaydın dışındadır.
