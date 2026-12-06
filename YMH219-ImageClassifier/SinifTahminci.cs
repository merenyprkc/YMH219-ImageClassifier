using Microsoft.ML;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier;

/// <summary>
/// Eğitilmiş model.zip dosyasını yükler ve tahmin için kullanır.
/// </summary>
public sealed class SinifTahminci : IDisposable
{
    private readonly MLContext _mlContext = new();
    private PredictionEngine<ModelInput, ModelOutput>? _motor;

    // Score dizisindeki sıraya karşılık gelen kategori adları
    private string[] _kategoriler = [];

    // PredictionEngine thread-safe değildir; aynı anda tek tahmin yapılır
    private readonly object _kilit = new();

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
            var model = _mlContext.Model.Load(modelYolu, out var girdiSemasi);
            var yeniMotor = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);

            // Kategori adları Score sütununun slot adlarından okunur
            var skorSutunu = model.GetOutputSchema(girdiSemasi)["Score"];
            VBuffer<ReadOnlyMemory<char>> adlar = default;
            skorSutunu.GetSlotNames(ref adlar);
            var kategoriler = adlar.DenseValues().Select(a => a.ToString()).ToArray();

            // Yeni model hazır olunca eskisi serbest bırakılır
            lock (_kilit)
            {
                _motor?.Dispose();
                _motor = yeniMotor;
                _kategoriler = kategoriler;
            }
        }
        catch (Exception ex) when (ex is not FileNotFoundException)
        {
            throw new InvalidDataException("Model dosyası bozuk veya geçersiz. Modeli yeniden eğitin.", ex);
        }
    }

    /// <summary>
    /// Verilen görüntü için tahmin yapar. Dosya yoksa veya görüntü bozuksa anlaşılır hata fırlatır.
    /// </summary>
    public TahminSonucu Tahmin(string goruntuYolu)
    {
        if (_motor is null)
            throw new InvalidOperationException("Model yüklenmedi. Önce modeli eğitin veya yükleyin.");

        if (!File.Exists(goruntuYolu))
            throw new FileNotFoundException($"Görüntü dosyası bulunamadı: {goruntuYolu}");

        ModelOutput cikti;
        try
        {
            lock (_kilit)
            {
                cikti = _motor.Predict(new ModelInput { ImagePath = goruntuYolu });
            }
        }
        catch (Exception ex)
        {
            throw new InvalidDataException($"Görüntü okunamadı veya bozuk: {Path.GetFileName(goruntuYolu)}", ex);
        }

        // Güven skoru, en yüksek sınıf olasılığıdır
        // Tüm kategorilerin skorları, yüksekten düşüğe sıralanır
        var skorlar = cikti.Score
            .Select((skor, i) => new KategoriSkoru(i < _kategoriler.Length ? _kategoriler[i] : $"Sınıf {i}", skor))
            .OrderByDescending(k => k.Skor)
            .ToList();

        return new TahminSonucu(cikti.PredictedLabel, cikti.Score.Max(), skorlar);
    }

    /// <summary>
    /// Verilen görüntülerin hepsini sırayla tahmin eder. Bozuk görüntüler atlanır, sayısı raporlanır.
    /// </summary>
    public TopluTahminSonucu TopluTahmin(IReadOnlyList<string> dosyalar, IProgress<(int Islenen, int Toplam)>? ilerleme = null)
    {
        var sonuclar = new List<TopluSonuc>();
        var hataSayisi = 0;

        for (var i = 0; i < dosyalar.Count; i++)
        {
            try
            {
                var tahmin = Tahmin(dosyalar[i]);
                sonuclar.Add(new TopluSonuc(Path.GetFileName(dosyalar[i]), tahmin.Etiket, tahmin.Guven, DateTime.Now));
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                // Bozuk veya okunamayan görüntü: atla ve say
                hataSayisi++;
            }
            ilerleme?.Report((i + 1, dosyalar.Count));
        }

        return new TopluTahminSonucu(sonuclar, hataSayisi);
    }

    public void Dispose() => _motor?.Dispose();
}

/// <summary>
/// Tek bir görüntünün tahmin sonucu.
/// </summary>
public record TahminSonucu(string Etiket, float Guven, IReadOnlyList<KategoriSkoru> Skorlar);

/// <summary>
/// Bir kategorinin güven skoru.
/// </summary>
public record KategoriSkoru(string Etiket, float Skor);

/// <summary>
/// Toplu tahmindeki tek satır.
/// </summary>
public record TopluSonuc(string DosyaAdi, string Etiket, float Guven, DateTime Zaman);

/// <summary>
/// Toplu tahmin özeti: başarılı sonuçlar ve atlanan (hatalı) görüntü sayısı.
/// </summary>
public record TopluTahminSonucu(List<TopluSonuc> Sonuclar, int HataSayisi);
