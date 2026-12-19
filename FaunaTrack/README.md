<div align="center">

<img src="screenshots/FaunaTrack-Logo.png" alt="FaunaTrack logo" width="150" />

# FaunaTrack
### Egzotik ve farklı türlerdeki hayvanlar için bakım ve takip uygulaması

C# • .NET Windows Forms • SQL Server LocalDB

</div>

---

## Proje Hakkında

**FaunaTrack**, farklı hayvan türlerinin bakım süreçlerini ve günlük kayıtlarını tek bir masaüstü uygulamasında düzenli biçimde yönetmek amacıyla geliştirilmiş bir hayvan bakım ve takip sistemidir. Hayvan profilleri üzerinden beslenme, bakım, sağlık, su tüketimi, yaşam alanı koşulları, hijyen, üreme ve stok bilgileri takip edilebilir.

Uygulama; özellikle bakım kayıtlarının dağınık tutulması sorununu azaltmayı, hayvanlara ait geçmiş bilgileri tek yerde toplamayı ve düzenli bakım süreçlerini kolaylaştırmayı hedefler.

## Uygulama Modülleri

| Modül | Açıklama |
|---|---|
| **Hayvanlarım** | Hayvan profili oluşturma; tür, ad, alt tür/ırk, doğum tarihi ve cinsiyet bilgilerini kaydetme, arama, güncelleme ve silme. |
| **Beslenme Takibi** | Yem/mama türü, miktar, birim, tarih, saat ve açıklama bilgilerini hayvan bazında kaydetme. |
| **Bakım Takvimi** | Bakım işlemlerini tarih, saat ve tekrar aralığıyla planlama ve tamamlanma durumunu izleme. |
| **Sağlık Kayıtları** | Sağlık kayıt türü, tarih, veteriner, teşhis, tedavi ve not bilgilerini saklama. |
| **Su Takibi** | Su ekleme veya su değiştirme gibi işlemleri miktar, tarih ve saat bilgileriyle kaydetme. |
| **Ortam Takibi** | Akvaryum, teraryum veya kafes gibi yaşam alanları için sıcaklık, nem ve temizlik durumu bilgilerini izleme. |
| **Üreme ve Yavru Takibi** | Üreme olaylarını, eş/diğer ebeveyn bilgilerini, tarih, yavru sayısı ve durumu kaydetme. |
| **Yem ve Stok** | Yem/mama stoklarını, miktarları, minimum stok sınırını ve son kullanma tarihini takip etme. |
| **Temizlik ve Hijyen** | Yaşam alanı, altlık, kap ve ekipman temizliği gibi işlemleri tekrar aralığı ve notlarla kaydetme. |
| **Gelişim ve Fotoğraf** | Tarih, ağırlık, uzunluk ve gelişim notlarıyla birlikte hayvan fotoğrafı ekleme. |

## Ekran Görüntüleri

Aşağıda uygulamanın temel ekranlarından örnekler yer almaktadır.

### Ana Menü
![FaunaTrack ana menü](screenshots/01-AnaMenu.png)

### Hayvanlarım
![Hayvanlarım ekranı](screenshots/02-Hayvanlarim.png)

### Beslenme Takibi
![Beslenme Takibi ekranı](screenshots/03-BeslenmeTakibi.png)

### Bakım Takvimi
![Bakım Takvimi ekranı](screenshots/03-BakimTakvimi.png)

### Sağlık Kayıtları
![Sağlık Kayıtları ekranı](screenshots/04-SaglikKayitlari.png)

### Su Takibi
![Su Takibi ekranı](screenshots/05-SuTakibi.png)

### Ortam Takibi
![Ortam Takibi ekranı](screenshots/06-OrtamTakibi.png)

### Üreme ve Yavru Takibi
![Üreme ve Yavru Takibi ekranı](screenshots/07-UremeYavru.png)

### Yem ve Stok
![Yem ve Stok ekranı](screenshots/08-YemStok.png)

### Temizlik ve Hijyen
![Temizlik ve Hijyen ekranı](screenshots/09-TemizlikHijyen.png)

### Gelişim ve Fotoğraf
![Gelişim ve Fotoğraf ekranı](screenshots/10-GelisimFotograf.png)

## Kullanılan Teknolojiler

- **C#** – Uygulama geliştirme dili
- **.NET 10 (Windows)** – Uygulama platformu
- **Windows Forms** – Masaüstü kullanıcı arayüzü
- **SQL Server LocalDB** – Verilerin yerel veritabanında saklanması
- **Microsoft.Data.SqlClient** – SQL Server bağlantısı ve veri işlemleri
- **Visual Studio** – Geliştirme ortamı

## Veritabanı

Uygulama, SQL Server LocalDB üzerinde **FaunaTrackDb** veritabanını kullanır. Veritabanı; hayvan profilleri ve bu profillere bağlı bakım kayıtlarını ayrı tablolarda tutacak şekilde tasarlanmıştır.

Başlıca tablolar:

- `Hayvanlar`
- `BeslenmeKayitlari`
- `BakimKayitlari`
- `SaglikKayitlari`
- `SuTakibi`
- `OrtamTakibi`
- `UremeKayitlari`
- `YemStoklari`
- `HijyenKayitlari`
- `GelisimKayitlari`

Veritabanı şemasını incelemek veya SQL Server üzerinde kurmak için projedeki [`VeritabaniKurulum.sql`](FaunaTrack/VeritabaniKurulum.sql) dosyası kullanılabilir. Uygulama ayrıca ilk kullanımda veritabanını oluşturacak şekilde yapılandırılmıştır.

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. `FaunaTrack.slnx` çözüm dosyasını Visual Studio ile açın.
3. Gerekli NuGet paketlerinin geri yüklenmesini bekleyin.
4. Bilgisayarınızda **.NET 10 SDK** ve **SQL Server LocalDB** bileşenlerinin kurulu olduğundan emin olun.
5. `Hayvan Bakım` projesini başlangıç projesi olarak çalıştırın.

> **Not:** Bu proje Windows üzerinde çalışan bir Windows Forms uygulamasıdır. Çalıştırmak için Windows ve SQL Server LocalDB gerekir.

## Proje Yapısı

```text
FaunaTrack/
├── FaunaTrack.slnx
├── FaunaTrack/
│   ├── Hayvan Bakım.csproj
│   ├── Program.cs
│   ├── *Form.cs
│   ├── *Form.Designer.cs
│   ├── *Form.resx
│   ├── VeritabaniKurulum.sql
│   └── Properties/
└── screenshots/
    └── Uygulama ekran görüntüleri
```

## Geliştirme Notu

FaunaTrack, Görsel Programlama II dersi kapsamında geliştirilen bir masaüstü yazılım projesidir. Projede Windows Forms ekran tasarımı, C# ile olay/metot yönetimi, SQL bağlantısı ve ilişkisel veritabanı işlemleri bir araya getirilmiştir.

---

<div align="center">

**FaunaTrack — Hayvan bakım süreçlerini tek yerde takip edin.**

</div>
