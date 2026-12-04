namespace YMH219_ImageClassifier;

/// <summary>
/// Eğitim ve tahmin için modele verilen girdi satırı.
/// </summary>
public class ModelInput
{
    /// <summary>Görüntü dosyasının tam yolu.</summary>
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>Görüntünün kategori adı (klasör adı). Tahminde boş kalabilir.</summary>
    public string Label { get; set; } = string.Empty;
}
