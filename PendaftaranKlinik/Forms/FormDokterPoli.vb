Public Class FormDokterPoli
    Private _selectedPoliId As Integer = 0
    Private _selectedDokterId As Integer = 0
    Private _isLoadingDokter As Boolean = False

    Public Sub New()
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.ApplyModernFormTheme(Me)
        UiTheme.StyleSecondaryButton(btnBaruPoli)
        UiTheme.StylePrimaryButton(btnSimpanPoli)
        UiTheme.StyleSecondaryButton(btnUbahPoli)
        UiTheme.StyleDangerButton(btnHapusPoli)
        UiTheme.StyleSecondaryButton(btnLihatPoli)

        UiTheme.StyleSecondaryButton(btnBaruDok)
        UiTheme.StylePrimaryButton(btnSimpanDok)
        UiTheme.StyleSecondaryButton(btnUbahDok)
        UiTheme.StyleDangerButton(btnHapusDok)
        UiTheme.StyleSecondaryButton(btnLihatDok)

        UiTheme.StyleDataGridView(dgvPoli)
        UiTheme.StyleDataGridView(dgvDokter)
        UiTheme.ApplyCardBorder(pnlPoliForm)
        UiTheme.ApplyCardBorder(pnlPoliGrid)
        UiTheme.ApplyCardBorder(pnlDokForm)
        UiTheme.ApplyCardBorder(pnlDokGrid)

        AddHandler pnlTop.Paint, Sub(s, e)
                                     Using p As New Pen(UiTheme.BorderGray, 1)
                                         e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1)
                                     End Using
                                 End Sub
    End Sub

    Private Sub FormDokterPoli_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyRoleAccess()
        LoadPoli()
        LoadPoliCombos()
        LoadDokter()
    End Sub

    Private Sub ApplyRoleAccess()
        Dim canEdit = SessionManager.CanEditDokterPoli
        btnBaruPoli.Enabled = canEdit
        btnSimpanPoli.Enabled = canEdit
        btnUbahPoli.Enabled = canEdit
        btnHapusPoli.Enabled = canEdit
        txtKodePoli.ReadOnly = Not canEdit
        txtNamaPoli.ReadOnly = Not canEdit
        numTarifPoli.Enabled = canEdit
        txtKetPoli.ReadOnly = Not canEdit
        chkPoliAktif.Enabled = canEdit

        btnBaruDok.Enabled = canEdit
        btnSimpanDok.Enabled = canEdit
        btnUbahDok.Enabled = canEdit
        btnHapusDok.Enabled = canEdit
        txtKodeDokter.ReadOnly = Not canEdit
        txtNamaDokter.ReadOnly = Not canEdit
        txtSpesialis.ReadOnly = Not canEdit
        cboPoliDokter.Enabled = canEdit
        txtJadwal.ReadOnly = Not canEdit
        txtHpDokter.ReadOnly = Not canEdit
        chkDokterAktif.Enabled = canEdit

        If Not canEdit Then
            lblTitle.Text = $"Jadwal Poliklinik & Dokter — Mode Lihat ({SessionManager.Role})"
        End If
    End Sub

    Private Sub TxtCariPoli_TextChanged(sender As Object, e As EventArgs) Handles txtCariPoli.TextChanged
        LoadPoli()
    End Sub

    Private Sub TxtCariDokter_TextChanged(sender As Object, e As EventArgs) Handles txtCariDokter.TextChanged
        LoadDokter()
    End Sub

    Private Sub CboFilterPoli_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterPoli.SelectedIndexChanged
        If Not _isLoadingDokter Then LoadDokter()
    End Sub

    Private Sub BtnBaruPoli_Click(sender As Object, e As EventArgs) Handles btnBaruPoli.Click
        ResetFormPoli()
    End Sub

    Private Sub BtnBaruDok_Click(sender As Object, e As EventArgs) Handles btnBaruDok.Click
        ResetFormDokter()
    End Sub

    Private Sub BtnLihatPoli_Click(sender As Object, e As EventArgs) Handles btnLihatPoli.Click
        ShowSelectedPoliDetail()
    End Sub

    Private Sub DgvPoli_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPoli.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedPoliDetail()
    End Sub

    Private Sub ShowSelectedPoliDetail()
        If dgvPoli.CurrentRow Is Nothing OrElse dgvPoli.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih data poliklinik pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvPoli.CurrentRow
        Dim idPoli = Convert.ToInt32(r.Cells("id_poli").Value)
        Dim jmlDok = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dokter WHERE id_poli = @id AND aktif = 1;", New Dictionary(Of String, Object) From {{"@id", idPoli}}))

        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Kode Poliklinik", Convert.ToString(r.Cells("Kode").Value)),
            New KeyValuePair(Of String, String)("Nama Poliklinik", Convert.ToString(r.Cells("Nama Poliklinik").Value)),
            New KeyValuePair(Of String, String)("Tarif Pendaftaran", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Tarif Daftar").Value))),
            New KeyValuePair(Of String, String)("Status Operasional", Convert.ToString(r.Cells("Status").Value)),
            New KeyValuePair(Of String, String)("Jumlah Dokter Aktif", $"{jmlDok} dokter"),
            New KeyValuePair(Of String, String)("Keterangan", Convert.ToString(r.Cells("Keterangan").Value))
        }
        Using frm As New FormDetailData("Detail Poliklinik", Convert.ToString(r.Cells("Nama Poliklinik").Value), details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BtnLihatDok_Click(sender As Object, e As EventArgs) Handles btnLihatDok.Click
        ShowSelectedDokterDetail()
    End Sub

    Private Sub DgvDokter_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDokter.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedDokterDetail()
    End Sub

    Private Sub ShowSelectedDokterDetail()
        If dgvDokter.CurrentRow Is Nothing OrElse dgvDokter.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih data dokter pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvDokter.CurrentRow
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Kode Dokter", Convert.ToString(r.Cells("Kode").Value)),
            New KeyValuePair(Of String, String)("Nama Dokter", Convert.ToString(r.Cells("Nama Dokter").Value)),
            New KeyValuePair(Of String, String)("Spesialisasi", Convert.ToString(r.Cells("Spesialisasi").Value)),
            New KeyValuePair(Of String, String)("Poliklinik", Convert.ToString(r.Cells("Poliklinik").Value)),
            New KeyValuePair(Of String, String)("Jadwal Praktik", Convert.ToString(r.Cells("Jadwal Praktik").Value)),
            New KeyValuePair(Of String, String)("No. Telepon / HP", Convert.ToString(r.Cells("No. HP").Value)),
            New KeyValuePair(Of String, String)("Status Praktik", Convert.ToString(r.Cells("Status").Value))
        }
        Using frm As New FormDetailData("Detail Data Dokter", Convert.ToString(r.Cells("Nama Dokter").Value), details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub DgvPoli_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPoli.CellFormatting
        If e.RowIndex >= 0 AndAlso dgvPoli.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub DgvDokter_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvDokter.CellFormatting
        If e.RowIndex >= 0 AndAlso dgvDokter.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub LoadPoliCombos()
        _isLoadingDokter = True
        Try
            Dim dt = DatabaseHelper.ExecuteDataTable("SELECT id_poli, nama_poli FROM poliklinik ORDER BY nama_poli ASC;")
            cboPoliDokter.DisplayMember = "nama_poli"
            cboPoliDokter.ValueMember = "id_poli"
            cboPoliDokter.DataSource = dt

            Dim dtFilter = dt.Copy()
            Dim allRow = dtFilter.NewRow()
            allRow("id_poli") = 0
            allRow("nama_poli") = "Semua Poliklinik"
            dtFilter.Rows.InsertAt(allRow, 0)

            cboFilterPoli.DisplayMember = "nama_poli"
            cboFilterPoli.ValueMember = "id_poli"
            cboFilterPoli.DataSource = dtFilter
        Finally
            _isLoadingDokter = False
        End Try
    End Sub

    Private Sub LoadPoli()
        Dim kw = txtCariPoli.Text.Trim()
        Dim sql = "
SELECT id_poli,
       kode_poli AS 'Kode',
       nama_poli AS 'Nama Poliklinik',
       tarif_daftar AS 'Tarif Daftar',
       keterangan AS 'Keterangan',
       CASE WHEN aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS 'Status',
       aktif
FROM poliklinik
WHERE kode_poli LIKE @kw OR nama_poli LIKE @kw
ORDER BY nama_poli ASC;"
        dgvPoli.DataSource = DatabaseHelper.ExecuteDataTable(sql, New Dictionary(Of String, Object) From {{"@kw", $"%{kw}%"}})
        For Each col In {"id_poli", "aktif"}
            If dgvPoli.Columns.Contains(col) Then dgvPoli.Columns(col).Visible = False
        Next
        UiTheme.PolishGridColumns(dgvPoli)
    End Sub

    Private Sub ResetFormPoli()
        _selectedPoliId = 0
        errProvider.Clear()
        txtKodePoli.Clear()
        txtNamaPoli.Clear()
        numTarifPoli.Value = 50000
        txtKetPoli.Clear()
        chkPoliAktif.Checked = True
        txtKodePoli.Focus()
    End Sub

    Private Function ValidatePoli() As Boolean
        errProvider.Clear()
        If String.IsNullOrWhiteSpace(txtKodePoli.Text) Then
            errProvider.SetError(txtKodePoli, "Kode poliklinik wajib diisi.")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtNamaPoli.Text) Then
            errProvider.SetError(txtNamaPoli, "Nama poliklinik wajib diisi.")
            Return False
        End If

        Dim dup = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
            "SELECT COUNT(*) FROM poliklinik WHERE (UPPER(kode_poli) = UPPER(@k) OR LOWER(nama_poli) = LOWER(@n)) AND id_poli <> @id;",
            New Dictionary(Of String, Object) From {{"@k", txtKodePoli.Text.Trim()}, {"@n", txtNamaPoli.Text.Trim()}, {"@id", _selectedPoliId}}))
        If dup > 0 Then
            MessageBox.Show("Kode atau nama poliklinik sudah digunakan.", "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub BtnSimpanPoli_Click(sender As Object, e As EventArgs) Handles btnSimpanPoli.Click
        If _selectedPoliId > 0 Then
            MessageBox.Show("Klik 'Ubah' untuk menyimpan perubahan atau klik 'Baru' untuk menambah poliklinik baru.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidatePoli() Then Return

        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO poliklinik (kode_poli, nama_poli, tarif_daftar, keterangan, aktif) VALUES (@k, @n, @t, @ket, @a);",
            New Dictionary(Of String, Object) From {
                {"@k", txtKodePoli.Text.Trim().ToUpperInvariant()},
                {"@n", txtNamaPoli.Text.Trim()},
                {"@t", numTarifPoli.Value},
                {"@ket", txtKetPoli.Text.Trim()},
                {"@a", If(chkPoliAktif.Checked, 1, 0)}
            })
        MessageBox.Show("Poliklinik baru berhasil ditambahkan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetFormPoli()
        LoadPoli()
        LoadPoliCombos()
    End Sub

    Private Sub BtnUbahPoli_Click(sender As Object, e As EventArgs) Handles btnUbahPoli.Click
        If _selectedPoliId = 0 Then
            MessageBox.Show("Pilih data poliklinik dari tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidatePoli() Then Return

        DatabaseHelper.ExecuteNonQuery(
            "UPDATE poliklinik SET kode_poli = @k, nama_poli = @n, tarif_daftar = @t, keterangan = @ket, aktif = @a WHERE id_poli = @id;",
            New Dictionary(Of String, Object) From {
                {"@k", txtKodePoli.Text.Trim().ToUpperInvariant()},
                {"@n", txtNamaPoli.Text.Trim()},
                {"@t", numTarifPoli.Value},
                {"@ket", txtKetPoli.Text.Trim()},
                {"@a", If(chkPoliAktif.Checked, 1, 0)},
                {"@id", _selectedPoliId}
            })
        MessageBox.Show("Data poliklinik berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetFormPoli()
        LoadPoli()
        LoadPoliCombos()
        LoadDokter()
    End Sub

    Private Sub BtnHapusPoli_Click(sender As Object, e As EventArgs) Handles btnHapusPoli.Click
        If _selectedPoliId = 0 Then
            MessageBox.Show("Pilih data poliklinik yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim refDok = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dokter WHERE id_poli = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedPoliId}}))
        Dim refReg = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM pendaftaran WHERE id_poli = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedPoliId}}))
        If refDok > 0 OrElse refReg > 0 Then
            MessageBox.Show("Poliklinik ini masih terhubung dengan data dokter atau pendaftaran. Nonaktifkan saja jika sudah tidak digunakan.",
                            "Hapus Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Yakin ingin menghapus poliklinik '{txtNamaPoli.Text}'?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        DatabaseHelper.ExecuteNonQuery("DELETE FROM poliklinik WHERE id_poli = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedPoliId}})
        MessageBox.Show("Poliklinik berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetFormPoli()
        LoadPoli()
        LoadPoliCombos()
    End Sub

    Private Sub DgvPoli_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPoli.CellClick
        If e.RowIndex < 0 OrElse dgvPoli.Rows(e.RowIndex).IsNewRow Then Return
        Dim r = dgvPoli.Rows(e.RowIndex)
        _selectedPoliId = Convert.ToInt32(r.Cells("id_poli").Value)
        txtKodePoli.Text = Convert.ToString(r.Cells("Kode").Value)
        txtNamaPoli.Text = Convert.ToString(r.Cells("Nama Poliklinik").Value)
        numTarifPoli.Value = Convert.ToDecimal(r.Cells("Tarif Daftar").Value)
        txtKetPoli.Text = Convert.ToString(r.Cells("Keterangan").Value)
        chkPoliAktif.Checked = (Convert.ToInt32(r.Cells("aktif").Value) = 1)
    End Sub

    Private Sub LoadDokter()
        Dim kw = txtCariDokter.Text.Trim()
        Dim filterPoliId As Integer = 0
        If cboFilterPoli.SelectedValue IsNot Nothing AndAlso Not TypeOf cboFilterPoli.SelectedValue Is DataRowView Then
            filterPoliId = Convert.ToInt32(cboFilterPoli.SelectedValue)
        End If

        Dim sql = "
SELECT d.id_dokter,
       d.kode_dokter AS 'Kode',
       d.nama_dokter AS 'Nama Dokter',
       d.spesialisasi AS 'Spesialisasi',
       p.nama_poli AS 'Poliklinik',
       d.jadwal_praktik AS 'Jadwal Praktik',
       d.no_hp AS 'No. HP',
       CASE WHEN d.aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS 'Status',
       d.id_poli,
       d.aktif
FROM dokter d
INNER JOIN poliklinik p ON p.id_poli = d.id_poli
WHERE (d.kode_dokter LIKE @kw OR d.nama_dokter LIKE @kw OR d.spesialisasi LIKE @kw)"
        Dim prm As New Dictionary(Of String, Object) From {{"@kw", $"%{kw}%"}}
        If filterPoliId > 0 Then
            sql &= " AND d.id_poli = @ip"
            prm.Add("@ip", filterPoliId)
        End If
        sql &= " ORDER BY d.nama_dokter ASC;"

        dgvDokter.DataSource = DatabaseHelper.ExecuteDataTable(sql, prm)
        For Each col In {"id_dokter", "id_poli", "aktif"}
            If dgvDokter.Columns.Contains(col) Then dgvDokter.Columns(col).Visible = False
        Next
        UiTheme.PolishGridColumns(dgvDokter)
    End Sub

    Private Sub ResetFormDokter()
        _selectedDokterId = 0
        errProvider.Clear()
        txtKodeDokter.Clear()
        txtNamaDokter.Clear()
        txtSpesialis.Clear()
        If cboPoliDokter.Items.Count > 0 Then cboPoliDokter.SelectedIndex = 0
        txtJadwal.Clear()
        txtHpDokter.Clear()
        chkDokterAktif.Checked = True
        txtKodeDokter.Focus()
    End Sub

    Private Function ValidateDokter() As Boolean
        errProvider.Clear()
        If String.IsNullOrWhiteSpace(txtKodeDokter.Text) Then
            errProvider.SetError(txtKodeDokter, "Kode dokter wajib diisi.")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtNamaDokter.Text) Then
            errProvider.SetError(txtNamaDokter, "Nama dokter wajib diisi.")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtSpesialis.Text) Then
            errProvider.SetError(txtSpesialis, "Spesialisasi wajib diisi.")
            Return False
        End If
        If cboPoliDokter.SelectedValue Is Nothing Then
            errProvider.SetError(cboPoliDokter, "Pilih poliklinik terlebih dahulu.")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtJadwal.Text) Then
            errProvider.SetError(txtJadwal, "Jadwal praktik wajib diisi.")
            Return False
        End If

        Dim dup = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
            "SELECT COUNT(*) FROM dokter WHERE UPPER(kode_dokter) = UPPER(@k) AND id_dokter <> @id;",
            New Dictionary(Of String, Object) From {{"@k", txtKodeDokter.Text.Trim()}, {"@id", _selectedDokterId}}))
        If dup > 0 Then
            MessageBox.Show("Kode dokter sudah terdaftar.", "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub BtnSimpanDok_Click(sender As Object, e As EventArgs) Handles btnSimpanDok.Click
        If _selectedDokterId > 0 Then
            MessageBox.Show("Klik 'Ubah' untuk menyimpan perubahan atau klik 'Baru' untuk menambah dokter baru.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateDokter() Then Return

        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO dokter (kode_dokter, nama_dokter, spesialisasi, id_poli, jadwal_praktik, no_hp, aktif) VALUES (@k, @n, @s, @ip, @j, @hp, @a);",
            New Dictionary(Of String, Object) From {
                {"@k", txtKodeDokter.Text.Trim().ToUpperInvariant()},
                {"@n", txtNamaDokter.Text.Trim()},
                {"@s", txtSpesialis.Text.Trim()},
                {"@ip", Convert.ToInt32(cboPoliDokter.SelectedValue)},
                {"@j", txtJadwal.Text.Trim()},
                {"@hp", txtHpDokter.Text.Trim()},
                {"@a", If(chkDokterAktif.Checked, 1, 0)}
            })
        MessageBox.Show("Data dokter baru berhasil disimpan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetFormDokter()
        LoadDokter()
    End Sub

    Private Sub BtnUbahDok_Click(sender As Object, e As EventArgs) Handles btnUbahDok.Click
        If _selectedDokterId = 0 Then
            MessageBox.Show("Pilih data dokter pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateDokter() Then Return

        DatabaseHelper.ExecuteNonQuery(
            "UPDATE dokter SET kode_dokter = @k, nama_dokter = @n, spesialisasi = @s, id_poli = @ip, jadwal_praktik = @j, no_hp = @hp, aktif = @a WHERE id_dokter = @id;",
            New Dictionary(Of String, Object) From {
                {"@k", txtKodeDokter.Text.Trim().ToUpperInvariant()},
                {"@n", txtNamaDokter.Text.Trim()},
                {"@s", txtSpesialis.Text.Trim()},
                {"@ip", Convert.ToInt32(cboPoliDokter.SelectedValue)},
                {"@j", txtJadwal.Text.Trim()},
                {"@hp", txtHpDokter.Text.Trim()},
                {"@a", If(chkDokterAktif.Checked, 1, 0)},
                {"@id", _selectedDokterId}
            })
        MessageBox.Show("Data dokter berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetFormDokter()
        LoadDokter()
    End Sub

    Private Sub BtnHapusDok_Click(sender As Object, e As EventArgs) Handles btnHapusDok.Click
        If _selectedDokterId = 0 Then
            MessageBox.Show("Pilih data dokter yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim refReg = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM pendaftaran WHERE id_dokter = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedDokterId}}))
        If refReg > 0 Then
            MessageBox.Show("Dokter ini sudah memiliki riwayat kunjungan pasien dan tidak dapat dihapus. Nonaktifkan status praktik jika sudah tidak aktif.",
                            "Hapus Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Yakin ingin menghapus data dokter '{txtNamaDokter.Text}'?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        DatabaseHelper.ExecuteNonQuery("DELETE FROM dokter WHERE id_dokter = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedDokterId}})
        MessageBox.Show("Data dokter berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetFormDokter()
        LoadDokter()
    End Sub

    Private Sub DgvDokter_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDokter.CellClick
        If e.RowIndex < 0 OrElse dgvDokter.Rows(e.RowIndex).IsNewRow Then Return
        Dim r = dgvDokter.Rows(e.RowIndex)
        _selectedDokterId = Convert.ToInt32(r.Cells("id_dokter").Value)
        txtKodeDokter.Text = Convert.ToString(r.Cells("Kode").Value)
        txtNamaDokter.Text = Convert.ToString(r.Cells("Nama Dokter").Value)
        txtSpesialis.Text = Convert.ToString(r.Cells("Spesialisasi").Value)
        cboPoliDokter.SelectedValue = Convert.ToInt32(r.Cells("id_poli").Value)
        txtJadwal.Text = Convert.ToString(r.Cells("Jadwal Praktik").Value)
        txtHpDokter.Text = Convert.ToString(r.Cells("No. HP").Value)
        chkDokterAktif.Checked = (Convert.ToInt32(r.Cells("aktif").Value) = 1)
    End Sub
End Class
