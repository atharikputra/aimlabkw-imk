# Aimlab Unity Trainer

Project Unity sederhana untuk latihan aim bergaya FPS. Pemain masuk dari menu utama, mengatur sensitivity dan suara, lalu menjalankan sesi latihan berdurasi singkat dengan target yang muncul secara acak.

## Fitur

- Gameplay first-person dengan kontrol mouse.
- Sistem countdown sebelum match dimulai.
- Timer sesi latihan.
- Score bertambah saat target berhasil ditembak.
- Target otomatis muncul kembali setelah dihancurkan.
- Pengaturan sensitivity bergaya Valorant.
- Toggle suara untuk efek `PopSFX`.
- Pembatas FPS lewat `FPSManager`.

## Teknologi

- Unity `6000.3.9f1`
- Universal Render Pipeline `17.3.0`
- Unity Input System `1.18.0`
- TextMesh Pro

## Struktur Project

```text
Assets/
  Scenes/
    AimlabScene.unity
  TutorialInfo/
    Scripts/
      GameManager.cs
      PlayerShoot.cs
      MouseLook.cs
      TargetSpawner.cs
      Target.cs
      FPSManager.cs
  Sphere.prefab
  Target.mat
  PopSFX.mp3
  InputSystem_Actions.inputactions
Packages/
  manifest.json
ProjectSettings/
  ProjectVersion.txt
```

## Cara Menjalankan

1. Install Unity Editor versi `6000.3.9f1` atau versi Unity 6 yang kompatibel.
2. Buka project ini melalui Unity Hub.
3. Tunggu Unity menyelesaikan proses import asset dan package.
4. Buka scene:

```text
Assets/Scenes/AimlabScene.unity
```

5. Tekan tombol Play di Unity Editor.
6. Dari main menu, atur sensitivity atau suara jika perlu, lalu mulai game.

## Cara Bermain

- Gerakkan mouse untuk melihat sekitar.
- Klik kiri untuk menembak.
- Tembak target berbentuk sphere untuk mendapatkan score.
- Setelah target kena, target baru akan muncul otomatis.
- Saat waktu habis, game akan menampilkan score akhir.

## Script Utama

### `GameManager.cs`

Mengatur alur game dari menu, settings, countdown, match aktif, hingga endgame. Script ini juga menyimpan score, timer, suara, dan pengaturan sensitivity.

### `PlayerShoot.cs`

Menangani input klik kiri dan raycast dari tengah kamera. Jika raycast mengenai object dengan komponen `Target`, score akan bertambah dan target dihancurkan.

### `MouseLook.cs`

Mengatur rotasi kamera dan badan player menggunakan Unity Input System. Sensitivity menggunakan multiplier yang disesuaikan dengan gaya Valorant.

### `TargetSpawner.cs`

Mengatur area spawn target, jumlah maksimal target di layar, dan membuat target baru ketika target lama dihancurkan.

### `Target.cs`

Script sederhana pada target. Saat terkena tembakan, target memberi tahu spawner untuk membuat target baru, lalu menghancurkan dirinya sendiri.

### `FPSManager.cs`

Mengatur target frame rate dan VSync agar gameplay terasa stabil.

## Catatan Development

- Folder `Library/`, `Temp/`, `Logs/`, dan cache Unity tidak perlu dimasukkan ke repository.
- File penting yang perlu disimpan biasanya berada di `Assets/`, `Packages/`, dan `ProjectSettings/`.
- Jika ada error input, pastikan package `Input System` aktif dan scene memakai setup input yang sesuai.

## Rencana Pengembangan

- Menambahkan accuracy percentage.
- Menambahkan hit/miss counter.
- Menambahkan mode latihan berbeda.
- Menambahkan leaderboard lokal.
- Menambahkan menu pause.
- Menambahkan build release untuk Windows.

## Lisensi

Belum ada lisensi yang ditentukan. Tambahkan file `LICENSE` jika project ini akan dibagikan secara publik.
