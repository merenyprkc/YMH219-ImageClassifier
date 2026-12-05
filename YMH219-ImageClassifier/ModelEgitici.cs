using Microsoft.ML;

namespace YMH219_ImageClassifier;

/// <summary>
/// Veri/&lt;kategori&gt;/*.jpg klasör yapısından görüntüleri okuyup modeli eğitir.
/// Yöntem: ResNet18 (ONNX) ile özellik çıkarımı + SdcaMaximumEntropy sınıflandırıcı.
/// </summary>
public class ModelEgitici
{
    // Desteklenen görüntü uzantıları
    private static readonly string[] Uzantilar = [".jpg", ".jpeg", ".png"];

    // ResNet18 girdi boyutu
    private const int GoruntuBoyutu = 224;

    private readonly MLContext _mlContext = new(seed: 1);

    /// <summary>
    /// Çalışma klasöründen yukarı doğru çıkarak "Veri" klasörünü arar. Bulamazsa null döner.
    /// </summary>
    public static string? VeriKlasoruBul()
    {
        var klasor = new DirectoryInfo(AppContext.BaseDirectory);
        while (klasor is not null)
        {
            var aday = Path.Combine(klasor.FullName, "Veri");
            if (Directory.Exists(aday))
                return aday;
            klasor = klasor.Parent;
        }
        return null;
    }

    /// <summary>
    /// Veri klasöründeki kategori alt klasörlerini tarar ve (yol, etiket) listesi döndürür.
    /// </summary>
    public static List<ModelInput> VeriyiOku(string veriKlasoru)
    {
        if (!Directory.Exists(veriKlasoru))
            throw new DirectoryNotFoundException($"Veri klasörü bulunamadı: {veriKlasoru}");

        var liste = new List<ModelInput>();
        var kategoriSayisi = 0;

        foreach (var kategoriKlasoru in Directory.GetDirectories(veriKlasoru))
        {
            var etiket = Path.GetFileName(kategoriKlasoru);
            var dosyalar = Directory.EnumerateFiles(kategoriKlasoru)
                .Where(f => Uzantilar.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                .ToList();

            // Görüntüsü olmayan klasör kategori sayılmaz
            if (dosyalar.Count == 0)
                continue;

            kategoriSayisi++;
            liste.AddRange(dosyalar.Select(f => new ModelInput { ImagePath = f, Label = etiket }));
        }

        if (kategoriSayisi < 2)
            throw new InvalidOperationException(
                $"Eğitim için en az 2 kategori gerekir, {kategoriSayisi} bulundu. " +
                "Görüntüleri Veri/<kategori adı>/ klasörlerine koyun.");

        return liste;
    }

    /// <summary>
    /// Eğitim hattını kurar ve verilen veriyle modeli eğitir.
    /// </summary>
    public ITransformer Egit(IDataView egitimVerisi)
    {
        var hat = _mlContext.Transforms.Conversion.MapValueToKey("LabelKey", "Label")
            .Append(_mlContext.Transforms.LoadImages("ImageObject", null, "ImagePath"))
            .Append(_mlContext.Transforms.ResizeImages("ImageObject", GoruntuBoyutu, GoruntuBoyutu))
            .Append(_mlContext.Transforms.ExtractPixels("Pixels", "ImageObject"))
            .Append(_mlContext.Transforms.DnnFeaturizeImage("Features",
                m => m.ModelSelector.ResNet18(_mlContext, m.OutputColumn, m.InputColumn), "Pixels"))
            // Özellikler bir kez hesaplanıp önbelleğe alınır; SDCA her turda ResNet'i yeniden çalıştırmaz
            .AppendCacheCheckpoint(_mlContext)
            .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("LabelKey", "Features"))
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        return hat.Fit(egitimVerisi);
    }

    /// <summary>
    /// Veriyi %80 eğitim / %20 test olarak ayırır, eğitir, test doğruluğunu hesaplar
    /// ve modeli model.zip olarak kaydeder.
    /// </summary>
    public EgitimSonucu EgitVeKaydet(string veriKlasoru, string modelYolu, IProgress<string>? ilerleme = null)
    {
        var saat = System.Diagnostics.Stopwatch.StartNew();

        ilerleme?.Report("Görüntüler okunuyor...");
        var girdiler = VeriyiOku(veriKlasoru);
        var kategoriler = girdiler.Select(g => g.Label).Distinct().Order().ToArray();
        var veri = _mlContext.Data.LoadFromEnumerable(girdiler);

        // Eğitim / test ayrımı
        var ayrim = _mlContext.Data.TrainTestSplit(veri, testFraction: 0.2, seed: 1);

        ilerleme?.Report("Model eğitiliyor (ResNet18 + SDCA)...");
        var model = Egit(ayrim.TrainSet);

        ilerleme?.Report("Doğruluk hesaplanıyor...");
        var tahminler = model.Transform(ayrim.TestSet);
        var metrik = _mlContext.MulticlassClassification.Evaluate(tahminler, labelColumnName: "LabelKey");

        ilerleme?.Report("Model kaydediliyor...");
        var klasor = Path.GetDirectoryName(Path.GetFullPath(modelYolu));
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);
        _mlContext.Model.Save(model, veri.Schema, modelYolu);

        saat.Stop();
        return new EgitimSonucu(
            Dogruluk: metrik.MicroAccuracy,
            Sure: saat.Elapsed,
            EgitimSayisi: _mlContext.Data.CreateEnumerable<ModelInput>(ayrim.TrainSet, reuseRowObject: true).Count(),
            TestSayisi: _mlContext.Data.CreateEnumerable<ModelInput>(ayrim.TestSet, reuseRowObject: true).Count(),
            Kategoriler: kategoriler,
            ModelYolu: modelYolu);
    }
}

/// <summary>
/// Eğitim sonrası özet bilgiler.
/// </summary>
public record EgitimSonucu(
    double Dogruluk,
    TimeSpan Sure,
    int EgitimSayisi,
    int TestSayisi,
    string[] Kategoriler,
    string ModelYolu);
