namespace KutuphaneSistemi.Models;

public class Odunc
{
    /// <summary>Geciken her gün için kesilecek ceza (TL).</summary>
    public const decimal GunlukCeza = 2.5m;

    public int Id { get; set; }
    public int KitapId { get; set; }
    public int UyeId { get; set; }
    public DateTime AlisTarihi { get; set; }
    public DateTime SonTeslimTarihi { get; set; }
    public DateTime? IadeTarihi { get; set; }

    public bool IadeEdildi => IadeTarihi.HasValue;

    /// <summary>İade edildiyse iade gününe, edilmediyse bugüne göre gecikme gün sayısı.</summary>
    public int GecikmeGunu
    {
        get
        {
            var bitis = IadeTarihi ?? DateTime.Today;
            var fark = (bitis.Date - SonTeslimTarihi.Date).Days;
            return Math.Max(0, fark);
        }
    }

    public bool Gecikti => GecikmeGunu > 0;

    public decimal Ceza => GecikmeGunu * GunlukCeza;

    /// <summary>Üyenin tipine göre (öğrenci 15, personel 30 gün) yeni bir ödünç kaydı oluşturur.</summary>
    public static Odunc Olustur(Kitap kitap, Kisi uye)
    {
        var bugun = DateTime.Today;
        return new Odunc
        {
            KitapId = kitap.Id,
            UyeId = uye.Id,
            AlisTarihi = bugun,
            SonTeslimTarihi = bugun.AddDays(uye.OduncGunSuresi)
        };
    }
}
