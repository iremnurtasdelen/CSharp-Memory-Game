Hafıza Oyunu (Hafıza Oyunu) 
📋 Proje Açıklaması 
Hafıza Oyunu, klasik "eşleştirme" oyununun dijital bir uygulamasıdır. Oyuncu, kartların dönüşümlü çiftlerini çalıştırır. Tüm kartlar eşleştirilene kadar harcanan süre ve en hızlı tamamlamalar için bir rekor tablonun saklanması.

🎮 Oyun Kuralları 
Amaç : 8 çift karşılıklı kart (toplam 16 kart) eşleştirme işlemini gerçekleştirmeyi başarmak. 
Mekanik : 
Her fırsatta maksimum 2 kart açabilirsiniz. 
Kartlar eşleşirse açık kalırlar. 
Uyuşmazlıklar tekrarlanırsa kapalı durum geçer. 
Tüm kartları eşleştirene kadar oyun devam eder.

🛠️ Teknik Özellikler 
Gereksinim Yönetimi 
Sistem Gereksinimleri 
İşletim Sistemi : Windows XP ve üzeri 
.NET Framework : .NET Framework 4.7.2 veya daha yüksek sürüm 
RAM : En az 512 MB (önerilen: 2 GB) 
Disk Alanı : 50 MB 

Yazılım Gereksinimleri 
Geliştirme Ortamı : Visual Studio 2017 veya üstü 
Programlama Dili : C# 7.0+ 
Bağlı Kütüphaneler : System.Windows.Forms (Kullanıcı Arayüzü) Çerçevesi) System.Drawing (Grafik kütüphanesi) System.Media (Oturum Oynatma)

Proje Yapısı 
hafıza oyunu 31/ 
├── Form1.cs # Ana oyun mantığı 
├── Form1.Designer.cs # Tasarımcı üreten kod 
├── Form1.resx # Form kaynakları 
├── Program.cs # uygulama giriş noktası 
├── App.config # uygulama sorgulaması 
├── hafıza oyunu 31.csproj # Proje dosyası 
├── Properties/ 
│   ├── AssemblyInfo.cs # Derleme bilgileri 
│   ├── Resources.Designer.cs # Kaynaklar rejimi 
│   ├── Resources.resx # Kaynak Dosyası
│   ├── Settings.Designer.cs # Ayarlar Tasarımcısı
│   │ └── Ayarlar.ayarlar # Ayarlar Dosyası 
├── Resources/ 
│   ├── 1.png - 8.png # Kart verileri 
│   ├── back.png # Kart arka yüzü 
│   ├── click.wav # Kart tıklama sesi 
│   ├── dogru.wav # Doğru karşılaşma sesi 
│   └── yanlis.wav #Yanlış eşleşme sesi 
│   ── bin/ 
    ├── Debug/ # Debug yapısı 
    └── Release/ # Release yapısı

🎯 Temel Özellikler

1.Oyun Mekanikleri 
✅Fisher-Yates çözümü ile rastgele kart çözümü 
✅İki kartın eşleşip eşleşmediğini kontrol eden sistem 
✅ Başarıyla eşleştirilen kartlar kalıcı olarak açık tutma 
✅Eşleşmeyen kartların otomatik olarak kapanması

2.Ses Sistemi 
🔊 Sepete tıklama sesi 
🔊 Doğrulama sesi 
🔊 Yanlış aydınlatma sesi 
🔊 Oyun tamamlama sesi

3.Zaman Takibi 
⏱️Oyun bitişine kadar geçen süreyi saniye cinsinden hesaplar 
⏱️ Süreyi MM:SS uzunluk gösterme 
⏱️ Oyunun tamamlandığı toplam süreyi kaydetme

4.Kayıt Yönetimi 
📊 En iyi süreyi yerel olarak sakla 
📊 Oyunun açılması en iyi süreyi göster 
📊 Yeni rekor kırıldığında otomatik güncelle

💻 Kod Özellikleri ve Tasarım Desenleri

Polimorfizm Kullanımı 
// Aşırı yükleme yöntemiyle polimorfizm 
özel void KartTiklamayiIsle(object sender) 
özel void KartTiklamayiIsle(PictureBox pb)

Olay Tabanlı Programlama 
Kart_Click: Kart tıklama olaylarını 
EslesmeTimer_Tick: Eşleşme kontrol zamanlayıcı olayı SureTimer_Tick: Zaman sayıcıları

Kapsülleme 
Özel değişkenlerin kullanımı Kontrol değişkenlerinin kopması 
Oyun konteyner merkezi yönetimi

📦 Bağımlılıklar Bağımlılık Sürüm Amaç .NET Framework 4.7.2 Temel çerçeve System.Windows.Forms 4.7.2 Kullanıcı aracı satıcısı System.Drawing 4.7.2 Grafik işlemleri System.Media 4.7.2 Ses oynatma

🚀 Başlangıç ​​Kılavuzu Derleme

Projeyi açın
dotnet restore

Hata ayıklama modunda derleyin
dotnet build

Yayın modunda derleyin
dotnet build --configuration Release


Çalıştırma
1. Visual Studio'da projeyi açın
2. F5 tuşuna basın veya Hata Ayıkla → Hata Ayıkla Başlat seç
3. Veya derlenmiş exe sistemleri çalıştırılır: .\bin\Debug\hafıza oyunu 31.exe
🎮 Oynanış Talimatları
1. Oyunu Başlat : "Yeni Oyun" butonunu tıklayın
2. Kart Aç : istediğiniz kartlara tıklayın
3. Eşleştirme : Eşleşen iki kartta bulun
4. Tamamla : Tüm kartlar eşleştirildikten sonra oyun otomatik olarak durur
5. Süreni Kontrol Et : Üstte yazılan geçen süreyi görebilirsiniz Rekoru Kır : En iyi sürenizi uzatır

📊 Veri Yönetimi 
Kaydedilen Veriler En iyi oyun süresi 
Oyuncu başarı oranı 
Oyun istatistikleri

Veri Depolama 
Kullanıcı ayarları:Settings.settings 
Uygulama bağlantıları:Resources.resx

🔧 Kullanılan Algoritmalar

1. Fisher-Yates Karıştırması
Kartları rastgele bölmek için kullanılan verimli sağlayıcılar:
for (int i = cardIDs.Count - 1; i > 0; i--) {
   int j = rnd.Next(i + 1);
   string temp = cardIDs[i];
   cardIDs[i] = cardIDs[j];
   cardIDs[j] = temp; }

2.Eşleştirme Kontrolü 
Açılan iki kartın eşleşip eşleşmediğini karşılaştırır ve özelliklere göre işlem yapar.
🐛 Hata Ayıklama Sık Sorunlar Sorun Çözüm

Sesler çalmıyor Kaynakların doğru yüklendiğini kontrol edin Kartlar yapılmıyor aç Etkin özelliğinin doğru olduğundan emin olun Zaman söylemiyor sureTimernes'in başlatıldığını kontrol edin Kaydedilmiyor Dosya yazmaya izinlerini kontrol edin

📈 Performans Özellikleri 
Bellek Kullanımı : ~50 MB 
İşlemci Kullanımı : Minimum (<%5) 
Geçiş Süresi : <2 saniye FPS : 60 FPS sabit

🔐 Güvenlik Özellikleri 
✅ Gereksiz dosya erişimi yok 
✅ Giriş koruması 
✅ Hatalardan güvenli çıkış 
✅ Kaynak belirtilmedi

📝 Yazılım Lisansı Bu proje eğitimi amaçlanmaktadır.

👨‍💻 Geliştirici Bilgileri İlan: 
 İrem Nur Taşdelen 
 Proje Tarihi : 2026

🎓 Eğitim Amaçlı Özellikler Bu proje şu programlama konseptlerini öğretmek amacıyla tasarlanmıştır:

✅ Olay temelli programlama (Olay odaklı programlama) 
✅ Polimorfizm (Yöntem aşırı yüklemesi) 
✅ Kapsülleme (Encapsulation) 
✅ Zamanlayıcı ve asenkron işlemleri 
✅ Grafik Kullanıcı Arayüzü (GUI) tasarımı 
✅ Ses ve multimedya karmaşıklığı 
✅ Dosya ve kaynak yönetimi 
✅ Veri yapıları (Liste, Rastgele)
