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

    private Panel pnlHeader = null!;
    private Label lblBaslik = null!;
    private AppleStatusBadge badgeAktifIslem = null!;
    private Panel pnlHeaderBorder = null!;

    private SplitContainer splitAna = null!;
    private AppleCardPanel cardTts = null!;
    private Label lblTtsBaslik = null!;
    private Label lblSesSecim = null!;
    private ComboBox cmbSesler = null!;
    private Label lblHiz = null!;
    private TrackBar trkHiz = null!;
    private Label lblSesSeviyesi = null!;
    private TrackBar trkSesSeviyesi = null!;
    private RichTextBox rtbTtsMetin = null!;
    private Panel pnlTtsButonlar = null!;
    private AppleButton btnTtsBaslat = null!;
    private AppleButton btnTtsDuraklat = null!;
    private AppleButton btnTtsDurdur = null!;
    private AppleButton btnTtsTemizle = null!;

    private AppleCardPanel cardStt = null!;
    private Label lblSttBaslik = null!;
    private Label lblTanimaDili = null!;
    private ComboBox cmbTanimaDili = null!;
    private Panel pnlSttButonlar = null!;
    private AppleButton btnSttBaslat = null!;
    private AppleButton btnSttDurdur = null!;
    private AppleButton btnSttTemizle = null!;
    private AppleButton btnSttKaydet = null!;
    private RichTextBox rtbSttSonuc = null!;
    private Label lblGecmisBaslik = null!;
    private ListBox lstTanimaGecmisi = null!;

    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblDurum = null!;

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblBaslik = new Label();
        badgeAktifIslem = new AppleStatusBadge();
        pnlHeaderBorder = new Panel();

        splitAna = new SplitContainer();
        cardTts = new AppleCardPanel();
        lblTtsBaslik = new Label();
        lblSesSecim = new Label();
        cmbSesler = new ComboBox();
        lblHiz = new Label();
        trkHiz = new TrackBar();
        lblSesSeviyesi = new Label();
        trkSesSeviyesi = new TrackBar();
        rtbTtsMetin = new RichTextBox();
        pnlTtsButonlar = new Panel();
        btnTtsBaslat = new AppleButton();
        btnTtsDuraklat = new AppleButton();
        btnTtsDurdur = new AppleButton();
        btnTtsTemizle = new AppleButton();

        cardStt = new AppleCardPanel();
        lblSttBaslik = new Label();
        lblTanimaDili = new Label();
        cmbTanimaDili = new ComboBox();
        pnlSttButonlar = new Panel();
        btnSttBaslat = new AppleButton();
        btnSttDurdur = new AppleButton();
        btnSttTemizle = new AppleButton();
        btnSttKaydet = new AppleButton();
        rtbSttSonuc = new RichTextBox();
        lblGecmisBaslik = new Label();
        lstTanimaGecmisi = new ListBox();

        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardTts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trkSesSeviyesi).BeginInit();
        pnlTtsButonlar.SuspendLayout();
        cardStt.SuspendLayout();
        pnlSttButonlar.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // Header
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.BackColor = AppleTheme.WindowBackground;
        pnlHeader.Size = new Size(1060, 62);
        pnlHeader.Padding = new Padding(16, 12, 16, 12);
        pnlHeader.Controls.Add(badgeAktifIslem);
        pnlHeader.Controls.Add(lblBaslik);

        lblBaslik.Location = new Point(16, 16);
        lblBaslik.Size = new Size(460, 30);
        lblBaslik.Font = AppleTheme.FontTitle;
        lblBaslik.ForeColor = AppleTheme.TextPrimary;
        lblBaslik.Text = "Speech-to-Text ve Text-to-Speech";

        badgeAktifIslem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        badgeAktifIslem.Location = new Point(744, 16);
        badgeAktifIslem.Size = new Size(300, 30);
        badgeAktifIslem.Text = "Aktif İşlem: Boşta";

        pnlHeaderBorder.Dock = DockStyle.Top;
        pnlHeaderBorder.Height = 1;
        pnlHeaderBorder.BackColor = AppleTheme.HairlineBorder;

        // SplitContainer
        splitAna.Dock = DockStyle.Fill;
        splitAna.Location = new Point(0, 63);
        splitAna.Size = new Size(1060, 580);
        splitAna.SplitterDistance = 525;
        splitAna.SplitterWidth = 14;
        splitAna.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.Padding = new Padding(16, 14, 0, 14);
        splitAna.Panel2.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel2.Padding = new Padding(0, 14, 16, 14);
        splitAna.Panel1.Controls.Add(cardTts);
        splitAna.Panel2.Controls.Add(cardStt);

        // TTS Card (Left)
        cardTts.Dock = DockStyle.Fill;
        cardTts.Padding = new Padding(16);
        cardTts.Controls.Add(rtbTtsMetin);
        cardTts.Controls.Add(pnlTtsButonlar);
        cardTts.Controls.Add(trkSesSeviyesi);
        cardTts.Controls.Add(lblSesSeviyesi);
        cardTts.Controls.Add(trkHiz);
        cardTts.Controls.Add(lblHiz);
        cardTts.Controls.Add(cmbSesler);
        cardTts.Controls.Add(lblSesSecim);
        cardTts.Controls.Add(lblTtsBaslik);

        lblTtsBaslik.Location = new Point(16, 14);
        lblTtsBaslik.Size = new Size(460, 26);
        lblTtsBaslik.Font = AppleTheme.FontSection;
        lblTtsBaslik.ForeColor = AppleTheme.TextPrimary;
        lblTtsBaslik.Text = "Text-to-Speech (Metinden Sese)";

        lblSesSecim.Location = new Point(16, 48);
        lblSesSecim.Size = new Size(95, 24);
        lblSesSecim.Font = AppleTheme.FontBody;
        lblSesSecim.ForeColor = AppleTheme.TextSecondary;
        lblSesSecim.Text = "Ses Seçimi:";

        cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSesler.Location = new Point(116, 45);
        cmbSesler.Size = new Size(376, 26);
        cmbSesler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbSesler.Font = AppleTheme.FontBody;

        lblHiz.Location = new Point(16, 84);
        lblHiz.Size = new Size(95, 24);
        lblHiz.Font = AppleTheme.FontBody;
        lblHiz.ForeColor = AppleTheme.TextSecondary;
        lblHiz.Text = "Okuma Hızı: 0";

        trkHiz.Location = new Point(116, 78);
        trkHiz.Size = new Size(140, 36);
        trkHiz.Minimum = -10;
        trkHiz.Maximum = 10;
        trkHiz.Value = 0;
        trkHiz.TickStyle = TickStyle.None;
        trkHiz.Scroll += (_, _) => lblHiz.Text = $"Okuma Hızı: {trkHiz.Value}";

        lblSesSeviyesi.Location = new Point(268, 84);
        lblSesSeviyesi.Size = new Size(92, 24);
        lblSesSeviyesi.Font = AppleTheme.FontBody;
        lblSesSeviyesi.ForeColor = AppleTheme.TextSecondary;
        lblSesSeviyesi.Text = "Ses: %100";

        trkSesSeviyesi.Location = new Point(362, 78);
        trkSesSeviyesi.Size = new Size(130, 36);
        trkSesSeviyesi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        trkSesSeviyesi.Minimum = 0;
        trkSesSeviyesi.Maximum = 100;
        trkSesSeviyesi.Value = 100;
        trkSesSeviyesi.TickStyle = TickStyle.None;
        trkSesSeviyesi.Scroll += (_, _) => lblSesSeviyesi.Text = $"Ses: %{trkSesSeviyesi.Value}";

        rtbTtsMetin.Location = new Point(16, 122);
        rtbTtsMetin.Size = new Size(476, 364);
        rtbTtsMetin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbTtsMetin.BorderStyle = BorderStyle.FixedSingle;
        rtbTtsMetin.BackColor = AppleTheme.WindowBackground;
        rtbTtsMetin.ForeColor = AppleTheme.TextPrimary;
        rtbTtsMetin.Font = new Font("Segoe UI", 10.5F);
        rtbTtsMetin.Text = "Merhaba, bu uygulama Nesne Tabanlı Programlama dersi için geliştirilmiş Text-to-Speech ve Speech-to-Text aracıdır.";

        pnlTtsButonlar.Dock = DockStyle.Bottom;
        pnlTtsButonlar.BackColor = AppleTheme.CardBackground;
        pnlTtsButonlar.Height = 48;
        pnlTtsButonlar.Padding = new Padding(0, 8, 0, 0);
        pnlTtsButonlar.Controls.AddRange(new Control[] { btnTtsBaslat, btnTtsDuraklat, btnTtsDurdur, btnTtsTemizle });

        btnTtsBaslat.Variant = AppleButtonVariant.Primary;
        btnTtsBaslat.Location = new Point(0, 8);
        btnTtsBaslat.Size = new Size(112, 36);
        btnTtsBaslat.Text = "Sesli Oku";
        btnTtsBaslat.Click += BtnTtsBaslat_Click;

        btnTtsDuraklat.Variant = AppleButtonVariant.Secondary;
        btnTtsDuraklat.Location = new Point(120, 8);
        btnTtsDuraklat.Size = new Size(118, 36);
        btnTtsDuraklat.Enabled = false;
        btnTtsDuraklat.Text = "Duraklat";
        btnTtsDuraklat.Click += BtnTtsDuraklat_Click;

        btnTtsDurdur.Variant = AppleButtonVariant.Destructive;
        btnTtsDurdur.Location = new Point(246, 8);
        btnTtsDurdur.Size = new Size(106, 36);
        btnTtsDurdur.Enabled = false;
        btnTtsDurdur.Text = "Durdur";
        btnTtsDurdur.Click += BtnTtsDurdur_Click;

        btnTtsTemizle.Variant = AppleButtonVariant.Secondary;
        btnTtsTemizle.Location = new Point(360, 8);
        btnTtsTemizle.Size = new Size(108, 36);
        btnTtsTemizle.Text = "Temizle";
        btnTtsTemizle.Click += (_, _) => rtbTtsMetin.Clear();

        // STT Card (Right)
        cardStt.Dock = DockStyle.Fill;
        cardStt.Padding = new Padding(16);
        cardStt.Controls.AddRange(new Control[]
        {
            lblSttBaslik, lblTanimaDili, cmbTanimaDili, pnlSttButonlar, rtbSttSonuc, lblGecmisBaslik, lstTanimaGecmisi
        });

        lblSttBaslik.Location = new Point(16, 14);
        lblSttBaslik.Size = new Size(460, 26);
        lblSttBaslik.Font = AppleTheme.FontSection;
        lblSttBaslik.ForeColor = AppleTheme.TextPrimary;
        lblSttBaslik.Text = "Speech-to-Text (Konuşmadan Metne)";

        lblTanimaDili.Location = new Point(16, 48);
        lblTanimaDili.Size = new Size(100, 24);
        lblTanimaDili.Font = AppleTheme.FontBody;
        lblTanimaDili.ForeColor = AppleTheme.TextSecondary;
        lblTanimaDili.Text = "Tanıma Dili:";

        cmbTanimaDili.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTanimaDili.Location = new Point(120, 45);
        cmbTanimaDili.Size = new Size(372, 26);
        cmbTanimaDili.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbTanimaDili.Font = AppleTheme.FontBody;

        pnlSttButonlar.Location = new Point(16, 82);
        pnlSttButonlar.Size = new Size(476, 40);
        pnlSttButonlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlSttButonlar.BackColor = AppleTheme.CardBackground;
        pnlSttButonlar.Controls.AddRange(new Control[] { btnSttBaslat, btnSttDurdur, btnSttTemizle, btnSttKaydet });

        btnSttBaslat.Variant = AppleButtonVariant.Success;
        btnSttBaslat.Location = new Point(0, 2);
        btnSttBaslat.Size = new Size(134, 36);
        btnSttBaslat.Text = "Dinlemeyi Başlat";
        btnSttBaslat.Click += BtnSttBaslat_Click;

        btnSttDurdur.Variant = AppleButtonVariant.Destructive;
        btnSttDurdur.Location = new Point(142, 2);
        btnSttDurdur.Size = new Size(98, 36);
        btnSttDurdur.Enabled = false;
        btnSttDurdur.Text = "Durdur";
        btnSttDurdur.Click += BtnSttDurdur_Click;

        btnSttTemizle.Variant = AppleButtonVariant.Secondary;
        btnSttTemizle.Location = new Point(248, 2);
        btnSttTemizle.Size = new Size(96, 36);
        btnSttTemizle.Text = "Temizle";
        btnSttTemizle.Click += BtnSttTemizle_Click;

        btnSttKaydet.Variant = AppleButtonVariant.Primary;
        btnSttKaydet.Location = new Point(352, 2);
        btnSttKaydet.Size = new Size(118, 36);
        btnSttKaydet.Text = ".txt Kaydet";
        btnSttKaydet.Click += BtnSttKaydet_Click;

        rtbSttSonuc.Location = new Point(16, 130);
        rtbSttSonuc.Size = new Size(476, 224);
        rtbSttSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        rtbSttSonuc.BorderStyle = BorderStyle.FixedSingle;
        rtbSttSonuc.BackColor = AppleTheme.WindowBackground;
        rtbSttSonuc.ForeColor = AppleTheme.TextPrimary;
        rtbSttSonuc.Font = new Font("Segoe UI", 10.5F);

        lblGecmisBaslik.Location = new Point(16, 364);
        lblGecmisBaslik.Size = new Size(476, 24);
        lblGecmisBaslik.Font = AppleTheme.FontBody;
        lblGecmisBaslik.ForeColor = AppleTheme.TextSecondary;
        lblGecmisBaslik.Text = "Zaman Damgalı Tanıma Kayıtları";

        lstTanimaGecmisi.Location = new Point(16, 390);
        lstTanimaGecmisi.Size = new Size(476, 146);
        lstTanimaGecmisi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstTanimaGecmisi.BorderStyle = BorderStyle.FixedSingle;
        lstTanimaGecmisi.BackColor = AppleTheme.WindowBackground;
        lstTanimaGecmisi.ForeColor = AppleTheme.TextPrimary;
        lstTanimaGecmisi.Font = new Font("Consolas", 9F);
        lstTanimaGecmisi.IntegralHeight = false;

        // StatusStrip
        statusStrip1.BackColor = AppleTheme.WindowBackground;
        statusStrip1.ForeColor = AppleTheme.TextSecondary;
        statusStrip1.Items.Add(lblDurum);
        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Hazır";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppleTheme.WindowBackground;
        ClientSize = new Size(1060, 670);
        MinimumSize = new Size(940, 560);
        Controls.Add(splitAna);
        Controls.Add(pnlHeaderBorder);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip1);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Speech-to-Text / Text-to-Speech (Apple HIG Mimarisi)";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlHeader.ResumeLayout(false);
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardTts.ResumeLayout(false);
        cardTts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkHiz).EndInit();
        ((System.ComponentModel.ISupportInitialize)trkSesSeviyesi).EndInit();
        pnlTtsButonlar.ResumeLayout(false);
        cardStt.ResumeLayout(false);
        pnlSttButonlar.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
