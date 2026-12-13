Public Class FormRekamMedis
    Private ReadOnly _initialDaftarId As Integer
    Private _selectedRmId As Integer = 0
    Private _isLoading As Boolean = False
    Private _biayaDaftarAktif As Decimal = 0D

    Public Sub New()
        Me.New(0)
    End Sub

    Public Sub New(idDaftar As Integer)
        _initialDaftarId = idDaftar
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.ApplyModernFormTheme(Me)
        UiTheme.StyleSecondaryButton(btnBaru)
        UiTheme.StylePrimaryButton(btnSimpan)
        UiTheme.StyleSecondaryButton(btnUbah)
        UiTheme.StyleDangerButton(btnHapus)
        UiTheme.StyleSecondaryButton(btnLihat)
        UiTheme.StyleDataGridView(dgvRm)
        UiTheme.ApplyCardBorder(pnlFormCard)
        UiTheme.ApplyCardBorder(pnlGridCard)

        AddHandler pnlTop.Paint, Sub(s, e)
                                     Using p As New Pen(UiTheme.BorderGray, 1)
                                         e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1)
                                     End Using
                                 End Sub
    End Sub

    Private Sub FormRekamMedis_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isLoading = True
        Try
            cboStatusBayar.SelectedIndex = 0
            LoadKunjunganLookup()
            LoadData()
            If _initialDaftarId > 0 Then
                cboKunjungan.SelectedValue = _initialDaftarId
            End If
        Finally
            _isLoading = False
        End Try
        UpdateKunjunganInfo()
    End Sub

    Private Sub TxtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub BtnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        ResetForm()
    End Sub

    Private Sub BtnLihat_Click(sender As Object, e As EventArgs) Handles btnLihat.Click
        ShowSelectedRmDetail()
    End Sub

    Private Sub DgvRm_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRm.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedRmDetail()
    End Sub

    Private Sub ShowSelectedRmDetail()
        If dgvRm.CurrentRow Is Nothing OrElse dgvRm.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih data rekam medis pada tabel terlebih dahulu untuk melihat detailnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvRm.CurrentRow
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Tanggal Periksa", Convert.ToString(r.Cells("Tanggal").Value)),
            New KeyValuePair(Of String, String)("No. Antrean", Convert.ToString(r.Cells("Antrean").Value)),
            New KeyValuePair(Of String, String)("No. Rekam Medis", Convert.ToString(r.Cells("No. RM").Value)),
            New KeyValuePair(Of String, String)("Nama Pasien", Convert.ToString(r.Cells("Nama Pasien").Value)),
            New KeyValuePair(Of String, String)("Poliklinik", Convert.ToString(r.Cells("Poliklinik").Value)),
            New KeyValuePair(Of String, String)("Tekanan Darah", Convert.ToString(r.Cells("tekanan_darah").Value) & " mmHg"),
            New KeyValuePair(Of String, String)("Suhu Tubuh", Convert.ToString(r.Cells("suhu_tubuh").Value) & " °C"),
            New KeyValuePair(Of String, String)("Berat Badan", Convert.ToString(r.Cells("berat_badan").Value) & " kg"),
            New KeyValuePair(Of String, String)("Diagnosis", Convert.ToString(r.Cells("Diagnosis").Value)),
            New KeyValuePair(Of String, String)("Tindakan Medis", Convert.ToString(r.Cells("Tindakan").Value)),
            New KeyValuePair(Of String, String)("Resep Obat", Convert.ToString(r.Cells("resep_obat").Value)),
            New KeyValuePair(Of String, String)("Status Farmasi", Convert.ToString(r.Cells("Status Resep").Value)),
            New KeyValuePair(Of String, String)("Biaya Tindakan", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("biaya_tindakan").Value))),
            New KeyValuePair(Of String, String)("Biaya Obat", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("biaya_obat").Value))),
            New KeyValuePair(Of String, String)("Total Bayar", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Total Bayar").Value))),
            New KeyValuePair(Of String, String)("Status Pembayaran", Convert.ToString(r.Cells("Status Bayar").Value)),
            New KeyValuePair(Of String, String)("Catatan Dokter", Convert.ToString(r.Cells("catatan").Value))
        }
        Using frm As New FormDetailData("Detail Rekam Medis & Billing", $"{r.Cells("No. RM").Value} — {r.Cells("Nama Pasien").Value}", details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub NumBiaya_ValueChanged(sender As Object, e As EventArgs) Handles numBiayaTindakan.ValueChanged, numBiayaObat.ValueChanged
        RecalcTotal()
    End Sub

    Private Sub DgvRm_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRm.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing Then Return
        Dim colName = dgvRm.Columns(e.ColumnIndex).Name
        If colName = "Status Bayar" OrElse colName = "Status Resep" Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub LoadKunjunganLookup()
        Dim sql = "
SELECT p.id_daftar,
       (p.tanggal_kunjungan || ' | ' || p.no_antrean || ' - ' || ps.nama_lengkap || ' (' || pl.nama_poli || ')') AS label_kunjungan,
       p.keluhan_utama,
       p.jenis_bayar,
       p.biaya_daftar,
       ps.alergi
FROM pendaftaran p
INNER JOIN pasien ps ON ps.id_pasien = p.id_pasien
INNER JOIN poliklinik pl ON pl.id_poli = p.id_poli
WHERE p.status_antrean <> 'Batal'
ORDER BY p.tanggal_kunjungan DESC, p.id_daftar DESC;"
        Dim dt = DatabaseHelper.ExecuteDataTable(sql)
        cboKunjungan.DisplayMember = "label_kunjungan"
        cboKunjungan.ValueMember = "id_daftar"
        cboKunjungan.DataSource = dt
    End Sub

    Private Sub CboKunjungan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboKunjungan.SelectedIndexChanged
        If _isLoading Then Return
        UpdateKunjunganInfo()
    End Sub

    Private Sub UpdateKunjunganInfo()
        Dim drv = TryCast(cboKunjungan.SelectedItem, DataRowView)
        If drv Is Nothing Then Return

        _biayaDaftarAktif = Convert.ToDecimal(drv("biaya_daftar"))
        Dim keluhan = Convert.ToString(drv("keluhan_utama"))
        Dim jaminan = Convert.ToString(drv("jenis_bayar"))
        Dim alergi = Convert.ToString(drv("alergi"))
        lblInfoPasien.Text = $"Jaminan: {jaminan} (Admin: {UiTheme.FormatRupiah(_biayaDaftarAktif)}) | Alergi: {alergi}" & Environment.NewLine & $"Keluhan: {keluhan}"
        RecalcTotal()
    End Sub

    Private Sub RecalcTotal()
        Dim total = _biayaDaftarAktif + numBiayaTindakan.Value + numBiayaObat.Value
        lblTotalBayar.Text = UiTheme.FormatRupiah(total)
    End Sub

    Private Sub LoadData()
        Dim kw = txtCari.Text.Trim()
        Dim sql = "
SELECT rm.id_rm,
       rm.id_daftar,
       rm.tanggal_periksa AS 'Tanggal',
       p.no_antrean AS 'Antrean',
       ps.no_rm AS 'No. RM',
       ps.nama_lengkap AS 'Nama Pasien',
       pl.nama_poli AS 'Poliklinik',
       rm.diagnosis AS 'Diagnosis',
       rm.tindakan AS 'Tindakan',
       rm.total_bayar AS 'Total Bayar',
       rm.status_bayar AS 'Status Bayar',
       rm.status_resep AS 'Status Resep',
       rm.tekanan_darah,
       rm.suhu_tubuh,
       rm.berat_badan,
       rm.resep_obat,
       rm.biaya_tindakan,
       rm.biaya_obat,
       rm.catatan
FROM rekam_medis rm
INNER JOIN pendaftaran p ON p.id_daftar = rm.id_daftar
INNER JOIN pasien ps ON ps.id_pasien = p.id_pasien
INNER JOIN poliklinik pl ON pl.id_poli = p.id_poli
INNER JOIN dokter d ON d.id_dokter = p.id_dokter
WHERE ps.no_rm LIKE @kw OR ps.nama_lengkap LIKE @kw OR rm.diagnosis LIKE @kw OR d.nama_dokter LIKE @kw
ORDER BY rm.id_rm DESC;"
        dgvRm.DataSource = DatabaseHelper.ExecuteDataTable(sql, New Dictionary(Of String, Object) From {{"@kw", $"%{kw}%"}})
        For Each col In {"id_rm", "id_daftar", "tekanan_darah", "suhu_tubuh", "berat_badan", "resep_obat", "biaya_tindakan", "biaya_obat", "catatan"}
            If dgvRm.Columns.Contains(col) Then dgvRm.Columns(col).Visible = False
        Next
        UiTheme.PolishGridColumns(dgvRm)
    End Sub

    Private Sub ResetForm()
        _selectedRmId = 0
        errProvider.Clear()
        txtTekananDarah.Text = "120/80"
        numSuhu.Value = 36.6D
        numBerat.Value = 60
        txtDiagnosis.Clear()
        txtTindakan.Clear()
        txtResep.Clear()
        numBiayaTindakan.Value = 0
        numBiayaObat.Value = 0
        cboStatusBayar.SelectedIndex = 0
        txtCatatan.Clear()
        UpdateKunjunganInfo()
    End Sub

    Private Function ValidateInput() As Boolean
        errProvider.Clear()
        If cboKunjungan.SelectedValue Is Nothing Then
            errProvider.SetError(cboKunjungan, "Pilih kunjungan pasien terlebih dahulu.")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtDiagnosis.Text) Then
            errProvider.SetError(txtDiagnosis, "Diagnosis wajib diisi.")
            txtDiagnosis.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtTindakan.Text) Then
            errProvider.SetError(txtTindakan, "Tindakan medis wajib diisi.")
            txtTindakan.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If _selectedRmId > 0 Then
            MessageBox.Show("Data rekam medis sedang dalam mode edit. Klik 'Ubah' untuk memperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateInput() Then Return

        Dim idDaftar = Convert.ToInt32(cboKunjungan.SelectedValue)
        Dim exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM rekam_medis WHERE id_daftar = @id;", New Dictionary(Of String, Object) From {{"@id", idDaftar}}))
        If exists > 0 Then
            MessageBox.Show("Kunjungan ini sudah memiliki catatan rekam medis. Pilih barisnya di tabel untuk mengubah.", "Sudah Ada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim total = _biayaDaftarAktif + numBiayaTindakan.Value + numBiayaObat.Value
        Dim resepText = txtResep.Text.Trim()
        Dim statusResep = If(String.IsNullOrWhiteSpace(resepText), "Tidak Ada Resep", "Menunggu Farmasi")
        Try
            DatabaseHelper.ExecuteNonQuery("
INSERT INTO rekam_medis (id_daftar, tanggal_periksa, tekanan_darah, suhu_tubuh, berat_badan, diagnosis, tindakan, resep_obat, status_resep, biaya_tindakan, biaya_obat, total_bayar, status_bayar, catatan)
VALUES (@id, @tgl, @td, @suhu, @bb, @diag, @tind, @resep, @sr, @bt, @bo, @tot, @sb, @cat);",
                New Dictionary(Of String, Object) From {
                    {"@id", idDaftar},
                    {"@tgl", Date.Today.ToString("yyyy-MM-dd")},
                    {"@td", txtTekananDarah.Text.Trim()},
                    {"@suhu", numSuhu.Value},
                    {"@bb", numBerat.Value},
                    {"@diag", txtDiagnosis.Text.Trim()},
                    {"@tind", txtTindakan.Text.Trim()},
                    {"@resep", resepText},
                    {"@sr", statusResep},
                    {"@bt", numBiayaTindakan.Value},
                    {"@bo", numBiayaObat.Value},
                    {"@tot", total},
                    {"@sb", cboStatusBayar.SelectedItem.ToString()},
                    {"@cat", txtCatatan.Text.Trim()}
                })

            DatabaseHelper.ExecuteNonQuery("UPDATE pendaftaran SET status_antrean = 'Selesai' WHERE id_daftar = @id;", New Dictionary(Of String, Object) From {{"@id", idDaftar}})

            Dim infoFarmasi = If(statusResep = "Menunggu Farmasi", " Resep otomatis masuk ke antrean Farmasi/Apoteker.", "")
            MessageBox.Show("Rekam medis berhasil disimpan dan status antrean diperbarui menjadi 'Selesai'." & infoFarmasi, "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan rekam medis: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedRmId = 0 Then
            MessageBox.Show("Pilih data rekam medis pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateInput() Then Return

        Dim total = _biayaDaftarAktif + numBiayaTindakan.Value + numBiayaObat.Value
        Dim resepText = txtResep.Text.Trim()
        Try
            DatabaseHelper.ExecuteNonQuery("
UPDATE rekam_medis
SET tekanan_darah = @td, suhu_tubuh = @suhu, berat_badan = @bb, diagnosis = @diag,
    tindakan = @tind, resep_obat = @resep,
    status_resep = CASE WHEN status_resep = 'Diserahkan' THEN 'Diserahkan' WHEN TRIM(@resep) = '' THEN 'Tidak Ada Resep' ELSE 'Menunggu Farmasi' END,
    biaya_tindakan = @bt, biaya_obat = @bo,
    total_bayar = @tot, status_bayar = @sb, catatan = @cat
WHERE id_rm = @id;",
                New Dictionary(Of String, Object) From {
                    {"@td", txtTekananDarah.Text.Trim()},
                    {"@suhu", numSuhu.Value},
                    {"@bb", numBerat.Value},
                    {"@diag", txtDiagnosis.Text.Trim()},
                    {"@tind", txtTindakan.Text.Trim()},
                    {"@resep", resepText},
                    {"@bt", numBiayaTindakan.Value},
                    {"@bo", numBiayaObat.Value},
                    {"@tot", total},
                    {"@sb", cboStatusBayar.SelectedItem.ToString()},
                    {"@cat", txtCatatan.Text.Trim()},
                    {"@id", _selectedRmId}
                })
            MessageBox.Show("Data rekam medis berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui rekam medis: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedRmId = 0 Then
            MessageBox.Show("Pilih data rekam medis yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Apakah Anda yakin ingin menghapus catatan rekam medis ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        DatabaseHelper.ExecuteNonQuery("DELETE FROM rekam_medis WHERE id_rm = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedRmId}})
        MessageBox.Show("Catatan rekam medis berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetForm()
        LoadData()
    End Sub

    Private Sub DgvRm_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRm.CellClick
        If e.RowIndex < 0 OrElse dgvRm.Rows(e.RowIndex).IsNewRow Then Return
        Dim r = dgvRm.Rows(e.RowIndex)

        _isLoading = True
        Try
            _selectedRmId = Convert.ToInt32(r.Cells("id_rm").Value)
            cboKunjungan.SelectedValue = Convert.ToInt32(r.Cells("id_daftar").Value)
            txtTekananDarah.Text = Convert.ToString(r.Cells("tekanan_darah").Value)
            numSuhu.Value = Math.Clamp(Convert.ToDecimal(r.Cells("suhu_tubuh").Value), numSuhu.Minimum, numSuhu.Maximum)
            numBerat.Value = Math.Clamp(Convert.ToDecimal(r.Cells("berat_badan").Value), numBerat.Minimum, numBerat.Maximum)
            txtDiagnosis.Text = Convert.ToString(r.Cells("Diagnosis").Value)
            txtTindakan.Text = Convert.ToString(r.Cells("Tindakan").Value)
            txtResep.Text = Convert.ToString(r.Cells("resep_obat").Value)
            numBiayaTindakan.Value = Convert.ToDecimal(r.Cells("biaya_tindakan").Value)
            numBiayaObat.Value = Convert.ToDecimal(r.Cells("biaya_obat").Value)

            Dim sb = Convert.ToString(r.Cells("Status Bayar").Value)
            If cboStatusBayar.Items.Contains(sb) Then cboStatusBayar.SelectedItem = sb
            txtCatatan.Text = Convert.ToString(r.Cells("catatan").Value)
        Finally
            _isLoading = False
        End Try
        UpdateKunjunganInfo()
    End Sub
End Class
