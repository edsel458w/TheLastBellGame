# THE LAST BELL

Game 2D *psychological horror* bergaya pixel art, dibuat dengan Unity. Proyek tugas mata kuliah **IFB-303 Teknik Multimedia**, Institut Teknologi Nasional (Itenas).

Raka terbangun di sekolah yang kosong. Jam dinding mati di angka 18.13, dan sosok hitam mengejarnya di lorong. Dengan senter, ia menelusuri lima ruangan, mengumpulkan foto, kunci dan kaset, sampai ia harus menghadapi kenangan tentang Nara dan pintu yang dulu tidak ia buka.

## Alur permainan

| Area | Ruangan | Yang terjadi |
|---|---|---|
| 1 | Ruang Kelas | Pesan misterius, ambil kunci kelas, keluar ke lorong |
| 2 | Lorong | Kejaran pertama: lompati kursi dan masuk lewat pintu |
| 1 | Ruang Kelas (kembali) | Foto Raka & Nara muncul di meja |
| 3 | Ruang Guru | Ambil kaset dan kunci gudang |
| 4 | Gudang | Putar kaset, lalu sembunyi di balik peti dari kejaran kedua |
| 5 | Lorong Terbakar | Kejaran terakhir, kilas balik, dan ending |

## Kontrol

| Tombol | Aksi |
|---|---|
| A / D | Jalan |
| Shift | Lari |
| Space | Lompat |
| C | Jongkok / sembunyi |
| F | Senter |
| E | Periksa / lanjut dialog |

## Cara membuka proyek

1. Pasang **Unity 6000.6.10f1** lewat Unity Hub.
2. Clone repo ini:
   ```
   git clone https://github.com/edsel458w/TheLastBellGame.git
   ```
3. Di Unity Hub pilih **Add → Add project from disk**, lalu pilih folder `TheLastBell`.
4. Buka scene `Assets/Scenes/MainMenu.unity` dan tekan **Play**.

Pembukaan pertama agak lama karena Unity membuat ulang folder `Library`.

## Struktur repo

```
TheLastBell/            Proyek Unity
  Assets/Scenes/        MainMenu dan Area1–Area5
  Assets/Scripts/       Logika game (pemain, musuh, UI, tiap area)
  Assets/Sprites/       Background area, karakter, properti
  Assets/Resources/UI/  Frame menu utama dan layar TERTANGKAP
  Assets/Tests/         PlayMode test alur cerita
aseprite/               File sumber Aseprite (karakter, ruangan, UI)
```

## Tes

Alur cerita diuji dengan 7 PlayMode test di `Assets/Tests/StoryFlowTests.cs`. Jalankan lewat **Window → General → Test Runner → PlayMode → Run All**.

## Tim — Kelompok 6

- Alfarezal Fathir Rivansyah
- Handhika Adhitya Pranata
- Mohammad Imam Tanthowi
- Edsel Sulthan
