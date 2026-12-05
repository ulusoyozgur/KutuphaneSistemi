namespace KutuphaneSistemi.Models;

/// <summary>
/// Kütüphane üyelerinin ortak özelliklerini tutan soyut temel sınıf.
/// Doğrudan nesnesi oluşturulamaz; Ogrenci veya Personel üzerinden kullanılır.
/// </summary>
public abstract class Kisi
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Eposta { get; set; } = "";
    public DateTime KayitTarihi { get; set; } = DateTime.Today;

    public string AdSoyad => $"{Ad} {Soyad}";

    /// <summary>Aynı anda ödünç alınabilecek en fazla kitap sayısı.</summary>
    public abstract int MaksOduncSayisi { get; }

    /// <summary>Bir kitabın kaç gün içinde iade edilmesi gerektiği.</summary>
    public abstract int OduncGunSuresi { get; }

    /// <summary>Arayüzde gösterilecek üye tipi adı.</summary>
    public abstract string UyeTipi { get; }

    public override string ToString() => $"{AdSoyad} ({UyeTipi})";
}
