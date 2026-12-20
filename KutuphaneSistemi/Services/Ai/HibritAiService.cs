using System.IO;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Services.Ai;

public class HibritAiService : IAiService
{
    private readonly IAiService birincil;
    private readonly IAiService yedek;

    public HibritAiService(IAiService birincil, IAiService yedek)
    {
        this.birincil = birincil;
        this.yedek = yedek;
        SonKullanilan = birincil;
    }

    public IAiService SonKullanilan { get; private set; }
    public string? SonHata { get; private set; }

    public string Ad => SonKullanilan.Ad;

    public Task<List<AiSonuc>> AraAsync(string sorgu, IReadOnlyList<Kitap> kitaplar, int adet = 5) =>
        Dene(s => s.AraAsync(sorgu, kitaplar, adet));

    public Task<List<AiSonuc>> OnerAsync(Kisi uye, IReadOnlyList<Kitap> okuduklari,
        IReadOnlyList<Kitap> adaylar, int adet = 5) =>
        Dene(s => s.OnerAsync(uye, okuduklari, adaylar, adet));

    private async Task<List<AiSonuc>> Dene(Func<IAiService, Task<List<AiSonuc>>> islem)
    {
        try
        {
            var sonuc = await islem(birincil);
            SonKullanilan = birincil;
            SonHata = null;
            return sonuc;
        }
        catch (Exception ex)
        {
            SonKullanilan = yedek;
            SonHata = ex.InnerException == null ? ex.Message : $"{ex.Message} ({ex.InnerException.Message})";
            try
            {
                File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "ai_hata.log"),
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {ex.GetType().Name}: {SonHata}{Environment.NewLine}");
            }
            catch (IOException)
            {
            }
            return await islem(yedek);
        }
    }
}
