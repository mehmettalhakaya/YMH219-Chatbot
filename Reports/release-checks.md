# Dağıtım hazırlığı kontrolleri

- PASS: GitHub'dan temiz klon alınıp Release / x64 ve kilitli NuGet geri yüklemesiyle derlendi.
- PASS: Temiz klonda 34 kontrollü davranış testi geçti.
- PASS: [GitHub Actions Windows 2022 çalışması](https://github.com/mehmettalhakaya/YMH219-Chatbot/actions/runs/50657757029) bağımsız ortamda Release derlemesi ve 34 testi başarıyla tamamladı.
- PASS: ZIP bütünlük kontrolünden geçti; çıkarılan 28 dosyanın içerikleri kaynak paket klasörüyle karşılaştırıldı.
- PASS: Test başlatıcısı geçici çıkarma klasörüne kopyalanarak **paketteki Chatbot.exe derlemesine** karşı çalıştırıldı. 34 kontrol ve gerçek yerel modelle iki mesajlık bağlam denemesi geçti.
- PASS: Kaynak depoda bin/obj/.vs, model ağırlığı veya kullanıcı sohbeti izlenmiyor.

Paket: `Chatbot-v1.0.0-Windows-x64.zip` (792550 bayt)

SHA-256: `3276ed1e150d65d03282793cec7507c21c060050717f54ba5a9991d6a11ca12b`

Yerel model ve Ollama ayrı kurulur; ZIP'e dahil değildir. Paket içindeki servis, model ve bağlam işlevleri test başlatıcısıyla sınanmıştır. Başarılı sohbetin son masaüstü arayüz denemesi, ekran görüntüleri ve GIF henüz tamamlanmamıştır; bilgisayar denetim bağlantısı `Transport closed` hatası vermiştir. Farklı fiziksel bilgisayarda deneme ve Classroom teslimi bu kaydın dışındadır.
