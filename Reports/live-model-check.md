# Canlı yerel model kontrolü

- Ortam: Windows x64, .NET Framework 4.7.2; AMD Ryzen 7 7435HS / 16 mantıksal işlemci.
- Sunucu: Ollama 0.40.25, yalnız `127.0.0.1:11434`.
- Model: qwen3.5:4b, Q4_K_M, 4.2B; mevcut yerel önbellekten kullanıldı.
- Çalıştırma: CPU. Model ağırlıkları depoya yüklenmedi.
- Komut: `Chatbot.Checks.exe Reports/service-checks.md --live`.

İlk kullanıcı mesajı: `Deneme kodum MaviLale42. Bunu hatırla ve yalnız Tamam yaz.`

İlk model yanıtı: `Tamam`

İkinci kullanıcı mesajı: `Deneme kodum neydi? Yalnız kodu yaz.`

İkinci model yanıtı: `MaviLale42`

İkinci istekte ilk kullanıcı mesajı ve ilk bot yanıtı da gönderildi. Aynı çalıştırmada 34 kontrollü davranış testi geçti. Bu deneme bağlam iletimini doğrular; modelin genel doğruluğunu ölçmez.
