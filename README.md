# 🐾 FaunaTrack – Egzotik Hayvan Bakım ve Sağlık Takip Sistemi

FaunaTrack, egzotik hayvanların bakım, beslenme, sağlık ve yaşam koşullarını düzenli şekilde takip edebilmek amacıyla geliştirilmiş bir masaüstü uygulamasıdır.

Özellikle yılan, karınca ve diğer egzotik canlıların bakım süreçlerini tek bir platform üzerinden yönetmeyi hedefler.

Uygulama, hayvan sahiplerinin bakım süreçlerini kolaylaştırmak, kayıtları düzenli tutmak ve hayvanların gelişimini takip edebilmek için geliştirilmiştir.

## 🚀 Projenin Özellikleri

FaunaTrack aşağıdaki modüllerden oluşmaktadır:

| Modül | Açıklama |
|---|---|
| 🐍 Hayvanlarım | Hayvan ekleme, düzenleme ve listeleme işlemleri. |
| 🍽️ Beslenme Takibi | Beslenme tarihlerini ve öğün kayıtlarını takip etme. |
| 💧 Su Takibi | Su değişimi ve su tüketimi kayıtlarını tutma. |
| 🩺 Sağlık Kayıtları | Hayvanların sağlık durumlarını ve sağlık geçmişini kaydetme. |
| 📅 Bakım Takvimi | Düzenli bakım işlemlerini planlama ve takip etme. |
| 🌡️ Ortam Takibi | Sıcaklık, nem ve yaşam ortamı koşullarını takip etme. |
| 🥚 Üreme ve Yavru Takibi | Üreme süreçlerini ve yavru kayıtlarını yönetme. |
| 📦 Yem ve Stok Yönetimi | Yem stoklarını ve miktarlarını takip etme. |
| 🧹 Temizlik ve Hijyen | Yaşam alanı ve ekipman temizliği kayıtlarını tutma. |
| 📸 Gelişim ve Fotoğraf | Hayvanların fotoğraflarını, ağırlık ve uzunluk bilgilerini kaydetme. |
| 🐍 Deri Değişimi | Yılanların deri değiştirme süreçlerini takip etme. |

## 🖥️ Uygulama Ekran Görüntüleri

Uygulamanın temel ekranlarından örnekler:

### Ana Menü
![Ana Menü](FaunaTrack/screenshots/01-AnaMenu.png)

### Hayvanlarım
![Hayvanlarım](FaunaTrack/screenshots/02-Hayvanlarim.png)

### Bakım Takvimi
![Bakım Takvimi](FaunaTrack/screenshots/03-BakimTakvimi.png)

### Beslenme Takibi
![Beslenme Takibi](FaunaTrack/screenshots/03-BeslenmeTakibi.png)

### Sağlık Kayıtları
![Sağlık Kayıtları](FaunaTrack/screenshots/04-SaglikKayitlari.png)

### Su Takibi
![Su Takibi](FaunaTrack/screenshots/05-SuTakibi.png)

### Ortam Takibi
![Ortam Takibi](FaunaTrack/screenshots/06-OrtamTakibi.png)

### Üreme ve Yavru Takibi
![Üreme ve Yavru Takibi](FaunaTrack/screenshots/07-UremeYavru.png)

### Yem ve Stok Yönetimi
![Yem ve Stok Yönetimi](FaunaTrack/screenshots/08-YemStok.png)

### Temizlik ve Hijyen
![Temizlik ve Hijyen](FaunaTrack/screenshots/09-TemizlikHijyen.png)

### Gelişim ve Fotoğraf
![Gelişim ve Fotoğraf](FaunaTrack/screenshots/10-GelisimFotograf.png)

## 🛠️ Kullanılan Teknolojiler

- **Programlama Dili:** C#
- **Arayüz:** Windows Forms
- **IDE:** Microsoft Visual Studio
- **Veritabanı:** Microsoft SQL Server LocalDB
- **Veritabanı Yönetimi:** SQL
- **Arayüz Tasarımı:** Windows Forms Designer

## 🗄️ Veritabanı

Projede SQL Server LocalDB kullanılmıştır.

Veritabanı adı: `FaunaTrackDb`

Veritabanı kurulum dosyası proje içerisinde `VeritabaniKurulum.sql` adıyla bulunmaktadır.

## ⚙️ Kurulum ve Çalıştırma

1. Projeyi GitHub üzerinden bilgisayarınıza indirin.
2. `FaunaTrack.slnx` çözüm dosyasını Visual Studio ile açın.
3. Gerekli NuGet paketlerinin yüklenmesini bekleyin.
4. SQL Server LocalDB bileşeninin kurulu olduğundan emin olun.
5. Projeyi derleyin ve çalıştırın.

## 📁 Proje Dosya Yapısı

```text
FaunaTrack/
│
├── FaunaTrack.slnx
│
└── FaunaTrack/
    ├── Hayvan Bakim.csproj
    ├── Program.cs
    ├── Form1.cs
    ├── HayvanlarForm.cs
    ├── BeslenmeTakibiForm.cs
    ├── SuTakibiForm.cs
    ├── SaglikKayitlariForm.cs
    ├── BakimTakvimiForm.cs
    ├── OrtamTakibi.cs
    ├── UremeYavruForm.cs
    ├── YemStokForm.cs
    ├── HijyenForm.cs
    ├── GelisimFotografForm.cs
    ├── VeritabaniKurulum.sql
    └── screenshots/
```

## 🎯 Projenin Amacı

FaunaTrack'in temel amacı, egzotik hayvanların bakım süreçlerini dijital ortama taşıyarak daha düzenli, kontrollü ve kolay yönetilebilir bir sistem oluşturmaktır.

Hayvanların günlük ihtiyaçlarından sağlık kayıtlarına, ortam koşullarından gelişim süreçlerine kadar birçok bilginin tek bir uygulamada toplanması hedeflenmiştir.

---

**FaunaTrack – Egzotik dostlarınızın bakımında dijital yardımcınız. 🐾**
