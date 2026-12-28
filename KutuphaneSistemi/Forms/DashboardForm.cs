using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneSistemi.Data;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Forms;

public class DashboardForm : Form
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private readonly IstatistikRepository istatistik = new();
    private readonly OduncRepository oduncRepo = new();

    private readonly KpiKart kartKitap = new("📚", "Kitap", Color.FromArgb(37, 99, 235));
    private readonly KpiKart kartUye = new("👥", "Üye", Color.FromArgb(124, 58, 237));
    private readonly KpiKart kartOdunc = new("📤", "Ödünçte", Color.FromArgb(217, 119, 6));
    private readonly KpiKart kartGeciken = new("⏰", "Gecikmiş", Color.FromArgb(220, 38, 38));

    private readonly ChartControl grafikTurler = new();
    private readonly ChartControl grafikOkunan = new();
    private readonly ChartControl grafikAylik = new();
    private readonly GridControl gcGeciken;
    private readonly GridView gvGeciken;
    private readonly Label lblGuncelleme = new();

    public DashboardForm()
    {
        (gcGeciken, gvGeciken) = GridStil.Olustur();
        ArayuzuKur();
        Load += (_, _) => Yenile();
        Activated += (_, _) => Yenile();
    }

    private void ArayuzuKur()
    {
        Text = "Özet";
        ClientSize = new Size(1200, 760);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(241, 245, 249);
        AutoScroll = true;

        var baslik = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(20, 12, 20, 0) };
        var lblBaslik = new Label
        {
            Text = "Kütüphane Özeti",
            Font = new Font("Segoe UI Semibold", 16F),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Dock = DockStyle.Left
        };
        lblGuncelleme.AutoSize = true;
        lblGuncelleme.Dock = DockStyle.Right;
        lblGuncelleme.ForeColor = Color.FromArgb(100, 116, 139);
        lblGuncelleme.Padding = new Padding(0, 10, 0, 0);
        baslik.Controls.Add(lblBaslik);
        baslik.Controls.Add(lblGuncelleme);

        var izgara = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(14, 0, 14, 14)
        };
        for (var i = 0; i < 4; i++) izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        izgara.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
        izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        foreach (var (kart, sutun) in new[] { (kartKitap, 0), (kartUye, 1), (kartOdunc, 2), (kartGeciken, 3) })
        {
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(6);
            izgara.Controls.Add(kart, sutun, 0);
        }

        GrafikHazirla(grafikTurler, "Türlere göre kitaplar");
        GrafikHazirla(grafikOkunan, "En çok ödünç alınan türler");
        GrafikHazirla(grafikAylik, "Son 6 ayda ödünç sayısı");

        izgara.Controls.Add(Kutu(grafikTurler), 0, 1);
        izgara.SetColumnSpan(izgara.GetControlFromPosition(0, 1)!, 2);
        izgara.Controls.Add(Kutu(grafikOkunan), 2, 1);
        izgara.SetColumnSpan(izgara.GetControlFromPosition(2, 1)!, 2);
        izgara.Controls.Add(Kutu(grafikAylik), 0, 2);
        izgara.SetColumnSpan(izgara.GetControlFromPosition(0, 2)!, 2);

        GecikenTablosunuHazirla();
        var gecikenKutu = Kutu(gcGeciken, "Gecikmiş ödünçler");
        izgara.Controls.Add(gecikenKutu, 2, 2);
        izgara.SetColumnSpan(gecikenKutu, 2);

        Controls.Add(izgara);
        Controls.Add(baslik);
    }

    private static Panel Kutu(Control icerik, string? baslik = null)
    {
        var kutu = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            Padding = new Padding(10),
            BackColor = Color.White
        };
        icerik.Dock = DockStyle.Fill;
        kutu.Controls.Add(icerik);
        if (baslik != null)
        {
            kutu.Controls.Add(new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI Semibold", 11F),
                ForeColor = Color.FromArgb(15, 23, 42)
            });
        }
        return kutu;
    }

    private static void GrafikHazirla(ChartControl c, string baslik)
    {
        c.Titles.Add(new ChartTitle
        {
            Text = baslik,
            Font = new Font("Segoe UI Semibold", 11F),
            Alignment = StringAlignment.Near,
            TextColor = Color.FromArgb(15, 23, 42)
        });
        c.EmptyChartText.Text = "Henüz veri yok";
        c.Legend.Visibility = DefaultBoolean.False;
        c.BorderOptions.Visibility = DefaultBoolean.False;
        c.BackColor = Color.White;
    }

    private void GecikenTablosunuHazirla()
    {
        gvGeciken.OptionsView.ShowGroupPanel = false;
        gvGeciken.OptionsView.ShowAutoFilterRow = false;
        gvGeciken.OptionsCustomization.AllowGroup = false;
        GridStil.Sutun(gvGeciken, nameof(OduncDetay.KitapBaslik), "Kitap", 160);
        GridStil.Sutun(gvGeciken, nameof(OduncDetay.UyeAdSoyad), "Üye", 130);
        GridStil.Sutun(gvGeciken, nameof(OduncDetay.GecikmeGunu), "Gün", 50, ortala: true);
        var ceza = GridStil.Sutun(gvGeciken, nameof(OduncDetay.Ceza), "Ceza", 70, ortala: true);
        ceza.DisplayFormat.FormatType = FormatType.Numeric;
        ceza.DisplayFormat.FormatString = "C";
        ceza.DisplayFormat.Format = Tr;
        gvGeciken.Appearance.Row.ForeColor = Color.FromArgb(185, 28, 28);
        gvGeciken.OptionsSelection.EnableAppearanceFocusedRow = false;
        gvGeciken.OptionsView.EnableAppearanceEvenRow = false;
        gvGeciken.CustomDrawEmptyForeground += (_, e) =>
        {
            e.DefaultDraw();
            TextRenderer.DrawText(e.Graphics, "✓ Gecikmiş ödünç yok", new Font("Segoe UI", 11F),
                e.Bounds, Color.FromArgb(22, 163, 74), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        };
    }

    public void Yenile()
    {
        try
        {
            var o = istatistik.OzetGetir();
            kartKitap.Guncelle($"{o.KitapCesidi}", $"{o.KopyaSayisi} kopya • {o.RaftaKopya} rafta");
            kartUye.Guncelle($"{o.UyeSayisi}", "kayıtlı üye");
            kartOdunc.Guncelle($"{o.AktifOdunc}", o.KopyaSayisi == 0 ? "kopya ödünçte"
                : $"kopyaların %{100 * (o.KopyaSayisi - o.RaftaKopya) / o.KopyaSayisi}'i");
            kartGeciken.Guncelle($"{o.GecikenOdunc}", o.GecikenOdunc == 0 ? "her şey zamanında"
                : $"biriken ceza {o.BirikenCeza.ToString("C", Tr)}");

            HalkaGrafik(grafikTurler, istatistik.TureGoreKitaplar());
            CubukGrafik(grafikOkunan, istatistik.EnCokOkunanTurler(), Color.FromArgb(124, 58, 237));
            AlanGrafik(grafikAylik, istatistik.AylikOduncler(), Color.FromArgb(37, 99, 235));

            gcGeciken.DataSource = oduncRepo.Listele(OduncRepository.Filtre.Gecikenler);

            lblGuncelleme.Text = $"Son güncelleme: {DateTime.Now.ToString("dd MMMM yyyy, HH:mm", Tr)}";
        }
        catch (Exception ex)
        {
            lblGuncelleme.Text = $"Veriler yüklenemedi: {ex.Message}";
        }
    }

    private static void HalkaGrafik(ChartControl c, List<IstatistikRepository.Dagilim> veri)
    {
        c.Series.Clear();
        if (veri.Count == 0) return;

        var toplam = veri.Sum(d => d.Sayi);
        var dilimler = veri
            .GroupBy(d => d.Sayi * 20 < toplam ? "Diğer" : d.Etiket)
            .Select(g => (Etiket: g.Key, Sayi: g.Sum(d => d.Sayi)))
            .OrderBy(d => d.Etiket == "Diğer")
            .ThenByDescending(d => d.Sayi);

        var seri = new Series("Türler", ViewType.Doughnut) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var d in dilimler) seri.Points.Add(new SeriesPoint(d.Etiket, d.Sayi));
        seri.Label.TextPattern = "{A}: {V}";
        ((DoughnutSeriesView)seri.View).HoleRadiusPercent = 55;
        ((PieSeriesLabel)seri.Label).Position = PieSeriesLabelPosition.TwoColumns;
        seri.Label.ResolveOverlappingMode = ResolveOverlappingMode.Default;
        c.Series.Add(seri);
        c.Legend.Visibility = DefaultBoolean.False;
    }

    private static void CubukGrafik(ChartControl c, List<IstatistikRepository.Dagilim> veri, Color renk)
    {
        c.Series.Clear();
        if (veri.Count == 0) return;

        var seri = new Series("Ödünç", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var d in veri) seri.Points.Add(new SeriesPoint(d.Etiket, d.Sayi));
        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V}";
        var gorunum = (BarSeriesView)seri.View;
        gorunum.Color = renk;
        gorunum.FillStyle.FillMode = FillMode.Solid;
        gorunum.BarWidth = 0.5;
        c.Series.Add(seri);
        EksenleriSadelestir(c);
    }

    private static void AlanGrafik(ChartControl c, List<IstatistikRepository.Dagilim> veri, Color renk)
    {
        c.Series.Clear();
        var seri = new Series("Aylık", ViewType.Area) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var d in veri) seri.Points.Add(new SeriesPoint(d.Etiket, d.Sayi));
        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V}";
        var gorunum = (AreaSeriesView)seri.View;
        gorunum.Color = Color.FromArgb(90, renk);
        gorunum.Border.Color = renk;
        gorunum.Border.Thickness = 2;
        c.Series.Add(seri);
        EksenleriSadelestir(c);
    }

    private static void EksenleriSadelestir(ChartControl c)
    {
        if (c.Diagram is not XYDiagram d) return;
        d.AxisY.GridLines.Color = Color.FromArgb(241, 245, 249);
        d.AxisY.WholeRange.AlwaysShowZeroLevel = true;
        d.AxisY.Label.TextPattern = "{V:0}";
        d.AxisY.NumericScaleOptions.GridSpacing = 1;
        d.AxisY.NumericScaleOptions.AutoGrid = true;
        d.AxisX.Tickmarks.Visible = false;
        d.DefaultPane.BorderVisible = false;
    }

    private class KpiKart : Panel
    {
        private readonly Label lblDeger = new();
        private readonly Label lblAlt = new();

        public KpiKart(string ikon, string baslik, Color vurgu)
        {
            BackColor = Color.White;
            Padding = new Padding(20, 12, 16, 8);

            var serit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = vurgu };

            var lblBaslik = new Label
            {
                Text = $"{ikon}  {baslik}",
                Dock = DockStyle.Top,
                Height = 26,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 10.5F)
            };
            lblDeger.Dock = DockStyle.Top;
            lblDeger.Height = 46;
            lblDeger.Font = new Font("Segoe UI Semibold", 24F);
            lblDeger.ForeColor = vurgu;
            lblAlt.Dock = DockStyle.Top;
            lblAlt.Height = 26;
            lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
            lblAlt.Font = new Font("Segoe UI", 9.5F);

            var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 0) };
            icerik.Controls.Add(lblAlt);
            icerik.Controls.Add(lblDeger);
            icerik.Controls.Add(lblBaslik);

            Controls.Add(icerik);
            Controls.Add(serit);
        }

        public void Guncelle(string deger, string alt)
        {
            lblDeger.Text = deger;
            lblAlt.Text = alt;
        }
    }
}
