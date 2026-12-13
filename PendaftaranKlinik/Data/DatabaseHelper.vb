Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.Data.Sqlite

Public NotInheritable Class DatabaseHelper
    Private Sub New()
    End Sub

    Private Shared ReadOnly DbFolder As String = Path.Combine(Application.StartupPath, "Database")
    Public Shared ReadOnly DbPath As String = Path.Combine(DbFolder, "klinik_sehat.db")

    Private Shared ReadOnly Property ConnectionString As String
        Get
            Return $"Data Source={DbPath};Foreign Keys=True;"
        End Get
    End Property

    Public Shared Function GetConnection() As SqliteConnection
        If Not Directory.Exists(DbFolder) Then
            Directory.CreateDirectory(DbFolder)
        End If

        Dim conn As New SqliteConnection(ConnectionString)
        conn.Open()
        Using cmd As New SqliteCommand("PRAGMA foreign_keys = ON;", conn)
            cmd.ExecuteNonQuery()
        End Using
        Return conn
    End Function

    Public Shared Function HashPassword(plainText As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = Encoding.UTF8.GetBytes(plainText)
            Dim hash = sha.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b As Byte In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Public Shared Sub InitializeDatabase()
        Using conn = GetConnection()
            Dim schemaSql As String = "
CREATE TABLE IF NOT EXISTS users (
    id_user INTEGER PRIMARY KEY AUTOINCREMENT,
    username TEXT NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    nama_lengkap TEXT NOT NULL,
    role TEXT NOT NULL CHECK (role IN ('Admin', 'Petugas Loket', 'Dokter')),
    aktif INTEGER NOT NULL DEFAULT 1,
    created_at TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS poliklinik (
    id_poli INTEGER PRIMARY KEY AUTOINCREMENT,
    kode_poli TEXT NOT NULL UNIQUE,
    nama_poli TEXT NOT NULL UNIQUE,
    tarif_daftar REAL NOT NULL DEFAULT 50000,
    keterangan TEXT,
    aktif INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS dokter (
    id_dokter INTEGER PRIMARY KEY AUTOINCREMENT,
    kode_dokter TEXT NOT NULL UNIQUE,
    nama_dokter TEXT NOT NULL,
    spesialisasi TEXT NOT NULL,
    id_poli INTEGER NOT NULL,
    jadwal_praktik TEXT NOT NULL,
    no_hp TEXT,
    aktif INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY (id_poli) REFERENCES poliklinik(id_poli) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS pasien (
    id_pasien INTEGER PRIMARY KEY AUTOINCREMENT,
    no_rm TEXT NOT NULL UNIQUE,
    nik TEXT NOT NULL UNIQUE,
    nama_lengkap TEXT NOT NULL,
    tempat_lahir TEXT,
    tanggal_lahir TEXT NOT NULL,
    jenis_kelamin TEXT NOT NULL CHECK (jenis_kelamin IN ('Laki-laki', 'Perempuan')),
    golongan_darah TEXT DEFAULT '-',
    no_hp TEXT NOT NULL,
    alamat TEXT NOT NULL,
    alergi TEXT DEFAULT 'Tidak Ada',
    jenis_jaminan TEXT NOT NULL DEFAULT 'Umum',
    no_jaminan TEXT,
    created_at TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS pendaftaran (
    id_daftar INTEGER PRIMARY KEY AUTOINCREMENT,
    no_pendaftaran TEXT NOT NULL UNIQUE,
    no_antrean TEXT NOT NULL,
    tanggal_kunjungan TEXT NOT NULL,
    waktu_daftar TEXT NOT NULL,
    id_pasien INTEGER NOT NULL,
    id_poli INTEGER NOT NULL,
    id_dokter INTEGER NOT NULL,
    keluhan_utama TEXT NOT NULL,
    jenis_bayar TEXT NOT NULL DEFAULT 'Umum',
    biaya_daftar REAL NOT NULL DEFAULT 0,
    status_antrean TEXT NOT NULL DEFAULT 'Menunggu'
        CHECK (status_antrean IN ('Menunggu', 'Dipanggil', 'Diperiksa', 'Selesai', 'Batal')),
    created_by INTEGER,
    FOREIGN KEY (id_pasien) REFERENCES pasien(id_pasien) ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (id_poli) REFERENCES poliklinik(id_poli) ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (id_dokter) REFERENCES dokter(id_dokter) ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (created_by) REFERENCES users(id_user) ON UPDATE CASCADE ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS rekam_medis (
    id_rm INTEGER PRIMARY KEY AUTOINCREMENT,
    id_daftar INTEGER NOT NULL UNIQUE,
    tanggal_periksa TEXT NOT NULL,
    tekanan_darah TEXT,
    suhu_tubuh REAL DEFAULT 36.5,
    berat_badan REAL DEFAULT 60,
    diagnosis TEXT NOT NULL,
    tindakan TEXT NOT NULL,
    resep_obat TEXT,
    biaya_tindakan REAL NOT NULL DEFAULT 0,
    biaya_obat REAL NOT NULL DEFAULT 0,
    total_bayar REAL NOT NULL DEFAULT 0,
    status_bayar TEXT NOT NULL DEFAULT 'Lunas' CHECK (status_bayar IN ('Lunas', 'Belum Lunas')),
    catatan TEXT,
    FOREIGN KEY (id_daftar) REFERENCES pendaftaran(id_daftar) ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_pendaftaran_tanggal ON pendaftaran(tanggal_kunjungan);
CREATE INDEX IF NOT EXISTS idx_pendaftaran_status ON pendaftaran(status_antrean);
CREATE INDEX IF NOT EXISTS idx_pasien_nama ON pasien(nama_lengkap);
"
            Using cmd As New SqliteCommand(schemaSql, conn)
                cmd.ExecuteNonQuery()
            End Using

            SeedInitialData(conn)
        End Using
    End Sub

    Private Shared Sub SeedInitialData(conn As SqliteConnection)
        Using checkCmd As New SqliteCommand("SELECT COUNT(*) FROM users;", conn)
            Dim count = Convert.ToInt32(checkCmd.ExecuteScalar())
            If count > 0 Then Return
        End Using

        Dim nowStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Dim todayStr = Date.Today.ToString("yyyy-MM-dd")
        Dim yestStr = Date.Today.AddDays(-1).ToString("yyyy-MM-dd")
        Dim twoDaysAgoStr = Date.Today.AddDays(-2).ToString("yyyy-MM-dd")

        Using tx = conn.BeginTransaction()
            Try
                ' 1. Seed Users
                Dim usersData = {
                    ("admin", HashPassword("admin123"), "Administrator Klinik", "Admin"),
                    ("loket", HashPassword("loket123"), "Siti Rahmawati", "Petugas Loket"),
                    ("dokter", HashPassword("dokter123"), "dr. Ahmad Fauzi", "Dokter")
                }
                For Each u In usersData
                    Using cmd As New SqliteCommand("INSERT INTO users (username, password_hash, nama_lengkap, role, aktif, created_at) VALUES (@u, @p, @n, @r, 1, @c);", conn, tx)
                        cmd.Parameters.AddWithValue("@u", u.Item1)
                        cmd.Parameters.AddWithValue("@p", u.Item2)
                        cmd.Parameters.AddWithValue("@n", u.Item3)
                        cmd.Parameters.AddWithValue("@r", u.Item4)
                        cmd.Parameters.AddWithValue("@c", nowStr)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' 2. Seed Poliklinik
                Dim poliData = {
                    ("UMU", "Poli Umum", 50000D, "Pemeriksaan kesehatan umum, surat sehat, dan rujukan"),
                    ("GIG", "Poli Gigi & Mulut", 75000D, "Pemeriksaan gigi, tambal, cabut, dan scaling"),
                    ("KIA", "Poli KIA & Kebidanan", 65000D, "Kesehatan ibu hamil, imunisasi, dan KB"),
                    ("ANA", "Poli Anak", 70000D, "Konsultasi kesehatan bayi, balita, dan anak"),
                    ("MAT", "Poli Mata", 80000D, "Pemeriksaan visus, iritasi, dan kesehatan mata")
                }
                For Each p In poliData
                    Using cmd As New SqliteCommand("INSERT INTO poliklinik (kode_poli, nama_poli, tarif_daftar, keterangan, aktif) VALUES (@k, @n, @t, @ket, 1);", conn, tx)
                        cmd.Parameters.AddWithValue("@k", p.Item1)
                        cmd.Parameters.AddWithValue("@n", p.Item2)
                        cmd.Parameters.AddWithValue("@t", p.Item3)
                        cmd.Parameters.AddWithValue("@ket", p.Item4)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' 3. Seed Dokter (id_poli 1..5 sesuai urutan insert)
                Dim dokterData = {
                    ("DR-001", "dr. Ahmad Fauzi", "Dokter Umum", 1, "Senin - Sabtu, 08:00 - 14:00", "081260112201"),
                    ("DR-002", "dr. Nadia Putri Lestari", "Dokter Umum", 1, "Senin - Jumat, 14:00 - 20:00", "081260112202"),
                    ("DR-003", "drg. Rina Kartika", "Dokter Gigi", 2, "Senin - Sabtu, 09:00 - 16:00", "081260112203"),
                    ("DR-004", "dr. Dewi Sartika, Sp.OG", "Spesialis Kebidanan", 3, "Senin, Rabu, Jumat, 09:00 - 15:00", "081260112204"),
                    ("DR-005", "dr. Hendra Wijaya, Sp.A", "Spesialis Anak", 4, "Selasa, Kamis, Sabtu, 08:30 - 14:30", "081260112205"),
                    ("DR-006", "dr. Budi Santoso, Sp.M", "Spesialis Mata", 5, "Senin - Kamis, 10:00 - 16:00", "081260112206")
                }
                For Each d In dokterData
                    Using cmd As New SqliteCommand("INSERT INTO dokter (kode_dokter, nama_dokter, spesialisasi, id_poli, jadwal_praktik, no_hp, aktif) VALUES (@k, @n, @s, @ip, @j, @hp, 1);", conn, tx)
                        cmd.Parameters.AddWithValue("@k", d.Item1)
                        cmd.Parameters.AddWithValue("@n", d.Item2)
                        cmd.Parameters.AddWithValue("@s", d.Item3)
                        cmd.Parameters.AddWithValue("@ip", d.Item4)
                        cmd.Parameters.AddWithValue("@j", d.Item5)
                        cmd.Parameters.AddWithValue("@hp", d.Item6)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' 4. Seed Pasien
                Dim pasienData = {
                    ("RM-202611-0001", "1271011205950001", "Andi Pratama Siregar", "Medan", "1995-05-12", "Laki-laki", "O", "081370110001", "Jl. Dr. Mansyur No. 45, Medan", "Tidak Ada", "BPJS Kesehatan", "0001458923101"),
                    ("RM-202611-0002", "1271024808980002", "Dina Amelia Nasution", "Binjai", "1998-08-08", "Perempuan", "A", "081370110002", "Jl. Setia Budi No. 112, Medan", "Amoxicillin", "Umum", ""),
                    ("RM-202611-0003", "1271031503870003", "Rizky Ramadhan Lubis", "Medan", "1987-03-15", "Laki-laki", "B", "081370110003", "Jl. Sisingamangaraja No. 88, Medan", "Tidak Ada", "Asuransi Swasta", "ASR-889210"),
                    ("RM-202611-0004", "1271046109010004", "Putri Wulandari", "Deli Serdang", "2001-09-21", "Perempuan", "AB", "081370110004", "Jl. Jamin Ginting Km 7, Medan", "Debu & Dingin", "BPJS Kesehatan", "0001928374651"),
                    ("RM-202611-0005", "1271050411900005", "Bambang Kusumo", "Tebing Tinggi", "1990-11-04", "Laki-laki", "O", "081370110005", "Jl. Gatot Subroto No. 21, Medan", "Tidak Ada", "Umum", ""),
                    ("RM-202611-0006", "1271065502180006", "Aisyah Zahra", "Medan", "2018-02-15", "Perempuan", "A", "081370110006", "Jl. Ringroad Gagak Hitam No. 14, Medan", "Tidak Ada", "Umum", ""),
                    ("RM-202611-0007", "1271072207780007", "Hendra Gunawan", "Pematangsiantar", "1978-07-22", "Laki-laki", "B", "081370110007", "Jl. Iskandar Muda No. 70, Medan", "Sulfa", "BPJS Kesehatan", "0001776521908"),
                    ("RM-202611-0008", "1271086904930008", "Maya Sari Harahap", "Medan", "1993-04-29", "Perempuan", "O", "081370110008", "Jl. Karya Jaya No. 9, Medan", "Tidak Ada", "Asuransi Swasta", "ASR-441092")
                }
                For Each ps In pasienData
                    Using cmd As New SqliteCommand("INSERT INTO pasien (no_rm, nik, nama_lengkap, tempat_lahir, tanggal_lahir, jenis_kelamin, golongan_darah, no_hp, alamat, alergi, jenis_jaminan, no_jaminan, created_at) VALUES (@rm, @nik, @nama, @tmp, @tgl, @jk, @gol, @hp, @alm, @alg, @jj, @nj, @c);", conn, tx)
                        cmd.Parameters.AddWithValue("@rm", ps.Item1)
                        cmd.Parameters.AddWithValue("@nik", ps.Item2)
                        cmd.Parameters.AddWithValue("@nama", ps.Item3)
                        cmd.Parameters.AddWithValue("@tmp", ps.Item4)
                        cmd.Parameters.AddWithValue("@tgl", ps.Item5)
                        cmd.Parameters.AddWithValue("@jk", ps.Item6)
                        cmd.Parameters.AddWithValue("@gol", ps.Item7)
                        cmd.Parameters.AddWithValue("@hp", ps.Item8)
                        cmd.Parameters.AddWithValue("@alm", ps.Item9)
                        cmd.Parameters.AddWithValue("@alg", ps.Item10)
                        cmd.Parameters.AddWithValue("@jj", ps.Item11)
                        cmd.Parameters.AddWithValue("@nj", ps.Item12)
                        cmd.Parameters.AddWithValue("@c", nowStr)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' 5. Seed Pendaftaran (hari ini & 2 hari sebelumnya)
                Dim regPrefixToday = Date.Today.ToString("yyyyMMdd")
                Dim regPrefixYest = Date.Today.AddDays(-1).ToString("yyyyMMdd")
                Dim regPrefixTwo = Date.Today.AddDays(-2).ToString("yyyyMMdd")

                Dim daftarData = {
                    ($"REG-{regPrefixTwo}-001", "UMU-001", twoDaysAgoStr, "08:30", 1, 1, 1, "Demam dan batuk berdahak sejak 3 hari", "BPJS Kesehatan", 0D, "Selesai", 2),
                    ($"REG-{regPrefixYest}-001", "GIG-001", yestStr, "09:15", 2, 2, 3, "Gigi geraham kanan berlubang dan ngilu", "Umum", 75000D, "Selesai", 2),
                    ($"REG-{regPrefixYest}-002", "MAT-001", yestStr, "10:40", 3, 5, 6, "Mata merah dan perih setelah bekerja di depan layar", "Asuransi Swasta", 80000D, "Selesai", 2),
                    ($"REG-{regPrefixToday}-001", "UMU-001", todayStr, "08:10", 4, 1, 1, "Pusing dan tekanan darah terasa tinggi", "BPJS Kesehatan", 0D, "Selesai", 2),
                    ($"REG-{regPrefixToday}-002", "UMU-002", todayStr, "08:45", 5, 1, 1, "Kontrol rutin dan nyeri punggung bawah", "Umum", 50000D, "Diperiksa", 2),
                    ($"REG-{regPrefixToday}-003", "ANA-001", todayStr, "09:05", 6, 4, 5, "Batuk pilek ringan dan nafsu makan menurun", "Umum", 70000D, "Dipanggil", 2),
                    ($"REG-{regPrefixToday}-004", "GIG-001", todayStr, "09:30", 7, 2, 3, "Pembersihan karang gigi (scaling) berkala", "BPJS Kesehatan", 0D, "Menunggu", 2),
                    ($"REG-{regPrefixToday}-005", "KIA-001", todayStr, "10:00", 8, 3, 4, "Kontrol kehamilan rutin trimester kedua", "Asuransi Swasta", 65000D, "Menunggu", 2)
                }
                For Each df In daftarData
                    Using cmd As New SqliteCommand("INSERT INTO pendaftaran (no_pendaftaran, no_antrean, tanggal_kunjungan, waktu_daftar, id_pasien, id_poli, id_dokter, keluhan_utama, jenis_bayar, biaya_daftar, status_antrean, created_by) VALUES (@np, @na, @tgl, @wkt, @ip, @ipo, @idok, @kel, @jb, @bd, @st, @cb);", conn, tx)
                        cmd.Parameters.AddWithValue("@np", df.Item1)
                        cmd.Parameters.AddWithValue("@na", df.Item2)
                        cmd.Parameters.AddWithValue("@tgl", df.Item3)
                        cmd.Parameters.AddWithValue("@wkt", df.Item4)
                        cmd.Parameters.AddWithValue("@ip", df.Item5)
                        cmd.Parameters.AddWithValue("@ipo", df.Item6)
                        cmd.Parameters.AddWithValue("@idok", df.Item7)
                        cmd.Parameters.AddWithValue("@kel", df.Item8)
                        cmd.Parameters.AddWithValue("@jb", df.Item9)
                        cmd.Parameters.AddWithValue("@bd", df.Item10)
                        cmd.Parameters.AddWithValue("@st", df.Item11)
                        cmd.Parameters.AddWithValue("@cb", df.Item12)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' 6. Seed Rekam Medis untuk 4 kunjungan yang sudah Selesai (id_daftar 1..4)
                Dim rmData = {
                    (1, twoDaysAgoStr, "118/78", 37.8D, 66.0D, "ISPA Akut (J06.9)", "Pemeriksaan fisik & edukasi istirahat", "Paracetamol 500mg 3x1, Ambroxol 30mg 3x1", 0D, 0D, 0D, "Lunas", "Ditanggung BPJS Kesehatan"),
                    (2, yestStr, "115/75", 36.6D, 54.0D, "Karies Dentis (K02.9)", "Penambalan sementara & pembersihan kavitas", "Asam Mefenamat 500mg 3x1 (bila nyeri)", 120000D, 35000D, 230000D, "Lunas", "Kontrol ulang 7 hari"),
                    (3, yestStr, "122/80", 36.5D, 72.0D, "Konjungtivitis Ringan (H10.9)", "Pemeriksaan slit-lamp & irigasi mata", "Tetes mata Cendo Lyteers 3x1 tetes", 85000D, 45000D, 210000D, "Lunas", "Kurangi paparan layar berlebih"),
                    (4, todayStr, "135/85", 36.7D, 58.0D, "Cephalgia / Hipertensi Ringan", "Observasi tekanan darah & edukasi diet rendah garam", "Paracetamol 500mg, Amlodipine 5mg 1x1", 0D, 0D, 0D, "Lunas", "Ditanggung BPJS Kesehatan")
                }
                For Each r In rmData
                    Using cmd As New SqliteCommand("INSERT INTO rekam_medis (id_daftar, tanggal_periksa, tekanan_darah, suhu_tubuh, berat_badan, diagnosis, tindakan, resep_obat, biaya_tindakan, biaya_obat, total_bayar, status_bayar, catatan) VALUES (@id, @tgl, @td, @suhu, @bb, @diag, @tind, @resep, @bt, @bo, @tot, @sb, @cat);", conn, tx)
                        cmd.Parameters.AddWithValue("@id", r.Item1)
                        cmd.Parameters.AddWithValue("@tgl", r.Item2)
                        cmd.Parameters.AddWithValue("@td", r.Item3)
                        cmd.Parameters.AddWithValue("@suhu", r.Item4)
                        cmd.Parameters.AddWithValue("@bb", r.Item5)
                        cmd.Parameters.AddWithValue("@diag", r.Item6)
                        cmd.Parameters.AddWithValue("@tind", r.Item7)
                        cmd.Parameters.AddWithValue("@resep", r.Item8)
                        cmd.Parameters.AddWithValue("@bt", r.Item9)
                        cmd.Parameters.AddWithValue("@bo", r.Item10)
                        cmd.Parameters.AddWithValue("@tot", r.Item11)
                        cmd.Parameters.AddWithValue("@sb", r.Item12)
                        cmd.Parameters.AddWithValue("@cat", r.Item13)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                tx.Commit()
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Sub

    Public Shared Function ExecuteDataTable(sql As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn = GetConnection()
            Using cmd As New SqliteCommand(sql, conn)
                AddParameters(cmd, parameters)
                Using reader = cmd.ExecuteReader()
                    For i As Integer = 0 To reader.FieldCount - 1
                        Dim colName = reader.GetName(i)
                        If Not dt.Columns.Contains(colName) Then
                            dt.Columns.Add(colName, GetType(Object))
                        End If
                    Next
                    While reader.Read()
                        Dim row = dt.NewRow()
                        For i As Integer = 0 To reader.FieldCount - 1
                            row(i) = If(reader.IsDBNull(i), DBNull.Value, reader.GetValue(i))
                        Next
                        dt.Rows.Add(row)
                    End While
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Shared Function ExecuteNonQuery(sql As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Integer
        Using conn = GetConnection()
            Using cmd As New SqliteCommand(sql, conn)
                AddParameters(cmd, parameters)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Shared Function ExecuteScalar(sql As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Object
        Using conn = GetConnection()
            Using cmd As New SqliteCommand(sql, conn)
                AddParameters(cmd, parameters)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Private Shared Sub AddParameters(cmd As SqliteCommand, parameters As Dictionary(Of String, Object))
        If parameters Is Nothing Then Return
        For Each kvp In parameters
            cmd.Parameters.AddWithValue(kvp.Key, If(kvp.Value Is Nothing, DBNull.Value, kvp.Value))
        Next
    End Sub

    Public Shared Function GenerateNoRM() As String
        Dim prefix = "RM-" & Date.Today.ToString("yyyyMM") & "-"
        Dim sql = "SELECT COUNT(*) FROM pasien WHERE no_rm LIKE @p;"
        Dim count = Convert.ToInt32(ExecuteScalar(sql, New Dictionary(Of String, Object) From {{"@p", prefix & "%"}}))
        Dim nextNum = count + 1
        Dim candidate = prefix & nextNum.ToString("D4")
        While Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM pasien WHERE no_rm = @rm;", New Dictionary(Of String, Object) From {{"@rm", candidate}})) > 0
            nextNum += 1
            candidate = prefix & nextNum.ToString("D4")
        End While
        Return candidate
    End Function

    Public Shared Function GenerateNoPendaftaran(tgl As Date) As String
        Dim prefix = "REG-" & tgl.ToString("yyyyMMdd") & "-"
        Dim sql = "SELECT COUNT(*) FROM pendaftaran WHERE no_pendaftaran LIKE @p;"
        Dim count = Convert.ToInt32(ExecuteScalar(sql, New Dictionary(Of String, Object) From {{"@p", prefix & "%"}}))
        Dim nextNum = count + 1
        Dim candidate = prefix & nextNum.ToString("D3")
        While Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM pendaftaran WHERE no_pendaftaran = @np;", New Dictionary(Of String, Object) From {{"@np", candidate}})) > 0
            nextNum += 1
            candidate = prefix & nextNum.ToString("D3")
        End While
        Return candidate
    End Function

    Public Shared Function GenerateNoAntrean(idPoli As Integer, kodePoli As String, tgl As Date) As String
        Dim tglStr = tgl.ToString("yyyy-MM-dd")
        Dim sql = "SELECT COUNT(*) FROM pendaftaran WHERE id_poli = @ip AND tanggal_kunjungan = @tgl;"
        Dim count = Convert.ToInt32(ExecuteScalar(sql, New Dictionary(Of String, Object) From {
            {"@ip", idPoli},
            {"@tgl", tglStr}
        }))
        Return $"{kodePoli.ToUpperInvariant()}-{(count + 1).ToString("D3")}"
    End Function
End Class
