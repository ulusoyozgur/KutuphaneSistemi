using System.Globalization;
using Dapper;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Data;

/// <summary>Ödünç kayıtları için veritabanı işlemleri.</summary>
public class OduncRepository
{
    private const string TarihFormati = "yyyy-MM-dd";

    public enum Filtre { Odunctekiler, Gecikenler, Tumu }

    /// <summary>Veritabanındaki satırın karşılığı; tarihler metin olarak gelir.</summary>
    public class OduncSatiri
    {
        public long Id { get; set; }
        public long KitapId { get; set; }
        public long UyeId { get; set; }
        public string AlisTarihi { get; set; } = "";
        public string SonTeslimTarihi { get; set; } = "";
        public string? IadeTarihi { get; set; }
        public string KitapBaslik { get; set; } = "";
        public string Yazar { get; set; } = "";
        public string UyeAdSoyad { get; set; } = "";
        public string UyeTip { get; set; } = "";
    }

    private const string DetaySorgusu = """
        SELECT o.Id, o.KitapId, o.UyeId, o.AlisTarihi, o.SonTeslimTarihi, o.IadeTarihi,
               k.Baslik AS KitapBaslik, k.Yazar,
               u.Ad || ' ' || u.Soyad AS UyeAdSoyad, u.Tip AS UyeTip
        FROM Oduncler o
        JOIN Kitaplar k ON k.Id = o.KitapId
        JOIN Uyeler u ON u.Id = o.UyeId
        """;

    public List<OduncDetay> Listele(Filtre filtre, string arama = "")
    {
        var kosullar = new List<string>();
        if (filtre == Filtre.Odunctekiler)
            kosullar.Add("o.IadeTarihi IS NULL");
        if (filtre == Filtre.Gecikenler)
            kosullar.Add("o.IadeTarihi IS NULL AND o.SonTeslimTarihi < @bugun");
        if (!string.IsNullOrWhiteSpace(arama))
            kosullar.Add("(k.Baslik LIKE @desen OR k.Yazar LIKE @desen OR (u.Ad || ' ' || u.Soyad) LIKE @desen)");

        var where = kosullar.Count == 0 ? "" : " WHERE " + string.Join(" AND ", kosullar);
        var sql = DetaySorgusu + where + " ORDER BY o.IadeTarihi IS NOT NULL, o.SonTeslimTarihi, o.Id DESC";

        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.Query<OduncSatiri>(sql, new
        {
            bugun = Metin(DateTime.Today),
            desen = $"%{arama.Trim()}%"
        }).Select(Donustur).ToList();
    }

    public OduncDetay? Getir(int id)
    {
        using var baglanti = Veritabani.BaglantiAc();
        var satir = baglanti.QuerySingleOrDefault<OduncSatiri>(DetaySorgusu + " WHERE o.Id = @id", new { id });
        return satir == null ? null : Donustur(satir);
    }

    /// <summary>Üyenin teslim tarihi geçmiş ve henüz iade etmediği kitap sayısı.</summary>
    public int GecikenSayisi(int uyeId)
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.ExecuteScalar<int>("""
            SELECT COUNT(*) FROM Oduncler
            WHERE UyeId = @uyeId AND IadeTarihi IS NULL AND SonTeslimTarihi < @bugun
            """, new { uyeId, bugun = Metin(DateTime.Today) });
    }

    /// <summary>Üye bu kitabı şu an elinde tutuyor mu?</summary>
    public bool ElindeMi(int kitapId, int uyeId)
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.ExecuteScalar<int>("""
            SELECT COUNT(*) FROM Oduncler
            WHERE KitapId = @kitapId AND UyeId = @uyeId AND IadeTarihi IS NULL
            """, new { kitapId, uyeId }) > 0;
    }

    /// <summary>
    /// Ödünç kaydını ekler ve kitabın raftaki sayısını bir azaltır.
    /// İkisi tek bir transaction içinde yapılır: biri başarısız olursa ikisi de geri alınır.
    /// </summary>
    public int Ekle(Odunc odunc)
    {
        using var baglanti = Veritabani.BaglantiAc();
        using var tx = baglanti.BeginTransaction();

        var guncellenen = baglanti.Execute(
            "UPDATE Kitaplar SET Mevcut = Mevcut - 1 WHERE Id = @KitapId AND Mevcut > 0",
            new { odunc.KitapId }, tx);
        if (guncellenen == 0)
            throw new InvalidOperationException("Bu kitabın rafta kopyası kalmadı.");

        odunc.Id = baglanti.ExecuteScalar<int>("""
            INSERT INTO Oduncler (KitapId, UyeId, AlisTarihi, SonTeslimTarihi)
            VALUES (@KitapId, @UyeId, @AlisTarihi, @SonTeslimTarihi);
            SELECT last_insert_rowid();
            """, new
            {
                odunc.KitapId,
                odunc.UyeId,
                AlisTarihi = Metin(odunc.AlisTarihi),
                SonTeslimTarihi = Metin(odunc.SonTeslimTarihi)
            }, tx);

        tx.Commit();
        return odunc.Id;
    }

    /// <summary>İade tarihini yazar ve kitabı rafa geri koyar (tek transaction).</summary>
    public void IadeEt(Odunc odunc)
    {
        if (odunc.IadeTarihi == null)
            throw new ArgumentException("İade tarihi belirtilmemiş.");

        using var baglanti = Veritabani.BaglantiAc();
        using var tx = baglanti.BeginTransaction();

        var guncellenen = baglanti.Execute(
            "UPDATE Oduncler SET IadeTarihi = @tarih WHERE Id = @Id AND IadeTarihi IS NULL",
            new { tarih = Metin(odunc.IadeTarihi.Value), odunc.Id }, tx);
        if (guncellenen == 0)
            throw new InvalidOperationException("Bu kayıt zaten iade edilmiş.");

        baglanti.Execute("UPDATE Kitaplar SET Mevcut = Mevcut + 1 WHERE Id = @KitapId",
            new { odunc.KitapId }, tx);

        tx.Commit();
    }

    // --- Yardımcılar ---

    private static string Metin(DateTime tarih) => tarih.ToString(TarihFormati, CultureInfo.InvariantCulture);

    private static DateTime Tarih(string metin) =>
        DateTime.ParseExact(metin, TarihFormati, CultureInfo.InvariantCulture);

    private static OduncDetay Donustur(OduncSatiri s) => new()
    {
        Id = (int)s.Id,
        KitapId = (int)s.KitapId,
        UyeId = (int)s.UyeId,
        AlisTarihi = Tarih(s.AlisTarihi),
        SonTeslimTarihi = Tarih(s.SonTeslimTarihi),
        IadeTarihi = string.IsNullOrEmpty(s.IadeTarihi) ? null : Tarih(s.IadeTarihi),
        KitapBaslik = s.KitapBaslik,
        Yazar = s.Yazar,
        UyeAdSoyad = s.UyeAdSoyad,
        UyeTipi = s.UyeTip == "Ogrenci" ? "Öğrenci" : "Personel"
    };
}
