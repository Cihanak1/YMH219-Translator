using System.Net.NetworkInformation;
using System.Text;

namespace TranslatorApp;

public partial class Form1 : Form
{
    private const int MaksimumUtf8Bayt = 500;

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
        BaytSayisiniGuncelle();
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

    private void txtKaynakMetin_TextChanged(object? sender, EventArgs e)
    {
        BaytSayisiniGuncelle();
    }

    private void BaytSayisiniGuncelle()
    {
        int baytSayisi = Encoding.UTF8.GetByteCount(txtKaynakMetin.Text);
        lblKarakterSayisi.Text = $"{baytSayisi} / {MaksimumUtf8Bayt} bayt";
        lblKarakterSayisi.ForeColor = baytSayisi > MaksimumUtf8Bayt
            ? Color.Firebrick
            : SystemColors.ControlText;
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
            MessageBox.Show(
                "Lütfen kaynak ve hedef dili seçin.",
                "Dil Seçimi Gerekli",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (kaynakDil.Kod == hedefDil.Kod)
        {
            MessageBox.Show(
                "Kaynak dil ve hedef dil aynı olamaz. Lütfen farklı diller seçin.",
                "Geçersiz Dil Seçimi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        string kaynakMetin = txtKaynakMetin.Text.Trim();
        if (string.IsNullOrWhiteSpace(kaynakMetin))
        {
            MessageBox.Show(
                "Lütfen çevrilecek bir metin girin.",
                "Boş Metin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtKaynakMetin.Focus();
            return;
        }

        int baytSayisi = Encoding.UTF8.GetByteCount(kaynakMetin);
        if (baytSayisi > MaksimumUtf8Bayt)
        {
            MessageBox.Show(
                $"Girilen metin {baytSayisi} UTF-8 bayt uzunluğunda. API tek istekte en fazla {MaksimumUtf8Bayt} bayt kabul eder. Lütfen metni kısaltın.",
                "Metin Sınırı Aşıldı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!NetworkInterface.GetIsNetworkAvailable())
        {
            lblDurum.Text = "İnternet bağlantısı bulunamadı.";
            MessageBox.Show(
                "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.",
                "Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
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
        catch (HttpRequestException)
        {
            lblDurum.Text = "Bağlantı hatası oluştu.";
            MessageBox.Show(
                "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.",
                "Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (TaskCanceledException)
        {
            lblDurum.Text = "Çeviri isteği zaman aşımına uğradı.";
            MessageBox.Show(
                "Çeviri servisi zamanında yanıt vermedi. Lütfen tekrar deneyin.",
                "Zaman Aşımı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            lblDurum.Text = "Çeviri tamamlanamadı.";
            MessageBox.Show(
                ex.Message,
                "Çeviri Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception)
        {
            lblDurum.Text = "Beklenmeyen bir hata oluştu.";
            MessageBox.Show(
                "Çeviri sırasında beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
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
