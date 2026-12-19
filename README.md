# Ses ve Özellikleri – Eğitici Oyun

CET372 dönem projesi olarak geliştirilen, **ses ve özellikleri** konusunu etkileşimli aktivitelerle öğreten Unity 2D eğitici oyun.

Oyuncu adını girerek başlar. Karakter, diyaloglar ve mini oyunlar üzerinden ses konusunu adım adım öğrenir.

## Konu Başlıkları ve Aktiviteler

| # | Aktivite | Öğrenme hedefi |
|---|----------|----------------|
| 1 | Kart sınıflandırma (sürükle-bırak) | Yapay ve doğal ses kaynaklarını ayırt etme |
| 2 | Ses hızı simülasyonu | Sesin katı, sıvı ve gazlardaki yayılma hızı |
| 3 | Şimşek ve gök gürültüsü | Işık ile ses arasındaki süreden uzaklık hesaplama |
| 4 | Stüdyo testi ve defter | Malzemelerin ses yalıtımı, boşluk doldurma |
| 5 | Duvar inşa etme | Ses yalıtımı için doğru malzeme kombinasyonu |
| 6 | Meteor mini oyunu | Sesin boşlukta yayılamaması |
| – | Değerlendirme (quiz) | Konu tekrarı ve ölçme |

## Teknik Bilgiler

- **Motor:** Unity (Universal Render Pipeline, 2D)
- **Dil:** C#
- **UI:** Unity UI + TextMesh Pro
- **Yapı:** Tek sahne (`MainScene`). Ekranlar paneller açılıp kapatılarak değişir.
- **Diyaloglar:** `Assets/Diyaloglar` altındaki `DialogueData` ScriptableObject dosyaları. Metinlerde `%isim%` oyuncunun adıyla değiştirilir.

### Önemli Scriptler (`Assets/Scripts`)

- `LocalDialogueController`: diyalog akışı ve satıra bağlı olaylar
- `DragObject` / `DropObject`: sürükle-bırak sınıflandırma
- `SoundSpeedSimulation`: ses hızı simülasyonu
- `LightningActivity`: şimşek aktivitesi
- `StudioTestManager` / `NotebookManager`: stüdyo testi ve not defteri
- `WallBuilderManager`: duvar inşa mini oyunu
- `MeteorMiniGame`: meteor kaçma oyunu
- `QuizManager`: değerlendirme soruları

## Çalıştırma

1. Projeyi Unity Hub ile açın (URP destekli bir Unity sürümü).
2. `Assets/Scenes/MainScene.unity` sahnesini açın.
3. Play tuşuna basın.

## Yazar

Ahmet Yusuf Söylemezoğlu

## Lisans

Tüm hakları saklıdır. Bu proje herkese açık bir lisansla yayınlanmamıştır. Kaynak kodun görüntülenebilir olması kullanma, kopyalama veya dağıtma izni vermez. Ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.
