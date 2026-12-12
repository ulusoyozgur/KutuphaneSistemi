using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Services;

/// <summary>
/// Ödünç verme ve iade kuralları. Formlar veritabanına doğrudan değil, bu sınıf üzerinden erişir;
/// böylece kurallar tek bir yerde durur.
/// </summary>
public class OduncService
{
    private readonly OduncRepository oduncRepo = new();
    private readonly KitapRepository kitapRepo = new();
    private readonly UyeRepository uyeRepo = new();

    /// <summary>Bir üyenin ödünç durumu (arayüzde bilgi göstermek için).</summary>
    public record UyeDurumu(Kisi Uye, int ElindekiKitap, int GecikenKitap)
    {
        public bool SinirDoldu => ElindekiKitap >= Uye.MaksOduncSayisi;
        public bool OduncAlabilir => !SinirDoldu && GecikenKitap == 0;
    }

    public UyeDurumu DurumGetir(Kisi uye) =>
        new(uye, uyeRepo.AktifOduncSayisi(uye.Id), oduncRepo.GecikenSayisi(uye.Id));

    /// <summary>
    /// Kuralları kontrol edip kitabı üyeye ödünç verir. Kural ihlalinde açıklayıcı bir hata fırlatır.
    /// </summary>
    public Odunc OduncVer(int kitapId, int uyeId)
    {
        var kitap = kitapRepo.Getir(kitapId)
            ?? throw new InvalidOperationException("Kitap bulunamadı.");
        var uye = uyeRepo.Getir(uyeId)
            ?? throw new InvalidOperationException("Üye bulunamadı.");

        if (!kitap.OduncVerilebilir)
            throw new InvalidOperationException($"\"{kitap.Baslik}\" kitabının rafta kopyası kalmadı.");

        var durum = DurumGetir(uye);

        // Polimorfizm: sınır öğrenci için 3, personel için 5; burada tipe göre if yazılmıyor.
        if (durum.SinirDoldu)
            throw new InvalidOperationException(
                $"{uye.AdSoyad} ({uye.UyeTipi}) aynı anda en fazla {uye.MaksOduncSayisi} kitap alabilir. " +
                $"Şu an elinde {durum.ElindekiKitap} kitap var.");

        if (durum.GecikenKitap > 0)
            throw new InvalidOperationException(
                $"{uye.AdSoyad} kişisinin teslim tarihi geçmiş {durum.GecikenKitap} kitabı var. " +
                "Yeni kitap almadan önce bunları iade etmeli.");

        if (oduncRepo.ElindeMi(kitapId, uyeId))
            throw new InvalidOperationException($"{uye.AdSoyad} bu kitabı zaten ödünç almış.");

        var odunc = Odunc.Olustur(kitap, uye);
        oduncRepo.Ekle(odunc);
        return odunc;
    }

    /// <summary>Kitabı bugünün tarihiyle iade alır; gecikme varsa ceza hesaplanmış kaydı döndürür.</summary>
    public OduncDetay IadeAl(int oduncId)
    {
        var odunc = oduncRepo.Getir(oduncId)
            ?? throw new InvalidOperationException("Ödünç kaydı bulunamadı.");
        if (odunc.IadeEdildi)
            throw new InvalidOperationException("Bu kitap zaten iade edilmiş.");

        odunc.IadeTarihi = DateTime.Today;
        oduncRepo.IadeEt(odunc);
        return odunc;
    }
}
