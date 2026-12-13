# Aplikasi Pendaftaran Klinik — Klinik Sehat Sentosa

Projek Akhir Pemrograman Visual menggunakan **VB.NET Windows Forms (.NET 10)** dengan **Database Lokal Relasional SQLite** (`Microsoft.Data.Sqlite`).

## Cara Menjalankan di Visual Studio
1. Ekstrak arsip ZIP ini ke folder lokal Anda.
2. Buka file `PendaftaranKlinik.slnx` menggunakan **Visual Studio**.
3. Pastikan koneksi internet aktif pada build pertama agar NuGet otomatis mengunduh paket `Microsoft.Data.Sqlite` (v9.0.0).
4. Tekan **F5** (Start Debugging). Database lokal `Database\klinik_sehat.db` akan dibuat dan diisi data contoh secara otomatis pada saat aplikasi pertama kali dijalankan.

## Akun Demo Default
| Role | Username | Password |
| :--- | :--- | :--- |
| Administrator | `admin` | `admin123` |
| Petugas Loket | `loket` | `loket123` |
| Dokter | `dokter` | `dokter123` |

## Daftar Form & Modul (8 Form Terhubung)
1. **FormLogin** — Autentikasi petugas (SHA-256 hash) + validasi input.
2. **FormUtama** — Dashboard operasional klinik real-time (4 kartu KPI, antrean hari ini dengan aksi cepat Panggil/Periksa/Rekam Medis, rekap per poliklinik, navigasi sidebar, jam real-time).
3. **FormPendaftaran** — Pendaftaran pasien rawat jalan, nomor pendaftaran & antrean otomatis per poli per hari (`UMU-001`, `GIG-001`, dst.), filter tanggal/poli/status, pencarian, dan **Cetak Tiket Antrean** (`PrintPreviewDialog`).
4. **FormPasien** — Master data pasien & No. Rekam Medis otomatis (`RM-YYYYMM-XXXX`), validasi NIK 16 digit & duplikasi, filter jaminan, pencarian, ekspor CSV.
5. **FormDokterPoli** — Master Poliklinik & Master Dokter (2 tab berelasi melalui Foreign Key `id_poli`).
6. **FormRekamMedis** — Input tanda vital, diagnosis, tindakan medis, resep obat, kalkulasi billing otomatis, dan pembaruan status antrean ke `Selesai`.
7. **FormLaporan** — Filter rentang tanggal, poliklinik, status, dan jaminan; ringkasan KPI periode; **Ekspor CSV** (UTF-8 BOM siap Excel); dan **Cetak Laporan** landscape.
8. **FormManajemenUser** — Pengelolaan akun dan hak akses petugas (khusus Admin).

## Struktur Database Lokal Relasional (6 Tabel SQLite)
- `users` — Akun petugas klinik (`Admin`, `Petugas Loket`, `Dokter`)
- `poliklinik` — Daftar poliklinik dan tarif administrasi
- `dokter` — Data dokter & jadwal praktik (`id_poli` -> `poliklinik.id_poli`)
- `pasien` — Data master pasien & jaminan kesehatan
- `pendaftaran` — Transaksi pendaftaran & antrean (`id_pasien`, `id_poli`, `id_dokter`, `created_by`)
- `rekam_medis` — Hasil pemeriksaan & billing (`id_daftar` -> `pendaftaran.id_daftar`)
