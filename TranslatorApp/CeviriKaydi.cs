namespace TranslatorApp;

// Basarili ceviri kayitlarini saklamak icin basit veri modeli
public class CeviriKaydi
{
    public string KaynakDil { get; set; } = string.Empty;
    public string HedefDil { get; set; } = string.Empty;
    public string KaynakMetin { get; set; } = string.Empty;
    public string CevrilenMetin { get; set; } = string.Empty;
    public DateTime Tarih { get; set; } = DateTime.Now;

    public override string ToString()
    {
        string kisaKaynak = Kisalt(KaynakMetin, 35);
        string kisaCeviri = Kisalt(CevrilenMetin, 35);
        return $"[{Tarih:dd.MM.yyyy HH:mm}] {KaynakDil} -> {HedefDil} | {kisaKaynak} => {kisaCeviri}";
    }

    private static string Kisalt(string metin, int maksUzunluk)
    {
        string tekSatir = metin.Replace("\r\n", " ").Replace("\n", " ").Trim();
        if (tekSatir.Length <= maksUzunluk)
        {
            return tekSatir;
        }

        return tekSatir.Substring(0, maksUzunluk) + "...";
    }
}
