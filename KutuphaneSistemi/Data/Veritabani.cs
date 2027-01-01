using System.IO;
using Microsoft.Data.Sqlite;

namespace KutuphaneSistemi.Data;

public static class Veritabani
{
    private static readonly string DosyaYolu =
        Path.Combine(AppContext.BaseDirectory, "kutuphane.db");

    private static readonly string BaglantiMetni =
        new SqliteConnectionStringBuilder { DataSource = DosyaYolu }.ToString();

    public static SqliteConnection BaglantiAc()
    {
        var baglanti = new SqliteConnection(BaglantiMetni);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = "PRAGMA foreign_keys = ON;";
        komut.ExecuteNonQuery();

        baglanti.CreateFunction<string?, string?, bool>("icerir", Icerir, isDeterministic: true);

        return baglanti;
    }

    private static bool Icerir(string? metin, string? aranan) =>
        metin != null && aranan != null &&
        Sadelestir(metin).Contains(Sadelestir(aranan), StringComparison.Ordinal);

    private static string Sadelestir(string metin) =>
        metin.Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i').ToLowerInvariant();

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
