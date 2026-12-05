using Microsoft.ML;

namespace YMH219_ImageClassifier;

/// <summary>
/// Eğitilmiş model.zip dosyasını yükler ve tahmin için kullanır.
/// </summary>
public sealed class SinifTahminci : IDisposable
{
    private readonly MLContext _mlContext = new();
    private PredictionEngine<ModelInput, ModelOutput>? _motor;

    /// <summary>Model başarıyla yüklendi mi?</summary>
    public bool ModelYuklendi => _motor is not null;

    /// <summary>
    /// Modeli dosyadan yükler. Dosya yoksa veya bozuksa anlaşılır hata fırlatır.
    /// </summary>
    public void ModelYukle(string modelYolu)
    {
        if (!File.Exists(modelYolu))
            throw new FileNotFoundException($"Model dosyası bulunamadı: {modelYolu}. Önce \"Modeli Eğit\" butonuyla modeli eğitin.");

        try
        {
            var model = _mlContext.Model.Load(modelYolu, out _);
            var yeniMotor = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);

            // Yeni model hazır olunca eskisi serbest bırakılır
            _motor?.Dispose();
            _motor = yeniMotor;
        }
        catch (Exception ex) when (ex is not FileNotFoundException)
        {
            throw new InvalidDataException("Model dosyası bozuk veya geçersiz. Modeli yeniden eğitin.", ex);
        }
    }

    public void Dispose() => _motor?.Dispose();
}
