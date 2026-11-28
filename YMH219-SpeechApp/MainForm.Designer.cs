#nullable enable
using System.Drawing;
using System.Windows.Forms;
using YMH219_SpeechApp.UI;

namespace YMH219_SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private StudioHeaderBar headerBar = null!;
    private StudioFooterBar footerBar = null!;
    private Panel pnlWorkspace = null!;
    private SplitContainer splitAna = null!;

    // Left TTS Card
    private StudioCard cardTts = null!;
    private Label lblTtsBaslik = null!;
    private StudioWaveMeter waveTts = null!;
    private Label lblSesSecim = null!;
    private ComboBox cmbSesler = null!;
    private Label lblHiz = null!;
    private StudioSlider sldHiz = null!;
    private Label lblSesSeviyesi = null!;
    private StudioSlider sldSesSeviyesi = null!;
    private StudioRichBox rtbTtsMetin = null!;
    private Panel pnlTtsButonlar = null!;
    private StudioButton btnTtsBaslat = null!;
    private StudioButton btnTtsDuraklat = null!;
    private StudioButton btnTtsDurdur = null!;
    private StudioButton btnTtsYukle = null!;
    private StudioButton btnTtsTemizle = null!;

    // Right STT Card
    private StudioCard cardStt = null!;
    private Label lblSttBaslik = null!;
    private StudioWaveMeter waveStt = null!;
    private Label lblTanimaDili = null!;
    private ComboBox cmbTanimaDili = null!;
    private Panel pnlSttButonlar = null!;
    private StudioButton btnSttBaslat = null!;
    private StudioButton btnSttDurdur = null!;
    private StudioButton btnSttTemizle = null!;
    private StudioButton btnSttKaydet = null!;
    private StudioRichBox rtbSttSonuc = null!;
    private Label lblGecmisBaslik = null!;
    private ListBox lstTanimaGecmisi = null!;

    private void InitializeComponent()
    {
        headerBar = new StudioHeaderBar();
        footerBar = new StudioFooterBar();
        pnlWorkspace = new Panel();
        splitAna = new SplitContainer();

        cardTts = new StudioCard();
        lblTtsBaslik = new Label();
        waveTts = new StudioWaveMeter();
        lblSesSecim = new Label();
        cmbSesler = new ComboBox();
        lblHiz = new Label();
        sldHiz = new StudioSlider();
        lblSesSeviyesi = new Label();
        sldSesSeviyesi = new StudioSlider();
        rtbTtsMetin = new StudioRichBox();
        pnlTtsButonlar = new Panel();
        btnTtsBaslat = new StudioButton();
        btnTtsDuraklat = new StudioButton();
        btnTtsDurdur = new StudioButton();
        btnTtsYukle = new StudioButton();
        btnTtsTemizle = new StudioButton();

        cardStt = new StudioCard();
        lblSttBaslik = new Label();
        waveStt = new StudioWaveMeter();
        lblTanimaDili = new Label();
        cmbTanimaDili = new ComboBox();
        pnlSttButonlar = new Panel();
        btnSttBaslat = new StudioButton();
        btnSttDurdur = new StudioButton();
        btnSttTemizle = new StudioButton();
        btnSttKaydet = new StudioButton();
        rtbSttSonuc = new StudioRichBox();
        lblGecmisBaslik = new Label();
        lstTanimaGecmisi = new ListBox();

        pnlWorkspace.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardTts.SuspendLayout();
        pnlTtsButonlar.SuspendLayout();
        cardStt.SuspendLayout();
        pnlSttButonlar.SuspendLayout();
        SuspendLayout();

        // Hero Header
        headerBar.IconKind = StudioIconKind.Voice;
        headerBar.IconAccent = StudioTheme.Violet;
        headerBar.Title = "Voice & Speech Studio";
        headerBar.Subtitle = "Çift Yönlü Text-to-Speech Sentezi ve Mikrofon Speech-to-Text Dikte";
        headerBar.BadgeText = "Aktif İşlem: Boşta";

        // Workspace
        pnlWorkspace.Dock = DockStyle.Fill;
        pnlWorkspace.BackColor = StudioTheme.AppCanvas;
        pnlWorkspace.Padding = new Padding(18, 14, 18, 14);
        pnlWorkspace.Controls.Add(splitAna);

        splitAna.Dock = DockStyle.Fill;
        splitAna.BackColor = StudioTheme.AppCanvas;
        splitAna.SplitterDistance = 540;
        splitAna.SplitterWidth = 14;
        splitAna.Panel1.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel2.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel1.Controls.Add(cardTts);
        splitAna.Panel2.Controls.Add(cardStt);

        // TTS Card (Left)
        cardTts.Dock = DockStyle.Fill;
        cardTts.Padding = new Padding(16);
        cardTts.Controls.AddRange(new Control[]
        {
            lblTtsBaslik, waveTts, lblSesSecim, cmbSesler, lblHiz, sldHiz, lblSesSeviyesi, sldSesSeviyesi, rtbTtsMetin, pnlTtsButonlar
        });
        cardTts.Resize += (_, _) =>
        {
            int w = Math.Max(300, cardTts.ClientSize.Width - 32);
            waveTts.Left = 16 + w - waveTts.Width;
            cmbSesler.Width = Math.Max(140, w - 104);
            int sliderW = Math.Max(80, (w - 208) / 2);
            sldHiz.Width = sliderW;
            lblSesSeviyesi.Left = sldHiz.Right + 14;
            sldSesSeviyesi.Left = lblSesSeviyesi.Right + 6;
            sldSesSeviyesi.Width = Math.Max(80, 16 + w - sldSesSeviyesi.Left);
            rtbTtsMetin.Width = w;
            rtbTtsMetin.Height = Math.Max(120, pnlTtsButonlar.Top - rtbTtsMetin.Top - 8);
            pnlTtsButonlar.BringToFront();
        };

        lblTtsBaslik.Location = new Point(16, 16);
        lblTtsBaslik.Size = new Size(320, 26);
        lblTtsBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTtsBaslik.ForeColor = StudioTheme.TextPrimary;
        lblTtsBaslik.Text = "Text-to-Speech (Metinden Sese)";

        waveTts.Location = new Point(360, 16);
        waveTts.Size = new Size(140, 24);
        waveTts.WaveColor = StudioTheme.RoyalBlue;

        lblSesSecim.Location = new Point(16, 54);
        lblSesSecim.Size = new Size(96, 22);
        lblSesSecim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSesSecim.ForeColor = StudioTheme.TextSecondary;
        lblSesSecim.Text = "Ses Seçimi";

        cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSesler.Location = new Point(116, 50);
        cmbSesler.Size = new Size(384, 28);
        cmbSesler.Font = new Font("Segoe UI", 9.5F);

        lblHiz.Location = new Point(16, 92);
        lblHiz.Size = new Size(88, 22);
        lblHiz.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHiz.ForeColor = StudioTheme.TextSecondary;
        lblHiz.Text = "Hız: 0";

        sldHiz.Location = new Point(106, 89);
        sldHiz.Size = new Size(134, 28);
        sldHiz.Minimum = -10;
        sldHiz.Maximum = 10;
        sldHiz.Value = 0;
        sldHiz.FillColor = StudioTheme.RoyalBlue;
        sldHiz.ValueChanged += (_, _) => lblHiz.Text = $"Hız: {sldHiz.Value}";

        lblSesSeviyesi.Location = new Point(252, 92);
        lblSesSeviyesi.Size = new Size(82, 22);
        lblSesSeviyesi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSesSeviyesi.ForeColor = StudioTheme.TextSecondary;
        lblSesSeviyesi.Text = "Ses: %100";

        sldSesSeviyesi.Location = new Point(340, 89);
        sldSesSeviyesi.Size = new Size(160, 28);
        sldSesSeviyesi.Minimum = 0;
        sldSesSeviyesi.Maximum = 100;
        sldSesSeviyesi.Value = 100;
        sldSesSeviyesi.FillColor = StudioTheme.Violet;
        sldSesSeviyesi.ValueChanged += (_, _) => lblSesSeviyesi.Text = $"Ses: %{sldSesSeviyesi.Value}";

        rtbTtsMetin.Location = new Point(16, 130);
        rtbTtsMetin.Size = new Size(484, 370);
        rtbTtsMetin.Inner.Text = "Merhaba, bu uygulama Nesne Tabanlı Programlama dersi için geliştirilmiş Text-to-Speech ve Speech-to-Text aracıdır.";

        pnlTtsButonlar.Dock = DockStyle.Bottom;
        pnlTtsButonlar.BackColor = StudioTheme.CardSurface;
        pnlTtsButonlar.Height = 48;
        pnlTtsButonlar.Padding = new Padding(0, 10, 0, 0);
        pnlTtsButonlar.Controls.AddRange(new Control[]
        {
            btnTtsBaslat, btnTtsDuraklat, btnTtsDurdur, btnTtsYukle, btnTtsTemizle
        });

        btnTtsBaslat.Variant = StudioButtonVariant.Primary;
        btnTtsBaslat.Glyph = StudioGlyph.Play;
        btnTtsBaslat.Location = new Point(0, 10);
        btnTtsBaslat.Size = new Size(106, 38);
        btnTtsBaslat.Text = "Sesli Oku";
        btnTtsBaslat.Click += BtnTtsBaslat_Click;

        btnTtsDuraklat.Variant = StudioButtonVariant.Secondary;
        btnTtsDuraklat.Glyph = StudioGlyph.Pause;
        btnTtsDuraklat.Location = new Point(112, 10);
        btnTtsDuraklat.Size = new Size(102, 38);
        btnTtsDuraklat.Enabled = false;
        btnTtsDuraklat.Text = "Duraklat";
        btnTtsDuraklat.Click += BtnTtsDuraklat_Click;

        btnTtsDurdur.Variant = StudioButtonVariant.Destructive;
        btnTtsDurdur.Glyph = StudioGlyph.Stop;
        btnTtsDurdur.Location = new Point(220, 10);
        btnTtsDurdur.Size = new Size(92, 38);
        btnTtsDurdur.Enabled = false;
        btnTtsDurdur.Text = "Durdur";
        btnTtsDurdur.Click += BtnTtsDurdur_Click;

        btnTtsYukle.Variant = StudioButtonVariant.Ghost;
        btnTtsYukle.Glyph = StudioGlyph.Folder;
        btnTtsYukle.Location = new Point(318, 10);
        btnTtsYukle.Size = new Size(92, 38);
        btnTtsYukle.Text = ".txt Aç";
        btnTtsYukle.Click += BtnTtsYukle_Click;

        btnTtsTemizle.Variant = StudioButtonVariant.Ghost;
        btnTtsTemizle.Glyph = StudioGlyph.Trash;
        btnTtsTemizle.Location = new Point(416, 10);
        btnTtsTemizle.Size = new Size(80, 38);
        btnTtsTemizle.Text = "Sil";
        btnTtsTemizle.Click += (_, _) => rtbTtsMetin.Inner.Clear();

        // STT Card (Right)
        cardStt.Dock = DockStyle.Fill;
        cardStt.Padding = new Padding(16);
        cardStt.Controls.AddRange(new Control[]
        {
            lblSttBaslik, waveStt, lblTanimaDili, cmbTanimaDili, pnlSttButonlar, rtbSttSonuc, lblGecmisBaslik, lstTanimaGecmisi
        });
        cardStt.Resize += (_, _) =>
        {
            int w = Math.Max(300, cardStt.ClientSize.Width - 32);
            waveStt.Left = 16 + w - waveStt.Width;
            cmbTanimaDili.Width = Math.Max(140, w - 104);
            pnlSttButonlar.Width = w;
            rtbSttSonuc.Width = w;
            lblGecmisBaslik.Width = w;
            lstTanimaGecmisi.Width = w;
            int availH = Math.Max(220, cardStt.ClientSize.Height - 150);
            int topH = (int)(availH * 0.56f);
            rtbSttSonuc.Height = topH;
            lblGecmisBaslik.Top = rtbSttSonuc.Bottom + 10;
            lstTanimaGecmisi.Top = lblGecmisBaslik.Bottom + 4;
            lstTanimaGecmisi.Height = Math.Max(60, cardStt.ClientSize.Height - lstTanimaGecmisi.Top - 14);
        };

        lblSttBaslik.Location = new Point(16, 16);
        lblSttBaslik.Size = new Size(320, 26);
        lblSttBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSttBaslik.ForeColor = StudioTheme.TextPrimary;
        lblSttBaslik.Text = "Speech-to-Text (Konuşmadan Metne)";

        waveStt.Location = new Point(360, 16);
        waveStt.Size = new Size(140, 24);
        waveStt.WaveColor = StudioTheme.Emerald;

        lblTanimaDili.Location = new Point(16, 54);
        lblTanimaDili.Size = new Size(96, 22);
        lblTanimaDili.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTanimaDili.ForeColor = StudioTheme.TextSecondary;
        lblTanimaDili.Text = "Tanıma Dili";

        cmbTanimaDili.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTanimaDili.Location = new Point(116, 50);
        cmbTanimaDili.Size = new Size(384, 28);
        cmbTanimaDili.Font = new Font("Segoe UI", 9.5F);

        pnlSttButonlar.Location = new Point(16, 86);
        pnlSttButonlar.Size = new Size(484, 40);
        pnlSttButonlar.BackColor = StudioTheme.CardSurface;
        pnlSttButonlar.Controls.AddRange(new Control[] { btnSttBaslat, btnSttDurdur, btnSttTemizle, btnSttKaydet });

        btnSttBaslat.Variant = StudioButtonVariant.Success;
        btnSttBaslat.Glyph = StudioGlyph.Play;
        btnSttBaslat.Location = new Point(0, 1);
        btnSttBaslat.Size = new Size(158, 38);
        btnSttBaslat.Text = "Dinlemeyi Başlat";
        btnSttBaslat.Click += BtnSttBaslat_Click;

        btnSttDurdur.Variant = StudioButtonVariant.Destructive;
        btnSttDurdur.Glyph = StudioGlyph.Stop;
        btnSttDurdur.Location = new Point(164, 1);
        btnSttDurdur.Size = new Size(96, 38);
        btnSttDurdur.Enabled = false;
        btnSttDurdur.Text = "Durdur";
        btnSttDurdur.Click += BtnSttDurdur_Click;

        btnSttTemizle.Variant = StudioButtonVariant.Secondary;
        btnSttTemizle.Glyph = StudioGlyph.Trash;
        btnSttTemizle.Location = new Point(266, 1);
        btnSttTemizle.Size = new Size(98, 38);
        btnSttTemizle.Text = "Temizle";
        btnSttTemizle.Click += BtnSttTemizle_Click;

        btnSttKaydet.Variant = StudioButtonVariant.Primary;
        btnSttKaydet.Glyph = StudioGlyph.Export;
        btnSttKaydet.Location = new Point(370, 1);
        btnSttKaydet.Size = new Size(124, 38);
        btnSttKaydet.Text = ".txt Kaydet";
        btnSttKaydet.Click += BtnSttKaydet_Click;

        rtbSttSonuc.Location = new Point(16, 134);
        rtbSttSonuc.Size = new Size(484, 210);

        lblGecmisBaslik.Location = new Point(16, 354);
        lblGecmisBaslik.Size = new Size(484, 22);
        lblGecmisBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblGecmisBaslik.ForeColor = StudioTheme.TextSecondary;
        lblGecmisBaslik.Text = "Zaman Damgalı Tanıma Kayıtları";

        lstTanimaGecmisi.Location = new Point(16, 380);
        lstTanimaGecmisi.Size = new Size(484, 150);
        lstTanimaGecmisi.BorderStyle = BorderStyle.FixedSingle;
        lstTanimaGecmisi.BackColor = StudioTheme.InputSurface;
        lstTanimaGecmisi.ForeColor = StudioTheme.TextPrimary;
        lstTanimaGecmisi.Font = new Font("Consolas", 9F);
        lstTanimaGecmisi.IntegralHeight = false;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudioTheme.AppCanvas;
        ClientSize = new Size(1120, 690);
        MinimumSize = new Size(980, 580);
        Controls.Add(pnlWorkspace);
        Controls.Add(footerBar);
        Controls.Add(headerBar);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Voice & Speech Studio";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlWorkspace.ResumeLayout(false);
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardTts.ResumeLayout(false);
        pnlTtsButonlar.ResumeLayout(false);
        cardStt.ResumeLayout(false);
        pnlSttButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
