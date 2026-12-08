namespace TranslatorApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    private TableLayoutPanel tblAnaDuzen = null!;
    private TableLayoutPanel tblUstBar = null!;
    private TableLayoutPanel tblMetinler = null!;
    private FlowLayoutPanel flpButonlar = null!;
    private GroupBox grpGecmis = null!;
    private TableLayoutPanel tblGecmis = null!;
    private FlowLayoutPanel flpGecmisButonlar = null!;

    private Label lblKaynakDil = null!;
    private ComboBox cmbKaynakDil = null!;
    private Button btnDilDegistir = null!;
    private Label lblHedefDil = null!;
    private ComboBox cmbHedefDil = null!;

    private Label lblKaynakMetin = null!;
    private Label lblCeviri = null!;
    private TextBox txtKaynakMetin = null!;
    private TextBox txtCeviri = null!;
    private Label lblKarakterSayisi = null!;
    private Label lblBilgi = null!;

    private Button btnCevir = null!;
    private Button btnIptal = null!;
    private Button btnTemizle = null!;
    private Button btnKopyala = null!;
    private ProgressBar progressBar1 = null!;

    private ListBox lstGecmis = null!;
    private Button btnGecmisiKaydet = null!;
    private Button btnGecmisiTemizle = null!;

    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblDurum = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tblAnaDuzen = new TableLayoutPanel();
        tblUstBar = new TableLayoutPanel();
        lblKaynakDil = new Label();
        cmbKaynakDil = new ComboBox();
        btnDilDegistir = new Button();
        lblHedefDil = new Label();
        cmbHedefDil = new ComboBox();
        tblMetinler = new TableLayoutPanel();
        lblKaynakMetin = new Label();
        lblCeviri = new Label();
        txtKaynakMetin = new TextBox();
        txtCeviri = new TextBox();
        lblKarakterSayisi = new Label();
        lblBilgi = new Label();
        flpButonlar = new FlowLayoutPanel();
        btnCevir = new Button();
        btnIptal = new Button();
        btnTemizle = new Button();
        btnKopyala = new Button();
        progressBar1 = new ProgressBar();
        grpGecmis = new GroupBox();
        tblGecmis = new TableLayoutPanel();
        lstGecmis = new ListBox();
        flpGecmisButonlar = new FlowLayoutPanel();
        btnGecmisiKaydet = new Button();
        btnGecmisiTemizle = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();

        tblAnaDuzen.SuspendLayout();
        tblUstBar.SuspendLayout();
        tblMetinler.SuspendLayout();
        flpButonlar.SuspendLayout();
        grpGecmis.SuspendLayout();
        tblGecmis.SuspendLayout();
        flpGecmisButonlar.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // tblAnaDuzen
        tblAnaDuzen.ColumnCount = 1;
        tblAnaDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblAnaDuzen.Controls.Add(tblUstBar, 0, 0);
        tblAnaDuzen.Controls.Add(tblMetinler, 0, 1);
        tblAnaDuzen.Controls.Add(flpButonlar, 0, 2);
        tblAnaDuzen.Controls.Add(grpGecmis, 0, 3);
        tblAnaDuzen.Dock = DockStyle.Fill;
        tblAnaDuzen.Name = "tblAnaDuzen";
        tblAnaDuzen.Padding = new Padding(10, 10, 10, 6);
        tblAnaDuzen.RowCount = 4;
        tblAnaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tblAnaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        tblAnaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tblAnaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        tblAnaDuzen.TabIndex = 0;

        // tblUstBar
        tblUstBar.ColumnCount = 5;
        tblUstBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblUstBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblUstBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tblUstBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblUstBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblUstBar.Controls.Add(lblKaynakDil, 0, 0);
        tblUstBar.Controls.Add(cmbKaynakDil, 1, 0);
        tblUstBar.Controls.Add(btnDilDegistir, 2, 0);
        tblUstBar.Controls.Add(lblHedefDil, 3, 0);
        tblUstBar.Controls.Add(cmbHedefDil, 4, 0);
        tblUstBar.Dock = DockStyle.Fill;
        tblUstBar.Name = "tblUstBar";
        tblUstBar.RowCount = 1;
        tblUstBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblUstBar.TabIndex = 0;

        // lblKaynakDil
        lblKaynakDil.Anchor = AnchorStyles.Left;
        lblKaynakDil.AutoSize = true;
        lblKaynakDil.Margin = new Padding(0, 0, 6, 0);
        lblKaynakDil.Name = "lblKaynakDil";
        lblKaynakDil.TabIndex = 0;
        lblKaynakDil.Text = "Kaynak Dil:";

        // cmbKaynakDil
        cmbKaynakDil.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynakDil.FormattingEnabled = true;
        cmbKaynakDil.Name = "cmbKaynakDil";
        cmbKaynakDil.TabIndex = 1;

        // btnDilDegistir
        btnDilDegistir.Anchor = AnchorStyles.None;
        btnDilDegistir.Name = "btnDilDegistir";
        btnDilDegistir.Size = new Size(112, 28);
        btnDilDegistir.TabIndex = 2;
        btnDilDegistir.Text = "Dilleri Değiştir";
        btnDilDegistir.UseVisualStyleBackColor = true;
        btnDilDegistir.Click += btnDilDegistir_Click;

        // lblHedefDil
        lblHedefDil.Anchor = AnchorStyles.Left;
        lblHedefDil.AutoSize = true;
        lblHedefDil.Margin = new Padding(6, 0, 6, 0);
        lblHedefDil.Name = "lblHedefDil";
        lblHedefDil.TabIndex = 3;
        lblHedefDil.Text = "Hedef Dil:";

        // cmbHedefDil
        cmbHedefDil.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedefDil.FormattingEnabled = true;
        cmbHedefDil.Name = "cmbHedefDil";
        cmbHedefDil.TabIndex = 4;

        // tblMetinler
        tblMetinler.ColumnCount = 2;
        tblMetinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMetinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMetinler.Controls.Add(lblKaynakMetin, 0, 0);
        tblMetinler.Controls.Add(lblCeviri, 1, 0);
        tblMetinler.Controls.Add(txtKaynakMetin, 0, 1);
        tblMetinler.Controls.Add(txtCeviri, 1, 1);
        tblMetinler.Controls.Add(lblKarakterSayisi, 0, 2);
        tblMetinler.Controls.Add(lblBilgi, 1, 2);
        tblMetinler.Dock = DockStyle.Fill;
        tblMetinler.Name = "tblMetinler";
        tblMetinler.RowCount = 3;
        tblMetinler.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tblMetinler.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMetinler.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tblMetinler.TabIndex = 1;

        // lblKaynakMetin
        lblKaynakMetin.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblKaynakMetin.AutoSize = true;
        lblKaynakMetin.Name = "lblKaynakMetin";
        lblKaynakMetin.TabIndex = 0;
        lblKaynakMetin.Text = "Kaynak Metin";

        // lblCeviri
        lblCeviri.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblCeviri.AutoSize = true;
        lblCeviri.Margin = new Padding(8, 0, 0, 0);
        lblCeviri.Name = "lblCeviri";
        lblCeviri.TabIndex = 1;
        lblCeviri.Text = "Çeviri Sonucu";

        // txtKaynakMetin
        txtKaynakMetin.Dock = DockStyle.Fill;
        txtKaynakMetin.Font = new Font("Segoe UI", 10F);
        txtKaynakMetin.Margin = new Padding(0, 3, 6, 3);
        txtKaynakMetin.Multiline = true;
        txtKaynakMetin.Name = "txtKaynakMetin";
        txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
        txtKaynakMetin.TabIndex = 2;
        txtKaynakMetin.TextChanged += txtKaynakMetin_TextChanged;

        // txtCeviri
        txtCeviri.Dock = DockStyle.Fill;
        txtCeviri.Font = new Font("Segoe UI", 10F);
        txtCeviri.Margin = new Padding(6, 3, 0, 3);
        txtCeviri.Multiline = true;
        txtCeviri.Name = "txtCeviri";
        txtCeviri.ReadOnly = true;
        txtCeviri.ScrollBars = ScrollBars.Vertical;
        txtCeviri.TabIndex = 3;

        // lblKarakterSayisi
        lblKarakterSayisi.Anchor = AnchorStyles.Left;
        lblKarakterSayisi.AutoSize = true;
        lblKarakterSayisi.Name = "lblKarakterSayisi";
        lblKarakterSayisi.TabIndex = 4;
        lblKarakterSayisi.Text = "0 / 500 bayt";

        // lblBilgi
        lblBilgi.Anchor = AnchorStyles.Right;
        lblBilgi.AutoSize = true;
        lblBilgi.ForeColor = SystemColors.GrayText;
        lblBilgi.Name = "lblBilgi";
        lblBilgi.TabIndex = 5;
        lblBilgi.Text = "Metinler çeviri için internet üzerinden gönderilir; hassas bilgi girmeyin.";

        // flpButonlar
        flpButonlar.Controls.Add(btnCevir);
        flpButonlar.Controls.Add(btnIptal);
        flpButonlar.Controls.Add(btnTemizle);
        flpButonlar.Controls.Add(btnKopyala);
        flpButonlar.Controls.Add(progressBar1);
        flpButonlar.Dock = DockStyle.Fill;
        flpButonlar.Name = "flpButonlar";
        flpButonlar.Padding = new Padding(0, 4, 0, 0);
        flpButonlar.TabIndex = 2;
        flpButonlar.WrapContents = false;

        // btnCevir
        btnCevir.Margin = new Padding(0, 3, 8, 3);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(100, 30);
        btnCevir.TabIndex = 0;
        btnCevir.Text = "Çevir";
        btnCevir.UseVisualStyleBackColor = true;
        btnCevir.Click += btnCevir_Click;

        // btnIptal
        btnIptal.Enabled = false;
        btnIptal.Margin = new Padding(0, 3, 8, 3);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(90, 30);
        btnIptal.TabIndex = 1;
        btnIptal.Text = "İptal";
        btnIptal.UseVisualStyleBackColor = true;
        btnIptal.Click += btnIptal_Click;

        // btnTemizle
        btnTemizle.Margin = new Padding(0, 3, 8, 3);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(95, 30);
        btnTemizle.TabIndex = 2;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;

        // btnKopyala
        btnKopyala.Margin = new Padding(0, 3, 14, 3);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(95, 30);
        btnKopyala.TabIndex = 3;
        btnKopyala.Text = "Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += btnKopyala_Click;

        // progressBar1
        progressBar1.Margin = new Padding(4, 6, 0, 3);
        progressBar1.Name = "progressBar1";
        progressBar1.Size = new Size(180, 22);
        progressBar1.Style = ProgressBarStyle.Blocks;
        progressBar1.TabIndex = 4;
        progressBar1.Visible = false;

        // grpGecmis
        grpGecmis.Controls.Add(tblGecmis);
        grpGecmis.Dock = DockStyle.Fill;
        grpGecmis.Margin = new Padding(0, 4, 0, 0);
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Padding = new Padding(8, 6, 8, 8);
        grpGecmis.TabIndex = 3;
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Çeviri Geçmişi";

        // tblGecmis
        tblGecmis.ColumnCount = 2;
        tblGecmis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblGecmis.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
        tblGecmis.Controls.Add(lstGecmis, 0, 0);
        tblGecmis.Controls.Add(flpGecmisButonlar, 1, 0);
        tblGecmis.Dock = DockStyle.Fill;
        tblGecmis.Name = "tblGecmis";
        tblGecmis.RowCount = 1;
        tblGecmis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblGecmis.TabIndex = 0;

        // lstGecmis
        lstGecmis.Dock = DockStyle.Fill;
        lstGecmis.FormattingEnabled = true;
        lstGecmis.HorizontalScrollbar = true;
        lstGecmis.ItemHeight = 15;
        lstGecmis.Margin = new Padding(0, 0, 8, 0);
        lstGecmis.Name = "lstGecmis";
        lstGecmis.TabIndex = 0;
        lstGecmis.SelectedIndexChanged += lstGecmis_SelectedIndexChanged;

        // flpGecmisButonlar
        flpGecmisButonlar.Controls.Add(btnGecmisiKaydet);
        flpGecmisButonlar.Controls.Add(btnGecmisiTemizle);
        flpGecmisButonlar.Dock = DockStyle.Fill;
        flpGecmisButonlar.FlowDirection = FlowDirection.TopDown;
        flpGecmisButonlar.Name = "flpGecmisButonlar";
        flpGecmisButonlar.TabIndex = 1;
        flpGecmisButonlar.WrapContents = false;

        // btnGecmisiKaydet
        btnGecmisiKaydet.Margin = new Padding(0, 0, 0, 6);
        btnGecmisiKaydet.Name = "btnGecmisiKaydet";
        btnGecmisiKaydet.Size = new Size(135, 30);
        btnGecmisiKaydet.TabIndex = 0;
        btnGecmisiKaydet.Text = "Geçmişi Kaydet";
        btnGecmisiKaydet.UseVisualStyleBackColor = true;
        btnGecmisiKaydet.Click += btnGecmisiKaydet_Click;

        // btnGecmisiTemizle
        btnGecmisiTemizle.Margin = new Padding(0, 0, 0, 6);
        btnGecmisiTemizle.Name = "btnGecmisiTemizle";
        btnGecmisiTemizle.Size = new Size(135, 30);
        btnGecmisiTemizle.TabIndex = 1;
        btnGecmisiTemizle.Text = "Geçmişi Temizle";
        btnGecmisiTemizle.UseVisualStyleBackColor = true;
        btnGecmisiTemizle.Click += btnGecmisiTemizle_Click;

        // statusStrip1
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.Location = new Point(0, 578);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(850, 22);
        statusStrip1.TabIndex = 1;
        statusStrip1.Text = "statusStrip1";

        // lblDurum
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(37, 17);
        lblDurum.Text = "Hazır.";

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(850, 600);
        Controls.Add(tblAnaDuzen);
        Controls.Add(statusStrip1);
        KeyPreview = true;
        MinimumSize = new Size(760, 540);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çok Dilli Sözlük ve Çeviri";
        FormClosing += Form1_FormClosing;
        KeyDown += Form1_KeyDown;

        tblAnaDuzen.ResumeLayout(false);
        tblUstBar.ResumeLayout(false);
        tblUstBar.PerformLayout();
        tblMetinler.ResumeLayout(false);
        tblMetinler.PerformLayout();
        flpButonlar.ResumeLayout(false);
        grpGecmis.ResumeLayout(false);
        tblGecmis.ResumeLayout(false);
        flpGecmisButonlar.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
