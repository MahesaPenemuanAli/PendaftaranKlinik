Public NotInheritable Class SessionManager
    Private Sub New()
    End Sub

    Public Shared Property IdUser As Integer = 0
    Public Shared Property Username As String = String.Empty
    Public Shared Property NamaLengkap As String = String.Empty
    Public Shared Property Role As String = String.Empty

    Public Shared ReadOnly Property IsLoggedIn As Boolean
        Get
            Return IdUser > 0
        End Get
    End Property

    Public Shared ReadOnly Property IsAdmin As Boolean
        Get
            Return String.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared ReadOnly Property IsLoket As Boolean
        Get
            Return String.Equals(Role, "Petugas Loket", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared ReadOnly Property IsDokter As Boolean
        Get
            Return String.Equals(Role, "Dokter", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared ReadOnly Property IsApoteker As Boolean
        Get
            Return String.Equals(Role, "Apoteker", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    ' === ATURAN HAK AKSES BERBASIS LOGIKA INDUSTRI KESEHATAN (RBAC KLINIK) ===

    ''' <summary>Pendaftaran rawat jalan & manajemen antrean: hanya Admin dan Petugas Loket (Admisi).</summary>
    Public Shared ReadOnly Property CanAccessPendaftaran As Boolean
        Get
            Return IsAdmin OrElse IsLoket
        End Get
    End Property

    ''' <summary>Melihat biodata & alergi pasien: semua peran klinis & admisi (Apoteker wajib cek alergi obat).</summary>
    Public Shared ReadOnly Property CanViewPasien As Boolean
        Get
            Return IsAdmin OrElse IsLoket OrElse IsDokter OrElse IsApoteker
        End Get
    End Property

    ''' <summary>Tambah/ubah/hapus master pasien: hanya Admin dan Petugas Loket (Admisi).</summary>
    Public Shared ReadOnly Property CanEditPasien As Boolean
        Get
            Return IsAdmin OrElse IsLoket
        End Get
    End Property

    ''' <summary>Rekam Medis (diagnosis, vital, tindakan, resep): kerahasiaan medis, hanya Dokter & Admin.</summary>
    Public Shared ReadOnly Property CanAccessRekamMedis As Boolean
        Get
            Return IsAdmin OrElse IsDokter
        End Get
    End Property

    ''' <summary>Input & ubah catatan klinis rekam medis: Dokter (utama) & Admin.</summary>
    Public Shared ReadOnly Property CanEditRekamMedis As Boolean
        Get
            Return IsAdmin OrElse IsDokter
        End Get
    End Property

    ''' <summary>Melihat jadwal dokter & tarif poli: Admin, Petugas Loket, dan Dokter.</summary>
    Public Shared ReadOnly Property CanViewDokterPoli As Boolean
        Get
            Return IsAdmin OrElse IsLoket OrElse IsDokter
        End Get
    End Property

    ''' <summary>Mengubah master poliklinik & dokter: hanya Admin.</summary>
    Public Shared ReadOnly Property CanEditDokterPoli As Boolean
        Get
            Return IsAdmin
        End Get
    End Property

    ''' <summary>Melihat ketersediaan stok obat: Admin, Apoteker, dan Dokter (read-only untuk cek stok sebelum meresepkan).</summary>
    Public Shared ReadOnly Property CanViewStokObat As Boolean
        Get
            Return IsAdmin OrElse IsApoteker OrElse IsDokter
        End Get
    End Property

    ''' <summary>Mengelola master obat, restok, dan mutasi stok: khusus Apoteker dan Admin.</summary>
    Public Shared ReadOnly Property CanEditStokObat As Boolean
        Get
            Return IsAdmin OrElse IsApoteker
        End Get
    End Property

    ''' <summary>Menyerahkan obat resep dokter ke pasien (dispensing & potong stok): khusus Apoteker dan Admin.</summary>
    Public Shared ReadOnly Property CanDispenseResep As Boolean
        Get
            Return IsAdmin OrElse IsApoteker
        End Get
    End Property

    ''' <summary>Laporan kunjungan & ekspor PDF/CSV: Admin, Petugas Loket, dan Apoteker.</summary>
    Public Shared ReadOnly Property CanAccessLaporan As Boolean
        Get
            Return IsAdmin OrElse IsLoket OrElse IsApoteker
        End Get
    End Property

    ''' <summary>Manajemen akun pengguna & role: khusus Admin.</summary>
    Public Shared ReadOnly Property CanAccessManajemenUser As Boolean
        Get
            Return IsAdmin
        End Get
    End Property

    ''' <summary>Memanggil pasien pada antrean dashboard: Admin, Petugas Loket, dan Dokter.</summary>
    Public Shared ReadOnly Property CanCallQueue As Boolean
        Get
            Return IsAdmin OrElse IsLoket OrElse IsDokter
        End Get
    End Property

    ''' <summary>Mengubah status antrean ke Diperiksa: Dokter dan Admin.</summary>
    Public Shared ReadOnly Property CanExamineQueue As Boolean
        Get
            Return IsAdmin OrElse IsDokter
        End Get
    End Property

    Public Shared Function GetRoleDescription(roleName As String) As String
        Select Case If(roleName, "").Trim()
            Case "Admin"
                Return "Akses penuh seluruh modul operasional, master data, farmasi, laporan, dan manajemen pengguna."
            Case "Petugas Loket"
                Return "Admisi & Kasir: kelola pendaftaran/antrean, master pasien, lihat jadwal dokter, dan laporan. Tidak dapat membuka diagnosis rekam medis."
            Case "Dokter"
                Return "Tenaga Medis: periksa pasien, kelola rekam medis & resep, lihat alergi pasien, dan cek ketersediaan stok obat (read-only)."
            Case "Apoteker"
                Return "Instalasi Farmasi: kelola master & stok obat, restok/mutasi, serahkan resep dokter, cek alergi pasien (read-only), dan laporan."
            Case Else
                Return "Akses standar petugas klinik."
        End Select
    End Function

    Public Shared Sub SetSession(id As Integer, user As String, nama As String, userRole As String)
        IdUser = id
        Username = user
        NamaLengkap = nama
        Role = userRole
    End Sub

    Public Shared Sub Clear()
        IdUser = 0
        Username = String.Empty
        NamaLengkap = String.Empty
        Role = String.Empty
    End Sub
End Class
