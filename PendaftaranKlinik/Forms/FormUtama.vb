Public Class FormUtama
    Public Sub New()
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.ApplyModernFormTheme(Me)
        UiTheme.StylePrimaryButton(btnQuickDaftar)
        UiTheme.StylePrimaryButton(btnBukaRm)
        UiTheme.StyleSecondaryButton(btnLihatAntrean)
        UiTheme.StyleSecondaryButton(btnPanggil)
        UiTheme.StyleSecondaryButton(btnPeriksa)
        UiTheme.StyleSecondaryButton(btnRefresh)
        UiTheme.StyleDataGridView(dgvAntreanHariIni)
        UiTheme.StyleDataGridView(dgvRekapPoli)

        UiTheme.ApplyCardBorder(pnlKpi1)
        UiTheme.ApplyCardBorder(pnlKpi2)
        UiTheme.ApplyCardBorder(pnlKpi3)
        UiTheme.ApplyCardBorder(pnlKpi4)
        UiTheme.ApplyCardBorder(pnlQueueCard)
        UiTheme.ApplyCardBorder(pnlPoliCard)

        For Each sbBtn In {btnMenuDashboard, btnMenuPendaftaran, btnMenuPasien, btnMenuRekamMedis, btnMenuStokObat, btnMenuDokterPoli, btnMenuLaporan, btnMenuUser, btnLogout, btnExit}
            UiTheme.ApplyRoundedCorners(sbBtn, 8)
        Next

        AddHandler pnlHeader.Paint, Sub(s, e)
                                        Using p As New Pen(UiTheme.BorderGray, 1)
                                            e.Graphics.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
                                        End Using
                                    End Sub
    End Sub

    Private Sub SetActiveSidebarButton(activeBtn As Button)
        Dim navButtons = {btnMenuDashboard, btnMenuPendaftaran, btnMenuPasien, btnMenuRekamMedis, btnMenuStokObat, btnMenuDokterPoli, btnMenuLaporan, btnMenuUser}
        For Each btn In navButtons
            If btn Is activeBtn Then
                btn.BackColor = UiTheme.PrimaryTeal
                btn.ForeColor = Color.White
                btn.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
                btn.FlatAppearance.MouseOverBackColor = UiTheme.PrimaryDark
            Else
                btn.BackColor = UiTheme.SidebarNavy
                btn.ForeColor = UiTheme.SidebarText
                btn.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
                btn.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover
            End If
        Next
    End Sub

    Private Sub ApplyRolePermissions()
        btnMenuDashboard.Visible = True
        btnMenuPendaftaran.Visible = SessionManager.CanAccessPendaftaran
        btnMenuPasien.Visible = SessionManager.CanViewPasien
        btnMenuRekamMedis.Visible = SessionManager.CanAccessRekamMedis
        btnMenuStokObat.Visible = SessionManager.CanViewStokObat
        btnMenuDokterPoli.Visible = SessionManager.CanViewDokterPoli
        btnMenuLaporan.Visible = SessionManager.CanAccessLaporan
        btnMenuUser.Visible = SessionManager.CanAccessManajemenUser

        ' Susun ulang posisi tombol sidebar yang aktif agar rapi tanpa celah kosong
        Dim navButtons = {btnMenuDashboard, btnMenuPendaftaran, btnMenuPasien, btnMenuRekamMedis, btnMenuStokObat, btnMenuDokterPoli, btnMenuLaporan, btnMenuUser}
        Dim nextY As Integer = 112
        For Each btn In navButtons
            If btn.Visible Then
                btn.Location = New Point(14, nextY)
                nextY += 50
            End If
        Next

        ' Atur tombol aksi cepat di header & tabel antrean sesuai peran klinis
        If SessionManager.CanAccessPendaftaran Then
            btnQuickDaftar.Visible = True
            btnQuickDaftar.Text = "+ Pendaftaran Baru"
        ElseIf SessionManager.IsApoteker Then
            btnQuickDaftar.Visible = True
            btnQuickDaftar.Text = "+ Buka Stok Farmasi"
        ElseIf SessionManager.IsDokter Then
            btnQuickDaftar.Visible = True
            btnQuickDaftar.Text = "+ Input Rekam Medis"
        Else
            btnQuickDaftar.Visible = False
        End If

        btnPanggil.Visible = SessionManager.CanCallQueue
        btnPeriksa.Visible = SessionManager.CanExamineQueue
        btnBukaRm.Visible = SessionManager.CanAccessRekamMedis

        ' Susun ulang tombol toolbar di pnlQueueCard agar tidak ada celah kosong
        Dim toolbarButtons = {btnLihatAntrean, btnPanggil, btnPeriksa, btnBukaRm, btnRefresh}
        Dim nextX As Integer = 18
        For Each tbBtn In toolbarButtons
            If tbBtn.Visible Then
                tbBtn.Location = New Point(nextX, 52)
                nextX += tbBtn.Width + 8
            End If
        Next

        ' Sesuaikan kartu KPI ke-4 untuk Apoteker agar menampilkan alert stok menipis
        If SessionManager.IsApoteker Then
            lblKpi4Title.Text = "STOK OBAT MENIPIS"
            lblKpi4Sub.Text = "Item perlu segera direstok"
        Else
            lblKpi4Title.Text = "PENDAPATAN HARI INI"
            lblKpi4Sub.Text = "Total pendaftaran & tindakan"
        End If
    End Sub

    Private Sub FormUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUserInfo.Text = $"Petugas: {SessionManager.NamaLengkap} ({SessionManager.Role})"
        lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  HH:mm:ss")
        ApplyRolePermissions()
        SetActiveSidebarButton(btnMenuDashboard)
        RefreshDashboard()
        LayoutResponsiveDashboard()
    End Sub

    Private Sub FormUtama_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        LayoutResponsiveDashboard()
    End Sub

    Private Sub LayoutResponsiveDashboard()
        If pnlContent Is Nothing OrElse pnlContent.ClientSize.Width < 400 Then Return
        UiTheme.LayoutHorizontalCards(pnlContent, {pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4}, 24, 24, 20, 16)

        Dim contentW = pnlContent.ClientSize.Width - 48
        Dim gap As Integer = 18
        Dim rightW = Math.Max(300, CInt(Math.Round(contentW * 0.3)))
        Dim leftW = Math.Max(420, contentW - rightW - gap)
        Dim cardTop = pnlKpi1.Bottom + 18
        Dim cardH = Math.Max(240, pnlContent.ClientSize.Height - cardTop - 24)

        pnlQueueCard.SetBounds(24, cardTop, leftW, cardH)
        pnlPoliCard.SetBounds(24 + leftW + gap, cardTop, contentW - leftW - gap, cardH)
    End Sub

    Private Sub ClockTimer_Tick(sender As Object, e As EventArgs) Handles clockTimer.Tick
        lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  HH:mm:ss")
    End Sub

    Private Sub OpenChildDialog(childForm As Form, navButton As Button)
        SetActiveSidebarButton(navButton)
        Using childForm
            childForm.ShowDialog(Me)
        End Using
        SetActiveSidebarButton(btnMenuDashboard)
        RefreshDashboard()
    End Sub

    Private Sub BtnMenuDashboard_Click(sender As Object, e As EventArgs) Handles btnMenuDashboard.Click
        SetActiveSidebarButton(btnMenuDashboard)
        RefreshDashboard()
    End Sub

    Private Sub BtnQuickDaftar_Click(sender As Object, e As EventArgs) Handles btnQuickDaftar.Click
        If SessionManager.CanAccessPendaftaran Then
            OpenChildDialog(New FormPendaftaran(), btnMenuPendaftaran)
        ElseIf SessionManager.IsApoteker Then
            OpenChildDialog(New FormStokObat(), btnMenuStokObat)
        ElseIf SessionManager.IsDokter Then
            OpenChildDialog(New FormRekamMedis(), btnMenuRekamMedis)
        End If
    End Sub

    Private Sub BtnMenuPendaftaran_Click(sender As Object, e As EventArgs) Handles btnMenuPendaftaran.Click
        If Not SessionManager.CanAccessPendaftaran Then Return
        OpenChildDialog(New FormPendaftaran(), btnMenuPendaftaran)
    End Sub

    Private Sub BtnMenuPasien_Click(sender As Object, e As EventArgs) Handles btnMenuPasien.Click
        If Not SessionManager.CanViewPasien Then Return
        OpenChildDialog(New FormPasien(), btnMenuPasien)
    End Sub

    Private Sub BtnMenuRekamMedis_Click(sender As Object, e As EventArgs) Handles btnMenuRekamMedis.Click
        If Not SessionManager.CanAccessRekamMedis Then Return
        OpenChildDialog(New FormRekamMedis(), btnMenuRekamMedis)
    End Sub

    Private Sub BtnMenuStokObat_Click(sender As Object, e As EventArgs) Handles btnMenuStokObat.Click
        If Not SessionManager.CanViewStokObat Then Return
        OpenChildDialog(New FormStokObat(), btnMenuStokObat)
    End Sub

    Private Sub BtnMenuDokterPoli_Click(sender As Object, e As EventArgs) Handles btnMenuDokterPoli.Click
        If Not SessionManager.CanViewDokterPoli Then Return
        OpenChildDialog(New FormDokterPoli(), btnMenuDokterPoli)
    End Sub

    Private Sub BtnMenuLaporan_Click(sender As Object, e As EventArgs) Handles btnMenuLaporan.Click
        If Not SessionManager.CanAccessLaporan Then Return
        OpenChildDialog(New FormLaporan(), btnMenuLaporan)
    End Sub

    Private Sub BtnMenuUser_Click(sender As Object, e As EventArgs) Handles btnMenuUser.Click
        If Not SessionManager.CanAccessManajemenUser Then Return
        OpenChildDialog(New FormManajemenUser(), btnMenuUser)
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshDashboard()
    End Sub

    Private Sub BtnPanggil_Click(sender As Object, e As EventArgs) Handles btnPanggil.Click
        If Not SessionManager.CanCallQueue Then Return
        UpdateSelectedQueueStatus("Dipanggil")
    End Sub

    Private Sub BtnPeriksa_Click(sender As Object, e As EventArgs) Handles btnPeriksa.Click
        If Not SessionManager.CanExamineQueue Then Return
        UpdateSelectedQueueStatus("Diperiksa")
    End Sub

    Private Sub BtnLihatAntrean_Click(sender As Object, e As EventArgs) Handles btnLihatAntrean.Click
        ShowSelectedQueueDetail()
    End Sub

    Private Sub DgvAntreanHariIni_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAntreanHariIni.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedQueueDetail()
    End Sub

    Private Sub ShowSelectedQueueDetail()
        If dgvAntreanHariIni.CurrentRow Is Nothing OrElse dgvAntreanHariIni.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih salah satu antrean pada tabel untuk melihat detailnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idDaftar = Convert.ToInt32(dgvAntreanHariIni.CurrentRow.Cells("id_daftar").Value)
        Dim sql = "
SELECT p.no_pendaftaran, p.no_antrean, p.tanggal_kunjungan, p.waktu_daftar, p.keluhan_utama, p.jenis_bayar, p.biaya_daftar, p.status_antrean,
       ps.no_rm, ps.nik, ps.nama_lengkap, ps.no_hp, ps.alergi,
       pl.nama_poli, d.nama_dokter,
       rm.diagnosis, rm.tindakan, rm.resep_obat, rm.status_resep, rm.total_bayar, rm.status_bayar
FROM pendaftaran p
INNER JOIN pasien ps ON ps.id_pasien = p.id_pasien
INNER JOIN poliklinik pl ON pl.id_poli = p.id_poli
INNER JOIN dokter d ON d.id_dokter = p.id_dokter
LEFT JOIN rekam_medis rm ON rm.id_daftar = p.id_daftar
WHERE p.id_daftar = @id LIMIT 1;"
        Dim dt = DatabaseHelper.ExecuteDataTable(sql, New Dictionary(Of String, Object) From {{"@id", idDaftar}})
        If dt.Rows.Count = 0 Then Return

        Dim r = dt.Rows(0)
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("No. Pendaftaran", Convert.ToString(r("no_pendaftaran"))),
            New KeyValuePair(Of String, String)("No. Antrean", Convert.ToString(r("no_antrean"))),
            New KeyValuePair(Of String, String)("Tanggal & Jam", $"{r("tanggal_kunjungan")} ({r("waktu_daftar")})"),
            New KeyValuePair(Of String, String)("Status Antrean", Convert.ToString(r("status_antrean"))),
            New KeyValuePair(Of String, String)("No. Rekam Medis", Convert.ToString(r("no_rm"))),
            New KeyValuePair(Of String, String)("NIK Pasien", Convert.ToString(r("nik"))),
            New KeyValuePair(Of String, String)("Nama Pasien", Convert.ToString(r("nama_lengkap"))),
            New KeyValuePair(Of String, String)("No. Telepon / HP", Convert.ToString(r("no_hp"))),
            New KeyValuePair(Of String, String)("Riwayat Alergi", Convert.ToString(r("alergi"))),
            New KeyValuePair(Of String, String)("Poliklinik", Convert.ToString(r("nama_poli"))),
            New KeyValuePair(Of String, String)("Dokter Tujuan", Convert.ToString(r("nama_dokter"))),
            New KeyValuePair(Of String, String)("Keluhan Utama", Convert.ToString(r("keluhan_utama"))),
            New KeyValuePair(Of String, String)("Jenis Jaminan", Convert.ToString(r("jenis_bayar"))),
            New KeyValuePair(Of String, String)("Biaya Pendaftaran", UiTheme.FormatRupiah(Convert.ToDecimal(r("biaya_daftar"))))
        }

        ' Kerahasiaan klinis: Diagnosis & Tindakan hanya ditampilkan untuk Dokter dan Admin
        If SessionManager.CanAccessRekamMedis Then
            details.Add(New KeyValuePair(Of String, String)("Diagnosis", If(IsDBNull(r("diagnosis")), "Belum diperiksa", Convert.ToString(r("diagnosis")))))
            details.Add(New KeyValuePair(Of String, String)("Tindakan Medis", If(IsDBNull(r("tindakan")), "-", Convert.ToString(r("tindakan")))))
        End If

        ' Resep obat ditampilkan untuk Dokter, Apoteker, dan Admin
        If SessionManager.CanAccessRekamMedis OrElse SessionManager.IsApoteker Then
            details.Add(New KeyValuePair(Of String, String)("Resep Obat", If(IsDBNull(r("resep_obat")), "-", Convert.ToString(r("resep_obat")))))
            details.Add(New KeyValuePair(Of String, String)("Status Farmasi", If(IsDBNull(r("status_resep")), "-", Convert.ToString(r("status_resep")))))
        End If

        details.Add(New KeyValuePair(Of String, String)("Total Pembayaran", If(IsDBNull(r("total_bayar")), UiTheme.FormatRupiah(Convert.ToDecimal(r("biaya_daftar"))), UiTheme.FormatRupiah(Convert.ToDecimal(r("total_bayar"))))))

        Using frm As New FormDetailData("Detail Kunjungan & Antrean", $"Antrean {r("no_antrean")} — {r("nama_lengkap")}", details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BtnBukaRm_Click(sender As Object, e As EventArgs) Handles btnBukaRm.Click
        If Not SessionManager.CanAccessRekamMedis Then Return
        If dgvAntreanHariIni.CurrentRow Is Nothing OrElse dgvAntreanHariIni.CurrentRow.IsNewRow Then
            OpenChildDialog(New FormRekamMedis(), btnMenuRekamMedis)
            Return
        End If

        Dim idDaftar = Convert.ToInt32(dgvAntreanHariIni.CurrentRow.Cells("id_daftar").Value)
        OpenChildDialog(New FormRekamMedis(idDaftar), btnMenuRekamMedis)
    End Sub

    Public Sub RefreshDashboard()
        Try
            Dim todayStr = Date.Today.ToString("yyyy-MM-dd")
            Dim pToday = New Dictionary(Of String, Object) From {{"@tgl", todayStr}}

            Dim totalPasien = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM pasien;"))
            Dim kunjunganHariIni = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM pendaftaran WHERE tanggal_kunjungan = @tgl AND status_antrean <> 'Batal';", pToday))
            Dim antreanAktif = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM pendaftaran WHERE tanggal_kunjungan = @tgl AND status_antrean IN ('Menunggu', 'Dipanggil', 'Diperiksa');", pToday))

            lblKpiPasien.Text = totalPasien.ToString("N0")
            lblKpiKunjungan.Text = kunjunganHariIni.ToString("N0")
            lblKpiAntrean.Text = antreanAktif.ToString("N0")

            If SessionManager.IsApoteker Then
                Dim stokMenipis = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM obat WHERE aktif = 1 AND stok <= stok_minimum;"))
                lblKpiPendapatan.Text = $"{stokMenipis:N0} Item"
            Else
                Dim sqlPendapatan = "
SELECT COALESCE(SUM(
    CASE
        WHEN rm.id_rm IS NOT NULL THEN rm.total_bayar
        ELSE p.biaya_daftar
    END
), 0)
FROM pendaftaran p
LEFT JOIN rekam_medis rm ON rm.id_daftar = p.id_daftar
WHERE p.tanggal_kunjungan = @tgl AND p.status_antrean <> 'Batal';"
                Dim pendapatanHariIni = Convert.ToDecimal(DatabaseHelper.ExecuteScalar(sqlPendapatan, pToday))
                lblKpiPendapatan.Text = UiTheme.FormatRupiah(pendapatanHariIni)
            End If

            Dim sqlQueue = "
SELECT p.id_daftar,
       p.no_antrean AS 'Antrean',
       p.waktu_daftar AS 'Jam',
       ps.no_rm AS 'No. RM',
       ps.nama_lengkap AS 'Nama Pasien',
       pl.nama_poli AS 'Poliklinik',
       d.nama_dokter AS 'Dokter',
       p.jenis_bayar AS 'Jaminan',
       p.status_antrean AS 'Status'
FROM pendaftaran p
INNER JOIN pasien ps ON ps.id_pasien = p.id_pasien
INNER JOIN poliklinik pl ON pl.id_poli = p.id_poli
INNER JOIN dokter d ON d.id_dokter = p.id_dokter
WHERE p.tanggal_kunjungan = @tgl
ORDER BY p.id_daftar ASC;"
            dgvAntreanHariIni.DataSource = DatabaseHelper.ExecuteDataTable(sqlQueue, pToday)
            If dgvAntreanHariIni.Columns.Contains("id_daftar") Then
                dgvAntreanHariIni.Columns("id_daftar").Visible = False
            End If
            UiTheme.PolishGridColumns(dgvAntreanHariIni)

            Dim sqlRekap = "
SELECT pl.nama_poli AS 'Poliklinik',
       COUNT(p.id_daftar) AS 'Total',
       SUM(CASE WHEN p.status_antrean IN ('Menunggu','Dipanggil','Diperiksa') THEN 1 ELSE 0 END) AS 'Aktif',
       SUM(CASE WHEN p.status_antrean = 'Selesai' THEN 1 ELSE 0 END) AS 'Selesai'
FROM poliklinik pl
LEFT JOIN pendaftaran p ON p.id_poli = pl.id_poli AND p.tanggal_kunjungan = @tgl AND p.status_antrean <> 'Batal'
WHERE pl.aktif = 1
GROUP BY pl.id_poli, pl.nama_poli
ORDER BY pl.nama_poli ASC;"
            dgvRekapPoli.DataSource = DatabaseHelper.ExecuteDataTable(sqlRekap, pToday)
            UiTheme.PolishGridColumns(dgvRekapPoli)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat ringkasan dashboard: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgvAntreanHariIni_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvAntreanHariIni.CellFormatting
        If e.RowIndex < 0 Then Return
        If dgvAntreanHariIni.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub UpdateSelectedQueueStatus(newStatus As String)
        If dgvAntreanHariIni.CurrentRow Is Nothing OrElse dgvAntreanHariIni.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih salah satu antrean pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim idDaftar = Convert.ToInt32(dgvAntreanHariIni.CurrentRow.Cells("id_daftar").Value)
        Dim noAntrean = Convert.ToString(dgvAntreanHariIni.CurrentRow.Cells("Antrean").Value)
        Dim namaPasien = Convert.ToString(dgvAntreanHariIni.CurrentRow.Cells("Nama Pasien").Value)

        Try
            DatabaseHelper.ExecuteNonQuery("UPDATE pendaftaran SET status_antrean = @st WHERE id_daftar = @id;", New Dictionary(Of String, Object) From {
                {"@st", newStatus},
                {"@id", idDaftar}
            })
            RefreshDashboard()
            MessageBox.Show($"Status antrean {noAntrean} ({namaPasien}) diperbarui menjadi '{newStatus}'.",
                            "Status Diperbarui", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui status antrean: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim res = MessageBox.Show("Apakah Anda yakin ingin logout dan kembali ke halaman login?",
                                  "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If res = DialogResult.Yes Then
            clockTimer.Stop()
            SessionManager.Clear()
            Dim frmLogin As New FormLogin()
            frmLogin.Show()
            Me.Close()
        End If
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim res = MessageBox.Show("Apakah Anda yakin ingin keluar dari aplikasi?",
                                  "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If res = DialogResult.Yes Then
            clockTimer.Stop()
            Application.Exit()
        End If
    End Sub
End Class
