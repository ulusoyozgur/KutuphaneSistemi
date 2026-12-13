using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using KutuphaneSistemi.Data;

namespace KutuphaneSistemi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        DevExpress.XtraEditors.Controls.Localizer.Active = new TurkceEditorMetinleri();
        DevExpress.XtraGrid.Localization.GridLocalizer.Active = new TurkceGridMetinleri();

        try
        {
            Veritabani.Hazirla();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Veritabanı hazırlanamadı:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}
