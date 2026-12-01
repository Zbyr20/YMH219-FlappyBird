# YMH219 – Flappy Bird Benzeri Masaüstü Oyunu

Windows Forms üzerinde **Timer** ile çalışan oyun döngüsü, **klavye olayları**, çalışma zamanında hareket eden nesneler ve **çarpışma kontrolü** kullanılarak geliştirilmiş Flappy Bird benzeri bir oyun. Oyun kuralları nesne tabanlı bir yapıyla (kalıtım + polimorfizm) arayüzden ayrılmıştır.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows` |
| Windows Forms | Form, Panel, Label, Button, StatusStrip, `System.Windows.Forms.Timer` |
| GDI+ (`System.Drawing`) | Kuş, borular, zemin ve yazıların çizimi |
| NuGet paketi | **Yok** – yalnızca .NET'in kendi kütüphaneleri |

## Kurulum ve Çalıştırma

1. Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) ve .NET 8 SDK kurulu olmalıdır.
2. `YMH219-FlappyBird.sln` dosyasını açın.
3. **F5** ile çalıştırın.

Komut satırından: `dotnet run --project FlappyBird`

### Kontroller

| Tuş | İşlev |
|---|---|
| `Space` / `↑` / `W` / sol tık | Kanat çırp (yukarı hareket) |
| `P` | Duraklat / devam et |
| `R` veya **Yeni Oyun** butonu | Yeniden başlat |

> Pencere odağı kaybedince (Alt+Tab vb.) oyun otomatik olarak duraklar.

## Temel Özellikler

- Kuş klavye ile yukarı hareket eder, **yer çekimi** ile aşağı iner (hız ve ivme `Bird` sınıfında).
- **En az 3 engel** sağdan sola hareket eder; ekrandan çıkan engel en sağdaki engelin arkasına **yeniden konumlandırılır**. Geniş ekranda (ör. Windows %150 ölçekleme) engel sayısı `PipeLayout.RequiredPipeCount` ile artırılır; böylece engel hiçbir zaman ekranın ortasında birden belirmez.
- Engele veya zemine çarpınca oyun durur ve **GAME OVER** ekranı gösterilir.
- Her geçilen engel **+1 skor**.
- **Yeni Oyun / Yeniden Başlat** (buton ve `R` tuşu), **Duraklat** (`P`).
- Skor, rekor, seviye, hız ve oyun durumu `GameState` sınıfının özellikleriyle yönetilir.

### İsteğe bağlı geliştirmeler (yapıldı)

- ✅ **En yüksek skor dosyada saklanır** (`%AppData%\YMH219-FlappyBird\highscore.txt`). Rekor oyun bitince, oyun ortasında yeniden başlatınca (`R`) ve pencere kapanırken kaydedilir. Dosya okunamazsa (kilitli/izin yok) üzerine yazılmaz.
- ✅ **Seviye ilerledikçe hız artar** (her 5 puanda +0.5 hız) ve boru aralığı daralır.
- ✅ **Ses efekti** (seviye atlama / çarpışma, açılıp kapatılabilir).

## Sınıf Yapısı

```
GameObject (abstract)          → X, Y, Width, Height, Bounds, Update(), Draw()
 ├── Bird                      → yer çekimi, Flap(), HitBox, döndürülmüş çizim
 └── PipePair                  → üst/alt boru, boşluk (gap), CollidesWith(), Reposition()
GameState                      → Score, HighScore, Level, Speed, Status (enum GameStatus)
GameEngine                     → oyun kuralları: Update(), Reset(), Flap(), çarpışma, skor, olaylar
PipeLayout (static)            → engel sayısı ve yeniden konumlandırma hesabı (çizimsiz, test edilebilir)
HighScoreStore                 → rekoru dosyaya yazma/okuma (hata kontrollü), SaveIfHigher()
GamePanel : Panel              → DoubleBuffered çizim yüzeyi (titreme yok)
MainForm                       → Timer, klavye (ProcessCmdKey), butonlar, etiketler
```

**Neden `ProcessCmdKey`?** Form üzerinde buton varken `Space` tuşu odaktaki butona "tıklar". Tuşları form seviyesinde `ProcessCmdKey` içinde yakalayarak bu sorun engellenir.

## Testler

`FlappyBird.Tests` NuGet paketi kullanmayan küçük bir konsol projesidir. Oyunun çizim yapmayan dosyalarını (`GameState`, `HighScoreStore`, `PipeLayout`) bağlantı olarak derler; bu yüzden Windows olmadan da çalışır.

```
dotnet run --project FlappyBird.Tests
```

Tüm testler geçerse çıkış kodu `0`'dır (`34 passed, 0 failed`).

## Ekran Görüntüleri

| Başlangıç | Oyun | Game Over |
|---|---|---|
| ![Başlangıç](screenshots/ekran1.png) | ![Oyun](screenshots/ekran2.png) | ![Game Over](screenshots/ekran3.png) |

> Ekran görüntüleri `screenshots/` klasöründedir.

## Bilinen Sınırlamalar / Geliştirme Notları

- Grafikler GDI+ ile çizilir; sprite/görsel dosya kullanılmamıştır.
- Ses efektleri Windows sistem sesleridir (`SystemSounds`).
- `System.Windows.Forms.Timer` yaklaşık 15–20 ms çözünürlüklüdür; çok yüksek FPS hedeflenmemiştir.
- Form boyutu sabittir (oyun alanı hesapları buna göre yapılmıştır).

## Öğrenci

- **Ad Soyad:** Zübeyir Aslan
- **Öğrenci No:** 240541099
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
