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

        // DevExpress görünümü: Windows 11 tarzı WXI teması ve uygulama geneli yazı tipi
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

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
