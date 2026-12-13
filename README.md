# Aplikasi Pendaftaran Klinik — Klinik Sehat Sentosa

Aplikasi Desktop Manajemen Klinik menggunakan **VB.NET Windows Forms (.NET 10)** dengan **Database Lokal Relasional SQLite** (`Microsoft.Data.Sqlite`).

## Cara Menjalankan di Visual Studio
1. Ekstrak arsip ZIP ini ke folder lokal Anda.
2. Buka file `PendaftaranKlinik.slnx` menggunakan **Visual Studio**.
3. Pastikan koneksi internet aktif pada build pertama agar NuGet otomatis mengunduh paket `Microsoft.Data.Sqlite` (v10.0.14).
4. Tekan **F5** (Start Debugging). Database lokal `Database\klinik_sehat.db` akan dibuat, dimigrasi otomatis jika sudah ada versi lama, dan diisi data contoh secara otomatis saat pertama kali dijalankan.

## Pembaruan Utama (Pengembangan)
1. **Tampilan UI Modern & Responsif (Designer-Friendly)**
   - Seluruh kontrol bawaan Visual Studio (`TextBox`, `ComboBox`, `NumericUpDown`, `DateTimePicker`, `TabControl`, `Button`, `DataGridView`) diperbarui tampilannya melalui `UiTheme.ApplyModernFormTheme` dengan gaya modern bergaya web (tab dengan garis aksen teal, tombol sudut membulat, input datar dengan highlight fokus, efek hover baris tabel).
   - Kartu KPI di Dashboard, Laporan, dan Stok Obat menyesuaikan lebar secara responsif saat jendela diubah ukurannya, sambil tetap mempertahankan struktur `Panel` standar agar 100% dapat diedit bebas di tab `[Design]` Visual Studio.
2. **Fitur Stok Obat & Farmasi (`FormStokObat`)**
   - Master obat lengkap (kode otomatis `OBT-XXX`, nama, kategori, satuan, stok, stok minimum, harga jual, tanggal kadaluarsa, lokasi rak).
   - Peringatan otomatis status stok (`Tersedia`, `Stok Menipis`, `Habis`, `Mendekati ED`, `Kadaluarsa`).
   - Mutasi cepat (`Restok Masuk`, `Keluar / Rusak`, `Penyesuaian`) dengan pencatatan riwayat mutasi stok (`riwayat_stok_obat`).
   - **Antrean Resep Dokter & Dispensing**: resep dari `FormRekamMedis` otomatis berstatus `Menunggu Farmasi`, dilengkapi pengecekan alergi pasien sebelum diserahkan, pengurangan stok otomatis, pembaruan biaya obat & total bayar, serta ekspor CSV & PDF.
3. **Hak Akses (RBAC) Berbasis Logika Industri Kesehatan + Role `Apoteker`**
   - Pemisahan kewenangan (segregation of duties) dan kerahasiaan rekam medis diterapkan di seluruh menu dan form.
   - Penambahan role **`Apoteker`** dengan akun default siap pakai.
4. **Perbaikan Bug Freeze Saat Ekspor Laporan & Tiket ke PDF**
   - `PrintPreviewDialog` / `PrintDocument` (yang sebelumnya memicu infinite pagination loop dan deadlock dialog *Microsoft Print to PDF*) diganti sepenuhnya dengan **`Helpers/PdfExporter.vb`** — generator PDF 1.4 murni tanpa dependensi eksternal yang menghasilkan file PDF langsung via `SaveFileDialog` secara instan tanpa membekukan sistem.
5. **Scroll Touchpad 2 Jari Responsif (Atas/Bawah & Kanan/Kiri)**
   - `Helpers/TouchpadScrollFilter.vb` mencegat `WM_MOUSEWHEEL`, `WM_MOUSEHWHEEL`, dan `Shift+Scroll` secara global dengan akumulasi delta presisi tinggi (*Precision Touchpad*), memungkinkan scroll vertikal dan horizontal mulus tepat di bawah kursor pada semua tabel (`DataGridView`) dan panel gulir tanpa harus klik terlebih dahulu.

## Akun Demo Default
| Role | Username | Password | Nama Petugas |
| :--- | :--- | :--- | :--- |
| Administrator | `admin` | `admin123` | Administrator Klinik |
| Petugas Loket | `loket` | `loket123` | Siti Rahmawati |
| Dokter | `dokter` | `dokter123` | dr. Andi Pratama |
| Apoteker | `apoteker` | `apotek123` | apt. Rina Melati, S.Farm |

## Matriks Hak Akses (Industri Kesehatan)
| Modul / Fitur | Admin | Petugas Loket | Dokter | Apoteker |
| :--- | :---: | :---: | :---: | :---: |
| Dashboard & Antrean | Penuh | Panggil Antrean | Panggil, Periksa, RM | Pantau + KPI Stok Menipis |
| Pendaftaran & Antrean | CRUD | CRUD | - | - |
| Data Pasien | CRUD | CRUD | Baca Saja (Alergi/Biodata) | Baca Saja (Verifikasi Alergi) |
| Rekam Medis & Billing | CRUD | - (Rahasia Klinis) | CRUD | - (Rahasia Klinis) |
| Stok Obat & Farmasi | CRUD + Dispensing | - | Baca Saja (Cek Ketersediaan) | CRUD + Restok + Dispensing |
| Poliklinik & Dokter | CRUD | Baca Saja | Baca Saja | - |
| Laporan Kunjungan | Penuh (CSV/PDF) | Tanpa Kolom Diagnosis | - | Penuh (CSV/PDF) |
| Manajemen Pengguna | CRUD | - | - | - |

## Struktur Database Lokal Relasional (8 Tabel SQLite)
- `users` — Akun petugas klinik (`Admin`, `Petugas Loket`, `Dokter`, `Apoteker`)
- `poliklinik` — Daftar poliklinik dan tarif administrasi
- `dokter` — Data dokter & jadwal praktik (`id_poli` -> `poliklinik.id_poli`)
- `pasien` — Data master pasien, alergi, & jaminan kesehatan
- `pendaftaran` — Transaksi pendaftaran & antrean (`id_pasien`, `id_poli`, `id_dokter`, `created_by`)
- `rekam_medis` — Hasil pemeriksaan, resep obat, `status_resep`, & billing (`id_daftar` -> `pendaftaran.id_daftar`)
- `obat` — Master stok obat farmasi, harga, stok minimum, dan kadaluarsa
- `riwayat_stok_obat` — Log mutasi stok masuk/keluar/dispensing (`id_obat`, `id_rm`, `petugas`)
