namespace KutuphaneSistemi.Models;

public class OduncDetay : Odunc
{
    public string KitapBaslik { get; set; } = "";
    public string Yazar { get; set; } = "";
    public string UyeAdSoyad { get; set; } = "";
    public string UyeTipi { get; set; } = "";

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
