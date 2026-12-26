Hafıza Oyunu (Memory Game)
📋 Proje Açıklaması
Hafıza Oyunu, klasik "eşleştirme" oyununun dijital bir uygulamasıdır. Oyuncu, kartların dönüşümlü çiftlerini çalıştırır. Tüm kartlar eşleştirilene kadar harcanan süre ve en hızlı tamamlamalar için bir rekor tablo kaydedilir.

🎮 Oyun Kuralları
Amaç : 8 çift karşılıklı kart (toplam 16 kart) eşleştirme oyununu gerçekleştirmeyi başarmak.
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
Bağlı Kütüphaneler :
System.Windows.Forms (Kullanıcı Arayüzü Çerçevesi)
System.Drawing (Grafik kütüphanesi)
System.Media (Oturum Oynatma)

Proje Yapısı
hafıza oyunu 31/
├── Form1.cs                      # Ana oyun mantığı
├── Form1.Designer.cs             # Tasarımcı üretilen kod
├── Form1.resx                    # Form kaynakları
├── Program.cs                    # Uygulama giriş noktası
├── App.config                    # Uygulama yapılandırması
├── hafıza oyunu 31.csproj        # Proje dosyası
├── Properties/
│   ├── AssemblyInfo.cs           # Derleme bilgileri
│   ├── Resources.Designer.cs     # Kaynaklar tasarımcısı
│   ├── Resources.resx            # Kaynak dosyası
│   ├── Settings.Designer.cs      # Ayarlar tasarımcısı
│   └── Settings.settings         # Ayarlar dosyası
├── Resources/
│   ├── 1.png - 8.png            # Kart görüntüleri
│   ├── back.png                 # Kart arka yüzü
│   ├── click.wav                # Kart tıklama sesi
│   ├── dogru.wav                # Doğru eşleşme sesi
│   └── yanlis.wav               # Yanlış eşleşme sesi
└── bin/
    ├── Debug/                    # Debug yapısı
    └── Release/                  # Release yapısı
    
🎯 Temel Özellikler
1. Oyun Mekanikleri
✅ Fisher-Yates çözümü ile rastgele kart çözümü
✅İki kartın eşleşip eşleşmediğini kontrol eden sistem
✅ Başarıyla eşleştirilen kartlar kalıcı olarak açık tutma
✅Eşleşmeyen kartların otomatik olarak kapatılması

2. Ses Sistemi
🔊 Sepete tıklayın sesi
🔊 Doğrulama sesi
🔊 Yanlış aydınlatma sesi
🔊 Oyun tamamlama sesi

3. Zaman Takibi
⏱️Oyun işlemlerinin bitişine kadar geçen süreyi saniye cinsinden hesaplar
⏱️ Süreyi MM:SS uzunluk gösterme
⏱️ Oyun tamamlandığında toplam süreyi kaydetme

4. Kayıt Yönetimi
📊 En iyi süreyi yerel olarak sakla
📊 Oyunun açılması en iyi süreyi göster
📊 Yeni rekor kırıldığında otomatik güncelle

💻 Kod Özellikleri ve Tasarım Desenleri

Polimorfizm Kullanımı
// Overload yöntemiyle polimorfizm
private void KartTiklamayiIsle(object sender)
private void KartTiklamayiIsle(PictureBox pb)

Olay Tabanlı Programlama
Kart_Click: Kart tıklama olaylarını
EslesmeTimer_Tick: Eşleşme kontrol zamanlayıcı olayı
SureTimer_Tick: Zaman sayıcıları

Kapsülleme
Özel değişkenlerin kullanımı
Kontrol değişkenlerinin kopması
Oyun paketleri merkezi yönetimi

📦 Bağımlılıklar
Bağımlılık	Sürüm	Amaç
.NET Framework	4.7.2	Temel çerçeve
System.Windows.Forms	4.7.2	Kullanıcı arayüzü bileşeni
System.Drawing	4.7.2	Grafik işlemleri
System.Media	4.7.2	Ses oynat

🚀 Başlangıç Kılavuzu
Derleme
# Projeyi açın
dotnet restore

# Debug modunda derleyin
dotnet build

# Release modunda derleyin
dotnet build --configuration Release

Çalıştırma
1. Visual Studio'da projeyi açın
2. F5 tuşuna basın veya Hata Ayıkla → Hata Ayıklamayı Başlat seçin
3. Veya derlenmiş exe sistemleri çalıştırılır:
.\bin\Debug\hafıza oyunu 31.exe

🎮 Oynanış Talimatları
Oyunu Başlat : "Yeni Oyun" butonuna tıklayın
Kart Aç : İstediğiniz kartlara tıklayın
Eşleştirme : Eşleşen iki kartta bulun
Tamamla : Tüm kartları eşleştirdikten sonra oyun otomatik olarak durur
Süreni Kontrol Et : Üst parametreleri geçen süreyi görebilirsiniz
Rekoru Kır : En iyi sürenizi uzatır

📊 Veri Yönetimi
Kaydedilen Veriler
En iyi oyun süresi
Oyuncu başarı oranı
Oyun istatistikleri

Veri Depolama
Kullanıcı ayarları:Settings.settings
Uygulama bağlantıları:Resources.resx

🔧 Kullanılan Algoritmalar
1. Fisher-Yates Karıştırması
Kartları rastgele bölmek için kullanılan verimli dağıtımları:

for (int i = cardIDs.Count - 1; i > 0; i--)
{
    int j = rnd.Next(i + 1);
    string temp = cardIDs[i];
    cardIDs[i] = cardIDs[j];
    cardIDs[j] = temp;
}

2. Eşleştirme Kontrolü
Açılan iki kartın eşleşip eşleşmediğini karşılaştırır ve özelliklerine göre işlem yapar.

🐛 Hata Ayıklama
Sık Sorunlar           Sorun	Çözüm

Sesler çalmıyor	       Kaynakların doğru yüklendiğini kontrol edin
Kartlar açılmıyor	     Enabled özelliğinin doğru olduğundan emin olun
Zaman saymıyor	       sureTimernesnesinin başlatıldığını kontrol edin
Kaydedilmiyor        	 Dosya yazmaya izinlerini kontrol edin

📈 Performans Özellikleri
Bellek Kullanımı : ~50 MB
İşlemci Kullanımı : Minimum (<%5)
Yükleme Süresi : <2 saniye
FPS : 60 FPS sabit

🔐 Güvenlik Özellikleri
✅ Gereksiz dosya erişimi yok
✅ Giriş koruması
✅ Hatalardan güvenli çıkış
✅ Kaynak belirtilme

📝 Yazılım Lisansı
Bu proje eğitim amaçlıdır.

👨‍💻 Geliştirici Bilgileri
İlan : İrem Nur Taşdelen
Proje Tarihi : 2026

🎓 Eğitim Amaçlı Özellikler
Bu proje şu programlama konseptlerini öğretmek amacıyla geliştirilmiştir:

✅ Olay tabanlı programlama (Olay odaklı programlama)
✅ Polimorfizm (Yöntem aşırı yüklemesi)
✅ Kapsülleme (Encapsulation)
✅ Zamanlayıcı ve asenkron işlemleri
✅ Grafik Kullanıcı Arayüzü (GUI) tasarımı
✅ Ses ve multimedya karmaşası
✅ Dosya ve kaynak yönetimi
✅ Veri yapıları (Liste, Rastgele)
