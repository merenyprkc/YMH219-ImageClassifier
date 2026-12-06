#nullable enable

namespace YMH219_ImageClassifier;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Button btnModeliEgit = null!;
    private ProgressBar progressEgitim = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblDurum = null!;
    private Label lblSure = null!;
    private Label lblDogruluk = null!;
    private Button btnGoruntuSec = null!;
    private PictureBox pbGoruntu = null!;
    private Label lblTahmin = null!;
    private ListView lvSkorlar = null!;
    private Button btnTopluTahmin = null!;
    private Button btnSonuclariKaydet = null!;
    private ListView lvToplu = null!;
    private Label lblToplu = null!;
    private ColumnHeader colSkorKategori = null!;
    private ColumnHeader colSkorGuven = null!;
    private ColumnHeader colTopluDosya = null!;
    private ColumnHeader colTopluTahmin = null!;
    private ColumnHeader colTopluGuven = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        btnModeliEgit = new Button();
        progressEgitim = new ProgressBar();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblSure = new Label();
        lblDogruluk = new Label();
        btnGoruntuSec = new Button();
        pbGoruntu = new PictureBox();
        lblTahmin = new Label();
        lvSkorlar = new ListView();
        btnTopluTahmin = new Button();
        btnSonuclariKaydet = new Button();
        lvToplu = new ListView();
        lblToplu = new Label();
        colSkorKategori = new ColumnHeader();
        colSkorGuven = new ColumnHeader();
        colTopluDosya = new ColumnHeader();
        colTopluTahmin = new ColumnHeader();
        colTopluGuven = new ColumnHeader();
        ((System.ComponentModel.ISupportInitialize)pbGoruntu).BeginInit();
        SuspendLayout();

        // btnModeliEgit
        btnModeliEgit.Location = new Point(12, 12);
        btnModeliEgit.Name = "btnModeliEgit";
        btnModeliEgit.Size = new Size(140, 32);
        btnModeliEgit.Text = "Modeli Eğit";
        btnModeliEgit.UseVisualStyleBackColor = true;
        btnModeliEgit.Click += btnModeliEgit_Click;

        // progressEgitim
        progressEgitim.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        progressEgitim.Location = new Point(170, 18);
        progressEgitim.Name = "progressEgitim";
        progressEgitim.Size = new Size(618, 20);
        progressEgitim.Style = ProgressBarStyle.Marquee;
        progressEgitim.Visible = false;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip.Name = "statusStrip";

        // lblDurum
        lblDurum.Name = "lblDurum";
        lblDurum.Text = "Hazır.";

        // lblSure
        lblSure.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSure.Location = new Point(12, 84);
        lblSure.Name = "lblSure";
        lblSure.Size = new Size(380, 23);
        lblSure.Text = "Eğitim süresi: -";

        // lblDogruluk
        lblDogruluk.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDogruluk.Location = new Point(12, 108);
        lblDogruluk.Name = "lblDogruluk";
        lblDogruluk.Size = new Size(380, 23);
        lblDogruluk.Text = "Doğruluk: -";

        // btnGoruntuSec
        btnGoruntuSec.Enabled = false;
        btnGoruntuSec.Location = new Point(12, 144);
        btnGoruntuSec.Name = "btnGoruntuSec";
        btnGoruntuSec.Size = new Size(140, 32);
        btnGoruntuSec.Text = "Görüntü Seç";
        btnGoruntuSec.UseVisualStyleBackColor = true;
        btnGoruntuSec.Click += btnGoruntuSec_Click;

        // pbGoruntu
        pbGoruntu.BorderStyle = BorderStyle.FixedSingle;
        pbGoruntu.Location = new Point(12, 184);
        pbGoruntu.Name = "pbGoruntu";
        pbGoruntu.Size = new Size(320, 280);
        pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
        pbGoruntu.TabStop = false;

        // lblTahmin
        lblTahmin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTahmin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTahmin.Location = new Point(350, 184);
        lblTahmin.Name = "lblTahmin";
        lblTahmin.Size = new Size(520, 30);
        lblTahmin.Text = "Tahmin: -";

        // lvSkorlar
        lvSkorlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lvSkorlar.Columns.AddRange(new ColumnHeader[] { colSkorKategori, colSkorGuven });
        lvSkorlar.FullRowSelect = true;
        lvSkorlar.GridLines = true;
        lvSkorlar.Location = new Point(350, 224);
        lvSkorlar.Name = "lvSkorlar";
        lvSkorlar.Size = new Size(528, 180);
        lvSkorlar.View = View.Details;

        // btnTopluTahmin
        btnTopluTahmin.Enabled = false;
        btnTopluTahmin.Location = new Point(170, 144);
        btnTopluTahmin.Name = "btnTopluTahmin";
        btnTopluTahmin.Size = new Size(220, 32);
        btnTopluTahmin.Text = "Klasör Seç ve Toplu Tahmin";
        btnTopluTahmin.UseVisualStyleBackColor = true;
        btnTopluTahmin.Click += btnTopluTahmin_Click;

        // btnSonuclariKaydet
        btnSonuclariKaydet.Enabled = false;
        btnSonuclariKaydet.Location = new Point(408, 144);
        btnSonuclariKaydet.Name = "btnSonuclariKaydet";
        btnSonuclariKaydet.Size = new Size(140, 32);
        btnSonuclariKaydet.Text = "Sonuçları Kaydet";
        btnSonuclariKaydet.UseVisualStyleBackColor = true;
        btnSonuclariKaydet.Click += btnSonuclariKaydet_Click;

        // lvToplu
        lvToplu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lvToplu.Columns.AddRange(new ColumnHeader[] { colTopluDosya, colTopluTahmin, colTopluGuven });
        lvToplu.FullRowSelect = true;
        lvToplu.GridLines = true;
        lvToplu.Location = new Point(12, 480);
        lvToplu.Name = "lvToplu";
        lvToplu.Size = new Size(866, 150);
        lvToplu.View = View.Details;

        // lblToplu
        lblToplu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblToplu.Location = new Point(12, 636);
        lblToplu.Name = "lblToplu";
        lblToplu.Size = new Size(866, 23);
        lblToplu.Text = "Toplu tahmin sonucu: -";

        // colSkorKategori
        colSkorKategori.Text = "Kategori";
        colSkorKategori.Width = 250;

        // colSkorGuven
        colSkorGuven.Text = "Güven";
        colSkorGuven.Width = 120;

        // colTopluDosya
        colTopluDosya.Text = "Dosya adı";
        colTopluDosya.Width = 400;

        // colTopluTahmin
        colTopluTahmin.Text = "Tahmin";
        colTopluTahmin.Width = 200;

        // colTopluGuven
        colTopluGuven.Text = "Güven";
        colTopluGuven.Width = 120;

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(890, 700);
        MinimumSize = new Size(800, 600);
        Controls.Add(lblToplu);
        Controls.Add(lvToplu);
        Controls.Add(btnSonuclariKaydet);
        Controls.Add(btnTopluTahmin);
        Controls.Add(lvSkorlar);
        Controls.Add(lblTahmin);
        Controls.Add(pbGoruntu);
        Controls.Add(btnGoruntuSec);
        Controls.Add(lblDogruluk);
        Controls.Add(lblSure);
        Controls.Add(statusStrip);
        Controls.Add(progressEgitim);
        Controls.Add(btnModeliEgit);
        Name = "Form1";
        Text = "Görüntü Sınıflandırıcı";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)pbGoruntu).EndInit();
        ResumeLayout(false);
    }
}
