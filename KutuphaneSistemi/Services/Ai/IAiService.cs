using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Services.Ai;

public record AiSonuc(Kitap Kitap, double Puan, string Gerekce);

public interface IAiService
{
    string Ad { get; }

    Task<List<AiSonuc>> AraAsync(string sorgu, IReadOnlyList<Kitap> kitaplar, int adet = 5);

    Task<List<AiSonuc>> OnerAsync(Kisi uye, IReadOnlyList<Kitap> okuduklari, IReadOnlyList<Kitap> adaylar, int adet = 5);
}
