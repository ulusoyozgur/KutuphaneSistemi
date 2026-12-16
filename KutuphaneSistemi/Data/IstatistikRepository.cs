using System.Globalization;
using Dapper;

namespace KutuphaneSistemi.Data;

public class IstatistikRepository
{
    public record Ozet(int KitapCesidi, int KopyaSayisi, int RaftaKopya, int UyeSayisi, int AktifOdunc, int GecikenOdunc, decimal BirikenCeza);
    public record Dagilim(string Etiket, int Sayi);

    private static string Bugun => DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public Ozet OzetGetir()
    {
        using var b = Veritabani.BaglantiAc();
        var kitap = b.QuerySingle<(long Cesit, long Kopya, long Rafta)>(
            "SELECT COUNT(*), IFNULL(SUM(Adet), 0), IFNULL(SUM(Mevcut), 0) FROM Kitaplar");
        var uye = b.ExecuteScalar<int>("SELECT COUNT(*) FROM Uyeler");
        var aktif = b.ExecuteScalar<int>("SELECT COUNT(*) FROM Oduncler WHERE IadeTarihi IS NULL");
        var gecikenGunleri = b.Query<long>("""
            SELECT CAST(julianday(@bugun) - julianday(SonTeslimTarihi) AS INTEGER)
            FROM Oduncler
            WHERE IadeTarihi IS NULL AND SonTeslimTarihi < @bugun
            """, new { bugun = Bugun }).ToList();

        return new Ozet((int)kitap.Cesit, (int)kitap.Kopya, (int)kitap.Rafta, uye, aktif,
            gecikenGunleri.Count, gecikenGunleri.Sum(g => g * Models.Odunc.GunlukCeza));
    }

    public List<Dagilim> TureGoreKitaplar()
    {
        using var b = Veritabani.BaglantiAc();
        return b.Query<(string Tur, long Sayi)>("""
            SELECT CASE WHEN IFNULL(Tur, '') = '' THEN 'Belirtilmemiş' ELSE Tur END, SUM(Adet)
            FROM Kitaplar
            GROUP BY 1
            ORDER BY 2 DESC
            """).Select(x => new Dagilim(x.Tur, (int)x.Sayi)).ToList();
    }

    public List<Dagilim> EnCokOkunanTurler(int adet = 6)
    {
        using var b = Veritabani.BaglantiAc();
        return b.Query<(string Tur, long Sayi)>("""
            SELECT CASE WHEN IFNULL(k.Tur, '') = '' THEN 'Belirtilmemiş' ELSE k.Tur END, COUNT(*)
            FROM Oduncler o
            JOIN Kitaplar k ON k.Id = o.KitapId
            GROUP BY 1
            ORDER BY 2 DESC
            LIMIT @adet
            """, new { adet }).Select(x => new Dagilim(x.Tur, (int)x.Sayi)).ToList();
    }

    public List<Dagilim> EnCokOkunanKitaplar(int adet = 5)
    {
        using var b = Veritabani.BaglantiAc();
        return b.Query<(string Baslik, long Sayi)>("""
            SELECT k.Baslik, COUNT(*)
            FROM Oduncler o
            JOIN Kitaplar k ON k.Id = o.KitapId
            GROUP BY k.Id
            ORDER BY 2 DESC, k.Baslik
            LIMIT @adet
            """, new { adet }).Select(x => new Dagilim(x.Baslik, (int)x.Sayi)).ToList();
    }

    public List<Dagilim> AylikOduncler(int aySayisi = 6)
    {
        var tr = new CultureInfo("tr-TR");
        var ilkAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(aySayisi - 1));

        using var b = Veritabani.BaglantiAc();
        var sayilar = b.Query<(string Ay, long Sayi)>("""
            SELECT substr(AlisTarihi, 1, 7), COUNT(*)
            FROM Oduncler
            WHERE AlisTarihi >= @ilk
            GROUP BY 1
            """, new { ilk = ilkAy.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) })
            .ToDictionary(x => x.Ay, x => (int)x.Sayi);

        return Enumerable.Range(0, aySayisi)
            .Select(i => ilkAy.AddMonths(i))
            .Select(ay => new Dagilim(
                ay.ToString("MMM yyyy", tr),
                sayilar.GetValueOrDefault(ay.ToString("yyyy-MM", CultureInfo.InvariantCulture))))
            .ToList();
    }
}
