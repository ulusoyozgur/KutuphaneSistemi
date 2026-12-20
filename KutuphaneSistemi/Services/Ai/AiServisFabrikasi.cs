using System.IO;
using System.Text.Json;
using KutuphaneSistemi.Data;

namespace KutuphaneSistemi.Services.Ai;

public static class AiServisFabrikasi
{
    public const string AyarDosyasi = "ai_ayarlari.json";
    private const string VarsayilanModel = "gemini-3.8-flash";

    public record Ayarlar(string? ApiAnahtari, string? Model);

    public static IAiService Olustur()
    {
        var yerel = new YerelAiService(() => new OduncRepository().KitapOduncSayilari());
        var (anahtar, model) = AyarlariOku();
        return string.IsNullOrWhiteSpace(anahtar)
            ? yerel
            : new HibritAiService(new GeminiAiService(anahtar, model), yerel);
    }

    private static (string? Anahtar, string Model) AyarlariOku()
    {
        var anahtar = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        var model = VarsayilanModel;

        var yol = Path.Combine(AppContext.BaseDirectory, AyarDosyasi);
        if (File.Exists(yol))
        {
            try
            {
                var ayar = JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(yol),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (!string.IsNullOrWhiteSpace(ayar?.ApiAnahtari)) anahtar = ayar.ApiAnahtari;
                if (!string.IsNullOrWhiteSpace(ayar?.Model)) model = ayar.Model;
            }
            catch (JsonException)
            {
            }
        }
        return (anahtar, model);
    }
}
