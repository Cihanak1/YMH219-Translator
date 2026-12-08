namespace TranslatorApp;

public partial class Form1 : Form
{
    private readonly List<Dil> _diller = new()
    {
        new Dil("Türkçe", "tr"),
        new Dil("İngilizce", "en"),
        new Dil("Almanca", "de"),
        new Dil("Fransızca", "fr"),
        new Dil("İspanyolca", "es"),
        new Dil("İtalyanca", "it"),
        new Dil("Rusça", "ru"),
        new Dil("Arapça", "ar")
    };

    public Form1()
    {
        InitializeComponent();
        DilleriYukle();
    }

    private void DilleriYukle()
    {
        cmbKaynakDil.Items.Clear();
        cmbHedefDil.Items.Clear();

        // Her iki ComboBox icin bagimsiz secim saglamak amaciyla ogeleri ayri ekliyoruz
        foreach (Dil dil in _diller)
        {
            cmbKaynakDil.Items.Add(dil);
            cmbHedefDil.Items.Add(dil);
        }

        // Varsayilan: Turkce -> Ingilizce
        DilSec(cmbKaynakDil, "tr");
        DilSec(cmbHedefDil, "en");
    }

    private void DilSec(ComboBox comboBox, string dilKodu)
    {
        for (int i = 0; i < comboBox.Items.Count; i++)
        {
            if (comboBox.Items[i] is Dil dil && dil.Kod == dilKodu)
            {
                comboBox.SelectedIndex = i;
                return;
            }
        }
    }

    private void btnDilDegistir_Click(object? sender, EventArgs e)
    {
        if (cmbKaynakDil.SelectedItem is not Dil kaynak || cmbHedefDil.SelectedItem is not Dil hedef)
        {
            return;
        }

        string eskiKaynakKod = kaynak.Kod;
        string eskiHedefKod = hedef.Kod;

        DilSec(cmbKaynakDil, eskiHedefKod);
        DilSec(cmbHedefDil, eskiKaynakKod);
    }
}
