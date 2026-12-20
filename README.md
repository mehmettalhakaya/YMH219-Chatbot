# MTK Chatbot

[![Windows build and checks](https://github.com/mehmettalhakaya/YMH219-Chatbot/actions/workflows/build.yml/badge.svg)](https://github.com/mehmettalhakaya/YMH219-Chatbot/actions/workflows/build.yml)

Yerel Ollama modeline bağlanan, önceki kullanıcı/bot mesajlarını modele göndererek konuşma bağlamını koruyan C# Windows Forms uygulaması. Mesajlaşma, sistem talimatı, model seçimi ve JSON sohbet kaydı içerir.

**Mehmet Talha Kaya · 250542009**

[GitHub](https://github.com/mehmettalhakaya) · [mtkaya.me](https://mtkaya.me)

![Bağlamı koruyan sohbet ve iptal akışı](docs/images/kullanim.gif)

## Windows paketini indir

[v1.0.0 Windows x64 ZIP paketini indir](https://github.com/mehmettalhakaya/YMH219-Chatbot/releases/download/v1.0.0/Chatbot-v1.0.0-Windows-x64.zip). ZIP'in tamamını bir klasöre çıkarıp DLL dosyalarını yanında tutarak `Chatbot.exe` dosyasını çalıştır. Ollama ve bir yerel sohbet modeli ayrıca kurulmalıdır; adımlar aşağıdadır.

## Kullanılan teknolojiler / NuGet paketleri

| Bileşen | Kullanım |
| --- | --- |
| C# 7.3 / .NET Framework 4.7.2, x64 | Uygulama |
| Windows Forms | RichTextBox, TextBox, ComboBox, Button, Timer, ProgressBar |
| HttpClient | Asenkron GET model listesi ve JSON gövdeli POST sohbet isteği |
| System.Text.Json **10.0.16** | İstek serileştirme, yanıt doğrulama, sohbet dosyaları |
| Ollama | Ayrı çalışan yerel LLM sunucusu |

Doğrudan NuGet bağımlılığı `System.Text.Json` paketidir. Kesin sürümler [packages.lock.json](packages.lock.json), lisans ve bildirimler [ThirdParty](ThirdParty) klasöründedir.

## Model tercihi ve kurulum

**Yerel Ollama** kullanılır. Bulut API anahtarı gerekmez. Uygulama yalnız `http://127.0.0.1:11434/` adresine bağlanır; bulut model adları ve uzak model bildirimleri model listesinden çıkarılır.

1. [Ollama Windows sürümünü](https://ollama.com/download/windows) kur.
2. Terminalde bir sohbet modeli indir:

```powershell
ollama pull qwen3.5:4b
```

3. Ollama'yı aç veya `ollama serve` komutunu çalıştır. Yüklü modelleri `ollama list` ile görebilirsin.
4. Uygulamayı aç, **Modelleri Yenile** düğmesine bas ve bir model seç.

Canlı bağlam denemesinde önceden indirilmiş **qwen3.5:4b (Q4_K_M, 4.2B)**, Ollama **0.40.25**, AMD Ryzen 7 7435HS üzerinde **CPU** ile kullanıldı. İlk yükleme bilgisayara ve modele göre değişir. Daha az bellek isteyen `qwen2.5:1.5b` alternatif olarak seçilebilir; bu projedeki canlı test qwen3.5:4b ile yapıldı.

Ollama ve model dosyaları depoya veya Windows ZIP paketine dahil değildir. İlk kurulum ve model indirmesi internet gerektirir. Model hazırken sohbet yerel olarak çalışır. Kullanılacak modele uygun RAM/VRAM gerekir.

## Uygulamayı çalıştırma

64 bit Windows ve **.NET Framework 4.7.2 veya üstü** gerekir. Derlenmiş pakette `Chatbot.exe` ve yanındaki DLL dosyaları aynı klasörde tutulur. Ollama sunucusu da ayrıca çalışmalıdır.

Kaynak koddan:

1. Visual Studio'da **.NET masaüstü geliştirme** iş yükünü ve **.NET Framework 4.7.2 targeting pack** bileşenini kur.
2. `git clone https://github.com/mehmettalhakaya/YMH219-Chatbot.git` ile depoyu klonla.
3. `Chatbot.csproj` dosyasını aç; NuGet paketlerini geri yükle.
4. Release yapılandırmasıyla derle ve çalıştır. Proje x64 hedefler.

Developer PowerShell for Visual Studio içinde, depo kökünden:

```powershell
msbuild Chatbot.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\bin\Release\Chatbot.exe
```

Ollama kurulu olduğu halde kapalıysa [scripts/Start-Ollama.ps1](scripts/Start-Ollama.ps1) yardımcısı kullanılabilir. Bu betik sistem ayarı değiştirmez; yerel sunucuyu başlatır.

## Temel özellikler ve kullanım

- Modeli seç ve istersen **sistem talimatını** düzenle. İlk başarılı mesajdan sonra model/rol sabitlenir; değiştirmek için **Yeni Sohbet** kullanılır.
- Mesajını yazıp **Gönder** veya **Ctrl+Enter** kullan. Yanıt sohbet alanında görünür.
- Önceki kullanıcı ve bot mesajları sonraki POST isteğine eklenir. Botun bağlamı uygulamanın gönderdiği geçmişten gelir.
- İstek sırasında form güncellenmeye devam eder; ilerleme çubuğu ve durum mesajı gösterilir. Çift istek engellenir. **İptal** veya **Esc** isteği iptal eder.
- Başarısız/iptal edilmiş mesaj geçmişe eklenmez ve giriş alanında kalır. Kullanıcı yeniden deneyebilir.
- **Sohbeti Kaydet**, model, sistem talimatı ve geçmişi JSON olarak kaydeder. **Sohbet Aç**, dosyayı doğrulayıp bağlamıyla geri getirir. Geçersiz dosya mevcut sohbetin yerini almaz.
- **Son Yanıtı Kopyala**, botun son yanıtını panoya alır.
- **PNG Çıktısı**, formun mevcut görünümünü ve görünür sohbet metnini imleçsiz bir PNG dosyasına aktarır.
- Servise erişim, eksik model, HTTP/JSON hatası, zaman aşımı ve dosya sorunlarında anlaşılır mesaj gösterilir.
- Özel chatbot ikonu, GitHub ve sürekli renk değiştiren `mtkaya.me` imzaları bulunur.

## Bağlam yönetimi ve sınırlar

Bir istek şu sırada hazırlanır: **system → user → assistant → user → … → yeni user**.

Yalnız tamamlanan kullanıcı/bot çiftleri oturum geçmişine eklenir. En fazla **12 tur / 24 mesaj** tutulur. Sistem talimatı ve mesajlar **14000 karakter** sınırını aşarsa en eski çiftler birlikte çıkarılır. Yeni isteğin eklenmesi de bu sınır içinde hazırlanır; sistem talimatı korunur. Arayüzdeki geçmiş, tutulan bağlamı gösterir.

Tek kullanıcı mesajı en fazla **2000 karakter**, sistem talimatı en fazla **1000 karakter** olabilir. Modele `num_ctx=8192`, `num_predict=512`, `temperature=0.4`, `stream=false` ve destekleyen modeller için `think=false` gönderilir. Yanıt üretim sınırında kesilirse durum mesajı bunu belirtir.

API çağrısı örneği:

```json
{
  "model": "qwen3.5:4b",
  "messages": [
    { "role": "system", "content": "Kısa Türkçe yanıt ver." },
    { "role": "user", "content": "Deneme kodum MaviLale42." },
    { "role": "assistant", "content": "Tamam." },
    { "role": "user", "content": "Kodum neydi?" }
  ],
  "stream": false,
  "think": false
}
```

[Ollama sohbet API'si](https://docs.ollama.com/api/chat) · [Model listeleme API'si](https://docs.ollama.com/api/tags)

## Nesne tabanlı tasarım

| Sınıf | Sorumluluk |
| --- | --- |
| `ChatMessage`, `ChatReply` | Mesaj rolü, içerik ve yanıt bilgisi |
| `Conversation` | Sistem talimatı, tamamlanan turlar ve sınırlı istek bağlamı |
| `IChatService` | Formun kullandığı asenkron servis sözleşmesi |
| `ChatServisi` | HttpClient ömrü, GET/POST, JSON ve servis hataları |
| `ConversationStore` | JSON dosyasını doğrulama, atomik kayıt ve geri yükleme |
| `Form1` / `Form1.Designer.cs` | Olaylar, kullanıcı geri bildirimi ve tasarım |
| `Form1.Export.cs` | Form kontrollerini ve RichTextBox'ın RTF çıktısını PNG'ye aktarma |
| `Form1.Demo.cs` | Gerçek servisle programlı form denemesi ve tanıtım kareleri |

Akış: **girdi → Conversation.Prepare → await POST → JSON doğrulama → Conversation.Complete → form**.

## Kontroller

```powershell
msbuild Checks\Checks.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\Checks\bin\Release\Chatbot.Checks.exe Reports\service-checks.md
```

**34 davranış kontrolü** geçti. Kontroller bağlam iletimini, mesaj sırasını, geçmiş sınırlarını, UTF-8/JSON'u, model listesini, HTTP hatalarını, zaman aşımı/iptali ve sohbet dosyalarını kapsar. Hata durumları kontrollü taşıyıcıyla üretilir.

Ollama ve yerel model hazırken komuta `--live` eklenirse iki gerçek sohbet isteği gönderilir. İlk mesajda verilen örnek kodun ikinci yanıtta hatırlanması kontrol edilir. Bu denemede ikinci yanıt **MaviLale42** oldu.

[Kontrol raporu](Reports/service-checks.md) · [Test açıklaması](Checks/README.md)

Uygulama içi demo ayrıca **8 form kontrolünü** doğrular: gerçek yanıtın gösterilmesi, bağlam, girişin temizlenmesi, bekleyen istek kontrolleri, JSON kaydetme/açma ve iptalden sonra giriş/geçmişin korunması. [Demo raporu](Reports/form-demo.json) · [Arayüz denemeleri](Reports/ui-checks.md)

Ollama hazırken `Chatbot.exe --demo <boş-çıktı-klasörü>` ile aynı form denemesi tekrar çalıştırılabilir. `demo-result.json` raporu ve PNG kareleri üretilir. Bu mod normal açılışta devreye girmez.

Her push ve pull request'te GitHub Actions üzerinde ayrı bir Windows 2022 ortamında kilitli NuGet geri yüklemesi, Release derlemesi ve 34 kontrollü test çalışır. [İlk başarılı çalışma](https://github.com/mehmettalhakaya/YMH219-Chatbot/actions/runs/50657757029), yerel kurulumdan bağımsız derlemeyi doğrular. Bu otomatik kontrol, başka bilgisayarda etkileşimli form denemesinin yerine geçmez.

## Ekran görüntüleri

### İlk yanıt

![İlk gerçek model yanıtı](docs/images/ilk-yanit.png)

### Önceki mesajın bağlamını koruyan ikinci yanıt

![Bağlamı koruyan sohbet](docs/images/baglamli-sohbet.png)

### İptalden sonra mesajın girişte kalması

![İstek iptali](docs/images/istek-iptali.png)

Yukarıdaki üç PNG ve GIF, gerçek Ollama yanıtlarıyla çalışan formun **PNG Çıktısı** yoluyla üretilmiştir. Program kendi kontrollerini çizer; RichTextBox metni kendi RTF yazdırma yoluyla aktarılır. Masaüstü fotoğrafı değildir; fare imleci içermez. Demo programlı olarak çalıştırılmıştır. Yanıtlar uygulamaya hazır cevap olarak yazılmamıştır.

### Ollama kapalıyken hata yönetimi

![Ollama bağlantı hatası](docs/images/servis-hatasi.png)

Bu bağlantı hatası görüntüsü önceki masaüstü denemesinde çalışan formdan alınmıştır. Servis kapalıyken anlaşılır mesajı gösterir; fare imleci içermez.

## Bilinen sınırlamalar / geliştirme notları

- Model yanıtlarının doğruluğu garanti edilmez. Bu uygulama bir yerel LLM istemcisidir; hazır cevap tablosu kullanmaz ve model eğitmez.
- Karakter sınırı kesin token sayısı değildir; çok uzun veya karmaşık bağlamlarda model daha eski ayrıntıları unutabilir. Çıkarılmış turlar dosyaya da eklenmez.
- İstek zaman aşımı **120 saniye**, servis yanıt sınırı **1 MiB**, sohbet dosyası sınırı **512 KiB**'dir. Büyük modeller daha fazla bellek/zaman isteyebilir.
- Yanıt tamamlandığında topluca gösterilir; token akışı, görsel/ses ekleme, araç çalıştırma ve bulut sağlayıcı desteği yoktur.
- Sohbetler otomatik diske kaydedilmez. Kaydetme kullanıcının seçtiği konuma yapılır; uygulama kapatılmadan önce önemli sohbetler kaydedilmelidir.
- Farklı bir fiziksel bilgisayarda açıp çalıştırma ve Classroom teslimi ayrıca yapılmalıdır.

Geliştirme aşamaları [commit geçmişinde](https://github.com/mehmettalhakaya/YMH219-Chatbot/commits/main/) ayrı ayrı tutulur; her tamamlanan aşama push edilir. Classroom için [GitHub profil bağlantısı](https://github.com/mehmettalhakaya) kullanılabilir.
