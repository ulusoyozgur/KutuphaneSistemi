using System.Globalization;
using Dapper;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Data;

/// <summary>
/// Uyeler tablosu için veritabanı işlemleri. Öğrenci ve personel aynı tabloda,
/// 'Tip' sütunuyla ayrılarak tutulur (tablo başına hiyerarşi).
/// </summary>
public class UyeRepository
{
    private const string TarihFormati = "yyyy-MM-dd";

    /// <summary>Veritabanındaki satırın birebir karşılığı; Kisi nesnesine çevrilir.</summary>
    public class UyeSatiri
    {
        public long Id { get; set; }
        public string Tip { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string? Telefon { get; set; }
        public string? Eposta { get; set; }
        public string KayitTarihi { get; set; } = "";
        public string? OgrenciNo { get; set; }
        public string? Bolum { get; set; }
        public string? SicilNo { get; set; }
        public string? Birim { get; set; }
    }

    public List<Kisi> TumunuGetir()
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.Query<UyeSatiri>("SELECT * FROM Uyeler ORDER BY Ad, Soyad")
            .Select(Donustur).ToList();
    }

    public Kisi? Getir(int id)
    {
        using var baglanti = Veritabani.BaglantiAc();
        var satir = baglanti.QuerySingleOrDefault<UyeSatiri>(
            "SELECT * FROM Uyeler WHERE Id = @id", new { id });
        return satir == null ? null : Donustur(satir);
    }

    /// <summary>Ad, soyad, öğrenci/sicil no veya e-postaya göre arar.</summary>
    public List<Kisi> Ara(string metin)
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.Query<UyeSatiri>("""
            SELECT * FROM Uyeler
            WHERE Ad LIKE @desen OR Soyad LIKE @desen OR (Ad || ' ' || Soyad) LIKE @desen
               OR OgrenciNo LIKE @desen OR SicilNo LIKE @desen OR Eposta LIKE @desen
            ORDER BY Ad, Soyad
            """, new { desen = $"%{metin.Trim()}%" })
            .Select(Donustur).ToList();
    }

    /// <summary>Üyenin şu an iade etmediği kitap sayısı.</summary>
    public int AktifOduncSayisi(int uyeId)
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Oduncler WHERE UyeId = @uyeId AND IadeTarihi IS NULL",
            new { uyeId });
    }

    /// <summary>Tüm üyelerin aktif ödünç sayıları (üye Id → sayı). Listede tek sorguyla göstermek için.</summary>
    public Dictionary<int, int> AktifOduncSayilari()
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.Query<(long UyeId, long Sayi)>("""
            SELECT UyeId, COUNT(*) FROM Oduncler
            WHERE IadeTarihi IS NULL
            GROUP BY UyeId
            """).ToDictionary(x => (int)x.UyeId, x => (int)x.Sayi);
    }

    public int Ekle(Kisi uye)
    {
        Dogrula(uye);
        using var baglanti = Veritabani.BaglantiAc();
        uye.Id = baglanti.ExecuteScalar<int>("""
            INSERT INTO Uyeler (Tip, Ad, Soyad, Telefon, Eposta, KayitTarihi, OgrenciNo, Bolum, SicilNo, Birim)
            VALUES (@Tip, @Ad, @Soyad, @Telefon, @Eposta, @KayitTarihi, @OgrenciNo, @Bolum, @SicilNo, @Birim);
            SELECT last_insert_rowid();
            """, Parametreler(uye));
        return uye.Id;
    }

    public void Guncelle(Kisi uye)
    {
        Dogrula(uye);
        using var baglanti = Veritabani.BaglantiAc();
        var etkilenen = baglanti.Execute("""
            UPDATE Uyeler SET
                Ad = @Ad, Soyad = @Soyad, Telefon = @Telefon, Eposta = @Eposta,
                OgrenciNo = @OgrenciNo, Bolum = @Bolum, SicilNo = @SicilNo, Birim = @Birim
            WHERE Id = @Id
            """, Parametreler(uye));
        if (etkilenen == 0)
            throw new InvalidOperationException("Güncellenecek üye bulunamadı.");
    }

    /// <summary>Üyeyi siler. Ödünç geçmişi olan üye silinemez.</summary>
    public void Sil(int id)
    {
        using var baglanti = Veritabani.BaglantiAc();
        var oduncSayisi = baglanti.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Oduncler WHERE UyeId = @id", new { id });
        if (oduncSayisi > 0)
            throw new InvalidOperationException("Bu üyenin ödünç geçmişi var, silinemez.");

        baglanti.Execute("DELETE FROM Uyeler WHERE Id = @id", new { id });
    }

    // --- Yardımcılar ---

    private static Kisi Donustur(UyeSatiri s)
    {
        Kisi uye = s.Tip switch
        {
            "Ogrenci" => new Ogrenci { OgrenciNo = s.OgrenciNo ?? "", Bolum = s.Bolum ?? "" },
            "Personel" => new Personel { SicilNo = s.SicilNo ?? "", Birim = s.Birim ?? "" },
            _ => throw new InvalidOperationException($"Bilinmeyen üye tipi: {s.Tip}")
        };

        uye.Id = (int)s.Id;
        uye.Ad = s.Ad;
        uye.Soyad = s.Soyad;
        uye.Telefon = s.Telefon ?? "";
        uye.Eposta = s.Eposta ?? "";
        uye.KayitTarihi = DateTime.TryParseExact(s.KayitTarihi, TarihFormati,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var tarih) ? tarih : DateTime.Today;
        return uye;
    }

    private static object Parametreler(Kisi uye)
    {
        var ogrenci = uye as Ogrenci;
        var personel = uye as Personel;
        return new
        {
            uye.Id,
            Tip = uye is Ogrenci ? "Ogrenci" : "Personel",
            uye.Ad,
            uye.Soyad,
            uye.Telefon,
            uye.Eposta,
            KayitTarihi = uye.KayitTarihi.ToString(TarihFormati, CultureInfo.InvariantCulture),
            OgrenciNo = ogrenci?.OgrenciNo,
            Bolum = ogrenci?.Bolum,
            SicilNo = personel?.SicilNo,
            Birim = personel?.Birim
        };
    }

    private static void Dogrula(Kisi uye)
    {
        if (string.IsNullOrWhiteSpace(uye.Ad))
            throw new ArgumentException("Ad boş olamaz.");
        if (string.IsNullOrWhiteSpace(uye.Soyad))
            throw new ArgumentException("Soyad boş olamaz.");
        if (uye is Ogrenci o && string.IsNullOrWhiteSpace(o.OgrenciNo))
            throw new ArgumentException("Öğrenci numarası boş olamaz.");
        if (uye is Personel p && string.IsNullOrWhiteSpace(p.SicilNo))
            throw new ArgumentException("Sicil numarası boş olamaz.");
        if (!string.IsNullOrWhiteSpace(uye.Eposta) && !uye.Eposta.Contains('@'))
            throw new ArgumentException("E-posta adresi geçersiz.");
    }
}
