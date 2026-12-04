namespace YMH219_ImageClassifier;

/// <summary>
/// Modelin tahmin sonucu.
/// </summary>
public class ModelOutput
{
    /// <summary>En yüksek skora sahip tahmin edilen kategori.</summary>
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Tüm kategorilerin olasılık skorları.</summary>
    public float[] Score { get; set; } = [];
}
