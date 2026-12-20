# Arayüz denemeleri

- PASS: Release formu açıldı; model listesi, sistem talimatı, sohbet ve giriş alanları, imzalar ve özel ikon görüntülendi.
- PASS: Ollama kapalıyken model listesi isteği anlaşılır bağlantı hatası gösterdi. Form açık kaldı ve Modelleri Yenile tekrar etkinleşti.
- PASS: Bu hata durumu çalışan formdan imleçsiz görüntü olarak alındı.

## Gerçek servisle uygulama içi demo

`Chatbot.exe --demo <boş-klasör>` uygulamanın aynı Form1 sınıfını, gerçek ChatServisi'ni ve aynı gönderme/iptal olaylarını çalıştırdı. qwen3.5:4b yerel modeli kullanıldı.

- PASS: Beklerken Gönder kapalı, İptal açık.
- PASS: İlk gerçek model yanıtı sohbet alanına yazıldı.
- PASS: Başarılı gönderimden sonra giriş temizlendi.
- PASS: İkinci yanıtta önceki mesajın bağlamı korundu.
- PASS: Yanıt, bağlam sayacı ve kayıt kontrolü güncellendi.
- PASS: JSON kaydı açılınca sohbet metni kayıpsız geri geldi.
- PASS: İptal düğmesinin olayı geçmişi değiştirmedi ve giriş metnini korudu.
- PASS: İptalden sonra kontroller normale döndü.

Ham sonuç ve gerçek model mesajları [form-demo.json](form-demo.json) dosyasındadır. Sekiz PNG kare uygulamanın kendi kontrollerinden dışa aktarıldı; RichTextBox kendi RTF yazdırma yoluyla çizildi. PNG'ler görsel olarak kontrol edildi; bu karelerden 8 kare / 9.7 saniyelik GIF hazırlandı. Fare imleci ve masaüstü içeriği aktarılmadı.

Bu son kontroller programlı form denemeleridir; elle fare/klavye ile yapıldığı iddia edilmez. Yerel sohbet dosyası işlemleri aynı ConversationStore üzerinden doğrulandı. Başka bir fiziksel bilgisayardaki etkileşimli deneme ve Classroom teslimi ayrıca yapılmalıdır.
