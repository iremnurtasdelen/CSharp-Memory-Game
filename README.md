# 🧠 Hafıza Oyunu (Memory Game)

## 📋 Proje Hakkında

Hafıza Oyunu, klasik kart eşleştirme oyununun C# ve Windows Forms kullanılarak geliştirilmiş masaüstü uygulamasıdır.

Oyuncunun amacı, kapalı kartları açarak aynı görsele sahip kart çiftlerini bulmaktır. Oyun boyunca geçen süre takip edilir ve tamamlanan oyunlar arasındaki en iyi süre yerel olarak saklanır.

## 🎮 Oyun Kuralları

- Oyunda toplam **16 kart (8 çift)** bulunmaktadır.
- Her hamlede en fazla 2 kart açılabilir.
- Açılan iki kart eşleşirse açık kalır.
- Kartlar eşleşmezse kısa bir süre sonra tekrar kapanır.
- Bütün kart çiftleri eşleştirildiğinde oyun tamamlanır.
- Oyuncunun tamamladığı süre kaydedilir.

## 🛠️ Teknik Özellikler

### ⚙️ Sistem Gereksinimleri

| Gereksinim | Açıklama |
| :--- | :--- |
| İşletim Sistemi | Windows XP ve üzeri |
| .NET Framework | .NET Framework 4.7.2 veya daha yüksek sürüm |
| RAM | En az 512 MB (önerilen: 2 GB) |
| Disk Alanı | 50 MB |

### 💻 Yazılım Gereksinimleri

| Gereksinim | Açıklama |
| :--- | :--- |
| Geliştirme Ortamı | Visual Studio 2017 veya üstü |
| Programlama Dili | C# 7.0+ |
| System.Windows.Forms | Kullanıcı arayüzü bileşenleri |
| System.Drawing | Grafik kütüphanesi |
| System.Media | Ses oynatma işlemleri |

## ✨ Temel Özellikler

### 1. Kart Eşleştirme Mekanizması

- Fisher-Yates algoritması ile kartların rastgele karıştırılması.
- İki kartın eşleşip eşleşmediğinin kontrol edilmesi.
- Doğru eşleşen kartların açık kalması.
- Yanlış eşleşen kartların otomatik olarak kapanması.

### 2. Ses Sistemi 🔊

- Kart tıklama sesi.
- Doğru eşleşme sesi.
- Yanlış eşleşme sesi.
- Oyun tamamlama sesi.

### 3. Zaman Takibi ⏱️

- Oyun süresinin saniye cinsinden hesaplanması.
- Sürenin MM:SS formatında gösterilmesi.
- Oyun tamamlandığında toplam sürenin kaydedilmesi.

### 4. Rekor ve Kayıt Yönetimi 🏆

- En iyi oyun süresinin yerel olarak saklanması.
- Oyun açıldığında mevcut rekorun gösterilmesi.
- Yeni rekor elde edildiğinde otomatik güncellenmesi.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Açıklama |
| :--- | :--- |
| C# | Programlama dili |
| Windows Forms | Grafik kullanıcı arayüzü |
| .NET Framework 4.7.2 | Uygulama çatısı |
| System.Drawing | Grafik işlemleri |
| System.Media | Ses oynatma |
| Visual Studio | Geliştirme ortamı |

## 💻 Kodlama Yapısı ve Kullanılan Programlama Kavramları

### Polimorfizm (Method Overloading)

`KartTiklamayiIsle` metodunun farklı parametrelerle aşırı yüklenmesi.

### Olay Tabanlı Programlama

- `Kart_Click`: Kart tıklama olayı.
- `EslesmeTimer_Tick`: Eşleşme kontrol zamanlayıcısı.
- `SureTimer_Tick`: Oyun süresini takip eden zamanlayıcı.

### Kapsülleme (Encapsulation)

- Özel değişkenlerin kullanılması.
- Oyun durumunu kontrol eden değişkenlerin yönetilmesi.
- Oyun bileşenlerinin merkezi olarak kontrol edilmesi.

## 🔀 Kullanılan Algoritma

### Fisher-Yates Karıştırma Algoritması

Kartların oyun başlangıcında rastgele sıralanmasını sağlamak için Fisher-Yates karıştırma algoritması kullanılmıştır.

Bu algoritma, listedeki elemanların rastgele yer değiştirmesini sağlayarak her oyunda farklı bir kart düzeni oluşturur.

## 📁 Proje Dosya Yapısı


hafiza_oyunu_31/
│
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Program.cs
├── App.config
├── hafiza_oyunu_31.csproj
│
├── Properties/
│   ├── AssemblyInfo.cs
│   ├── Resources.Designer.cs
│   ├── Resources.resx
│   ├── Settings.Designer.cs
│   └── Settings.settings
│
└── Resources/
    ├── 1.png - 8.png
    ├── back.png
    ├── click.wav
    ├── dogru.wav
    └── yanlis.wav

## ⚙️ Sistem Gereksinimleri

| Gereksinim | Açıklama |
|---|---|
| İşletim Sistemi | Windows XP ve üzeri (uyumluluk kullanılan .NET sürümüne bağlıdır) |
| .NET Framework | 4.7.2 veya üzeri |
| RAM | En az 512 MB (önerilen 2 GB) |
| Disk Alanı | Yaklaşık 50 MB |

## 🚀 Kurulum ve Çalıştırma
1. Projeyi İndirme
GitHub repository sayfasındaki Code → Download ZIP seçeneğini kullanarak projeyi indirebilirsiniz.
2. Projeyi Açma
İndirilen ZIP dosyasını çıkardıktan sonra .sln dosyasını Visual Studio ile açın.
3. Derleme
Visual Studio üzerinden projeyi derleyebilir veya uygun proje yapılandırmasıyla aşağıdaki komutları kullanabilirsiniz:
dotnet build
Release modunda derlemek için:
dotnet build --configuration Release
Not: Proje .NET Framework tabanlı olduğu için derleme ortamında uygun .NET Framework Developer Pack ve MSBuild araçlarının bulunması gerekebilir.
4. Oyunu Başlatma
Visual Studio üzerinden F5 tuşuna basarak oyunu çalıştırabilirsiniz.

## 🕹️ Oynanış Talimatları
1. Oyunu başlatın.
2. Yeni Oyun butonuna tıklayın.
3. Açmak istediğiniz karta tıklayın.
4. İkinci kartı açarak eşleşmeyi kontrol edin.
5. Eşleşen kartlar açık kalır.
6. Eşleşmeyen kartlar tekrar kapanır.
7. Bütün kartları eşleştirerek oyunu tamamlayın.
8. Geçen sürenizi ve rekorunuzu takip edin.

## 📊 Veri Yönetimi
Oyunda aşağıdaki bilgiler yerel olarak saklanır:
- En iyi oyun süresi.
- Oyuncunun oyun performansına ilişkin kayıtlar (uygulamada desteklendiği ölçüde).
Kullanıcı ayarları Settings.settings üzerinden yönetilir.

## 🐛 Sık Karşılaşılan Sorunlar

| Sorun | Kontrol Edilmesi Gerekenler |
| :--- | :--- |
| Sesler çalmıyor | Ses dosyalarının doğru konumda ve kaynaklara eklenmiş olduğunu kontrol edin. |
| Kartlar açılmıyor | Kartların `Enabled` ve tıklama olaylarını kontrol edin. |
| Zaman ilerlemiyor | `SureTimer` zamanlayıcısının başlatıldığını kontrol edin. |
| Rekor kaydedilmiyor | Uygulamanın kayıt konumuna yazma iznini kontrol edin. |

## 🎓 Eğitim Amaçlı Kazanımlar
Bu proje aşağıdaki programlama kavramlarını uygulamalı olarak geliştirmek amacıyla hazırlanmıştır:
- Olay Tabanlı Programlama (Event-Driven Programming)
- Polimorfizm (Method Overloading)
- Kapsülleme (Encapsulation)
- Zamanlayıcı (Timer) kullanımı
- Grafik Kullanıcı Arayüzü (GUI) tasarımı
- Ses ve kaynak yönetimi
- Dosya ve ayar yönetimi
- Veri yapıları ve rastgele sıralama algoritmaları

## 📝 Lisans
Bu proje eğitim amaçlı geliştirilmiştir.


