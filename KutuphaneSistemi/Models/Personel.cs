namespace KutuphaneSistemi.Models;

public class Personel : Kisi
{
    public string SicilNo { get; set; } = "";
    public string Birim { get; set; } = "";

    public override int MaksOduncSayisi => 5;
    public override int OduncGunSuresi => 30;
    public override string UyeTipi => "Personel";
}
