using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;

namespace TranslatorApp;

public partial class Form1 : Form
{
    private const int MaksimumUtf8Bayt = 500;

    private readonly CeviriServisi _ceviriServisi = new();
    private readonly List<CeviriKaydi> _gecmis = new();
    private readonly string _gecmisDosyaYolu;
    private CancellationTokenSource? _iptalKaynagi;
    private bool _ceviriDevamEdiyor;
    private bool _bozukGecmisDosyasiVar;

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

        string uygulamaKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TranslatorApp");
        _gecmisDosyaYolu = Path.Combine(uygulamaKlasoru, "gecmis.json");

        DilleriYukle();
        BaytSayisiniGuncelle();
        GecmisiYukle();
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

    private void DilSec(ComboBox comboBox, string dilKoduVeyaAdi)
    {
        for (int i = 0; i < comboBox.Items.Count; i++)
        {
            if (comboBox.Items[i] is Dil dil &&
                (dil.Kod.Equals(dilKoduVeyaAdi, StringComparison.OrdinalIgnoreCase) ||
                 dil.Ad.Equals(dilKoduVeyaAdi, StringComparison.OrdinalIgnoreCase)))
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
        if (_ceviriDevamEdiyor)
        {
            return;
        }

        if (cmbKaynakDil.SelectedItem is not Dil kaynak || cmbHedefDil.SelectedItem is not Dil hedef)
        {
            return;
        }

        string eskiKaynakKod = kaynak.Kod;
        string eskiHedefKod = hedef.Kod;

        DilSec(cmbKaynakDil, eskiHedefKod);
        DilSec(cmbHedefDil, eskiKaynakKod);

        // Mevcut basarili bir ceviri varsa yeni kaynak metin olarak aktar
        if (!string.IsNullOrWhiteSpace(txtCeviri.Text))
        {
            txtKaynakMetin.Text = txtCeviri.Text;
            txtCeviri.Clear();
            lblDurum.Text = "Diller değiştirildi.";
        }
    }

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        await CeviriyiBaslatAsync();
    }

    private async Task CeviriyiBaslatAsync()
    {
        if (_ceviriDevamEdiyor)
        {
            return;
        }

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

        _ceviriDevamEdiyor = true;
        _iptalKaynagi = new CancellationTokenSource();
        CeviriDurumunuAyarla(true);

        try
        {
            string sonuc = await _ceviriServisi.CevirAsync(
                kaynakMetin,
                kaynakDil.Kod,
                hedefDil.Kod,
                _iptalKaynagi.Token);

            txtCeviri.Text = sonuc;
            GecmiseEkle(new CeviriKaydi
            {
                KaynakDil = kaynakDil.Ad,
                HedefDil = hedefDil.Ad,
                KaynakMetin = kaynakMetin,
                CevrilenMetin = sonuc,
                Tarih = DateTime.Now
            });

            lblDurum.Text = "Çeviri tamamlandı.";
        }
        catch (OperationCanceledException)
        {
            // Kullanici iptali ile zaman asimini ayir
            if (_iptalKaynagi != null && _iptalKaynagi.IsCancellationRequested)
            {
                lblDurum.Text = "Çeviri iptal edildi.";
            }
            else
            {
                lblDurum.Text = "Çeviri isteği zaman aşımına uğradı.";
                MessageBox.Show(
                    "Çeviri servisi zamanında yanıt vermedi. Lütfen tekrar deneyin.",
                    "Zaman Aşımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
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
            _iptalKaynagi?.Dispose();
            _iptalKaynagi = null;
            _ceviriDevamEdiyor = false;

            if (!IsDisposed && !Disposing)
            {
                CeviriDurumunuAyarla(false);
            }
        }
    }

    private void GecmiseEkle(CeviriKaydi kayit)
    {
        _gecmis.Insert(0, kayit);
        lstGecmis.Items.Insert(0, kayit);
    }

    private void lstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_ceviriDevamEdiyor)
        {
            return;
        }

        if (lstGecmis.SelectedItem is not CeviriKaydi kayit)
        {
            return;
        }

        // Gecmis secimi yeni API istegi gondermez, kayitli bilgileri geri yukler
        DilSec(cmbKaynakDil, kayit.KaynakDil);
        DilSec(cmbHedefDil, kayit.HedefDil);
        txtKaynakMetin.Text = kayit.KaynakMetin;
        txtCeviri.Text = kayit.CevrilenMetin;
        lblDurum.Text = "Geçmiş kaydı yüklendi.";
    }

    private void btnGecmisiKaydet_Click(object? sender, EventArgs e)
    {
        if (_bozukGecmisDosyasiVar)
        {
            DialogResult onay = MessageBox.Show(
                "Mevcut yerel geçmiş dosyası bozuk olduğu için yüklenememişti. Üzerine mevcut geçmişi kaydetmek istiyor musunuz?",
                "Bozuk Geçmiş Dosyası",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes)
            {
                return;
            }
        }

        try
        {
            string? klasor = Path.GetDirectoryName(_gecmisDosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            JsonSerializerOptions ayarlar = new() { WriteIndented = true };
            string json = JsonSerializer.Serialize(_gecmis, ayarlar);
            File.WriteAllText(_gecmisDosyaYolu, json, Encoding.UTF8);

            _bozukGecmisDosyasiVar = false;
            lblDurum.Text = "Çeviri geçmişi yerel dosyaya kaydedildi.";
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Çeviri geçmişi dosyaya kaydedilemedi.",
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnGecmisiTemizle_Click(object? sender, EventArgs e)
    {
        DialogResult onay = MessageBox.Show(
            "Tüm çeviri geçmişini ve kaydedilmiş yerel geçmiş dosyasını temizlemek istiyor musunuz?",
            "Geçmişi Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        _gecmis.Clear();
        lstGecmis.Items.Clear();

        try
        {
            if (File.Exists(_gecmisDosyaYolu))
            {
                File.Delete(_gecmisDosyaYolu);
            }

            _bozukGecmisDosyasiVar = false;
            lblDurum.Text = "Çeviri geçmişi temizlendi.";
        }
        catch (Exception)
        {
            MessageBox.Show(
                "Ekrandaki geçmiş temizlendi ancak yerel geçmiş dosyası silinemedi.",
                "Dosya Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void GecmisiYukle()
    {
        if (!File.Exists(_gecmisDosyaYolu))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(_gecmisDosyaYolu, Encoding.UTF8);
            List<CeviriKaydi>? yuklenenler = JsonSerializer.Deserialize<List<CeviriKaydi>>(json);

            if (yuklenenler == null)
            {
                _bozukGecmisDosyasiVar = true;
                lblDurum.Text = "Geçmiş dosyası okunamadı.";
                return;
            }

            _gecmis.Clear();
            lstGecmis.Items.Clear();

            foreach (CeviriKaydi kayit in yuklenenler)
            {
                _gecmis.Add(kayit);
                lstGecmis.Items.Add(kayit);
            }

            if (_gecmis.Count > 0)
            {
                lblDurum.Text = $"{_gecmis.Count} geçmiş kaydı yüklendi.";
            }
        }
        catch (Exception)
        {
            // Bozuk gecmis dosyasi uygulamayi cokertmez ve sessizce ezilmez
            _bozukGecmisDosyasiVar = true;
            lblDurum.Text = "Yerel geçmiş dosyası bozuk olduğu için yüklenemedi.";
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        if (_iptalKaynagi != null && !_iptalKaynagi.IsCancellationRequested)
        {
            btnIptal.Enabled = false;
            lblDurum.Text = "Çeviri iptal ediliyor...";
            _iptalKaynagi.Cancel();
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        if (_ceviriDevamEdiyor)
        {
            return;
        }

        txtKaynakMetin.Clear();
        txtCeviri.Clear();
        lblDurum.Text = "Hazır.";
        txtKaynakMetin.Focus();
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCeviri.Text))
        {
            MessageBox.Show(
                "Kopyalanacak bir çeviri sonucu bulunmuyor.",
                "Boş Çeviri",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        Clipboard.SetText(txtCeviri.Text);
        lblDurum.Text = "Çeviri panoya kopyalandı.";
    }

    private async void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            await CeviriyiBaslatAsync();
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // Form kapanirken devam eden istegi guvenle iptal et
        if (_iptalKaynagi != null && !_iptalKaynagi.IsCancellationRequested)
        {
            _iptalKaynagi.Cancel();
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
