using System.Net;
using System.Text.Json;

namespace TranslatorApp;

// MyMemory Translation API ile HTTP GET uzerinden iletisim kuran servis sinifi
public class CeviriServisi
{
    private const string ApiAdresi = "https://api.mymemory.translated.net/get";

    // Her istekte yeni HttpClient olusturmamak icin tek ornek kullanilir
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<string> CevirAsync(
        string metin,
        string kaynakDilKodu,
        string hedefDilKodu,
        CancellationToken iptalBelirteci = default)
    {
        string kodlanmisMetin = Uri.EscapeDataString(metin);
        string kodlanmisDilCifti = Uri.EscapeDataString($"{kaynakDilKodu}|{hedefDilKodu}");
        string istekAdresi = $"{ApiAdresi}?q={kodlanmisMetin}&langpair={kodlanmisDilCifti}";

        using HttpResponseMessage yanit = await _httpClient.GetAsync(istekAdresi, iptalBelirteci);

        if (yanit.StatusCode == HttpStatusCode.TooManyRequests)
        {
            throw new InvalidOperationException("API istek sınırı aşıldı (HTTP 429). Lütfen daha sonra tekrar deneyin.");
        }

        if ((int)yanit.StatusCode >= 500)
        {
            throw new InvalidOperationException($"Çeviri sunucusu geçici olarak yanıt vermiyor (HTTP {(int)yanit.StatusCode}).");
        }

        if (!yanit.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Çeviri isteği başarısız oldu (HTTP {(int)yanit.StatusCode}).");
        }

        string jsonIcerik = await yanit.Content.ReadAsStringAsync(iptalBelirteci);
        return JsonYanitiniCozumle(jsonIcerik);
    }

    // API'den donen JSON yanitini dogrular ve ceviri metnini cikarir
    public static string JsonYanitiniCozumle(string jsonIcerik)
    {
        if (string.IsNullOrWhiteSpace(jsonIcerik))
        {
            throw new InvalidOperationException("Çeviri servisinden boş yanıt alındı.");
        }

        JsonDocument belge;
        try
        {
            belge = JsonDocument.Parse(jsonIcerik);
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("Çeviri servisinden geçersiz JSON yanıtı alındı.");
        }

        using (belge)
        {
            JsonElement kok = belge.RootElement;

            if (kok.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException("Çeviri servisinden beklenmeyen bir yanıt alındı.");
            }

            // Kota doldu bayragi varsa basarili sayma
            if (kok.TryGetProperty("quotaFinished", out JsonElement kotaElementi) &&
                kotaElementi.ValueKind == JsonValueKind.True)
            {
                throw new InvalidOperationException("Günlük ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");
            }

            // JSON icindeki responseStatus alanini kontrol et
            int durumKodu = DurumKodunuOku(kok);
            string? detay = kok.TryGetProperty("responseDetails", out JsonElement detayElementi) &&
                            detayElementi.ValueKind == JsonValueKind.String
                ? detayElementi.GetString()
                : null;

            if (durumKodu == 429)
            {
                throw new InvalidOperationException("Günlük ücretsiz çeviri kotası aşıldı. Lütfen daha sonra tekrar deneyin.");
            }

            if (durumKodu != 200)
            {
                if (!string.IsNullOrWhiteSpace(detay) &&
                    detay.Contains("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Günlük ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");
                }

                string hataMesaji = string.IsNullOrWhiteSpace(detay)
                    ? $"Çeviri servisi hata döndürdü (Durum: {durumKodu})."
                    : $"Çeviri servisi hata döndürdü: {detay}";
                throw new InvalidOperationException(hataMesaji);
            }

            if (!kok.TryGetProperty("responseData", out JsonElement veriElementi) ||
                veriElementi.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException("Çeviri yanıtında beklenen veri alanı bulunamadı.");
            }

            if (!veriElementi.TryGetProperty("translatedText", out JsonElement ceviriElementi) ||
                ceviriElementi.ValueKind != JsonValueKind.String)
            {
                throw new InvalidOperationException("Çeviri metni yanıt içinde bulunamadı.");
            }

            string? hamCeviri = ceviriElementi.GetString();
            if (string.IsNullOrWhiteSpace(hamCeviri))
            {
                throw new InvalidOperationException("Çeviri servisinden boş çeviri sonucu döndü.");
            }

            // Servis HTTP 200 donse bile kota uyarisini ceviri gibi dondurebilir
            if (hamCeviri.Contains("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Günlük ücretsiz çeviri kotası doldu. Lütfen daha sonra tekrar deneyin.");
            }

            return WebUtility.HtmlDecode(hamCeviri).Trim();
        }
    }

    private static int DurumKodunuOku(JsonElement kok)
    {
        if (!kok.TryGetProperty("responseStatus", out JsonElement durumElementi))
        {
            return 0;
        }

        if (durumElementi.ValueKind == JsonValueKind.Number && durumElementi.TryGetInt32(out int sayi))
        {
            return sayi;
        }

        if (durumElementi.ValueKind == JsonValueKind.String &&
            int.TryParse(durumElementi.GetString(), out int metinSayi))
        {
            return metinSayi;
        }

        return 0;
    }
}
