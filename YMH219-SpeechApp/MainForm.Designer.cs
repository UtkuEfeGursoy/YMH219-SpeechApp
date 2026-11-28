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

    private TableLayoutPanel tlpDecks = null!;
    private Label lblTelemetry = null!;

    // Left Deck: TTS Synthesizer (#14B8A6 Teal)
    private DeckPanel deckTts = null!;
    private Label lblTtsTitle = null!;
    private Label lblTtsBadge = null!;
    private StudioWaveMeter waveTts = null!;
    private Label lblSesSecim = null!;
    private ComboBox cmbSesler = null!;
    private Label lblHiz = null!;
    private StudioSlider sldHiz = null!;
    private Label lblSesSeviyesi = null!;
    private StudioSlider sldSesSeviyesi = null!;
    private DeckRichPad rtbTtsMetin = null!;
    private ProgressBar prgTtsOkuma = null!;
    private Panel pnlTtsButonlar = null!;
    private DeckButton btnTtsBaslat = null!;
    private DeckButton btnTtsDuraklat = null!;
    private DeckButton btnTtsDurdur = null!;
    private DeckButton btnTtsYukle = null!;
    private DeckButton btnTtsTemizle = null!;

    // Right Deck: STT Dictation (#F97316 Coral)
    private DeckPanel deckStt = null!;
    private Label lblSttTitle = null!;
    private Label lblSttBadge = null!;
    private StudioWaveMeter waveStt = null!;
    private Label lblTanimaDili = null!;
    private ComboBox cmbTanimaDili = null!;
    private Panel pnlSttButonlar = null!;
    private DeckButton btnSttBaslat = null!;
    private DeckButton btnSttDurdur = null!;
    private DeckButton btnSttWavCevir = null!;
    private DeckButton btnSttTemizle = null!;
    private DeckButton btnSttKaydet = null!;
    private DeckRichPad rtbSttSonuc = null!;
    private Label lblGecmisBaslik = null!;
    private ListBox lstTanimaGecmisi = null!;

    private void InitializeComponent()
    {
        tlpDecks = new TableLayoutPanel();
        lblTelemetry = new Label();

        deckTts = new DeckPanel();
        lblTtsTitle = new Label();
        lblTtsBadge = new Label();
        waveTts = new StudioWaveMeter();
        lblSesSecim = new Label();
        cmbSesler = new ComboBox();
        lblHiz = new Label();
        sldHiz = new StudioSlider();
        lblSesSeviyesi = new Label();
        sldSesSeviyesi = new StudioSlider();
        rtbTtsMetin = new DeckRichPad();
        prgTtsOkuma = new ProgressBar();
        pnlTtsButonlar = new Panel();
        btnTtsBaslat = new DeckButton();
        btnTtsDuraklat = new DeckButton();
        btnTtsDurdur = new DeckButton();
        btnTtsYukle = new DeckButton();
        btnTtsTemizle = new DeckButton();

        deckStt = new DeckPanel();
        lblSttTitle = new Label();
        lblSttBadge = new Label();
        waveStt = new StudioWaveMeter();
        lblTanimaDili = new Label();
        cmbTanimaDili = new ComboBox();
        pnlSttButonlar = new Panel();
        btnSttBaslat = new DeckButton();
        btnSttDurdur = new DeckButton();
        btnSttWavCevir = new DeckButton();
        btnSttTemizle = new DeckButton();
        btnSttKaydet = new DeckButton();
        rtbSttSonuc = new DeckRichPad();
        lblGecmisBaslik = new Label();
        lstTanimaGecmisi = new ListBox();

        tlpDecks.SuspendLayout();
        deckTts.SuspendLayout();
        pnlTtsButonlar.SuspendLayout();
        deckStt.SuspendLayout();
        pnlSttButonlar.SuspendLayout();
        SuspendLayout();

        tlpDecks.Dock = DockStyle.Fill;
        tlpDecks.BackColor = AudioTheme.ConsoleBg;
        tlpDecks.ColumnCount = 2;
        tlpDecks.RowCount = 1;
        tlpDecks.Padding = new Padding(14, 14, 14, 6);
        tlpDecks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpDecks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpDecks.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDecks.Controls.Add(deckTts, 0, 0);
        tlpDecks.Controls.Add(deckStt, 1, 0);

        // DECK A: TTS Synthesizer
        deckTts.Dock = DockStyle.Fill;
        deckTts.Margin = new Padding(4, 4, 8, 4);
        deckTts.AccentColor = AudioTheme.Teal;
        deckTts.Controls.AddRange(new Control[]
        {
            lblTtsTitle, lblTtsBadge, waveTts, lblSesSecim, cmbSesler,
            lblHiz, sldHiz, lblSesSeviyesi, sldSesSeviyesi, rtbTtsMetin, prgTtsOkuma, pnlTtsButonlar
        });
        deckTts.Resize += (_, _) =>
        {
            int w = Math.Max(320, deckTts.ClientSize.Width - 36);
            lblTtsBadge.Left = 18 + w - lblTtsBadge.Width;
            waveTts.Width = w;
            cmbSesler.Width = Math.Max(140, w - 102);
            int sliderW = Math.Max(80, (w - 200) / 2);
            sldHiz.Width = sliderW;
            lblSesSeviyesi.Left = sldHiz.Right + 14;
            sldSesSeviyesi.Left = lblSesSeviyesi.Right + 4;
            sldSesSeviyesi.Width = Math.Max(80, 18 + w - sldSesSeviyesi.Left);
            rtbTtsMetin.Width = w;
            prgTtsOkuma.Width = w;
            prgTtsOkuma.Top = pnlTtsButonlar.Top - 16;
            rtbTtsMetin.Height = Math.Max(120, prgTtsOkuma.Top - rtbTtsMetin.Top - 10);
        };

        lblTtsTitle.Location = new Point(18, 16);
        lblTtsTitle.Size = new Size(355, 24);
        lblTtsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTtsTitle.ForeColor = AudioTheme.TextBright;
        lblTtsTitle.Text = "DECK A // METİNDEN SESE (TTS)";

        lblTtsBadge.Location = new Point(390, 16);
        lblTtsBadge.Size = new Size(116, 24);
        lblTtsBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblTtsBadge.BackColor = AudioTheme.TealSoft;
        lblTtsBadge.ForeColor = Color.FromArgb(153, 246, 228);
        lblTtsBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblTtsBadge.Text = "TÜRKÇE HAZIR";

        waveTts.Location = new Point(18, 46);
        waveTts.Size = new Size(482, 28);
        waveTts.WaveColor = AudioTheme.Teal;

        lblSesSecim.Location = new Point(18, 86);
        lblSesSecim.Size = new Size(92, 22);
        lblSesSecim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSesSecim.ForeColor = AudioTheme.TextDim;
        lblSesSecim.Text = "Ses Profili";

        cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSesler.BackColor = AudioTheme.PadBg;
        cmbSesler.ForeColor = AudioTheme.TextBright;
        cmbSesler.Location = new Point(116, 82);
        cmbSesler.Size = new Size(384, 28);
        cmbSesler.Font = new Font("Segoe UI", 9F);

        lblHiz.Location = new Point(18, 122);
        lblHiz.Size = new Size(80, 22);
        lblHiz.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        lblHiz.ForeColor = AudioTheme.TextDim;
        lblHiz.Text = "Hız: 0";

        sldHiz.Location = new Point(100, 119);
        sldHiz.Size = new Size(140, 26);
        sldHiz.Minimum = -10;
        sldHiz.Maximum = 10;
        sldHiz.Value = 0;
        sldHiz.FillColor = AudioTheme.Teal;
        sldHiz.ValueChanged += (_, _) => lblHiz.Text = $"Hız: {sldHiz.Value}";

        lblSesSeviyesi.Location = new Point(254, 122);
        lblSesSeviyesi.Size = new Size(76, 22);
        lblSesSeviyesi.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        lblSesSeviyesi.ForeColor = AudioTheme.TextDim;
        lblSesSeviyesi.Text = "Ses: %100";

        sldSesSeviyesi.Location = new Point(334, 119);
        sldSesSeviyesi.Size = new Size(166, 26);
        sldSesSeviyesi.Minimum = 0;
        sldSesSeviyesi.Maximum = 100;
        sldSesSeviyesi.Value = 100;
        sldSesSeviyesi.FillColor = AudioTheme.Teal;
        sldSesSeviyesi.ValueChanged += (_, _) => lblSesSeviyesi.Text = $"Ses: %{sldSesSeviyesi.Value}";

        rtbTtsMetin.Location = new Point(18, 156);
        rtbTtsMetin.Size = new Size(482, 390);
        rtbTtsMetin.FocusColor = AudioTheme.Teal;
        rtbTtsMetin.Inner.Text = "Merhaba, bu uygulama Nesne Tabanlı Programlama dersi için geliştirilmiş yerleşik Türkçe okuma ve konuşma tanıma konsoludur.";

        prgTtsOkuma.Location = new Point(18, 560);
        prgTtsOkuma.Size = new Size(482, 8);
        prgTtsOkuma.Minimum = 0;
        prgTtsOkuma.Maximum = 100;

        pnlTtsButonlar.Dock = DockStyle.Bottom;
        pnlTtsButonlar.BackColor = AudioTheme.DeckBg;
        pnlTtsButonlar.Height = 56;
        pnlTtsButonlar.Padding = new Padding(18, 8, 18, 12);
        pnlTtsButonlar.Controls.AddRange(new Control[]
        {
            btnTtsBaslat, btnTtsDuraklat, btnTtsDurdur, btnTtsYukle, btnTtsTemizle
        });

        btnTtsBaslat.Variant = DeckBtnVariant.Teal;
        btnTtsBaslat.Glyph = DeckBtnGlyph.Play;
        btnTtsBaslat.Location = new Point(18, 8);
        btnTtsBaslat.Size = new Size(106, 36);
        btnTtsBaslat.Text = "Sesli Oku";
        btnTtsBaslat.Click += BtnTtsBaslat_Click;

        btnTtsDuraklat.Variant = DeckBtnVariant.Secondary;
        btnTtsDuraklat.Glyph = DeckBtnGlyph.Pause;
        btnTtsDuraklat.Location = new Point(130, 8);
        btnTtsDuraklat.Size = new Size(102, 36);
        btnTtsDuraklat.Enabled = false;
        btnTtsDuraklat.Text = "Duraklat";
        btnTtsDuraklat.Click += BtnTtsDuraklat_Click;

        btnTtsDurdur.Variant = DeckBtnVariant.Rose;
        btnTtsDurdur.Glyph = DeckBtnGlyph.Stop;
        btnTtsDurdur.Location = new Point(238, 8);
        btnTtsDurdur.Size = new Size(92, 36);
        btnTtsDurdur.Enabled = false;
        btnTtsDurdur.Text = "Durdur";
        btnTtsDurdur.Click += BtnTtsDurdur_Click;

        btnTtsYukle.Variant = DeckBtnVariant.Ghost;
        btnTtsYukle.Glyph = DeckBtnGlyph.Folder;
        btnTtsYukle.Location = new Point(336, 8);
        btnTtsYukle.Size = new Size(88, 36);
        btnTtsYukle.Text = ".txt Aç";
        btnTtsYukle.Click += BtnTtsYukle_Click;

        btnTtsTemizle.Variant = DeckBtnVariant.Ghost;
        btnTtsTemizle.Glyph = DeckBtnGlyph.Trash;
        btnTtsTemizle.Location = new Point(430, 8);
        btnTtsTemizle.Size = new Size(70, 36);
        btnTtsTemizle.Text = "Sil";
        btnTtsTemizle.Click += (_, _) => rtbTtsMetin.Inner.Clear();

        // DECK B: STT Dictation
        deckStt.Dock = DockStyle.Fill;
        deckStt.Margin = new Padding(8, 4, 4, 4);
        deckStt.AccentColor = AudioTheme.Coral;
        deckStt.Controls.AddRange(new Control[]
        {
            lblSttTitle, lblSttBadge, waveStt, lblTanimaDili, cmbTanimaDili,
            pnlSttButonlar, rtbSttSonuc, lblGecmisBaslik, lstTanimaGecmisi
        });
        deckStt.Resize += (_, _) =>
        {
            int w = Math.Max(320, deckStt.ClientSize.Width - 36);
            lblSttBadge.Left = 18 + w - lblSttBadge.Width;
            waveStt.Width = w;
            cmbTanimaDili.Width = Math.Max(140, w - 102);
            pnlSttButonlar.Width = w;
            rtbSttSonuc.Width = w;
            lblGecmisBaslik.Width = w;
            lstTanimaGecmisi.Width = w;
            int availH = Math.Max(220, deckStt.ClientSize.Height - 188);
            int topH = (int)(availH * 0.56f);
            rtbSttSonuc.Height = topH;
            lblGecmisBaslik.Top = rtbSttSonuc.Bottom + 10;
            lstTanimaGecmisi.Top = lblGecmisBaslik.Bottom + 4;
            lstTanimaGecmisi.Height = Math.Max(60, deckStt.ClientSize.Height - lstTanimaGecmisi.Top - 16);
        };

        lblSttTitle.Location = new Point(18, 16);
        lblSttTitle.Size = new Size(355, 24);
        lblSttTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSttTitle.ForeColor = AudioTheme.TextBright;
        lblSttTitle.Text = "DECK B // KONUŞMADAN METNE (STT)";

        lblSttBadge.Location = new Point(390, 16);
        lblSttBadge.Size = new Size(124, 24);
        lblSttBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblSttBadge.BackColor = AudioTheme.TrackBg;
        lblSttBadge.ForeColor = AudioTheme.TextDim;
        lblSttBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblSttBadge.Text = "TÜRKÇE HAZIR";

        waveStt.Location = new Point(18, 46);
        waveStt.Size = new Size(482, 28);
        waveStt.WaveColor = AudioTheme.Coral;

        lblTanimaDili.Location = new Point(18, 86);
        lblTanimaDili.Size = new Size(92, 22);
        lblTanimaDili.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTanimaDili.ForeColor = AudioTheme.TextDim;
        lblTanimaDili.Text = "Tanıma Motoru";

        cmbTanimaDili.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTanimaDili.BackColor = AudioTheme.PadBg;
        cmbTanimaDili.ForeColor = AudioTheme.TextBright;
        cmbTanimaDili.Location = new Point(116, 82);
        cmbTanimaDili.Size = new Size(384, 28);
        cmbTanimaDili.Font = new Font("Segoe UI", 9F);

        pnlSttButonlar.Location = new Point(18, 118);
        pnlSttButonlar.Size = new Size(512, 38);
        pnlSttButonlar.BackColor = AudioTheme.DeckBg;
        pnlSttButonlar.Controls.AddRange(new Control[] { btnSttBaslat, btnSttDurdur, btnSttWavCevir, btnSttTemizle, btnSttKaydet });

        btnSttBaslat.Variant = DeckBtnVariant.Coral;
        btnSttBaslat.Glyph = DeckBtnGlyph.Mic;
        btnSttBaslat.Location = new Point(0, 1);
        btnSttBaslat.Size = new Size(92, 36);
        btnSttBaslat.Text = "Dinle";
        btnSttBaslat.Click += BtnSttBaslat_Click;

        btnSttDurdur.Variant = DeckBtnVariant.Rose;
        btnSttDurdur.Glyph = DeckBtnGlyph.Stop;
        btnSttDurdur.Location = new Point(98, 1);
        btnSttDurdur.Size = new Size(86, 36);
        btnSttDurdur.Enabled = false;
        btnSttDurdur.Text = "Durdur";
        btnSttDurdur.Click += BtnSttDurdur_Click;

        btnSttWavCevir.Variant = DeckBtnVariant.Secondary;
        btnSttWavCevir.Glyph = DeckBtnGlyph.Folder;
        btnSttWavCevir.Location = new Point(190, 1);
        btnSttWavCevir.Size = new Size(112, 36);
        btnSttWavCevir.Text = ".wav Çevir";
        btnSttWavCevir.Click += BtnSttWavCevir_Click;

        btnSttTemizle.Variant = DeckBtnVariant.Ghost;
        btnSttTemizle.Glyph = DeckBtnGlyph.Trash;
        btnSttTemizle.Location = new Point(308, 1);
        btnSttTemizle.Size = new Size(68, 36);
        btnSttTemizle.Text = "Sil";
        btnSttTemizle.Click += BtnSttTemizle_Click;

        btnSttKaydet.Variant = DeckBtnVariant.Ghost;
        btnSttKaydet.Glyph = DeckBtnGlyph.Export;
        btnSttKaydet.Location = new Point(382, 1);
        btnSttKaydet.Size = new Size(108, 36);
        btnSttKaydet.Text = ".txt Kaydet";
        btnSttKaydet.Click += BtnSttKaydet_Click;

        rtbSttSonuc.Location = new Point(18, 164);
        rtbSttSonuc.Size = new Size(482, 220);
        rtbSttSonuc.FocusColor = AudioTheme.Coral;

        lblGecmisBaslik.Location = new Point(18, 394);
        lblGecmisBaslik.Size = new Size(482, 20);
        lblGecmisBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblGecmisBaslik.ForeColor = AudioTheme.Coral;
        lblGecmisBaslik.Text = "ZAMAN DAMGALI TANIMA KAYITLARI";

        lstTanimaGecmisi.Location = new Point(18, 418);
        lstTanimaGecmisi.Size = new Size(482, 190);
        lstTanimaGecmisi.BorderStyle = BorderStyle.FixedSingle;
        lstTanimaGecmisi.BackColor = AudioTheme.PadBg;
        lstTanimaGecmisi.ForeColor = AudioTheme.TextBright;
        lstTanimaGecmisi.Font = new Font("Consolas", 9F);
        lstTanimaGecmisi.IntegralHeight = false;

        lblTelemetry.Dock = DockStyle.Bottom;
        lblTelemetry.Height = 28;
        lblTelemetry.BackColor = AudioTheme.ConsoleBg;
        lblTelemetry.ForeColor = AudioTheme.TextMuted;
        lblTelemetry.Font = new Font("Consolas", 8.8F);
        lblTelemetry.Padding = new Padding(18, 0, 18, 4);
        lblTelemetry.TextAlign = ContentAlignment.MiddleLeft;
        lblTelemetry.Text = "[TÜRKÇE SES MOTORLARI HAZIR] Yerleşik Türkçe Okuma (Tolga) ve Çevrimdışı Vosk tr-TR Tanıma aktif.";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AudioTheme.ConsoleBg;
        ClientSize = new Size(1160, 680);
        MinimumSize = new Size(980, 560);
        Controls.Add(tlpDecks);
        Controls.Add(lblTelemetry);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Voice & Speech Mastering Console (Türkçe)";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        tlpDecks.ResumeLayout(false);
        deckTts.ResumeLayout(false);
        pnlTtsButonlar.ResumeLayout(false);
        deckStt.ResumeLayout(false);
        pnlSttButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
