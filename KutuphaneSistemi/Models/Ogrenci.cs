namespace KutuphaneSistemi.Models;

public class Ogrenci : Kisi
{
    public string OgrenciNo { get; set; } = "";
    public string Bolum { get; set; } = "";

    public override int MaksOduncSayisi => 3;
    public override int OduncGunSuresi => 15;
    public override string UyeTipi => "Öğrenci";
}
