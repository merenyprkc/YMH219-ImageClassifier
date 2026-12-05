#nullable enable

namespace YMH219_ImageClassifier;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Button btnModeliEgit = null!;
    private ProgressBar progressEgitim = null!;
    private Label lblDurum = null!;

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

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblDurum);
        Controls.Add(progressEgitim);
        Controls.Add(btnModeliEgit);
        Name = "Form1";
        Text = "Görüntü Sınıflandırıcı";
        ResumeLayout(false);
    }
}
