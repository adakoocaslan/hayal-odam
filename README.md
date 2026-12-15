# Hayal Odam

BPR213 Görsel Programlama I – bireysel final projesi.

## 1. Konu ve özet
Hayalindeki odayı kurmak için almak istediğin eşyaları (mobilya, aydınlatma, elektronik, dekor) tutan masaüstü uygulaması.
Her eşyanın adı, kategorisi, fiyatı, adedi, "satın alındı" durumu ve açıklaması vardır; kategoriye göre bir özel alanı da vardır
(Mobilya: malzeme, Aydınlatma: watt, Elektronik: garanti ayı, Dekor: renk).

Yapılabilenler:
- Eşya ekleme, listeleme, seçince ayrıntıyı görme
- Seçili eşyayı güncelleme ve silme (silmeden önce onay sorulur)
- Boş ve geçersiz girişlerin kontrolü (açık hata mesajı)
- Ada göre arama ve kategoriye göre filtreleme
- JSON dosyasına kalıcı kayıt, açılışta geri yükleme

Nesne tabanlı yapı: soyut `Esya` sınıfı ve 4 alt sınıfı (`Mobilya`, `Aydinlatma`, `Elektronik`, `Dekor`),
`IEsyaDeposu` arayüzü, `JsonEsyaDeposu`, `OdaYoneticisi`, `EsyaFabrikasi`.

## 2. Teknik bilgiler
- .NET SDK: 8.0 (`net8.0`)
- Avalonia: 11.x (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`)
- Dil: C# (code-behind, `x:Name` ve `Click` olayları)
- Kayıt dosyası: `esyalar.json`, şu klasörde: `%LocalAppData%\HayalOdam\` (Windows)
  (uygulamanın altındaki "Kayıt dosyası" satırında tam yol görünür)
- Kayıt: her ekleme/güncelleme/silme sonrası dosya yazılır (önce `.tmp`, sonra taşınır).
- Yükleme: açılışta dosya okunur. Dosya yoksa boş listeyle başlanır.
  Dosya bozuksa hata mesajı gösterilir, kaydetme kapatılır ve dosya silinmez/ezilmez.
- Silme ve güncelleme listedeki sıraya göre değil, her eşyanın `Id` değerine göre yapılır.

## 3. Çalıştırma
1. .NET 8 SDK kurulu olmalı (`dotnet --version`).
2. Bu klasörü VS Code'da aç (içinde `HayalOdam.csproj` olan klasör).
3. Terminalde:
   ```
   dotnet run
   ```
