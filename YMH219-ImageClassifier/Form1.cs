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

    private async void btnGoruntuSec_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Görüntü seçin",
            Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            // Önce görüntü gösterilir; bozuksa burada hata alınır
            GoruntuGoster(dialog.FileName);

            if (!_tahminci.ModelYuklendi)
            {
                lblTahmin.Text = "Tahmin: model yüklenmedi";
                MessageBox.Show(this, "Model yüklenmedi. Önce \"Modeli Eğit\" butonunu kullanın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGoruntuSec.Enabled = false;
            lblTahmin.Text = "Tahmin yapılıyor...";
            lvSkorlar.Items.Clear();
            var sonuc = await Task.Run(() => _tahminci.Tahmin(dialog.FileName));
            lblTahmin.Text = $"Tahmin: {sonuc.Etiket} ({sonuc.Guven:P1})";
            SkorlariListele(sonuc);
        }
        catch (FileNotFoundException ex)
        {
            lblTahmin.Text = "Tahmin: -";
            Hata("Görüntü dosyası bulunamadı.", ex);
        }
        catch (Exception ex) when (ex is InvalidDataException or ArgumentException or OutOfMemoryException)
        {
            lblTahmin.Text = "Tahmin: -";
            Hata("Seçilen dosya geçerli bir görüntü değil veya bozuk.", ex);
        }
        catch (Exception ex)
        {
            lblTahmin.Text = "Tahmin: -";
            Hata("Tahmin sırasında beklenmeyen bir hata oluştu.", ex);
        }
        finally
        {
            btnGoruntuSec.Enabled = true;
        }
    }

    // Tüm kategorilerin skorlarını (azalan sırada) listeler
    private void SkorlariListele(TahminSonucu sonuc)
    {
        lvSkorlar.BeginUpdate();
        lvSkorlar.Items.Clear();
        foreach (var skor in sonuc.Skorlar)
            lvSkorlar.Items.Add(new ListViewItem([skor.Etiket, skor.Skor.ToString("P1")]));
        lvSkorlar.EndUpdate();
    }

    // Görüntüyü dosyayı kilitlemeden yükler ve eski resmi serbest bırakır
    private void GoruntuGoster(string yol)
    {
        using var akis = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var kaynak = Image.FromStream(akis);
        var kopya = new Bitmap(kaynak); // dosyadan bağımsız kopya

        var eski = pbGoruntu.Image;
        pbGoruntu.Image = kopya;
        eski?.Dispose();
    }

    // Hata mesajını kullanıcıya gösterir, uygulama kapanmaz
    private void Hata(string mesaj, Exception ex)
    {
        lblDurum.Text = "Hata: " + mesaj;
        MessageBox.Show(this, $"{mesaj}\n\nAyrıntı: {ex.Message}", "Hata",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
