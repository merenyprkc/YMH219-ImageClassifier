# YMH219 Görüntü Sınıflandırıcı

Ad Soyad: Muhammed Eren Yaprakcı
Numara: 250542006

YMH219 Nesne Tabanlı Programlama dersi ödevi. Windows Forms ve ML.NET ile yazılmış bir görüntü sınıflandırma uygulamasıdır. Model uygulamanın içinden kod ile eğitilir, eğitilen model `model.zip` olarak kaydedilir ve tahminler bu modelden alınır.

## Teknolojiler

- Hedef framework: `net10.0-windows` (.NET 10 LTS), Windows Forms, platform x64
- C# (Nullable ve ImplicitUsings açık)

| Paket | Sürüm |
|---|---|
| Microsoft.ML | 6.0.0 |
| Microsoft.ML.ImageAnalytics | 6.0.0 |
| Microsoft.ML.OnnxTransformer | 6.0.0 |
| Microsoft.ML.OnnxRuntime | 1.32.0 |
| Microsoft.ML.DnnImageFeaturizer.ResNet18 | 0.24.0 |

Sürümler `dotnet add package` ile kurulmuş en güncel kararlı sürümlerdir. `dotnet list package --deprecated`, `--outdated` ve `--vulnerable` sonuçları temizdir.

### Seçilen eğitim yolu

Transfer learning: önceden eğitilmiş ResNet18 (ONNX) ile görüntülerden özellik çıkarılır, üstüne `SdcaMaximumEntropy` çok sınıflı sınıflandırıcı eğitilir.

Neden bu yol:
- `Microsoft.ML.TorchSharp` 0.24.0 paketinde görüntü sınıflandırma trainer'ı yok (yalnızca metin ve nesne algılama), bu yüzden kullanılamadı.
- TensorFlow tabanlı eski yollar (`Microsoft.ML.Vision`, `SciSharp.TensorFlow.Redist`) kullanılmadı.
- ResNet18 modeli NuGet paketiyle gelir, eğitim sırasında internet gerekmez.
- Eğitim CPU'da yaklaşık yarım dakika sürer.

Hat sırası: `LoadImages` → `ResizeImages` (224x224) → `ExtractPixels` → `DnnFeaturizeImage` (ResNet18) → `AppendCacheCheckpoint` → `SdcaMaximumEntropy` → `MapKeyToValue`.

## Veri seti

- Kaynak: TensorFlow "flower_photos" çiçek veri seti (Flickr fotoğrafları, Creative Commons Attribution 2.0 lisansı). İndirme: https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz
- Kategori sayısı: 5
- Kategoriler ve görüntü sayıları: papatya (60), karahindiba (60), gul (60), aycicegi (60), lale (60). Toplam 300 görüntü.
- Her kategoriden orijinal setten rastgele 60 görüntü seçilmiştir. Eğitim/test ayrımı %80 / %20 (232 eğitim, 68 test).
- Lisans ve fotoğrafçı bilgisi için indirilen arşivdeki `LICENSE.txt` dosyasına bakınız.

Veri klasörü (`Veri/`) boyutu nedeniyle repoda yoktur (`.gitignore`). Yeniden oluşturmak için:

1. Arşivi indirip açın.
2. Klasörleri şu adlarla `Veri/` altına kopyalayın: `daisy` → `papatya`, `dandelion` → `karahindiba`, `roses` → `gul`, `sunflowers` → `aycicegi`, `tulips` → `lale`.
3. Her klasörde `.jpg` dosyaları olmalıdır. Yapı: `Veri/<kategori adı>/*.jpg`.

Farklı kategoriler de kullanılabilir. En az 2 kategori gerekir.

## Eğitim ortamı

- İşlemci: Intel Core i7-12650H, 16 GB RAM
- Eğitim CPU üzerinde yapılır (ONNX Runtime CPU). GPU kullanılmaz.
- Eğitim süresi: yaklaşık 21 saniye (232 eğitim görüntüsü)
- Test doğruluğu: yaklaşık %82-84 (68 test görüntüsü). Repodaki `model.zip` için %83,8, arayüzden yapılan başka bir eğitimde %82,4 ölçüldü.
- Doğruluk ve süre, "Modeli Eğit" sonrası arayüzde de görünür. Eğitimden eğitime değerler biraz değişebilir.

## Kurulum ve çalıştırma

Gereksinim: Windows x64 ve .NET 10 SDK.

```
git clone <repo adresi>
cd YMH219-ImageClassifier
dotnet run --project YMH219-ImageClassifier
```

Ya da `YMH219-ImageClassifier.slnx` dosyasını Visual Studio'da açıp çalıştırın.

Eğitilmiş `model.zip` repoda hazırdır (yaklaşık 59 MB). Uygulama açılışta modeli otomatik yükler, eğitim yapmadan tahmin alınabilir. Yeniden eğitmek için `Veri/` klasörünü yukarıdaki gibi hazırlayıp "Modeli Eğit" butonuna basın. Yeni model çıktı klasöründeki `model.zip` dosyasına yazılır.

## Özellikler

- **Modeli Eğit:** Eğitim arka planda çalışır, arayüz donmaz. Süre ve test doğruluğu gösterilir, eğitim bitince model otomatik yüklenir.
- **Görüntü Seç (tekli tahmin):** Seçilen görüntü PictureBox'ta gösterilir, tahmin edilen etiket ve güven skoru yazılır (örn. lale %87,3).
- **Tüm skorlar:** Bütün kategorilerin güven skorları azalan sırada listelenir.
- **Klasör Seç ve Toplu Tahmin:** Klasördeki jpg/jpeg/png dosyaları arka planda tahmin edilir, sonuçlar tabloda gösterilir. Bozuk görüntüler atlanır ve hata sayısı raporlanır. Denemek için `Ornekler/` klasörü kullanılabilir (içinde bilerek bozuk bir dosya da vardır).
- **Sonuçları Kaydet:** Toplu tahmin sonuçları `.csv` veya `.txt` olarak kaydedilir (dosya adı, tahmin edilen etiket, güven skoru, tarih/saat).
- Dosya bulunamadı, bozuk görüntü, eksik veya bozuk model dosyası gibi durumlarda anlaşılır hata mesajı gösterilir.

## Proje yapısı

| Dosya | Görevi |
|---|---|
| `ModelEgitici.cs` | Veriyi okur, modeli eğitir, doğruluğu hesaplar, `model.zip` kaydeder |
| `SinifTahminci.cs` | Modeli yükler, tekli ve toplu tahmin yapar |
| `SonucKaydedici.cs` | Sonuçları csv/txt dosyasına yazar |
| `ModelInput.cs`, `ModelOutput.cs` | Veri sınıfları |
| `Form1.cs` | Yalnızca arayüz ve olaylar |

## Bilinen sınırlamalar

- Veri seti küçüktür (kategori başına 60 görüntü), doğruluk yaklaşık %83 ile sınırlıdır.
- Model eğitim dışı görüntülerde de yüksek güven skoru verebilir. Güven skoru gerçek doğruluğu göstermez.
- `Ornekler/` içindeki görüntüler eğitim verisinden alındığı için bunlarda doğruluk yapay olarak yüksek çıkar.
- Yalnızca Windows x64 desteklenir. GPU kullanılmaz.
- Modelin bilmediği bir kategori (örn. araba) yine de bilinen kategorilerden birine atanır.
- `model.zip` içinde ResNet18 ağırlıkları da bulunduğu için yaklaşık 59 MB'tır.

## Ekran görüntüleri

![Ana ekran ve eğitim sonucu](docs/ekran1.png)

![Tekli tahmin ve tüm skorlar](docs/ekran2.png)

![Toplu tahmin](docs/ekran3.png)
