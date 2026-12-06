using Dapper;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Data;

/// <summary>Kitaplar tablosu için veritabanı işlemleri (CRUD).</summary>
public class KitapRepository
{
    public List<Kitap> TumunuGetir()
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.Query<Kitap>("SELECT * FROM Kitaplar ORDER BY Baslik").ToList();
    }

    public Kitap? Getir(int id)
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.QuerySingleOrDefault<Kitap>(
            "SELECT * FROM Kitaplar WHERE Id = @id", new { id });
    }

    /// <summary>Başlık, yazar veya türde geçen kelimeye göre arar.</summary>
    public List<Kitap> Ara(string metin)
    {
        using var baglanti = Veritabani.BaglantiAc();
        return baglanti.Query<Kitap>("""
            SELECT * FROM Kitaplar
            WHERE Baslik LIKE @desen OR Yazar LIKE @desen OR Tur LIKE @desen
            ORDER BY Baslik
            """, new { desen = $"%{metin.Trim()}%" }).ToList();
    }

    /// <summary>Yeni kitabı ekler ve oluşan Id'yi döndürür. Mevcut adet, toplam adetle başlar.</summary>
    public int Ekle(Kitap kitap)
    {
        Dogrula(kitap);
        kitap.Mevcut = kitap.Adet;

        using var baglanti = Veritabani.BaglantiAc();
        kitap.Id = baglanti.ExecuteScalar<int>("""
            INSERT INTO Kitaplar (Isbn, Baslik, Yazar, Tur, Yayinevi, BasimYili, Ozet, Adet, Mevcut)
            VALUES (@Isbn, @Baslik, @Yazar, @Tur, @Yayinevi, @BasimYili, @Ozet, @Adet, @Mevcut);
            SELECT last_insert_rowid();
            """, kitap);
        return kitap.Id;
    }

    /// <summary>
    /// Kitap bilgilerini günceller. Toplam adet değişirse mevcut adet de aynı farkla değişir;
    /// ödünçteki kitap sayısının altına inilemez.
    /// </summary>
    public void Guncelle(Kitap kitap)
    {
        Dogrula(kitap);

        var eski = Getir(kitap.Id)
            ?? throw new InvalidOperationException("Güncellenecek kitap bulunamadı.");

        if (kitap.Adet < eski.OdunctekiAdet)
            throw new InvalidOperationException(
                $"Bu kitaptan {eski.OdunctekiAdet} adet ödünçte. Toplam adet bundan az olamaz.");

        kitap.Mevcut = eski.Mevcut + (kitap.Adet - eski.Adet);

        using var baglanti = Veritabani.BaglantiAc();
        baglanti.Execute("""
            UPDATE Kitaplar SET
                Isbn = @Isbn, Baslik = @Baslik, Yazar = @Yazar, Tur = @Tur,
                Yayinevi = @Yayinevi, BasimYili = @BasimYili, Ozet = @Ozet,
                Adet = @Adet, Mevcut = @Mevcut
            WHERE Id = @Id
            """, kitap);
    }

    /// <summary>Kitabı siler. Hiç ödünç kaydı olan kitap silinemez (geçmiş kayıtlar korunur).</summary>
    public void Sil(int id)
    {
        using var baglanti = Veritabani.BaglantiAc();

        var oduncSayisi = baglanti.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Oduncler WHERE KitapId = @id", new { id });
        if (oduncSayisi > 0)
            throw new InvalidOperationException(
                "Bu kitabın ödünç geçmişi var, silinemez. Adedini 0 yapabilirsiniz.");

        baglanti.Execute("DELETE FROM Kitaplar WHERE Id = @id", new { id });
    }

    private static void Dogrula(Kitap kitap)
    {
        if (string.IsNullOrWhiteSpace(kitap.Baslik))
            throw new ArgumentException("Kitap başlığı boş olamaz.");
        if (string.IsNullOrWhiteSpace(kitap.Yazar))
            throw new ArgumentException("Yazar adı boş olamaz.");
        if (kitap.Adet < 0)
            throw new ArgumentException("Adet negatif olamaz.");
        if (kitap.BasimYili > DateTime.Today.Year)
            throw new ArgumentException("Basım yılı gelecekte olamaz.");
    }
}
