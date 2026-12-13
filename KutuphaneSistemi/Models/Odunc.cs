namespace KutuphaneSistemi.Models;

public class Odunc
{
    public const decimal GunlukCeza = 2.5m;

    public int Id { get; set; }
    public int KitapId { get; set; }
    public int UyeId { get; set; }
    public DateTime AlisTarihi { get; set; }
    public DateTime SonTeslimTarihi { get; set; }
    public DateTime? IadeTarihi { get; set; }

    public bool IadeEdildi => IadeTarihi.HasValue;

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
