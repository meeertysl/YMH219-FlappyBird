# YMH219-FlappyBird — Flappy Bird Benzeri Masaüstü Oyunu

[![Build](https://github.com/meeertysl/YMH219-FlappyBird/actions/workflows/build.yml/badge.svg)](https://github.com/meeertysl/YMH219-FlappyBird/actions/workflows/build.yml)

Windows Forms üzerinde `Timer` ve klavye olayları ile yazılmış Flappy Bird benzeri bir oyun.
Kuşu boşluk tuşuyla zıplatarak borulardan geç, çarpmadan en yüksek skoru yap.
Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

**Öğrenci:** İsmet Mert Uysal — **No:** 250542017

## Kullanılan Teknolojiler
- C# / .NET 8 (Windows Forms)
- `System.Windows.Forms.Timer` (oyun döngüsü, ~60 kare/sn)
- `System.Drawing` (GDI+ ile çizim)
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
Gereksinimler: Windows, Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK.

```bash
git clone https://github.com/meeertysl/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet run --project FlappyBird
```

Visual Studio ile: `FlappyBird.sln` dosyasını açın ve **F5** ile çalıştırın.

## Nasıl Oynanır
| Tuş | İşlev |
|---|---|
| `Boşluk` / `↑` / `W` | Zıpla (ilk basış oyunu başlatır) |
| `R` / `Enter` | Yeni oyun / yeniden başlat |

Kuş yer çekimi ile sürekli aşağı düşer. Boruya veya zemine çarparsan oyun biter ve **Game Over** gösterilir.

## Özellikler
- Yer çekimi ve zıplama ile hareket eden kuş
- Sağdan sola hareket eden engeller; ekran dışına çıkanlar yeniden konumlandırılır
- Her geçilen engelde skor artışı
- Her 5 puanda seviye ve hız artışı
- Zemine veya boruya çarpınca Game Over ve yeniden başlatma
- En yüksek skorun dosyada saklanması (`%AppData%\FlappyBird\highscore.txt`)
- Çift tamponlu çizim (titremesiz görüntü)

## Proje Yapısı
```
FlappyBird/
├── Models/Bird.cs               # Kuşun fiziği (yer çekimi, zıplama, çarpışma kutusu)
├── Models/Pipe.cs               # Engel (boşluk, hareket, çarpışma)
├── Models/Game.cs               # Oyun durumu, skor, seviye, engel yönetimi
├── Services/HighScoreStore.cs   # En yüksek skor dosyası
├── GamePanel.cs                 # Çizim
├── MainForm.cs                  # Zamanlayıcı ve klavye girişi
└── Program.cs
```
Oyun kuralları (`Game`, `Bird`, `Pipe`) arayüzden bağımsızdır; `GamePanel` yalnızca çizer, `MainForm` zamanlayıcı ve girişi yönetir.

## Ekran Görüntüleri
![Oyun ekranı](FlappyBird/ekran1.png)
![Game Over](FlappyBird/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Oyun hızı zamanlayıcıya bağlı sabit adımlarla ilerler; çok yavaş bilgisayarlarda oyun yavaşlayabilir.
- Ses efekti ve farklı zorluk seviyeleri eklenmemiştir.
- Ardışık engellerin boşlukları arasındaki yükseklik farkı sınırlandırılmıştır; böylece oyun her zaman geçilebilir kalır.
