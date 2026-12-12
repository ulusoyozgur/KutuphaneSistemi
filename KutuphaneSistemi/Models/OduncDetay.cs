namespace KutuphaneSistemi.Models;

/// <summary>Listelerde gösterilmek üzere kitap ve üye bilgisiyle zenginleştirilmiş ödünç kaydı.</summary>
public class OduncDetay : Odunc
{
    public string KitapBaslik { get; set; } = "";
    public string Yazar { get; set; } = "";
    public string UyeAdSoyad { get; set; } = "";
    public string UyeTipi { get; set; } = "";

    /// <summary>Tablodaki "Durum" sütununda gösterilecek açıklama.</summary>
    public string DurumMetni
    {
        get
        {
            if (IadeEdildi)
                return Gecikti ? $"{GecikmeGunu} gün geç iade" : "İade edildi";
            if (Gecikti)
                return $"{GecikmeGunu} gün gecikti";

            var kalan = (SonTeslimTarihi.Date - DateTime.Today).Days;
            return kalan == 0 ? "Bugün son gün" : $"{kalan} gün kaldı";
        }
    }
}
