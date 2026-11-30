# YMH219-FlappyBird

YMH219 Nesne Tabanlı Programlama (NTP) dersi kapsamında **C#**, **.NET 8** ve **Avalonia UI** kullanılarak geliştirilmiş, hem **macOS** hem de **Windows** platformlarında sorunsuz çalışan masaüstü Flappy Bird oyunudur.

## Kullanılan Teknolojiler ve NuGet Paketleri

- **Programlama Dili:** C# (`.NET 8` / `net8.0`)
- **Kullanıcı Arayüzü Çatısı:** Avalonia UI (`11.3.11`)
- **NuGet Paketleri (`FlappyBird/FlappyBird.csproj`):**
  - `Avalonia` (`11.3.11`)
  - `Avalonia.Desktop` (`11.3.11`)
  - `Avalonia.Themes.Fluent` (`11.3.11`)
  - `Avalonia.Fonts.Inter` (`11.3.11`)
  - `Avalonia.Diagnostics` (`11.3.11` — yalnızca `Debug` yapılandırmasında)

## Proje Mimarisi

Uygulama, sorumlulukların ayrılması (Separation of Concerns) ve Nesne Tabanlı Programlama prensiplerine uygun olarak modüler sınıflara bölünmüştür:

- `FlappyBird/Models/Bird.cs`: Kuşun konumunu (`X`, `Y`), dikey hızını (`VelocityY`), dönüş açısını (`RotationAngle`), yer çekimi ve zıplama fiziğini yönetir.
- `FlappyBird/Models/PipeObstacle.cs`: Sağdan sola hareket eden üst/alt boru çiftlerini, geçilme durumunu (`IsPassed`), yeniden konumlandırmayı (`Reposition`) ve AABB çarpışma kontrolünü (`Intersects`) kapsüller.
- `FlappyBird/Models/GameState.cs`: Oyunun durumlarını (`Ready`, `Playing`, `GameOver`) tanımlar.
- `FlappyBird/Managers/ScoreManager.cs`: Anlık skoru (`CurrentScore`), en yüksek skoru (`HighScore`) ve `highscore.txt` dosyasına kalıcı kaydetme/okuma işlemlerini yönetir.
- `FlappyBird/Engine/GameEngine.cs`: Oyun döngüsünü, boru üretimini, hız (`PipeSpeed`), skor ve oyun durumu (`IsRunning`, `IsGameOver`) property'lerini koordine eder.
- `FlappyBird/Views/GameCanvas.cs` & `FlappyBird/Views/MainWindow.axaml(.cs)`: 2D çizim tuvalini, klavye/fare kontrollerini ve durum arayüzlerini (`Ready` / `Game Over`) yönetir.

## Kurulum ve Çalıştırma Adımları

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (veya uyumlu güncel .NET SDK; projede `RollForward=Major` yapılandırılmıştır)

### Adımlar

1. Depoyu klonlayın ve proje dizinine geçin:

```bash
git clone https://github.com/Enisehayatg/YMH219-FlappyBird.git
cd YMH219-FlappyBird
```

2. Bağımlılıkları geri yükleyin:

```bash
dotnet restore
```

3. Uygulamayı derleyip çalıştırın:

```bash
dotnet run --project FlappyBird
```

### Kontroller

- **`Space`** veya **`Yukarı Ok (↑)`** (veya oyun alanına fare tıklaması): Kuşu yukarı zıplatır / oyunu başlatır.
- **`R`** (veya ekrandaki **`Yeniden Başlat (R)`** butonu): Oyun bittiğinde veya istendiğinde oyunu sıfırlar ve yeniden başlatır.

## Uygulamanın Temel Özellikleri

- **Yer Çekimi ve Zıplama Fiziği:** `Bird` sınıfı üzerinden `deltaTime` tabanlı akıcı yer çekimi ivmesi, dikey hız sınırı (`MaxFallSpeed`), yukarı zıplama tepkisi (`FlapImpulse`) ve hıza bağlı dinamik eğim açısı.
- **Dinamik Engel Üretimi:** En az iki (uygulamada 3 adet) boru çifti (`PipeObstacle`) sağdan sola doğru sabit hızla hareket eder; ekranın solundan çıkan borular rastgele yeni geçit yüksekliğiyle sağ tarafa yeniden konumlandırılır.
- **Çarpışma Algılama:** Kuşun borulara veya zemine çarpması anında algılanarak oyun durdurulur (`IsRunning = false`, `IsGameOver = true`) ve ekranda **Game Over** bilgisi ile **Yeniden Başlat (R)** seçeneği gösterilir.
- **Anlık Skor ve Yüksek Skor Kaydı:** Geçilen her boru çiftinde anlık skor artar; kırılan en yüksek skor yerel `highscore.txt` dosyasında kalıcı olarak saklanır ve sonraki açılışlarda otomatik yüklenir.

## Ekran Görüntüleri

### Oyun Ekranı
![Oyun Ekranı](screenshots/ss1.png)

### Game Over Ekranı
![Game Over Ekranı](screenshots/ss2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Geliştirme ortamı **macOS** olduğu için hem **macOS** hem **Windows** işletim sistemlerinde tek kod tabanıyla derlenip çalıştırılabilen cross-platform **Avalonia UI** tercih edilmiştir.
- En yüksek skor verisi (`highscore.txt`) uygulamanın çalıştırıldığı çıktı dizininde (`AppContext.BaseDirectory`) tutulur; farklı ortamlarda dosya yazma izni yoksa hata fırlatılmadan oyun akışı korunur.
- Proje `.NET 8` (`net8.0`) hedefler; yalnızca `.NET 9` veya `.NET 10` yüklü sistemlerde de çalışabilmesi için `.csproj` dosyasında `<RollForward>Major</RollForward>` ayarı etkinleştirilmiştir.

## Öğrenci Bilgileri

- **Ad Soyad:** Enise Hayat Göğebakan
- **Öğrenci Numarası:** 220541065
