#nullable enable

namespace YMH219_ImageClassifier;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Button btnModeliEgit = null!;
    private ProgressBar progressEgitim = null!;
    private Label lblDurum = null!;
    private Label lblSure = null!;
    private Label lblDogruluk = null!;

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
        lblDurum = new Label();
        lblSure = new Label();
        lblDogruluk = new Label();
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

        // lblDurum
        lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDurum.Location = new Point(12, 56);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(776, 23);
        lblDurum.Text = "Hazır.";

        // lblSure
        lblSure.Location = new Point(12, 84);
        lblSure.Name = "lblSure";
        lblSure.Size = new Size(380, 23);
        lblSure.Text = "Eğitim süresi: -";

        // lblDogruluk
        lblDogruluk.Location = new Point(12, 108);
        lblDogruluk.Name = "lblDogruluk";
        lblDogruluk.Size = new Size(380, 23);
        lblDogruluk.Text = "Doğruluk: -";

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblDogruluk);
        Controls.Add(lblSure);
        Controls.Add(lblDurum);
        Controls.Add(progressEgitim);
        Controls.Add(btnModeliEgit);
        Name = "Form1";
        Text = "Görüntü Sınıflandırıcı";
        Load += Form1_Load;
        FormClosed += (_, _) => _tahminci.Dispose();
        ResumeLayout(false);
    }
}
