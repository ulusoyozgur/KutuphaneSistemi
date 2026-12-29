using System.Diagnostics;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;

namespace KutuphaneSistemi.Forms;

public static class GridStil
{
    public static (GridControl, GridView) Olustur()
    {
        var gc = new GridControl { Dock = DockStyle.Fill };
        var gv = new GridView(gc);
        gc.MainView = gv;

        gv.OptionsBehavior.AutoPopulateColumns = false;
        gv.OptionsBehavior.Editable = false;
        gv.OptionsSelection.EnableAppearanceFocusedCell = false;
        gv.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        gv.OptionsView.ShowIndicator = false;
        gv.OptionsView.ShowGroupPanel = true;
        gv.OptionsView.ShowAutoFilterRow = true;
        gv.OptionsView.EnableAppearanceEvenRow = true;
        gv.OptionsCustomization.AllowGroup = true;
        gv.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        gv.RowHeight = 30;
        gv.Appearance.HeaderPanel.FontStyleDelta = FontStyle.Bold;
        gv.AppearancePrint.HeaderPanel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        gv.AppearancePrint.HeaderPanel.BackColor = Color.FromArgb(226, 232, 240);
        gv.AppearancePrint.Row.Font = new Font("Segoe UI", 9F);
        gv.AppearancePrint.Lines.BackColor = Color.FromArgb(203, 213, 225);

        return (gc, gv);
    }

    public static GridColumn Sutun(GridView gv, string alan, string baslik, int genislik, bool ortala = false)
    {
        var s = gv.Columns.AddVisible(alan, baslik);
        s.Width = genislik;
        if (ortala)
        {
            s.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            s.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
        }
        return s;
    }

    public static void TarihSutunu(GridColumn s)
    {
        s.DisplayFormat.FormatType = FormatType.DateTime;
        s.DisplayFormat.FormatString = "dd.MM.yyyy";
        s.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        s.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
    }

    public static bool SatiraCiftTiklandi(GridControl gc, GridView gv)
    {
        var bilgi = gv.CalcHitInfo(gc.PointToClient(Control.MousePosition));
        return bilgi.InRow || bilgi.InRowCell;
    }

    public static void ExceleAktar(IWin32Window sahip, GridControl gc, string dosyaAdi) =>
        Aktar(sahip, dosyaAdi, "xlsx", "Excel", yol => gc.ExportToXlsx(yol));

    public static void PdfeAktar(IWin32Window sahip, GridControl gc, string dosyaAdi, string baslik, string altBilgi) =>
        Aktar(sahip, dosyaAdi, "pdf", "PDF", yol => PdfOlustur(gc, yol, baslik, altBilgi));

    private static void Aktar(IWin32Window sahip, string dosyaAdi, string uzanti, string tur, Action<string> yaz)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = $"{tur} dosyası (*.{uzanti})|*.{uzanti}",
            FileName = $"{dosyaAdi}_{DateTime.Now:yyyy-MM-dd}.{uzanti}"
        };
        if (dlg.ShowDialog(sahip) != DialogResult.OK) return;

        try
        {
            yaz(dlg.FileName);
            var ac = XtraMessageBox.Show(sahip, "Dosya kaydedildi. Şimdi açılsın mı?", $"{tur} dosyası hazır",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (ac == DialogResult.Yes)
                Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(sahip, ex.Message, "Aktarılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void PdfOlustur(GridControl gc, string yol, string baslik, string altBilgi)
    {
        using var ps = new PrintingSystem();
        using var link = new PrintableComponentLink(ps)
        {
            Component = gc,
            Landscape = true,
            PaperKind = DXPaperKind.A4,
            Margins = new DXMargins(50, 50, 50, 100)
        };

        link.CreateReportHeaderArea += (_, e) =>
        {
            var genislik = e.Graph.ClientPageSize.Width;
            e.Graph.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
            e.Graph.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            e.Graph.DrawString(baslik, Color.FromArgb(15, 23, 42), new RectangleF(0, 0, genislik, 32), BorderSide.None);
            e.Graph.Font = new Font("Segoe UI", 9F);
            e.Graph.DrawString($"Kütüphane Yönetim Sistemi  •  {DateTime.Now:dd.MM.yyyy HH:mm}  •  {altBilgi}",
                Color.FromArgb(100, 116, 139), new RectangleF(0, 32, genislik, 34), BorderSide.None);
        };

        link.CreateMarginalFooterArea += (_, e) =>
        {
            e.Graph.Font = new Font("Segoe UI", 8F);
            e.Graph.StringFormat = new BrickStringFormat(DXStringAlignment.Far);
            e.Graph.DrawPageInfo(PageInfo.NumberOfTotal, "Sayfa {0} / {1}", Color.FromArgb(100, 116, 139),
                new RectangleF(0, 5, e.Graph.ClientPageSize.Width, 20), BorderSide.None);
        };

        link.CreateDocument();
        link.ExportToPdf(yol);
    }

    public static void ExcelDugmesi(Button b)
    {
        b.Text = "⬇  Excel";
        b.Size = new Size(110, 36);
        b.Margin = new Padding(8, 0, 0, 0);
        b.FlatStyle = FlatStyle.Flat;
        b.BackColor = Color.FromArgb(240, 253, 244);
        b.ForeColor = Color.FromArgb(21, 128, 61);
        b.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
        b.Cursor = Cursors.Hand;
    }

    public static void PdfDugmesi(Button b)
    {
        b.Text = "PDF Rapor";
        b.Size = new Size(110, 36);
        b.Margin = new Padding(8, 0, 0, 0);
        b.FlatStyle = FlatStyle.Flat;
        b.BackColor = Color.FromArgb(51, 65, 85);
        b.ForeColor = Color.White;
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        b.Cursor = Cursors.Hand;
    }
}
