using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using KutuphaneSistemi.Models;

namespace KutuphaneSistemi.Services.Ai;

public class GeminiAiService : IAiService
{
    private static readonly HttpClient Http = new(new SocketsHttpHandler
    {
        ConnectTimeout = TimeSpan.FromSeconds(10),
        ConnectCallback = async (baglam, iptal) =>
        {
            var soket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            try
            {
                await soket.ConnectAsync(baglam.DnsEndPoint, iptal);
                return new NetworkStream(soket, ownsSocket: true);
            }
            catch
            {
                soket.Dispose();
                throw;
            }
        }
    })
    { Timeout = TimeSpan.FromSeconds(20) };

    private readonly string apiAnahtari;
    private readonly string modelAdi;

    public GeminiAiService(string apiAnahtari, string modelAdi)
    {
        this.apiAnahtari = apiAnahtari;
        this.modelAdi = modelAdi;
    }

    public string Ad => $"Gemini ({modelAdi})";

    public async Task<List<AiSonuc>> AraAsync(string sorgu, IReadOnlyList<Kitap> kitaplar, int adet = 5)
    {
        var istem = $"""
            Sen bir üniversite kütüphanesinin kitap arama asistanısın.
            Kullanıcının isteği: "{sorgu}"
            Aşağıdaki katalogdan isteğe en uygun en fazla {adet} kitabı seç.
            Sadece katalogdaki kitapları kullan, uygun kitap yoksa boş liste döndür.
            Her kitap için 0 ile 1 arasında uygunluk puanı ve Türkçe, tek cümlelik bir gerekçe yaz.
            Katalog:
            {KatalogJson(kitaplar)}
            """;
        return await SorAsync(istem, kitaplar);
    }

    public async Task<List<AiSonuc>> OnerAsync(Kisi uye, IReadOnlyList<Kitap> okuduklari, IReadOnlyList<Kitap> adaylar, int adet = 5)
    {
        var gecmis = okuduklari.Count == 0
            ? "Bu üyenin henüz ödünç geçmişi yok."
            : string.Join("\n", okuduklari.Select(k => $"- {k.Baslik} ({k.Yazar}, {k.Tur})"));

        var istem = $"""
            Sen bir üniversite kütüphanesinin kitap öneri asistanısın.
            Üye: {uye.UyeTipi}.
            Daha önce okudukları:
            {gecmis}
            Aşağıdaki katalogdan, okumadığı ve zevkine en uygun en fazla {adet} kitabı öner.
            Rafta olan kitapları (mevcut > 0) tercih et.
            Her kitap için 0 ile 1 arasında uygunluk puanı ve Türkçe, tek cümlelik, üyeye hitap eden bir gerekçe yaz.
            Katalog:
            {KatalogJson(adaylar)}
            """;
        return await SorAsync(istem, adaylar);
    }

    private static string HataMesaji(string metin)
    {
        try
        {
            using var belge = JsonDocument.Parse(metin);
            return belge.RootElement.GetProperty("error").GetProperty("message").GetString() ?? metin;
        }
        catch (Exception)
        {
            return metin.Length > 300 ? metin[..300] : metin;
        }
    }

    private static string KatalogJson(IEnumerable<Kitap> kitaplar) =>
        JsonSerializer.Serialize(kitaplar.Select(k => new
        {
            id = k.Id,
            baslik = k.Baslik,
            yazar = k.Yazar,
            tur = k.Tur,
            mevcut = k.Mevcut,
            ozet = k.Ozet.Length > 300 ? k.Ozet[..300] : k.Ozet
        }));

    private async Task<List<AiSonuc>> SorAsync(string istem, IReadOnlyList<Kitap> kitaplar)
    {
        var govde = new
        {
            contents = new[] { new { parts = new[] { new { text = istem } } } },
            generationConfig = new
            {
                temperature = 0.2,
                thinkingConfig = new { thinkingLevel = "low" },
                responseMimeType = "application/json",
                responseSchema = new
                {
                    type = "ARRAY",
                    items = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            id = new { type = "INTEGER" },
                            puan = new { type = "NUMBER" },
                            gerekce = new { type = "STRING" }
                        },
                        required = new[] { "id", "puan", "gerekce" }
                    }
                }
            }
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{modelAdi}:generateContent");
        istek.Headers.Add("x-goog-api-key", apiAnahtari);
        istek.Content = new StringContent(JsonSerializer.Serialize(govde), Encoding.UTF8, "application/json");

        using var yanit = await Http.SendAsync(istek);
        var metin = await yanit.Content.ReadAsStringAsync();
        if (!yanit.IsSuccessStatusCode)
            throw new InvalidOperationException($"Gemini isteği başarısız ({(int)yanit.StatusCode}): {HataMesaji(metin)}");

        using var belge = JsonDocument.Parse(metin);
        var cevap = belge.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "[]";

        using var liste = JsonDocument.Parse(cevap);
        var kitapSozluk = kitaplar.ToDictionary(k => k.Id);
        var sonuc = new List<AiSonuc>();
        foreach (var e in liste.RootElement.EnumerateArray())
        {
            var id = e.GetProperty("id").GetInt32();
            if (!kitapSozluk.TryGetValue(id, out var kitap) || sonuc.Any(s => s.Kitap.Id == id)) continue;
            sonuc.Add(new AiSonuc(kitap,
                Math.Clamp(e.GetProperty("puan").GetDouble(), 0, 1),
                e.GetProperty("gerekce").GetString() ?? ""));
        }
        return sonuc.OrderByDescending(s => s.Puan).ToList();
    }
}
