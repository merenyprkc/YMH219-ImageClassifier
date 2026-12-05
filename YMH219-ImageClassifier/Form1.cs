namespace YMH219_ImageClassifier;

/// <summary>
/// Ana form. Sadece arayüzü ve olayları yönetir.
/// </summary>
public partial class Form1 : Form
{
    // Eğitilen model, uygulamanın çalıştığı klasöre kaydedilir
    private static readonly string ModelYolu = Path.Combine(AppContext.BaseDirectory, "model.zip");

    private readonly SinifTahminci _tahminci = new();

    public Form1()
    {
        InitializeComponent();
    }

    // Açılışta model.zip varsa otomatik yüklenir
    private async void Form1_Load(object? sender, EventArgs e)
    {
        if (!File.Exists(ModelYolu))
        {
            lblDurum.Text = "Model bulunamadı. \"Modeli Eğit\" butonuyla eğitin.";
            return;
        }
        await ModeliYukleAsync();
    }

    // Modeli arka planda yükler, hata olursa durum etiketine yazar
    private async Task ModeliYukleAsync()
    {
        try
        {
            lblDurum.Text = "Model yükleniyor...";
            await Task.Run(() => _tahminci.ModelYukle(ModelYolu));
            lblDurum.Text = "Model yüklendi.";
        }
        catch (Exception ex)
        {
            Hata(ex.Message, ex);
        }
    }

    private async void btnModeliEgit_Click(object? sender, EventArgs e)
    {
        var veriKlasoru = ModelEgitici.VeriKlasoruBul();
        if (veriKlasoru is null)
        {
            // Veri klasörü bulunamazsa kullanıcıdan seçmesi istenir
            using var dialog = new FolderBrowserDialog
            {
                Description = "Kategori klasörlerini içeren veri klasörünü seçin (Veri/<kategori>/*.jpg)"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            veriKlasoru = dialog.SelectedPath;
        }

        // Eğitim sürerken butonu kapat, ilerleme çubuğunu göster
        btnModeliEgit.Enabled = false;
        progressEgitim.Visible = true;

        // Progress<T> UI thread'inde oluşturulduğu için mesajlar güvenle etikete yazılır
        var ilerleme = new Progress<string>(mesaj => lblDurum.Text = mesaj);

        try
        {
            // Eğitim arka planda çalışır, arayüz donmaz
            var sonuc = await Task.Run(() => new ModelEgitici().EgitVeKaydet(veriKlasoru, ModelYolu, ilerleme));

            // Süre ve doğruluk gösterilir
            lblSure.Text = $"Eğitim süresi: {sonuc.Sure.TotalSeconds:F0} sn (eğitim: {sonuc.EgitimSayisi}, test: {sonuc.TestSayisi} görüntü)";
            lblDogruluk.Text = $"Doğruluk: {sonuc.Dogruluk:P1} ({sonuc.Kategoriler.Length} kategori)";

            // Eğitim bitince model otomatik yüklenir
            await ModeliYukleAsync();
        }
        catch (DirectoryNotFoundException ex)
        {
            Hata("Veri klasörü bulunamadı.", ex);
        }
        catch (InvalidOperationException ex)
        {
            Hata(ex.Message, ex);
        }
        catch (Exception ex)
        {
            Hata("Eğitim sırasında beklenmeyen bir hata oluştu.", ex);
        }
        finally
        {
            progressEgitim.Visible = false;
            btnModeliEgit.Enabled = true;
        }
    }

    // Hata mesajını kullanıcıya gösterir, uygulama kapanmaz
    private void Hata(string mesaj, Exception ex)
    {
        lblDurum.Text = "Hata: " + mesaj;
        MessageBox.Show(this, $"{mesaj}\n\nAyrıntı: {ex.Message}", "Hata",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
