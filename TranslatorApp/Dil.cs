namespace TranslatorApp;

// Desteklenen dilleri temsil eden basit veri modeli
public class Dil
{
    public string Ad { get; set; }
    public string Kod { get; set; }

    public Dil(string ad, string kod)
    {
        Ad = ad;
        Kod = kod;
    }

    // ComboBox icinde dil adinin gorunmesini saglar
    public override string ToString()
    {
        return Ad;
    }
}
