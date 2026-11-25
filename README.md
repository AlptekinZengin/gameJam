# gameJam

Unity ile yapılmış, izometrik görünümlü 2D bir aksiyon oyunu. Mayıs 2026'da 3 kişilik bir ekiple, bir game jam kapsamında geliştirildi. Oyuncu bir elf savaşçıyı yönetir; kılıç, ok, fırlatma silahı ve dash ile iskelet askerlerle savaşır, kontrol noktalarından yeniden doğarak seviyeyi bitirmeye çalışır.

> **Önemli:** Telif nedeniyle üçüncü taraf sanat/karakter paketleri bu depoda **yoktur** (aşağıdaki "Kullanılan hazır paketler" bölümüne bakın). Kod derlenir; ancak paketler Unity'ye elle eklenmeden sahnelerde ve prefab'larda karakter/zemin görselleri eksik görünür.

## Oynanış ve kontroller

Oyun, izometrik bir haritada ızgara tabanlı (4 yönlü) hareket eden bir karakteri kontrol etmeye dayanır.

| Tuş | İşlev |
|---|---|
| W A S D / Yön tuşları | Hareket (4 yön) |
| Sol Shift | Dash (kısa süreli hızlı kaçış, bekleme süresi var) |
| Z | Kılıç saldırısı (yakındaki düşmanlara hasar) |
| X | Fırlatma saldırısı |
| Fare sol tuş | Yay ile ok atma (imleç yönüne) |
| V (basılı tut) | Savunma, alınan hasarı azaltır |
| B | İksir kullan (canın bir kısmını yeniler, hak başına bir kez) |
| Fare tekerleği | Kamerayı yakınlaştır / uzaklaştır |

Mekanikler:

- **Can ve haklar:** Oyuncunun can çubuğu ve 3 hakkı vardır. Can bitince kontrol noktasında yeniden doğar; haklar bitince oyun biter.
- **Ok sistemi:** Sınırlı sayıda ok vardır (varsayılan 4). Düşmanlardan düşen ok paketleri toplanarak yenilenir.
- **Kontrol noktaları (Checkpoint):** Üzerinden geçilince kaydedilir, ölünce oradan devam edilir.
- **İyileşme alanları (HealZone):** İçinde durdukça can yeniler.
- **Düşman yapay zekâsı:** İskelet asker devriye gezer, oyuncuyu fark edince kovalar ve yakınlaşınca saldırır. `EnemySpawner` belirli bir alanda düşman üretir.
- **Arayüz:** Can çubuğu, kalan hak ve ok sayacı (Alptekin Zengin'in arayüz çalışması), ana menüde ses/müzik ayarı ve geçiş (fade) efekti.

## Sahneler

`Assets/Scenes/` altında:

| Sahne | Açıklama |
|---|---|
| `Main_Menu` | Ana menü: Başla, ses ayarları, Çıkış. Başla, geçiş efektiyle `Level_01`'i yükler. |
| `Level_01` | Ana oyun seviyesi (izometrik harita, düşmanlar, kontrol noktaları, arayüz). |
| `GameOver_Scene` | Oyun sonu ekranı: görsel bir süre gösterilir, ekran kararır ve ana menüye dönülür. |
| `Mechanic_Test` | Mekanik denemeleri için test sahnesi. |
| `SampleScene`, `New Scene`, `Demo` | Deneme / artık sahneler (`Demo`, kaldırılan bir paketin demo sahnesinden kalmadır). |

Build ayarlarındaki sahneler: `Main_Menu`, `Mechanic_Test`, `SampleScene`, `Level_01`.

Kendi yazdığımız scriptler `Assets/Scripts/` (kamera, izometrik derinlik sıralama, kontrol noktaları, can/ok arayüzleri, spawner, iyileşme alanı), `Assets/Scripts/Oyuncu-ve-Dusman/` (oyuncu hareketi ve saldırısı `PlayerManager`, can sistemi `PlayerHealth`, ok ve iksir, düşman yapay zekâsı ve canı) ve `Assets/Scenes/` (`MenuManager`, `SesKontrol`, `GameOverBasit`) altındadır.

## Unity sürümü ve açma

- **Unity 6000.3.10f1** (Unity 6, URP 2D Renderer)
- Girdi için eski `Input` yöntemi kullanılır (`Input.GetAxisRaw`, `Input.GetKeyDown`).

Açmak için:

1. Depoyu klonlayın.
2. Unity Hub'dan **Add > Add project from disk** ile klasörü ekleyin ve belirtilen sürümle açın.
3. İlk açılışta paketler (`Packages/manifest.json`) otomatik indirilir.
4. Aşağıdaki hazır paketleri belirtilen klasörlere ekleyin, sonra `Assets/Scenes/Main_Menu` sahnesinden oynayın.

## Kullanılan hazır paketler

Aşağıdaki paketlerin lisansları yeniden dağıtıma izin vermediği için depoya **konmamıştır**. Kendi kopyanızı edinip belirtilen klasöre koyarsanız sahneler ve prefab'lar çalışır. Aranacak adlar paketlerin klasör adlarıdır; satın alma/indirme kaynağı olarak Unity Asset Store ve itch.io'da bu adlarla arama yapabilirsiniz.

| Paket | Yazar / Yapımcı | Nereden aranmalı | Konulacak klasör |
|---|---|---|---|
| **Skeletons Pack** (CommonSoldier iskelet düşman, demo scriptleri dahil) | Pixel Art Studio | Unity Asset Store: "Skeletons Pack" | `Assets/PixelArtStudio/` |
| **Free 32x32 Isometric Tileset Pack** (izometrik tile'lar, elf savaşçı animasyonları ve oyuncu scriptleri) | paketin kendi Readme dosyasına bakın | Asset Store / itch.io: "Free 32x32 Isometric Tileset Pack" | `Assets/dışar/Free 32x32 Isometric Tileset Pack/` |
| **MINIFANTASY - Forgotten Plains** (çiçek, ağaç, su, uçurum vb. süsler) | Krishna Palacio | itch.io: "Minifantasy Forgotten Plains" (Krishna Palacio) | `Assets/dışar/KrishnaPalacio/MINIFANTASY - Forgotten Plains/` (ortak dosyalar: `Assets/dışar/KrishnaPalacio/MinifantasyCommon/`) |
| **gotg-vec-2** (vektör bina SVG'leri) | kaynak ekip tarafından eklenecek | "gotg-vec-2" | `Assets/dışar/gotg-vec-2/` |
| **isometric-parts** (kristal / çukur izometrik parçaları) | kaynak ekip tarafından eklenecek | "isometric-parts" | `Assets/dışar/isometric-parts/` ve `Assets/Sprites/isometric-parts/` |

Notlar:

- Orijinal projede bu paketlerden gelen dosyaların `.meta` (GUID) kayıtları vardı. Paketi kendiniz içe aktardığınızda GUID'ler farklı olabilir; bu durumda sahnelerdeki eksik (missing) referansları elle yeniden bağlamanız gerekir.
- Oyuncu ve düşman kodu (`PlayerManager`, `PlayerHealth`, `ArrowManager`, `PotionManager`, `EnemyAI`, `EnemyHealth`) ekip tarafından paketlerin örnek kodundan geliştirildi; paket klasörlerinden çıkarılıp `Assets/Scripts/Oyuncu-ve-Dusman/` altına taşındı (Unity GUID'leri korundu, prefab bağlantıları paketler eklenince çalışır).
- Unity örnek içeriği (`TextMesh Pro/Examples & Extras`) depodan çıkarıldı; gerekirse TMP Essentials/Extras'ı Unity'den yeniden içe aktarabilirsiniz.

## Kenney

`Assets/kenney_isometric-roads-water` (ve `Assets/Sprites/kenney_isometric-roads-water`) içindeki izometrik yol ve su görselleri **Kenney** (Kenney Vleugels, [kenney.nl](https://kenney.nl)) tarafından hazırlanmıştır ve **CC0** lisanslıdır. Teşekkürler!

Ayrıca TextMesh Pro, Unity'nin kendi paketidir; `Assets/TextMesh Pro/Fonts` altındaki Liberation Sans yazı tipi SIL Open Font License ile gelir.

## Ekip

- **CodeCraftsman-78**: depo sahibi, oyun geliştirme
- **Songül Duran** ([songulduran](https://github.com/songulduran))
- **Alptekin Zengin** ([AlptekinZengin](https://github.com/AlptekinZengin)): arayüz (UI)

Bu herkese açık depo temizlenmiş bir sürümdür; ekibin tam geliştirme geçmişi (commit'ler, dallar) özel olarak saklanmaktadır.
