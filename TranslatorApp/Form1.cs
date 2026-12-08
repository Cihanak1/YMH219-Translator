namespace TranslatorApp;

public partial class Form1 : Form
{
    private readonly CeviriServisi _ceviriServisi = new();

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

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        if (cmbKaynakDil.SelectedItem is not Dil kaynakDil || cmbHedefDil.SelectedItem is not Dil hedefDil)
        {
            return;
        }

        string kaynakMetin = txtKaynakMetin.Text.Trim();
        if (string.IsNullOrWhiteSpace(kaynakMetin))
        {
            return;
        }

        CeviriDurumunuAyarla(true);

        try
        {
            string sonuc = await _ceviriServisi.CevirAsync(
                kaynakMetin,
                kaynakDil.Kod,
                hedefDil.Kod,
                CancellationToken.None);

            txtCeviri.Text = sonuc;
            lblDurum.Text = "Çeviri tamamlandı.";
        }
        catch (Exception ex)
        {
            lblDurum.Text = "Çeviri sırasında hata oluştu.";
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            CeviriDurumunuAyarla(false);
        }
    }

    private void CeviriDurumunuAyarla(bool ceviriYapiliyor)
    {
        btnCevir.Enabled = !ceviriYapiliyor;
        btnIptal.Enabled = ceviriYapiliyor;
        cmbKaynakDil.Enabled = !ceviriYapiliyor;
        cmbHedefDil.Enabled = !ceviriYapiliyor;
        btnDilDegistir.Enabled = !ceviriYapiliyor;
        btnTemizle.Enabled = !ceviriYapiliyor;
        txtKaynakMetin.ReadOnly = ceviriYapiliyor;

        progressBar1.Visible = ceviriYapiliyor;
        progressBar1.Style = ceviriYapiliyor ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;

        if (ceviriYapiliyor)
        {
            lblDurum.Text = "Çeviri yapılıyor...";
        }
    }
}
