using System.Drawing.Printing;
using System.IO;

namespace KutuphaneSistemi.Services;

public class PdfRapor
{
    public record Sutun(string Baslik, float Genislik, bool Ortala);

    public record Hucre(string Metin, Color? Renk = null, bool Kalin = false);

    public record Satir(List<Hucre> Hucreler, Color? Zemin = null);

    private const string YaziciAdi = "Microsoft Print to PDF";
    private const float BaslikYuksekligi = 60;
    private const float SatirYuksekligi = 24;

    private readonly string baslik;
    private readonly string altBaslik;
    private readonly List<Sutun> sutunlar;
    private readonly List<Satir> satirlar;

    private int siradakiSatir;
    private int sayfaNo;

    public PdfRapor(string baslik, string altBaslik, List<Sutun> sutunlar, List<Satir> satirlar)
    {
        this.baslik = baslik;
        this.altBaslik = altBaslik;
        this.sutunlar = sutunlar;
        this.satirlar = satirlar;
    }

    public void Kaydet(string yol)
    {
        using var belge = new PrintDocument
        {
            DocumentName = baslik,
            PrintController = new StandardPrintController()
        };
        belge.PrinterSettings.PrinterName = YaziciAdi;
        if (!belge.PrinterSettings.IsValid)
            throw new InvalidOperationException(
                $"\"{YaziciAdi}\" yazıcısı bulunamadı. Windows özelliklerinden etkinleştirip tekrar deneyin.");

        if (File.Exists(yol)) File.Delete(yol);
        belge.PrinterSettings.PrintToFile = true;
        belge.PrinterSettings.PrintFileName = yol;

        var a4 = belge.PrinterSettings.PaperSizes.Cast<PaperSize>().FirstOrDefault(p => p.Kind == PaperKind.A4);
        if (a4 != null) belge.DefaultPageSettings.PaperSize = a4;
        belge.DefaultPageSettings.Landscape = true;
        belge.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);

        siradakiSatir = 0;
        sayfaNo = 0;
        belge.PrintPage += SayfaCiz;
        belge.Print();
        DosyayiBekle(yol);
    }

    private void SayfaCiz(object? sender, PrintPageEventArgs e)
    {
        var g = e.Graphics!;
        var alan = e.MarginBounds;
        sayfaNo++;

        using var baslikYazisi = new Font("Segoe UI", 16F, FontStyle.Bold);
        using var bilgiYazisi = new Font("Segoe UI", 9F);
        using var kalinYazi = new Font("Segoe UI", 9F, FontStyle.Bold);
        using var bilgiRengi = new SolidBrush(Color.FromArgb(100, 116, 139));
        using var cizgi = new Pen(Color.FromArgb(203, 213, 225), 0.5F);

        float y = alan.Top;
        if (sayfaNo == 1)
        {
            using var baslikRengi = new SolidBrush(Color.FromArgb(15, 23, 42));
            g.DrawString(baslik, baslikYazisi, baslikRengi, alan.Left, y);
            g.DrawString(altBaslik, bilgiYazisi, bilgiRengi, alan.Left + 2, y + 32);
            y += BaslikYuksekligi;
        }

        var toplam = sutunlar.Sum(s => s.Genislik);
        var genislikler = sutunlar.Select(s => alan.Width * s.Genislik / toplam).ToList();

        using (var baslikZemini = new SolidBrush(Color.FromArgb(226, 232, 240)))
            g.FillRectangle(baslikZemini, alan.Left, y, alan.Width, SatirYuksekligi);
        SatirCiz(g, sutunlar.Select(s => new Hucre(s.Baslik, Kalin: true)).ToList(),
            genislikler, alan.Left, y, bilgiYazisi, kalinYazi, cizgi);
        y += SatirYuksekligi;

        var altSinir = alan.Bottom - 30;
        while (siradakiSatir < satirlar.Count && y + SatirYuksekligi <= altSinir)
        {
            var satir = satirlar[siradakiSatir++];
            if (satir.Zemin is Color zemin)
            {
                using var firca = new SolidBrush(zemin);
                g.FillRectangle(firca, alan.Left, y, alan.Width, SatirYuksekligi);
            }
            SatirCiz(g, satir.Hucreler, genislikler, alan.Left, y, bilgiYazisi, kalinYazi, cizgi);
            y += SatirYuksekligi;
        }

        using var sagaYasla = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Far };
        g.DrawString($"Sayfa {sayfaNo} / {SayfaSayisi(alan.Height)}", bilgiYazisi, bilgiRengi, alan, sagaYasla);
        e.HasMorePages = siradakiSatir < satirlar.Count;
    }

    private void SatirCiz(Graphics g, List<Hucre> hucreler, List<float> genislikler, float x, float y,
        Font yazi, Font kalinYazi, Pen cizgi)
    {
        for (var i = 0; i < hucreler.Count; i++)
        {
            var hucre = hucreler[i];
            using var renk = new SolidBrush(hucre.Renk ?? Color.Black);
            using var bicim = new StringFormat(StringFormatFlags.NoWrap)
            {
                Alignment = sutunlar[i].Ortala ? StringAlignment.Center : StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };
            g.DrawString(hucre.Metin, hucre.Kalin ? kalinYazi : yazi, renk,
                new RectangleF(x + 3, y, genislikler[i] - 6, SatirYuksekligi), bicim);
            g.DrawRectangle(cizgi, x, y, genislikler[i], SatirYuksekligi);
            x += genislikler[i];
        }
    }

    private int SayfaSayisi(int yukseklik)
    {
        var digerSayfa = (int)((yukseklik - 30 - SatirYuksekligi) / SatirYuksekligi);
        var ilkSayfa = (int)((yukseklik - 30 - SatirYuksekligi - BaslikYuksekligi) / SatirYuksekligi);
        var kalan = Math.Max(0, satirlar.Count - ilkSayfa);
        return 1 + (kalan + digerSayfa - 1) / digerSayfa;
    }

    private static void DosyayiBekle(string yol)
    {
        for (var i = 0; i < 100; i++)
        {
            try
            {
                using var dosya = File.Open(yol, FileMode.Open, FileAccess.Read, FileShare.None);
                if (dosya.Length > 0) return;
            }
            catch (IOException)
            {
            }
            Thread.Sleep(100);
        }
        throw new InvalidOperationException("PDF dosyası oluşturulamadı.");
    }
}
