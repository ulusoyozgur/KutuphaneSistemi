using System.Diagnostics;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using KutuphaneSistemi.Models;
using KutuphaneSistemi.Services;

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
        var gv = (GridView)gc.MainView;
        var kolonlar = gv.VisibleColumns.Cast<GridColumn>().ToList();

        var sutunlar = kolonlar.Select(k => new PdfRapor.Sutun(k.Caption, k.VisibleWidth,
            k.AppearanceCell.TextOptions.HAlignment == HorzAlignment.Center)).ToList();

        var satirlar = new List<PdfRapor.Satir>();
        for (var i = 0; i < gv.DataRowCount; i++)
        {
            var gecikti = gv.GetRow(i) is OduncDetay { Gecikti: true, IadeEdildi: false };
            var hucreler = kolonlar.Select(k =>
            {
                var vurgula = gecikti && k.FieldName is (nameof(OduncDetay.DurumMetni) or nameof(OduncDetay.Ceza));
                return new PdfRapor.Hucre(gv.GetRowCellDisplayText(i, k),
                    vurgula ? Color.FromArgb(220, 38, 38) : null, vurgula);
            }).ToList();
            satirlar.Add(new PdfRapor.Satir(hucreler, gecikti ? Color.FromArgb(254, 242, 242) : null));
        }

        var altBaslik = $"Kütüphane Yönetim Sistemi  •  {DateTime.Now:dd.MM.yyyy HH:mm}  •  {altBilgi}";
        new PdfRapor(baslik, altBaslik, sutunlar, satirlar).Kaydet(yol);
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
