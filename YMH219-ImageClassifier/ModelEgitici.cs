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
            .Append(_mlContext.Transforms.DnnFeaturizeImage("Features",
                m => m.ModelSelector.ResNet18(_mlContext, m.OutputColumn, m.InputColumn), "ImageObject"))
            .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("LabelKey", "Features"))
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        return hat.Fit(egitimVerisi);
    }

    /// <summary>
    /// Veri klasöründen okuyup eğitir.
    /// </summary>
    public ITransformer Egit(string veriKlasoru)
    {
        var veri = _mlContext.Data.LoadFromEnumerable(VeriyiOku(veriKlasoru));
        return Egit(veri);
    }
}
