Imports System.Drawing.Printing

Public Class FormPendaftaran
    Private _selectedId As Integer = 0
    Private _isLoading As Boolean = False
    Private _poliTable As DataTable

    Private _printAntrean As String = ""
    Private _printNoDaftar As String = ""
    Private _printTanggal As String = ""
    Private _printPasien As String = ""
    Private _printPoli As String = ""
    Private _printDokter As String = ""
    Private _printBayar As String = ""

    Public Sub New()
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.EnableDoubleBuffering(Me)
        UiTheme.StyleSecondaryButton(btnBaru)
        UiTheme.StylePrimaryButton(btnSimpan)
        UiTheme.StyleSecondaryButton(btnUbah)
        UiTheme.StyleDangerButton(btnHapus)
        UiTheme.StyleSecondaryButton(btnLihat)
        UiTheme.StyleSecondaryButton(btnCetakTiket)
        UiTheme.StyleSecondaryButton(btnRekamMedis)
        UiTheme.StyleSecondaryButton(btnPasienBaru)
        UiTheme.StyleDataGridView(dgvDaftar)
        UiTheme.ApplyCardBorder(pnlFormCard)
        UiTheme.ApplyCardBorder(pnlGridCard)

        AddHandler pnlTop.Paint, Sub(s, e)
                                     Using p As New Pen(UiTheme.BorderGray, 1)
                                         e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1)
                                     End Using
                                 End Sub
    End Sub

    Private Sub FormPendaftaran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isLoading = True
        Try
            cboStatus.SelectedIndex = 0
            cboJenisBayar.SelectedIndex = 0
            cboFilterStatus.SelectedIndex = 0
            LoadLookups()
            ResetForm()
        Finally
            _isLoading = False
        End Try
        LoadData()
    End Sub

    Private Sub BtnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        ResetForm()
    End Sub

    Private Sub BtnLihat_Click(sender As Object, e As EventArgs) Handles btnLihat.Click
        ShowSelectedRegistrationDetail()
    End Sub

    Private Sub DgvDaftar_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDaftar.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedRegistrationDetail()
    End Sub

    Private Sub ShowSelectedRegistrationDetail()
        If dgvDaftar.CurrentRow Is Nothing OrElse dgvDaftar.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih data pendaftaran pada tabel terlebih dahulu untuk melihat detailnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvDaftar.CurrentRow
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("No. Pendaftaran", Convert.ToString(r.Cells("No. Pendaftaran").Value)),
            New KeyValuePair(Of String, String)("No. Antrean", Convert.ToString(r.Cells("Antrean").Value)),
            New KeyValuePair(Of String, String)("Tanggal & Jam", $"{r.Cells("Tanggal").Value} ({r.Cells("Jam").Value})"),
            New KeyValuePair(Of String, String)("Status Antrean", Convert.ToString(r.Cells("Status").Value)),
            New KeyValuePair(Of String, String)("No. Rekam Medis", Convert.ToString(r.Cells("No. RM").Value)),
            New KeyValuePair(Of String, String)("Nama Pasien", Convert.ToString(r.Cells("Nama Pasien").Value)),
            New KeyValuePair(Of String, String)("Poliklinik", Convert.ToString(r.Cells("Poliklinik").Value)),
            New KeyValuePair(Of String, String)("Dokter Tujuan", Convert.ToString(r.Cells("Dokter").Value)),
            New KeyValuePair(Of String, String)("Jenis Pembayaran", Convert.ToString(r.Cells("Jenis Bayar").Value)),
            New KeyValuePair(Of String, String)("Biaya Pendaftaran", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Biaya Daftar").Value))),
            New KeyValuePair(Of String, String)("Keluhan Utama", Convert.ToString(r.Cells("Keluhan").Value))
        }
        Using frm As New FormDetailData("Detail Pendaftaran Kunjungan", $"{r.Cells("Antrean").Value} — {r.Cells("Nama Pasien").Value}", details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub ChkFilterTanggal_CheckedChanged(sender As Object, e As EventArgs) Handles chkFilterTanggal.CheckedChanged
        dtpFilterTanggal.Enabled = chkFilterTanggal.Checked
        If Not _isLoading Then LoadData()
    End Sub

    Private Sub DtpFilterTanggal_ValueChanged(sender As Object, e As EventArgs) Handles dtpFilterTanggal.ValueChanged
        If Not _isLoading Then LoadData()
    End Sub

    Private Sub CboFilterPoli_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterPoli.SelectedIndexChanged
        If Not _isLoading Then LoadData()
    End Sub

    Private Sub CboFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterStatus.SelectedIndexChanged
        If Not _isLoading Then LoadData()
    End Sub

    Private Sub TxtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        If Not _isLoading Then LoadData()
    End Sub

    Private Sub DgvDaftar_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvDaftar.CellFormatting
        If e.RowIndex >= 0 AndAlso dgvDaftar.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub LoadLookups()
        Dim dtPasien = DatabaseHelper.ExecuteDataTable("SELECT id_pasien, (no_rm || ' - ' || nama_lengkap) AS label_pasien, jenis_jaminan FROM pasien ORDER BY nama_lengkap ASC;")
        cboPasien.DisplayMember = "label_pasien"
        cboPasien.ValueMember = "id_pasien"
        cboPasien.DataSource = dtPasien

        _poliTable = DatabaseHelper.ExecuteDataTable("SELECT id_poli, kode_poli, nama_poli, tarif_daftar FROM poliklinik WHERE aktif = 1 ORDER BY nama_poli ASC;")
        cboPoli.DisplayMember = "nama_poli"
        cboPoli.ValueMember = "id_poli"
        cboPoli.DataSource = _poliTable

        Dim dtFilterPoli = _poliTable.Copy()
        Dim rowAll = dtFilterPoli.NewRow()
        rowAll("id_poli") = 0
        rowAll("kode_poli") = ""
        rowAll("nama_poli") = "Semua Poliklinik"
        rowAll("tarif_daftar") = 0
        dtFilterPoli.Rows.InsertAt(rowAll, 0)
        cboFilterPoli.DisplayMember = "nama_poli"
        cboFilterPoli.ValueMember = "id_poli"
        cboFilterPoli.DataSource = dtFilterPoli

        LoadDokterBySelectedPoli()
    End Sub

    Private Sub LoadDokterBySelectedPoli()
        If cboPoli.SelectedValue Is Nothing OrElse TypeOf cboPoli.SelectedValue Is DataRowView Then Return
        Dim idPoli = Convert.ToInt32(cboPoli.SelectedValue)
        Dim dtDok = DatabaseHelper.ExecuteDataTable(
            "SELECT id_dokter, (nama_dokter || ' (' || jadwal_praktik || ')') AS label_dokter FROM dokter WHERE id_poli = @ip AND aktif = 1 ORDER BY nama_dokter ASC;",
            New Dictionary(Of String, Object) From {{"@ip", idPoli}})
        cboDokter.DisplayMember = "label_dokter"
        cboDokter.ValueMember = "id_dokter"
        cboDokter.DataSource = dtDok
    End Sub

    Private Sub CboPasien_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPasien.SelectedIndexChanged
        If _isLoading OrElse _selectedId > 0 Then Return
        Dim drv = TryCast(cboPasien.SelectedItem, DataRowView)
        If drv Is Nothing Then Return
        Dim jaminan = Convert.ToString(drv("jenis_jaminan"))
        If cboJenisBayar.Items.Contains(jaminan) Then
            cboJenisBayar.SelectedItem = jaminan
        End If
    End Sub

    Private Sub OnPoliOrDateChanged(sender As Object, e As EventArgs) Handles cboPoli.SelectedIndexChanged, dtpTanggal.ValueChanged
        If _isLoading Then Return
        LoadDokterBySelectedPoli()
        If _selectedId = 0 Then
            RefreshAutoNumbers()
            UpdateTarifByJenisBayar(Nothing, EventArgs.Empty)
        End If
    End Sub

    Private Sub UpdateTarifByJenisBayar(sender As Object, e As EventArgs) Handles cboJenisBayar.SelectedIndexChanged
        If _isLoading Then Return
        If cboJenisBayar.SelectedItem IsNot Nothing AndAlso cboJenisBayar.SelectedItem.ToString() = "BPJS Kesehatan" Then
            numBiayaDaftar.Value = 0
            Return
        End If

        Dim drv = TryCast(cboPoli.SelectedItem, DataRowView)
        If drv IsNot Nothing Then
            numBiayaDaftar.Value = Convert.ToDecimal(drv("tarif_daftar"))
        End If
    End Sub

    Private Sub RefreshAutoNumbers()
        txtNoDaftar.Text = DatabaseHelper.GenerateNoPendaftaran(dtpTanggal.Value.Date)
        Dim drv = TryCast(cboPoli.SelectedItem, DataRowView)
        If drv IsNot Nothing Then
            Dim idPoli = Convert.ToInt32(drv("id_poli"))
            Dim kode = Convert.ToString(drv("kode_poli"))
            txtNoAntrean.Text = DatabaseHelper.GenerateNoAntrean(idPoli, kode, dtpTanggal.Value.Date)
        End If
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        errProvider.Clear()
        dtpTanggal.Value = Date.Today
        If cboPasien.Items.Count > 0 Then cboPasien.SelectedIndex = 0
        If cboPoli.Items.Count > 0 Then cboPoli.SelectedIndex = 0
        LoadDokterBySelectedPoli()
        cboJenisBayar.SelectedIndex = 0
        cboStatus.SelectedIndex = 0
        txtKeluhan.Clear()
        RefreshAutoNumbers()
        UpdateTarifByJenisBayar(Nothing, EventArgs.Empty)
    End Sub

    Private Sub LoadData()
        Try
            Dim kw = txtCari.Text.Trim()
            Dim sql = "
SELECT p.id_daftar,
       p.no_pendaftaran AS 'No. Pendaftaran',
       p.no_antrean AS 'Antrean',
       p.tanggal_kunjungan AS 'Tanggal',
       p.waktu_daftar AS 'Jam',
       ps.no_rm AS 'No. RM',
       ps.nama_lengkap AS 'Nama Pasien',
       pl.nama_poli AS 'Poliklinik',
       d.nama_dokter AS 'Dokter',
       p.jenis_bayar AS 'Jenis Bayar',
       p.biaya_daftar AS 'Biaya Daftar',
       p.status_antrean AS 'Status',
       p.keluhan_utama AS 'Keluhan',
       p.id_pasien,
       p.id_poli,
       p.id_dokter
FROM pendaftaran p
INNER JOIN pasien ps ON ps.id_pasien = p.id_pasien
INNER JOIN poliklinik pl ON pl.id_poli = p.id_poli
INNER JOIN dokter d ON d.id_dokter = p.id_dokter
WHERE (p.no_pendaftaran LIKE @kw OR p.no_antrean LIKE @kw OR ps.no_rm LIKE @kw OR ps.nama_lengkap LIKE @kw OR d.nama_dokter LIKE @kw)"
            Dim prm As New Dictionary(Of String, Object) From {{"@kw", $"%{kw}%"}}

            If chkFilterTanggal.Checked Then
                sql &= " AND p.tanggal_kunjungan = @tgl"
                prm.Add("@tgl", dtpFilterTanggal.Value.ToString("yyyy-MM-dd"))
            End If

            If cboFilterPoli.SelectedValue IsNot Nothing AndAlso Not TypeOf cboFilterPoli.SelectedValue Is DataRowView Then
                Dim idPoli = Convert.ToInt32(cboFilterPoli.SelectedValue)
                If idPoli > 0 Then
                    sql &= " AND p.id_poli = @ip"
                    prm.Add("@ip", idPoli)
                End If
            End If

            If cboFilterStatus.SelectedItem IsNot Nothing AndAlso cboFilterStatus.SelectedItem.ToString() <> "Semua" Then
                sql &= " AND p.status_antrean = @st"
                prm.Add("@st", cboFilterStatus.SelectedItem.ToString())
            End If

            sql &= " ORDER BY p.tanggal_kunjungan DESC, p.id_daftar DESC;"
            dgvDaftar.DataSource = DatabaseHelper.ExecuteDataTable(sql, prm)

            For Each col In {"id_daftar", "id_pasien", "id_poli", "id_dokter"}
                If dgvDaftar.Columns.Contains(col) Then dgvDaftar.Columns(col).Visible = False
            Next
            UiTheme.PolishGridColumns(dgvDaftar)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pendaftaran: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateInput() As Boolean
        errProvider.Clear()
        If cboPasien.SelectedValue Is Nothing Then
            errProvider.SetError(cboPasien, "Pasien wajib dipilih.")
            Return False
        End If
        If cboPoli.SelectedValue Is Nothing Then
            errProvider.SetError(cboPoli, "Poliklinik wajib dipilih.")
            Return False
        End If
        If cboDokter.SelectedValue Is Nothing Then
            errProvider.SetError(cboDokter, "Dokter tujuan wajib dipilih.")
            MessageBox.Show("Belum ada dokter aktif pada poliklinik yang dipilih.", "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtKeluhan.Text) Then
            errProvider.SetError(txtKeluhan, "Keluhan utama pasien wajib diisi.")
            txtKeluhan.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If _selectedId > 0 Then
            MessageBox.Show("Data sedang dalam mode edit. Klik 'Simpan Perubahan' atau klik 'Baru / Reset' untuk mendaftar pasien baru.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateInput() Then Return

        RefreshAutoNumbers()
        Try
            Dim sql = "
INSERT INTO pendaftaran (no_pendaftaran, no_antrean, tanggal_kunjungan, waktu_daftar, id_pasien, id_poli, id_dokter, keluhan_utama, jenis_bayar, biaya_daftar, status_antrean, created_by)
VALUES (@np, @na, @tgl, @wkt, @ipas, @ipol, @idok, @kel, @jb, @bd, @st, @cb);"
            DatabaseHelper.ExecuteNonQuery(sql, New Dictionary(Of String, Object) From {
                {"@np", txtNoDaftar.Text.Trim()},
                {"@na", txtNoAntrean.Text.Trim()},
                {"@tgl", dtpTanggal.Value.ToString("yyyy-MM-dd")},
                {"@wkt", DateTime.Now.ToString("HH:mm")},
                {"@ipas", Convert.ToInt32(cboPasien.SelectedValue)},
                {"@ipol", Convert.ToInt32(cboPoli.SelectedValue)},
                {"@idok", Convert.ToInt32(cboDokter.SelectedValue)},
                {"@kel", txtKeluhan.Text.Trim()},
                {"@jb", cboJenisBayar.SelectedItem.ToString()},
                {"@bd", numBiayaDaftar.Value},
                {"@st", cboStatus.SelectedItem.ToString()},
                {"@cb", If(SessionManager.IdUser > 0, CObj(SessionManager.IdUser), DBNull.Value)}
            })

            MessageBox.Show($"Pendaftaran berhasil disimpan dengan Nomor Antrean: {txtNoAntrean.Text}", "Pendaftaran Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            dtpFilterTanggal.Value = dtpTanggal.Value
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan pendaftaran: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih data pendaftaran pada tabel yang ingin diubah.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateInput() Then Return

        Try
            Dim sql = "
UPDATE pendaftaran
SET tanggal_kunjungan = @tgl, id_pasien = @ipas, id_poli = @ipol, id_dokter = @idok,
    keluhan_utama = @kel, jenis_bayar = @jb, biaya_daftar = @bd, status_antrean = @st
WHERE id_daftar = @id;"
            DatabaseHelper.ExecuteNonQuery(sql, New Dictionary(Of String, Object) From {
                {"@tgl", dtpTanggal.Value.ToString("yyyy-MM-dd")},
                {"@ipas", Convert.ToInt32(cboPasien.SelectedValue)},
                {"@ipol", Convert.ToInt32(cboPoli.SelectedValue)},
                {"@idok", Convert.ToInt32(cboDokter.SelectedValue)},
                {"@kel", txtKeluhan.Text.Trim()},
                {"@jb", cboJenisBayar.SelectedItem.ToString()},
                {"@bd", numBiayaDaftar.Value},
                {"@st", cboStatus.SelectedItem.ToString()},
                {"@id", _selectedId}
            })

            MessageBox.Show("Data pendaftaran berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui pendaftaran: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih data pendaftaran yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim res = MessageBox.Show($"Yakin ingin menghapus pendaftaran '{txtNoDaftar.Text}' (Antrean {txtNoAntrean.Text})? Data rekam medis terkait juga akan ikut terhapus.",
                                  "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If res <> DialogResult.Yes Then Return

        Try
            DatabaseHelper.ExecuteNonQuery("DELETE FROM pendaftaran WHERE id_daftar = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId}})
            MessageBox.Show("Data pendaftaran berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus pendaftaran: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnPasienBaru_Click(sender As Object, e As EventArgs) Handles btnPasienBaru.Click
        Using frm As New FormPasien()
            frm.ShowDialog(Me)
        End Using
        _isLoading = True
        LoadLookups()
        _isLoading = False
    End Sub

    Private Sub BtnRekamMedis_Click(sender As Object, e As EventArgs) Handles btnRekamMedis.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih salah satu kunjungan pasien pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using frm As New FormRekamMedis(_selectedId)
            frm.ShowDialog(Me)
        End Using
        LoadData()
    End Sub

    Private Sub DgvDaftar_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDaftar.CellClick
        If e.RowIndex < 0 OrElse dgvDaftar.Rows(e.RowIndex).IsNewRow Then Return
        Dim r = dgvDaftar.Rows(e.RowIndex)

        _isLoading = True
        Try
            _selectedId = Convert.ToInt32(r.Cells("id_daftar").Value)
            txtNoDaftar.Text = Convert.ToString(r.Cells("No. Pendaftaran").Value)
            txtNoAntrean.Text = Convert.ToString(r.Cells("Antrean").Value)

            Dim tglParsed As Date
            If Date.TryParse(Convert.ToString(r.Cells("Tanggal").Value), tglParsed) Then
                dtpTanggal.Value = tglParsed
            End If

            cboPasien.SelectedValue = Convert.ToInt32(r.Cells("id_pasien").Value)
            cboPoli.SelectedValue = Convert.ToInt32(r.Cells("id_poli").Value)
            LoadDokterBySelectedPoli()
            cboDokter.SelectedValue = Convert.ToInt32(r.Cells("id_dokter").Value)

            Dim jb = Convert.ToString(r.Cells("Jenis Bayar").Value)
            If cboJenisBayar.Items.Contains(jb) Then cboJenisBayar.SelectedItem = jb
            numBiayaDaftar.Value = Convert.ToDecimal(r.Cells("Biaya Daftar").Value)

            Dim st = Convert.ToString(r.Cells("Status").Value)
            If cboStatus.Items.Contains(st) Then cboStatus.SelectedItem = st
            txtKeluhan.Text = Convert.ToString(r.Cells("Keluhan").Value)

            _printAntrean = txtNoAntrean.Text
            _printNoDaftar = txtNoDaftar.Text
            _printTanggal = Convert.ToString(r.Cells("Tanggal").Value) & " " & Convert.ToString(r.Cells("Jam").Value)
            _printPasien = Convert.ToString(r.Cells("No. RM").Value) & " - " & Convert.ToString(r.Cells("Nama Pasien").Value)
            _printPoli = Convert.ToString(r.Cells("Poliklinik").Value)
            _printDokter = Convert.ToString(r.Cells("Dokter").Value)
            _printBayar = jb & " (" & UiTheme.FormatRupiah(numBiayaDaftar.Value) & ")"
        Finally
            _isLoading = False
        End Try
    End Sub

    Private Sub BtnCetakTiket_Click(sender As Object, e As EventArgs) Handles btnCetakTiket.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih data pendaftaran pada tabel terlebih dahulu untuk mencetak tiket antrean.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim doc As New PrintDocument()
        doc.DocumentName = "Tiket_Antrean_" & _printAntrean
        AddHandler doc.PrintPage, AddressOf PrintTiketPage

        Using preview As New PrintPreviewDialog()
            preview.Document = doc
            preview.Width = 680
            preview.Height = 620
            preview.StartPosition = FormStartPosition.CenterParent
            preview.ShowDialog(Me)
        End Using
    End Sub

    Private Sub PrintTiketPage(sender As Object, e As PrintPageEventArgs)
        Dim g = e.Graphics
        Dim left As Integer = 60
        Dim width As Integer = 340
        Dim y As Integer = 50

        Using penBorder As New Pen(Color.FromArgb(15, 118, 110), 2),
              penDash As New Pen(Color.Gray, 1) With {.DashStyle = Drawing2D.DashStyle.Dash},
              fClinic As New Font("Segoe UI", 13, FontStyle.Bold),
              fSub As New Font("Segoe UI", 8.5F, FontStyle.Regular),
              fBig As New Font("Segoe UI", 28, FontStyle.Bold),
              fBody As New Font("Segoe UI", 9.5F, FontStyle.Regular),
              fBold As New Font("Segoe UI", 9.5F, FontStyle.Bold)

            Dim centerFmt As New StringFormat() With {.Alignment = StringAlignment.Center}

            g.DrawRectangle(penBorder, left, y, width, 370)
            y += 18
            g.DrawString("KLINIK SEHAT SENTOSA", fClinic, Brushes.Teal, New RectangleF(left, y, width, 24), centerFmt)
            y += 24
            g.DrawString("Jl. Kesehatan Raya No. 10, Medan • Telp (061) 821-4500", fSub, Brushes.DimGray, New RectangleF(left, y, width, 18), centerFmt)
            y += 24
            g.DrawLine(penDash, left + 16, y, left + width - 16, y)
            y += 14

            g.DrawString("NOMOR ANTREAN POLIKLINIK", fBold, Brushes.Black, New RectangleF(left, y, width, 20), centerFmt)
            y += 22
            g.DrawString(_printAntrean, fBig, Brushes.Teal, New RectangleF(left, y, width, 48), centerFmt)
            y += 54
            g.DrawLine(penDash, left + 16, y, left + width - 16, y)
            y += 14

            Dim detailX = left + 18
            g.DrawString("No. Daftar : " & _printNoDaftar, fBody, Brushes.Black, detailX, y) : y += 22
            g.DrawString("Waktu      : " & _printTanggal, fBody, Brushes.Black, detailX, y) : y += 22
            g.DrawString("Pasien     : " & _printPasien, fBody, Brushes.Black, detailX, y) : y += 22
            g.DrawString("Poliklinik : " & _printPoli, fBold, Brushes.Black, detailX, y) : y += 22
            g.DrawString("Dokter     : " & _printDokter, fBody, Brushes.Black, detailX, y) : y += 22
            g.DrawString("Jaminan    : " & _printBayar, fBody, Brushes.Black, detailX, y) : y += 30

            g.DrawLine(penDash, left + 16, y, left + width - 16, y)
            y += 12
            g.DrawString("Harap menunggu hingga nomor Anda dipanggil.", fSub, Brushes.DimGray, New RectangleF(left, y, width, 18), centerFmt)
            y += 18
            g.DrawString("Semoga Lekas Sembuh — Terima Kasih", fBold, Brushes.Teal, New RectangleF(left, y, width, 18), centerFmt)
        End Using
    End Sub
End Class
