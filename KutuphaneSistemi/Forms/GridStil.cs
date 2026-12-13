using System.Diagnostics;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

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

    public static void ExceleAktar(IWin32Window sahip, GridControl gc, string dosyaAdi)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{dosyaAdi}_{DateTime.Now:yyyy-MM-dd}.xlsx"
        };
        if (dlg.ShowDialog(sahip) != DialogResult.OK) return;

        try
        {
            gc.ExportToXlsx(dlg.FileName);
            var ac = XtraMessageBox.Show(sahip, "Dosya kaydedildi. Şimdi açılsın mı?", "Excel'e aktarıldı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (ac == DialogResult.Yes)
                Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(sahip, ex.Message, "Aktarılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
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
}
