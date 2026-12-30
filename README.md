# Elmas Hırsızları

*Dijital Oyunlarda Yapay Zekâ – 2026-2027 Güz Dönemi Dönem Sonu Projesi*

Yapay zekâlı ortağınızla gece bir müzeye girip ünlü bir elması çalıyorsunuz. Rakip bir hırsız elması
kapıp kaçar; onu kovalar, kırdığı kelebek sergisini toparlar ve elması kaçış minibüsünde şoför gelene
kadar korursunuz.

| | |
|---|---|
| **Ekip** | Safa Maraşlıoğlu, Ufuk Furkan Tuyğun (görev dağılımı Trello'da) |
| **Unity sürümü** | Unity 6 (6000.x LTS), Input System paketi |
| **Trello** | https://trello.com/b/cIdQtDoQ |
| **Durum** | v0.1-oneri – proje önerisi ve depo iskeleti |

## Kontroller

| Eylem | Klavye / Fare | Gamepad |
|-------|---------------|---------|
| Move (hareket) | WASD | Sol çubuk |
| Sprint (koşma – ses üretir) | Sol Shift | Sol tetik / L3 |
| Interact (eşya al, kapı aç, yardımcıyla konuş) | E | Güney tuşu (A / ✕) |
| **YZ hata ayıklama görünümü** | **F1** | Select / View |
| Pause (duraklat) | Esc | Start |

## Görevler

1. **Depo (Yol)** – Ortak 3 yoldan en ucuzunu seçip yolu gösterir; kapı kapanınca yol yeniden hesaplanır.
2. **Sergi salonları (Gizlilik)** – 2 bekçiye yakalanmadan elmasa ulaş.
3. **Ana hol (Kovalamaca)** – Elması kapan rakip hırsızı yakala.
4. **Kelebek salonu (Sürü)** – Kelebekleri lazer alarmını doldurmadan kafese geri götür.
5. **Yükleme rampası (Hırsız)** – Minibüsteki elması şoför gelene kadar rakip hırsızdan koru.

## Derlemeyi çalıştırma

1. `Builds/` klasöründeki (ya da GitHub Releases'teki) `ElmasHirsizlari_Windows.zip` dosyasını indirin.
2. Zip'i bir klasöre açın.
3. `ElmasHirsizlari.exe` dosyasını çalıştırın.

## Projeyi Unity'de açma

1. Depoyu klonlayın: `git clone https://github.com/Oxeen46/yapayzeka-ders-Projesi.git`
2. Unity Hub → **Add project from disk** → depodaki `UnityProjesi/elmasHirsizlari` klasörünü seçin.
3. Unity 6000.3.27f1 ile açın; ilk açılışta `Library/` yeniden oluşturulur.
4. `Assets/Scenes/Main.unity` sahnesini açıp Play'e basın.

## Klasör yapısı

`Assets/` yolları `UnityProjesi/elmasHirsizlari/` klasörünün içindedir.

```
Assets/Scripts/Safa/Algo/   Perception, FSM, Guard, Pathfinding, Flock
Assets/Scripts/Safa/        Quests, UI (Debug/AIDebugView.cs: F1), Audio, Visual, Editor
Assets/Scripts/Ufuk/Algo/   BehaviourTree, Companion, Fuzzy, Steering, Runaway, GOAP, Thief
Assets/Scripts/Ufuk/        Player (hareket, can, kamera)
Assets/Tests/Editor/        Otomatik testler
Docs/                       Öneri belgesi, mimari diyagram, teknik rapor
Builds/                     Windows derlemesi (final)
```

Varlık kaynakları için bkz. [CREDITS.md](CREDITS.md).
