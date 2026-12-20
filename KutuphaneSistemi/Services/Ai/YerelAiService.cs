using System.Globalization;
using System.Text;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Services.Ai;

public class YerelAiService : IAiService
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private static readonly HashSet<string> DurakKelimeler = new()
    {
        "ve", "ile", "bir", "bu", "şu", "da", "de", "ki", "mi", "mı", "mu", "mü", "için", "gibi", "çok", "daha",
        "en", "olan", "olarak", "ama", "fakat", "veya", "ya", "her", "hem", "ne", "nasıl", "kitap", "kitabı",
        "kitaplar", "bana", "beni", "istiyorum", "öner", "önerir", "misin", "lütfen", "hakkında", "konulu",
        "temalı", "tarzı", "tarzında", "türünde", "şey", "olsun", "okumak", "okuyabileceğim"
    };

    private readonly Func<IReadOnlyDictionary<int, int>>? oduncSayilari;

    public YerelAiService(Func<IReadOnlyDictionary<int, int>>? oduncSayilari = null)
    {
        this.oduncSayilari = oduncSayilari;
    }

    public string Ad => "Yerel model (TF-IDF)";

    public Task<List<AiSonuc>> AraAsync(string sorgu, IReadOnlyList<Kitap> kitaplar, int adet = 5)
    {
        var model = new Model(kitaplar);
        var sorguVektoru = model.Vektor(Kokler(sorgu));

        var sonuc = kitaplar
            .Select(k => (Kitap: k, Puan: Kosinus(sorguVektoru, model.KitapVektoru(k))))
            .Where(x => x.Puan > 0)
            .OrderByDescending(x => x.Puan)
            .ThenByDescending(x => x.Kitap.Mevcut)
            .Take(adet)
            .Select(x => new AiSonuc(x.Kitap, x.Puan, OrtakKelimeler(sorgu, x.Kitap)))
            .ToList();

        return Task.FromResult(sonuc);
    }

    public Task<List<AiSonuc>> OnerAsync(Kisi uye, IReadOnlyList<Kitap> okuduklari, IReadOnlyList<Kitap> adaylar, int adet = 5)
    {
        if (okuduklari.Count == 0)
        {
            var sayilar = oduncSayilari?.Invoke() ?? new Dictionary<int, int>();
            var populer = adaylar
                .Where(k => k.OduncVerilebilir)
                .Select(k => (Kitap: k, Sayi: sayilar.GetValueOrDefault(k.Id)))
                .OrderByDescending(x => x.Sayi)
                .ThenBy(x => x.Kitap.Baslik)
                .Take(adet)
                .Select(x => new AiSonuc(x.Kitap, x.Sayi, x.Sayi > 0
                    ? $"Henüz ödünç geçmişi yok; bu kitap {x.Sayi} kez ödünç alındı, en çok ilgi görenlerden."
                    : "Henüz ödünç geçmişi yok; raftaki kitaplardan."))
                .ToList();
            return Task.FromResult(populer);
        }

        var tumu = okuduklari.Concat(adaylar).DistinctBy(k => k.Id).ToList();
        var model = new Model(tumu);
        var okunanIdler = okuduklari.Select(k => k.Id).ToHashSet();
        var turler = okuduklari.Select(k => k.Tur).Where(t => t.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var yazarlar = okuduklari.Select(k => k.Yazar).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var sonuc = adaylar
            .Where(k => !okunanIdler.Contains(k.Id))
            .Select(k =>
            {
                var enYakin = okuduklari
                    .Select(o => (Okunan: o, Benzerlik: Kosinus(model.KitapVektoru(o), model.KitapVektoru(k))))
                    .OrderByDescending(x => x.Benzerlik)
                    .First();

                var puan = okuduklari.Average(o => Kosinus(model.KitapVektoru(o), model.KitapVektoru(k)))
                           + (turler.Contains(k.Tur) ? 0.25 : 0)
                           + (yazarlar.Contains(k.Yazar) ? 0.35 : 0)
                           + (k.OduncVerilebilir ? 0.05 : 0);

                var gerekce = yazarlar.Contains(k.Yazar)
                    ? $"Daha önce okuduğun {k.Yazar} kitaplarından."
                    : turler.Contains(k.Tur)
                        ? $"Sevdiğin {k.Tur} türünde; en çok \"{enYakin.Okunan.Baslik}\" kitabına benziyor."
                        : $"\"{enYakin.Okunan.Baslik}\" ile ortak temaları var.";

                return new AiSonuc(k, puan, gerekce);
            })
            .Where(x => x.Puan > 0)
            .OrderByDescending(x => x.Puan)
            .Take(adet)
            .ToList();

        return Task.FromResult(sonuc);
    }

    private static string OrtakKelimeler(string sorgu, Kitap k)
    {
        var sorguKokleri = Kokler(sorgu).ToHashSet();
        var ortak = Kelimeler(BelgeMetni(k))
            .Where(w => sorguKokleri.Contains(Kok(w)))
            .Distinct()
            .Take(4)
            .ToList();
        return ortak.Count == 0 ? "Anlamca yakın bulundu." : $"Eşleşen kavramlar: {string.Join(", ", ortak)}";
    }

    private static string BelgeMetni(Kitap k) => $"{k.Baslik} {k.Yazar} {k.Tur} {k.Tur} {k.Ozet}";

    private static IEnumerable<string> Kelimeler(string metin)
    {
        var sb = new StringBuilder();
        foreach (var c in metin.ToLower(Tr))
            sb.Append(char.IsLetterOrDigit(c) ? c : ' ');
        return sb.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length >= 3 && !DurakKelimeler.Contains(w));
    }

    private static string Kok(string kelime) => kelime.Length <= 5 ? kelime : kelime[..5];

    private static List<string> Kokler(string metin) => Kelimeler(metin).Select(Kok).ToList();

    private static double Kosinus(Dictionary<string, double> a, Dictionary<string, double> b)
    {
        if (a.Count == 0 || b.Count == 0) return 0;
        var (kucuk, buyuk) = a.Count < b.Count ? (a, b) : (b, a);
        var carpim = kucuk.Sum(x => buyuk.TryGetValue(x.Key, out var v) ? x.Value * v : 0);
        var normA = Math.Sqrt(a.Values.Sum(v => v * v));
        var normB = Math.Sqrt(b.Values.Sum(v => v * v));
        return normA == 0 || normB == 0 ? 0 : carpim / (normA * normB);
    }

    private class Model
    {
        private readonly Dictionary<string, double> idf = new();
        private readonly Dictionary<int, Dictionary<string, double>> onbellek = new();

        public Model(IReadOnlyList<Kitap> kitaplar)
        {
            var belgeSayisi = Math.Max(1, kitaplar.Count);
            var gecenBelge = new Dictionary<string, int>();
            foreach (var k in kitaplar)
                foreach (var kok in Kokler(BelgeMetni(k)).Distinct())
                    gecenBelge[kok] = gecenBelge.GetValueOrDefault(kok) + 1;

            foreach (var (kok, sayi) in gecenBelge)
                idf[kok] = Math.Log((1.0 + belgeSayisi) / (1.0 + sayi)) + 1.0;
        }

        public Dictionary<string, double> Vektor(List<string> kokler)
        {
            var v = new Dictionary<string, double>();
            foreach (var g in kokler.GroupBy(x => x))
                if (idf.TryGetValue(g.Key, out var w))
                    v[g.Key] = (1 + Math.Log(g.Count())) * w;
            return v;
        }

        public Dictionary<string, double> KitapVektoru(Kitap k)
        {
            if (!onbellek.TryGetValue(k.Id, out var v))
            {
                v = Vektor(Kokler(BelgeMetni(k)));
                onbellek[k.Id] = v;
            }
            return v;
        }
    }
}
