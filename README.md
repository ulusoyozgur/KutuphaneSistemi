<img src="docs/logo.png" width="96" alt="Logo">

# Yapay Zekâ Destekli Kütüphane ve Kitap Ödünç Yönetim Sistemi

Bir üniversite kütüphanesinin kitap, üye ve ödünç işlemlerini yöneten masaüstü uygulaması. Kitaplar doğal dille aranabiliyor ve üyelere okuma geçmişlerine göre kişisel kitap önerisi yapılıyor.

> Fırat Üniversitesi Yazılım Mühendisliği — Nesne Tabanlı Programlama (C#) dönem projesi
> Hazırlayan: Özgür Ulusoy

![Özet ekranı](docs/01-ozet.png)

## Özellikler

- **Kitap yönetimi:** Ekleme, düzenleme, silme; başlık, yazar ve türe göre arama; ISBN, yayınevi, basım yılı, kopya sayısı ve özet bilgisi.
- **Üye yönetimi:** Öğrenci ve personel üyeler; her tipin kendi ödünç kuralları.
- **Ödünç verme ve iade:** Rafta kalan kopya sayısı otomatik güncellenir; gecikmeler ve cezalar anlık hesaplanır.
- **Kurallar:**
  - Öğrenci en fazla **3** kitap alabilir, süre **15 gün**.
  - Personel en fazla **5** kitap alabilir, süre **30 gün**.
  - Gecikme cezası günlük **₺2,50**.
  - Teslim tarihi geçmiş kitabı olan üye yeni kitap alamaz.
  - Rafta kopyası kalmayan kitap ve üyenin zaten elinde olan kitap ödünç verilemez.
- **Özet ekranı:** Kitap, üye, ödünç ve gecikme göstergeleri; türlere göre dağılım, en çok okunan türler ve son 6 ayın ödünç grafiği; gecikmiş ödünçler listesi.
- **PDF raporları:** Kitap, üye ve ödünç listeleri başlıklı ve sayfa numaralı PDF olarak kaydedilir; gecikenler raporda kırmızı görünür. Windows'un **Microsoft Print to PDF** yazıcısını kullanır.
- **Tablolar:** Filtre satırı, sütuna göre gruplama, sıralama ve **Excel'e aktarma**.
- **Akıllı Asistan:**
  - **Doğal dille arama:** "uzay ve gelecek" gibi bir cümleyle katalogdaki en uygun kitaplar bulunur.
  - **Kişisel öneri:** Üyenin okuduğu kitaplara bakılarak sevebileceği kitaplar gerekçesiyle önerilir.
- **Örnek veri:** Tek tıkla 50 kitap, 10 üye ve son altı ayın ödünç geçmişi yüklenir.

## Ekran Görüntüleri

| Kitaplar | Üyeler |
|---|---|
| ![Kitaplar](docs/02-kitaplar.png) | ![Üyeler](docs/03-uyeler.png) |

| Ödünç Verme ve İade | Akıllı Asistan |
|---|---|
| ![Ödünç](docs/04-odunc.png) | ![Akıllı Asistan](docs/05-asistan.png) |

Gecikmiş kitabı olan üyeye yeni kitap verilmek istendiğinde:

![Kural uyarısı](docs/06-kural.png)

Programın ürettiği PDF raporu:

![PDF raporu](docs/07-pdf.png)

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms 26.1 (Ribbon, GridControl, ChartControl, sekmeli MDI) |
| Veritabanı | SQLite (Microsoft.Data.Sqlite) |
| Veri erişimi | Dapper |
| Yapay zekâ | Google Gemini API ve yerel TF-IDF modeli |

## Nesne Yönelimli Tasarım

- **Kalıtım ve soyut sınıf:** `Kisi` soyut sınıfından `Ogrenci` ve `Personel` türetilir. Kitap sınırı (`MaksOduncSayisi`), ödünç süresi (`OduncGunSuresi`) ve üye tipi her alt sınıfta ayrı tanımlanır.
- **Çok biçimlilik:** `Odunc.Olustur(kitap, uye)` üyenin tipini bilmeden çalışır; teslim tarihi üyenin kendi `OduncGunSuresi` değerinden hesaplanır.
- **Arayüz:** `IAiService` arayüzünün üç uygulaması vardır:
  - `YerelAiService`: İnternetsiz çalışan TF-IDF ve kosinüs benzerliği modeli.
  - `GeminiAiService`: Google Gemini API ile çalışan model.
  - `HibritAiService`: Gemini'yi dener, ulaşılamazsa otomatik olarak yerel modele geçer.
- **Katmanlı yapı:**
  - `Models`: Varlık sınıfları.
  - `Data`: Repository sınıfları ve veritabanı.
  - `Services`: İş kuralları ve yapay zekâ.
  - `Forms`: Arayüz.
- **Veri bütünlüğü:** Ödünç verme ve iade işlemleri veritabanı **transaction**'ı içinde yapılır; kayıt ile rafta kalan kopya sayısı birlikte güncellenir.

## Proje Yapısı

```
KutuphaneSistemi/
├── Models/        Kisi, Ogrenci, Personel, Kitap, Odunc, OduncDetay
├── Data/          Veritabani, KitapRepository, UyeRepository, OduncRepository,
│                  IstatistikRepository, OrnekVeri
├── Services/      OduncService
│   └── Ai/        IAiService, YerelAiService, GeminiAiService, HibritAiService, AiServisFabrikasi
├── Forms/         Kitap, Üye, Ödünç, Özet ve Akıllı Asistan ekranları
├── AnaForm.cs     Ribbon menülü ana pencere
└── Program.cs
```

## Kurulum ve Çalıştırma

1. **Visual Studio 2026** ve **.NET 10 SDK** kurulu olmalı.
2. **DevExpress WinForms 26.1** kurulu olmalı (deneme sürümü yeterli).
3. `KutuphaneSistemi.slnx` dosyasını Visual Studio ile açıp **▶ Başlat**'a basın.
4. Veritabanı (`kutuphane.db`) ilk çalıştırmada otomatik oluşturulur. Hazır veriyle denemek için ribbon'daki **Örnek Veri** düğmesine basın.

Kurulum dosyası için proje **Release** yapılandırmasında derlenir; çıktı gerekli .NET bileşenlerini içerir.

### Gemini'yi etkinleştirme (isteğe bağlı)

Anahtar girilmezse Akıllı Asistan yerel modelle çalışır. Gemini kullanmak için:

1. [Google AI Studio](https://aistudio.google.com) üzerinden ücretsiz bir API anahtarı alın.
2. Uygulamanın çalıştığı klasöre (`bin\Debug\net10.0-windows`) `ai_ayarlari.json` adında bir dosya ekleyin:

```json
{
  "ApiAnahtari": "API_ANAHTARINIZ",
  "Model": "gemini-3.8-flash"
}
```

Bu dosya `.gitignore` içindedir; anahtar repoya gönderilmez. Alternatif olarak `GEMINI_API_KEY` ortam değişkeni de kullanılabilir.
