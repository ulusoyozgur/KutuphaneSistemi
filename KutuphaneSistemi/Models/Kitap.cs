namespace KutuphaneSistemi.Models;

public class Kitap
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Baslik { get; set; } = "";
    public string Yazar { get; set; } = "";
    public string Tur { get; set; } = "";
    public string Yayinevi { get; set; } = "";
    public int BasimYili { get; set; }
    public string Ozet { get; set; } = "";

    /// <summary>Kütüphanedeki toplam kopya sayısı.</summary>
    public int Adet { get; set; }

    /// <summary>Şu an rafta, ödünç verilebilir kopya sayısı.</summary>
    public int Mevcut { get; set; }

    public bool OduncVerilebilir => Mevcut > 0;
    public int OdunctekiAdet => Adet - Mevcut;

    public override string ToString() => $"{Baslik} - {Yazar}";
}
