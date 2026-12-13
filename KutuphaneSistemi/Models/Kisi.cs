namespace KutuphaneSistemi.Models;

public abstract class Kisi
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Eposta { get; set; } = "";
    public DateTime KayitTarihi { get; set; } = DateTime.Today;

    public string AdSoyad => $"{Ad} {Soyad}";

    public abstract int MaksOduncSayisi { get; }

    public abstract int OduncGunSuresi { get; }

    public abstract string UyeTipi { get; }

    public override string ToString() => $"{AdSoyad} ({UyeTipi})";
}
