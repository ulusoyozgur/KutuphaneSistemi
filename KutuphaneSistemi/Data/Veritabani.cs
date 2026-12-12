using System.IO;
using Microsoft.Data.Sqlite;

namespace KutuphaneSistemi.Data;

/// <summary>
/// SQLite bağlantısını yönetir ve uygulama ilk açıldığında tabloları oluşturur.
/// Veritabanı dosyası (kutuphane.db) programın çalıştığı klasörde tutulur.
/// </summary>
public static class Veritabani
{
    private static readonly string DosyaYolu =
        Path.Combine(AppContext.BaseDirectory, "kutuphane.db");

    private static readonly string BaglantiMetni =
        new SqliteConnectionStringBuilder { DataSource = DosyaYolu }.ToString();

    /// <summary>Açık bir bağlantı döndürür. Kullanan yer 'using' ile kapatmalıdır.</summary>
    public static SqliteConnection BaglantiAc()
    {
        var baglanti = new SqliteConnection(BaglantiMetni);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = "PRAGMA foreign_keys = ON;";
        komut.ExecuteNonQuery();

        return baglanti;
    }

    /// <summary>Tablolar yoksa oluşturur. Program başlarken bir kez çağrılır.</summary>
    public static void Hazirla()
    {
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            CREATE TABLE IF NOT EXISTS Uyeler (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Tip         TEXT    NOT NULL CHECK (Tip IN ('Ogrenci', 'Personel')),
                Ad          TEXT    NOT NULL,
                Soyad       TEXT    NOT NULL,
                Telefon     TEXT,
                Eposta      TEXT,
                KayitTarihi TEXT    NOT NULL,
                OgrenciNo   TEXT,
                Bolum       TEXT,
                SicilNo     TEXT,
                Birim       TEXT
            );

            CREATE TABLE IF NOT EXISTS Kitaplar (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Isbn      TEXT,
                Baslik    TEXT    NOT NULL,
                Yazar     TEXT    NOT NULL,
                Tur       TEXT,
                Yayinevi  TEXT,
                BasimYili INTEGER,
                Ozet      TEXT,
                Adet      INTEGER NOT NULL CHECK (Adet >= 0),
                Mevcut    INTEGER NOT NULL CHECK (Mevcut >= 0 AND Mevcut <= Adet)
            );

            CREATE TABLE IF NOT EXISTS Oduncler (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                KitapId         INTEGER NOT NULL REFERENCES Kitaplar(Id),
                UyeId           INTEGER NOT NULL REFERENCES Uyeler(Id),
                AlisTarihi      TEXT    NOT NULL,
                SonTeslimTarihi TEXT    NOT NULL,
                IadeTarihi      TEXT
            );

            CREATE INDEX IF NOT EXISTS IX_Oduncler_UyeId   ON Oduncler(UyeId);
            CREATE INDEX IF NOT EXISTS IX_Oduncler_KitapId ON Oduncler(KitapId);
            """;
        komut.ExecuteNonQuery();
    }
}
