using System.Text;

namespace YMH219_ImageClassifier;

/// <summary>
/// Toplu tahmin sonuçlarını .csv veya .txt dosyasına yazar.
/// </summary>
public static class SonucKaydedici
{
    /// <summary>
    /// Dosya uzantısına göre (.csv veya .txt) sonuçları kaydeder.
    /// Yazma hataları (IOException, UnauthorizedAccessException) çağıran tarafından yakalanır.
    /// </summary>
    public static void Kaydet(string dosyaYolu, IEnumerable<TopluSonuc> sonuclar)
    {
        var csv = string.Equals(Path.GetExtension(dosyaYolu), ".csv", StringComparison.OrdinalIgnoreCase);
        var sb = new StringBuilder();

        if (csv)
        {
            // Türkçe Excel ayırıcı olarak noktalı virgül kullanır
            sb.AppendLine("Dosya Adı;Tahmin Edilen Etiket;Güven Skoru;Tarih/Saat");
            foreach (var s in sonuclar)
                sb.AppendLine($"{Kacis(s.DosyaAdi)};{Kacis(s.Etiket)};{s.Guven:P1};{s.Zaman:yyyy-MM-dd HH:mm:ss}");
        }
        else
        {
            sb.AppendLine("Dosya Adı\tTahmin Edilen Etiket\tGüven Skoru\tTarih/Saat");
            foreach (var s in sonuclar)
                sb.AppendLine($"{s.DosyaAdi}\t{s.Etiket}\t{s.Guven:P1}\t{s.Zaman:yyyy-MM-dd HH:mm:ss}");
        }

        // BOM'lu UTF-8: Türkçe karakterler Excel'de doğru görünür
        File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    // CSV alanında ; " veya satır sonu varsa tırnak içine alır
    private static string Kacis(string deger) =>
        deger.IndexOfAny([';', '"', '\n', '\r']) >= 0 ? $"\"{deger.Replace("\"", "\"\"")}\"" : deger;
}
