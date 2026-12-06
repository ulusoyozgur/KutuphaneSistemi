using KutuphaneSistemi.Data;

namespace KutuphaneSistemi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Veritabani.Hazirla();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Veritabanı hazırlanamadı:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}
