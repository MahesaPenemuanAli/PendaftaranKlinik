Public Class FormPasien
    Private _selectedId As Integer = 0
    Private _isLoading As Boolean = False

    Public Sub New()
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
        UiTheme.StyleSecondaryButton(btnCsv)
        UiTheme.StyleDataGridView(dgvPasien)
        UiTheme.ApplyCardBorder(pnlFormCard)
        UiTheme.ApplyCardBorder(pnlGridCard)
        AddHandler pnlTop.Paint, Sub(s, e)
                                     Using p As New Pen(UiTheme.BorderGray, 1)
                                         e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1)
                                     End Using
                                 End Sub
    End Sub

    Private Sub FormPasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isLoading = True
        Try
            dtpTglLahir.MaxDate = Date.Today
            cboGolDarah.SelectedIndex = 0
            cboJaminan.SelectedIndex = 0
            cboFilterJaminan.SelectedIndex = 0
            ResetForm()
            ApplyRoleAccess()
        Finally
            _isLoading = False
        End Try
        LoadData()
    End Sub

    Private Sub ApplyRoleAccess()
        Dim canEdit = SessionManager.CanEditPasien
        btnBaru.Enabled = canEdit
        btnSimpan.Enabled = canEdit
        btnUbah.Enabled = canEdit
        btnHapus.Enabled = canEdit
        txtNik.ReadOnly = Not canEdit
        txtNama.ReadOnly = Not canEdit
        txtTempatLahir.ReadOnly = Not canEdit
        dtpTglLahir.Enabled = canEdit
        rbLaki.Enabled = canEdit
        rbPerempuan.Enabled = canEdit
        cboGolDarah.Enabled = canEdit
        txtNoHp.ReadOnly = Not canEdit
        txtAlamat.ReadOnly = Not canEdit
        txtAlergi.ReadOnly = Not canEdit
        cboJaminan.Enabled = canEdit
        txtNoJaminan.ReadOnly = Not canEdit
        If Not canEdit Then
            lblTitle.Text = $"Master Data Pasien — Mode Lihat ({SessionManager.Role})"
        End If
    End Sub

    Private Sub CboJaminan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboJaminan.SelectedIndexChanged
        Dim isUmum = (cboJaminan.SelectedItem Is Nothing OrElse cboJaminan.SelectedItem.ToString() = "Umum")
        txtNoJaminan.Enabled = Not isUmum
        If isUmum Then txtNoJaminan.Clear()
    End Sub

    Private Sub TxtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        If Not _isLoading Then LoadData()
    End Sub

    Private Sub CboFilterJaminan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterJaminan.SelectedIndexChanged
        If Not _isLoading Then LoadData()
    End Sub

    Private Sub BtnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        ResetForm()
    End Sub

    Private Sub BtnCsv_Click(sender As Object, e As EventArgs) Handles btnCsv.Click
        UiTheme.ExportDataGridViewToCsv(dgvPasien, $"Data_Pasien_{Date.Today:yyyyMMdd}.csv")
    End Sub

    Private Sub BtnLihat_Click(sender As Object, e As EventArgs) Handles btnLihat.Click
        ShowSelectedPatientDetail()
    End Sub

    Private Sub DgvPasien_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPasien.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedPatientDetail()
    End Sub

    Private Sub ShowSelectedPatientDetail()
        If dgvPasien.CurrentRow Is Nothing OrElse dgvPasien.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih data pasien pada tabel terlebih dahulu untuk melihat detailnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row = dgvPasien.CurrentRow
        Dim idPasien = Convert.ToInt32(row.Cells("id_pasien").Value)
        Dim totalKunjungan = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM pendaftaran WHERE id_pasien = @id;", New Dictionary(Of String, Object) From {{"@id", idPasien}}))

        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("No. Rekam Medis", Convert.ToString(row.Cells("No. RM").Value)),
            New KeyValuePair(Of String, String)("NIK", Convert.ToString(row.Cells("NIK").Value)),
            New KeyValuePair(Of String, String)("Nama Lengkap", Convert.ToString(row.Cells("Nama Pasien").Value)),
            New KeyValuePair(Of String, String)("Tempat, Tanggal Lahir", $"{row.Cells("tempat_lahir").Value}, {row.Cells("Tgl Lahir").Value}"),
            New KeyValuePair(Of String, String)("Jenis Kelamin", Convert.ToString(row.Cells("JK").Value)),
            New KeyValuePair(Of String, String)("Golongan Darah", Convert.ToString(row.Cells("Gol. Darah").Value)),
            New KeyValuePair(Of String, String)("No. Telepon / HP", Convert.ToString(row.Cells("No. HP").Value)),
            New KeyValuePair(Of String, String)("Alamat Lengkap", Convert.ToString(row.Cells("alamat").Value)),
            New KeyValuePair(Of String, String)("Riwayat Alergi", Convert.ToString(row.Cells("alergi").Value)),
            New KeyValuePair(Of String, String)("Jenis Jaminan", Convert.ToString(row.Cells("Jaminan").Value)),
            New KeyValuePair(Of String, String)("No. Kartu Jaminan", Convert.ToString(row.Cells("No. Jaminan").Value)),
            New KeyValuePair(Of String, String)("Total Riwayat Kunjungan", $"{totalKunjungan} kali kunjungan")
        }

        Using frm As New FormDetailData("Detail Biodata Pasien", $"{row.Cells("No. RM").Value} — {row.Cells("Nama Pasien").Value}", details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub LoadData()
        Try
            Dim kw = txtCari.Text.Trim()
            Dim jaminan = If(cboFilterJaminan.SelectedItem IsNot Nothing, cboFilterJaminan.SelectedItem.ToString(), "Semua")

            Dim sql = "
SELECT id_pasien,
       no_rm AS 'No. RM',
       nik AS 'NIK',
       nama_lengkap AS 'Nama Pasien',
       jenis_kelamin AS 'JK',
       tanggal_lahir AS 'Tgl Lahir',
       golongan_darah AS 'Gol. Darah',
       no_hp AS 'No. HP',
       jenis_jaminan AS 'Jaminan',
       no_jaminan AS 'No. Jaminan',
       tempat_lahir,
       alamat,
       alergi
FROM pasien
WHERE (no_rm LIKE @kw OR nik LIKE @kw OR nama_lengkap LIKE @kw OR no_hp LIKE @kw)"
            Dim p As New Dictionary(Of String, Object) From {{"@kw", $"%{kw}%"}}

            If jaminan <> "Semua" Then
                sql &= " AND jenis_jaminan = @jam"
                p.Add("@jam", jaminan)
            End If

            sql &= " ORDER BY id_pasien DESC;"
            Dim dt = DatabaseHelper.ExecuteDataTable(sql, p)
            dgvPasien.DataSource = dt

            For Each hiddenCol In {"id_pasien", "tempat_lahir", "alamat", "alergi"}
                If dgvPasien.Columns.Contains(hiddenCol) Then
                    dgvPasien.Columns(hiddenCol).Visible = False
                End If
            Next
            UiTheme.PolishGridColumns(dgvPasien)

            lblJumlah.Text = $"{dt.Rows.Count} pasien"
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pasien: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        errProvider.Clear()
        txtNoRM.Text = DatabaseHelper.GenerateNoRM()
        txtNik.Clear()
        txtNama.Clear()
        txtTempatLahir.Clear()
        dtpTglLahir.Value = New Date(1995, 1, 1)
        rbLaki.Checked = True
        If cboGolDarah.Items.Count > 0 Then cboGolDarah.SelectedIndex = 0
        txtNoHp.Clear()
        txtAlamat.Clear()
        txtAlergi.Text = "Tidak Ada"
        If cboJaminan.Items.Count > 0 Then cboJaminan.SelectedIndex = 0
        txtNoJaminan.Clear()
        txtNik.Focus()
    End Sub

    Private Function ValidateInput() As Boolean
        errProvider.Clear()
        Dim nik = txtNik.Text.Trim()
        If nik.Length <> 16 OrElse Not nik.All(AddressOf Char.IsDigit) Then
            errProvider.SetError(txtNik, "NIK harus berupa 16 digit angka.")
            txtNik.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNama.Text) Then
            errProvider.SetError(txtNama, "Nama lengkap pasien wajib diisi.")
            txtNama.Focus()
            Return False
        End If

        Dim hp = txtNoHp.Text.Trim()
        If hp.Length < 9 OrElse Not hp.All(AddressOf Char.IsDigit) Then
            errProvider.SetError(txtNoHp, "Nomor HP harus berisi minimal 9 digit angka.")
            txtNoHp.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtAlamat.Text) Then
            errProvider.SetError(txtAlamat, "Alamat pasien wajib diisi.")
            txtAlamat.Focus()
            Return False
        End If

        If cboJaminan.SelectedItem.ToString() <> "Umum" AndAlso String.IsNullOrWhiteSpace(txtNoJaminan.Text) Then
            errProvider.SetError(txtNoJaminan, "Nomor kartu jaminan wajib diisi untuk pasien BPJS/Asuransi.")
            txtNoJaminan.Focus()
            Return False
        End If

        Dim dupSql = "SELECT COUNT(*) FROM pasien WHERE nik = @nik AND id_pasien <> @id;"
        Dim dupCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(dupSql, New Dictionary(Of String, Object) From {
            {"@nik", nik},
            {"@id", _selectedId}
        }))
        If dupCount > 0 Then
            errProvider.SetError(txtNik, "NIK sudah terdaftar pada pasien lain.")
            MessageBox.Show("NIK tersebut sudah terdaftar di database pasien.", "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNik.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If _selectedId > 0 Then
            MessageBox.Show("Data sedang dalam mode edit. Klik tombol 'Ubah' untuk menyimpan perubahan atau klik 'Baru' untuk menambah pasien baru.",
                            "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If Not ValidateInput() Then Return

        Try
            Dim sql = "
INSERT INTO pasien (no_rm, nik, nama_lengkap, tempat_lahir, tanggal_lahir, jenis_kelamin, golongan_darah, no_hp, alamat, alergi, jenis_jaminan, no_jaminan, created_at)
VALUES (@rm, @nik, @nama, @tmp, @tgl, @jk, @gol, @hp, @alm, @alg, @jj, @nj, @c);"
            DatabaseHelper.ExecuteNonQuery(sql, New Dictionary(Of String, Object) From {
                {"@rm", txtNoRM.Text.Trim()},
                {"@nik", txtNik.Text.Trim()},
                {"@nama", txtNama.Text.Trim()},
                {"@tmp", txtTempatLahir.Text.Trim()},
                {"@tgl", dtpTglLahir.Value.ToString("yyyy-MM-dd")},
                {"@jk", If(rbLaki.Checked, "Laki-laki", "Perempuan")},
                {"@gol", cboGolDarah.SelectedItem.ToString()},
                {"@hp", txtNoHp.Text.Trim()},
                {"@alm", txtAlamat.Text.Trim()},
                {"@alg", If(String.IsNullOrWhiteSpace(txtAlergi.Text), "Tidak Ada", txtAlergi.Text.Trim())},
                {"@jj", cboJaminan.SelectedItem.ToString()},
                {"@nj", txtNoJaminan.Text.Trim()},
                {"@c", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}
            })

            MessageBox.Show("Data pasien baru berhasil disimpan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data pasien: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih data pasien pada tabel yang ingin diubah terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If Not ValidateInput() Then Return

        Try
            Dim sql = "
UPDATE pasien
SET nik = @nik, nama_lengkap = @nama, tempat_lahir = @tmp, tanggal_lahir = @tgl,
    jenis_kelamin = @jk, golongan_darah = @gol, no_hp = @hp, alamat = @alm,
    alergi = @alg, jenis_jaminan = @jj, no_jaminan = @nj
WHERE id_pasien = @id;"
            DatabaseHelper.ExecuteNonQuery(sql, New Dictionary(Of String, Object) From {
                {"@nik", txtNik.Text.Trim()},
                {"@nama", txtNama.Text.Trim()},
                {"@tmp", txtTempatLahir.Text.Trim()},
                {"@tgl", dtpTglLahir.Value.ToString("yyyy-MM-dd")},
                {"@jk", If(rbLaki.Checked, "Laki-laki", "Perempuan")},
                {"@gol", cboGolDarah.SelectedItem.ToString()},
                {"@hp", txtNoHp.Text.Trim()},
                {"@alm", txtAlamat.Text.Trim()},
                {"@alg", If(String.IsNullOrWhiteSpace(txtAlergi.Text), "Tidak Ada", txtAlergi.Text.Trim())},
                {"@jj", cboJaminan.SelectedItem.ToString()},
                {"@nj", txtNoJaminan.Text.Trim()},
                {"@id", _selectedId}
            })

            MessageBox.Show("Data pasien berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui data pasien: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih data pasien yang ingin dihapus terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim usedCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM pendaftaran WHERE id_pasien = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId}}))
        If usedCount > 0 Then
            MessageBox.Show($"Pasien ini memiliki {usedCount} riwayat kunjungan pendaftaran dan tidak dapat dihapus untuk menjaga integritas rekam medis.",
                            "Hapus Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim res = MessageBox.Show($"Apakah Anda yakin ingin menghapus data pasien '{txtNama.Text}' ({txtNoRM.Text})?",
                                  "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If res <> DialogResult.Yes Then Return

        Try
            DatabaseHelper.ExecuteNonQuery("DELETE FROM pasien WHERE id_pasien = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId}})
            MessageBox.Show("Data pasien berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data pasien: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgvPasien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPasien.CellClick
        If e.RowIndex < 0 OrElse dgvPasien.Rows(e.RowIndex).IsNewRow Then Return
        Dim row = dgvPasien.Rows(e.RowIndex)

        _selectedId = Convert.ToInt32(row.Cells("id_pasien").Value)
        txtNoRM.Text = Convert.ToString(row.Cells("No. RM").Value)
        txtNik.Text = Convert.ToString(row.Cells("NIK").Value)
        txtNama.Text = Convert.ToString(row.Cells("Nama Pasien").Value)
        txtTempatLahir.Text = Convert.ToString(row.Cells("tempat_lahir").Value)

        Dim tglParsed As Date
        If Date.TryParse(Convert.ToString(row.Cells("Tgl Lahir").Value), tglParsed) Then
            dtpTglLahir.Value = tglParsed
        End If

        Dim jk = Convert.ToString(row.Cells("JK").Value)
        rbLaki.Checked = (jk = "Laki-laki")
        rbPerempuan.Checked = (jk = "Perempuan")

        Dim gol = Convert.ToString(row.Cells("Gol. Darah").Value)
        cboGolDarah.SelectedItem = If(cboGolDarah.Items.Contains(gol), gol, "-")

        txtNoHp.Text = Convert.ToString(row.Cells("No. HP").Value)
        txtAlamat.Text = Convert.ToString(row.Cells("alamat").Value)
        txtAlergi.Text = Convert.ToString(row.Cells("alergi").Value)

        Dim jam = Convert.ToString(row.Cells("Jaminan").Value)
        cboJaminan.SelectedItem = If(cboJaminan.Items.Contains(jam), jam, "Umum")
        txtNoJaminan.Text = Convert.ToString(row.Cells("No. Jaminan").Value)
        errProvider.Clear()
    End Sub
End Class
