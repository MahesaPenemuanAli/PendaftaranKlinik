Public Class FormStokObat
    Private _selectedObatId As Integer = 0
    Private _isLoading As Boolean = False
    Private _obatTable As DataTable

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
        UiTheme.StyleSoftTealButton(btnProsesMutasi)
        UiTheme.StyleSecondaryButton(btnLihatObat)
        UiTheme.StyleSecondaryButton(btnCsvObat)
        UiTheme.StylePrimaryButton(btnPdfObat)
        UiTheme.StylePrimaryButton(btnSerahkanResep)
        UiTheme.StyleSecondaryButton(btnLihatResep)
        UiTheme.StyleSecondaryButton(btnRefreshResep)

        UiTheme.StyleDataGridView(dgvObat)
        UiTheme.StyleDataGridView(dgvResep)
        UiTheme.StyleDataGridView(dgvRiwayat)

        UiTheme.ApplyCardBorder(pnlKpi1)
        UiTheme.ApplyCardBorder(pnlKpi2)
        UiTheme.ApplyCardBorder(pnlKpi3)
        UiTheme.ApplyCardBorder(pnlKpi4)
        UiTheme.ApplyCardBorder(pnlFormCard)
        UiTheme.ApplyCardBorder(pnlGridCard)
        UiTheme.ApplyCardBorder(pnlResepCard)
        UiTheme.ApplyCardBorder(pnlRiwayatCard)
        UiTheme.ApplyRoundedCorners(lblAccessBadge, 8)

        AddHandler pnlTop.Paint, Sub(s, e)
                                     Using p As New Pen(UiTheme.BorderGray, 1)
                                         e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1)
                                     End Using
                                 End Sub
    End Sub

    Private Sub FormStokObat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isLoading = True
        Try
            cboKategori.SelectedIndex = 0
            cboSatuan.SelectedIndex = 0
            cboJenisMutasi.SelectedIndex = 0
            cboFilterKategori.SelectedIndex = 0
            cboFilterStatus.SelectedIndex = 0
            ApplyRoleAccess()
            ResetFormObat()
        Finally
            _isLoading = False
        End Try
        RefreshAll()
        LayoutResponsiveCards()
    End Sub

    Private Sub FormStokObat_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        LayoutResponsiveCards()
    End Sub

    Private Sub LayoutResponsiveCards()
        If Me.ClientSize.Width < 400 OrElse pnlTop Is Nothing Then Return
        Dim kpiTop = pnlTop.Bottom + 14
        UiTheme.LayoutHorizontalCards(Me, {pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4}, 20, 20, kpiTop, 16)
        Dim tabTop = pnlKpi1.Bottom + 14
        Dim tabH = Math.Max(240, Me.ClientSize.Height - tabTop - 20)
        tabFarmasi.SetBounds(20, tabTop, Math.Max(400, Me.ClientSize.Width - 40), tabH)
    End Sub

    Private Sub ApplyRoleAccess()
        Dim canEdit = SessionManager.CanEditStokObat
        Dim canDispense = SessionManager.CanDispenseResep

        If canEdit Then
            lblAccessBadge.Text = $"Akses Penuh Farmasi ({SessionManager.Role})"
            lblAccessBadge.BackColor = UiTheme.PrimarySoft
            lblAccessBadge.ForeColor = UiTheme.PrimaryDark
        Else
            lblAccessBadge.Text = $"Mode Lihat Saja ({SessionManager.Role} — Cek Stok Resep)"
            lblAccessBadge.BackColor = UiTheme.WarningSoft
            lblAccessBadge.ForeColor = UiTheme.WarningText
        End If

        btnBaru.Enabled = canEdit
        btnSimpan.Enabled = canEdit
        btnUbah.Enabled = canEdit
        btnHapus.Enabled = canEdit
        btnProsesMutasi.Enabled = canEdit
        txtNamaObat.ReadOnly = Not canEdit
        cboKategori.Enabled = canEdit
        cboSatuan.Enabled = canEdit
        numStok.Enabled = canEdit
        numStokMin.Enabled = canEdit
        numHarga.Enabled = canEdit
        dtpKedaluwarsa.Enabled = canEdit
        txtLokasiRak.ReadOnly = Not canEdit
        txtKeterangan.ReadOnly = Not canEdit
        chkAktif.Enabled = canEdit
        cboJenisMutasi.Enabled = canEdit
        numQtyMutasi.Enabled = canEdit
        txtKetMutasi.ReadOnly = Not canEdit

        btnSerahkanResep.Enabled = canDispense
        cboObatSerah.Enabled = canDispense
        numQtySerah.Enabled = canDispense
    End Sub

    Private Sub RefreshAll()
        LoadKpi()
        LoadObat()
        LoadObatSerahLookup()
        LoadResepQueue()
        LoadRiwayatMutasi()
    End Sub

    Private Sub LoadKpi()
        Try
            Dim totalJenis = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM obat WHERE aktif = 1;"))
            Dim totalUnit = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COALESCE(SUM(stok), 0) FROM obat WHERE aktif = 1;"))
            Dim stokMenipis = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM obat WHERE aktif = 1 AND stok <= stok_minimum;"))
            Dim resepMenunggu = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM rekam_medis WHERE status_resep = 'Menunggu Farmasi' AND COALESCE(TRIM(resep_obat), '') <> '';"))

            lblKpiJenis.Text = totalJenis.ToString("N0")
            lblKpiUnit.Text = totalUnit.ToString("N0")
            lblKpiMenipis.Text = stokMenipis.ToString("N0")
            lblKpiResep.Text = resepMenunggu.ToString("N0")
        Catch ex As Exception
            MessageBox.Show("Gagal memuat ringkasan stok obat: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadObat()
        Try
            Dim kw = txtCariObat.Text.Trim()
            Dim kat = If(cboFilterKategori.SelectedItem IsNot Nothing, cboFilterKategori.SelectedItem.ToString(), "Semua Kategori")
            Dim stFilter = If(cboFilterStatus.SelectedItem IsNot Nothing, cboFilterStatus.SelectedItem.ToString(), "Semua Status")
            Dim limitExp = Date.Today.AddDays(30).ToString("yyyy-MM-dd")

            Dim sql = "
SELECT id_obat,
       kode_obat AS 'Kode',
       nama_obat AS 'Nama Obat',
       kategori AS 'Kategori',
       satuan AS 'Satuan',
       stok AS 'Stok',
       stok_minimum AS 'Min. Stok',
       harga_satuan AS 'Harga Satuan',
       tanggal_kedaluwarsa AS 'Kedaluwarsa',
       lokasi_rak AS 'Rak',
       CASE
           WHEN stok <= 0 THEN 'Habis'
           WHEN stok <= stok_minimum THEN 'Menipis'
           ELSE 'Tersedia'
       END AS 'Status Stok',
       CASE WHEN aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS 'Status',
       keterangan,
       aktif
FROM obat
WHERE (kode_obat LIKE @kw OR nama_obat LIKE @kw OR lokasi_rak LIKE @kw)"
            Dim prm As New Dictionary(Of String, Object) From {{"@kw", $"%{kw}%"}}

            If kat <> "Semua Kategori" Then
                sql &= " AND kategori = @kat"
                prm.Add("@kat", kat)
            End If

            Select Case stFilter
                Case "Tersedia"
                    sql &= " AND stok > stok_minimum"
                Case "Menipis"
                    sql &= " AND stok > 0 AND stok <= stok_minimum"
                Case "Habis"
                    sql &= " AND stok <= 0"
                Case "Kedaluwarsa <= 30 Hari"
                    sql &= " AND tanggal_kedaluwarsa <= @expLimit"
                    prm.Add("@expLimit", limitExp)
            End Select

            sql &= " ORDER BY CASE WHEN stok <= 0 THEN 0 WHEN stok <= stok_minimum THEN 1 ELSE 2 END, nama_obat ASC;"
            _obatTable = DatabaseHelper.ExecuteDataTable(sql, prm)
            dgvObat.DataSource = _obatTable

            For Each col In {"id_obat", "keterangan", "aktif"}
                If dgvObat.Columns.Contains(col) Then dgvObat.Columns(col).Visible = False
            Next
            UiTheme.PolishGridColumns(dgvObat)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data stok obat: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadObatSerahLookup()
        Dim dt = DatabaseHelper.ExecuteDataTable("SELECT id_obat, (kode_obat || ' - ' || nama_obat || ' (Stok: ' || stok || ' ' || satuan || ')') AS label_obat, stok, harga_satuan, nama_obat FROM obat WHERE aktif = 1 AND stok > 0 ORDER BY nama_obat ASC;")
        cboObatSerah.DisplayMember = "label_obat"
        cboObatSerah.ValueMember = "id_obat"
        cboObatSerah.DataSource = dt
    End Sub

    Private Sub LoadResepQueue()
        Dim sql = "
SELECT rm.id_rm,
       rm.tanggal_periksa AS 'Tanggal',
       p.no_antrean AS 'Antrean',
       ps.no_rm AS 'No. RM',
       ps.nama_lengkap AS 'Nama Pasien',
       ps.alergi AS 'Alergi Pasien',
       d.nama_dokter AS 'Dokter',
       rm.diagnosis AS 'Diagnosis',
       rm.resep_obat AS 'Resep Obat',
       p.jenis_bayar AS 'Jaminan',
       rm.status_resep AS 'Status Resep',
       rm.biaya_obat,
       rm.total_bayar
FROM rekam_medis rm
INNER JOIN pendaftaran p ON p.id_daftar = rm.id_daftar
INNER JOIN pasien ps ON ps.id_pasien = p.id_pasien
INNER JOIN dokter d ON d.id_dokter = p.id_dokter
WHERE COALESCE(TRIM(rm.resep_obat), '') <> ''
ORDER BY CASE WHEN rm.status_resep = 'Menunggu Farmasi' THEN 0 ELSE 1 END, rm.id_rm DESC;"
        dgvResep.DataSource = DatabaseHelper.ExecuteDataTable(sql)
        For Each col In {"id_rm", "biaya_obat", "total_bayar"}
            If dgvResep.Columns.Contains(col) Then dgvResep.Columns(col).Visible = False
        Next
        UiTheme.PolishGridColumns(dgvResep)
    End Sub

    Private Sub LoadRiwayatMutasi()
        Dim sql = "
SELECT r.tanggal AS 'Tanggal',
       o.kode_obat AS 'Kode',
       o.nama_obat AS 'Nama Obat',
       r.jenis_transaksi AS 'Jenis',
       r.jumlah AS 'Jumlah',
       r.stok_sebelum AS 'Stok Awal',
       r.stok_sesudah AS 'Stok Akhir',
       r.referensi AS 'Referensi',
       r.petugas AS 'Petugas',
       r.keterangan AS 'Keterangan'
FROM riwayat_stok_obat r
INNER JOIN obat o ON o.id_obat = r.id_obat
ORDER BY r.id_riwayat DESC
LIMIT 150;"
        dgvRiwayat.DataSource = DatabaseHelper.ExecuteDataTable(sql)
        UiTheme.PolishGridColumns(dgvRiwayat)
    End Sub

    Private Sub ResetFormObat()
        _selectedObatId = 0
        errProvider.Clear()
        txtKodeObat.Text = DatabaseHelper.GenerateKodeObat()
        txtNamaObat.Clear()
        If cboKategori.Items.Count > 0 Then cboKategori.SelectedIndex = 0
        If cboSatuan.Items.Count > 0 Then cboSatuan.SelectedIndex = 0
        numStok.Value = 50
        numStokMin.Value = 15
        numHarga.Value = 10000
        dtpKedaluwarsa.Value = Date.Today.AddMonths(12)
        txtLokasiRak.Text = "Rak A-1"
        txtKeterangan.Clear()
        chkAktif.Checked = True
        txtKetMutasi.Clear()
    End Sub

    Private Function ValidateObatInput() As Boolean
        errProvider.Clear()
        If String.IsNullOrWhiteSpace(txtNamaObat.Text) Then
            errProvider.SetError(txtNamaObat, "Nama obat wajib diisi.")
            txtNamaObat.Focus()
            Return False
        End If
        If numHarga.Value <= 0 Then
            errProvider.SetError(numHarga, "Harga satuan harus lebih dari 0.")
            numHarga.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub TxtCariObat_TextChanged(sender As Object, e As EventArgs) Handles txtCariObat.TextChanged
        If Not _isLoading Then LoadObat()
    End Sub

    Private Sub CboFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged, cboFilterStatus.SelectedIndexChanged
        If Not _isLoading Then LoadObat()
    End Sub

    Private Sub BtnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        ResetFormObat()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not SessionManager.CanEditStokObat Then Return
        If _selectedObatId > 0 Then
            MessageBox.Show("Obat sedang dalam mode edit. Klik 'Ubah' untuk menyimpan perubahan atau 'Baru' untuk menambah obat baru.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateObatInput() Then Return

        Dim nowStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Dim kode = DatabaseHelper.GenerateKodeObat()
        Try
            Dim newIdObj = DatabaseHelper.ExecuteScalar("
INSERT INTO obat (kode_obat, nama_obat, kategori, satuan, stok, stok_minimum, harga_satuan, tanggal_kedaluwarsa, lokasi_rak, keterangan, aktif, updated_at)
VALUES (@k, @n, @kat, @sat, @st, @min, @hrg, @exp, @rak, @ket, @akt, @upd);
SELECT last_insert_rowid();", New Dictionary(Of String, Object) From {
                {"@k", kode},
                {"@n", txtNamaObat.Text.Trim()},
                {"@kat", cboKategori.SelectedItem.ToString()},
                {"@sat", cboSatuan.SelectedItem.ToString()},
                {"@st", CInt(numStok.Value)},
                {"@min", CInt(numStokMin.Value)},
                {"@hrg", numHarga.Value},
                {"@exp", dtpKedaluwarsa.Value.ToString("yyyy-MM-dd")},
                {"@rak", If(String.IsNullOrWhiteSpace(txtLokasiRak.Text), "-", txtLokasiRak.Text.Trim())},
                {"@ket", txtKeterangan.Text.Trim()},
                {"@akt", If(chkAktif.Checked, 1, 0)},
                {"@upd", nowStr}
            })

            Dim newId = Convert.ToInt32(newIdObj)
            If CInt(numStok.Value) > 0 Then
                DatabaseHelper.ExecuteNonQuery("
INSERT INTO riwayat_stok_obat (id_obat, tanggal, jenis_transaksi, jumlah, stok_sebelum, stok_sesudah, referensi, keterangan, petugas)
VALUES (@id, @tgl, 'Masuk', @jml, 0, @jml, 'ITEM-BARU', 'Penambahan master obat baru', @pet);", New Dictionary(Of String, Object) From {
                    {"@id", newId},
                    {"@tgl", nowStr},
                    {"@jml", CInt(numStok.Value)},
                    {"@pet", SessionManager.NamaLengkap}
                })
            End If

            MessageBox.Show($"Obat '{txtNamaObat.Text.Trim()}' ({kode}) berhasil ditambahkan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetFormObat()
            RefreshAll()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data obat: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If Not SessionManager.CanEditStokObat Then Return
        If _selectedObatId = 0 Then
            MessageBox.Show("Pilih data obat pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateObatInput() Then Return

        Dim nowStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Try
            Dim oldStok = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT stok FROM obat WHERE id_obat = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedObatId}}))
            Dim newStok = CInt(numStok.Value)

            DatabaseHelper.ExecuteNonQuery("
UPDATE obat
SET nama_obat = @n, kategori = @kat, satuan = @sat, stok = @st, stok_minimum = @min,
    harga_satuan = @hrg, tanggal_kedaluwarsa = @exp, lokasi_rak = @rak,
    keterangan = @ket, aktif = @akt, updated_at = @upd
WHERE id_obat = @id;", New Dictionary(Of String, Object) From {
                {"@n", txtNamaObat.Text.Trim()},
                {"@kat", cboKategori.SelectedItem.ToString()},
                {"@sat", cboSatuan.SelectedItem.ToString()},
                {"@st", newStok},
                {"@min", CInt(numStokMin.Value)},
                {"@hrg", numHarga.Value},
                {"@exp", dtpKedaluwarsa.Value.ToString("yyyy-MM-dd")},
                {"@rak", If(String.IsNullOrWhiteSpace(txtLokasiRak.Text), "-", txtLokasiRak.Text.Trim())},
                {"@ket", txtKeterangan.Text.Trim()},
                {"@akt", If(chkAktif.Checked, 1, 0)},
                {"@upd", nowStr},
                {"@id", _selectedObatId}
            })

            If newStok <> oldStok Then
                DatabaseHelper.ExecuteNonQuery("
INSERT INTO riwayat_stok_obat (id_obat, tanggal, jenis_transaksi, jumlah, stok_sebelum, stok_sesudah, referensi, keterangan, petugas)
VALUES (@id, @tgl, 'Penyesuaian', @jml, @old, @new, 'EDIT-MASTER', 'Penyesuaian stok melalui formulir master obat', @pet);", New Dictionary(Of String, Object) From {
                    {"@id", _selectedObatId},
                    {"@tgl", nowStr},
                    {"@jml", Math.Abs(newStok - oldStok)},
                    {"@old", oldStok},
                    {"@new", newStok},
                    {"@pet", SessionManager.NamaLengkap}
                })
            End If

            MessageBox.Show("Data obat berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetFormObat()
            RefreshAll()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui data obat: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not SessionManager.CanEditStokObat Then Return
        If _selectedObatId = 0 Then
            MessageBox.Show("Pilih data obat yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show($"Yakin ingin menghapus obat '{txtNamaObat.Text}' beserta riwayat mutasinya?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        Try
            DatabaseHelper.ExecuteNonQuery("DELETE FROM obat WHERE id_obat = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedObatId}})
            MessageBox.Show("Data obat berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetFormObat()
            RefreshAll()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus obat: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnProsesMutasi_Click(sender As Object, e As EventArgs) Handles btnProsesMutasi.Click
        If Not SessionManager.CanEditStokObat Then Return
        If _selectedObatId = 0 Then
            MessageBox.Show("Pilih salah satu obat pada tabel terlebih dahulu untuk melakukan restok/mutasi.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim jenis = cboJenisMutasi.SelectedItem.ToString()
        Dim qty = CInt(numQtyMutasi.Value)
        Dim ket = If(String.IsNullOrWhiteSpace(txtKetMutasi.Text), $"Mutasi {jenis} cepat oleh {SessionManager.NamaLengkap}", txtKetMutasi.Text.Trim())
        Dim nowStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

        Try
            Dim stokAwal = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT stok FROM obat WHERE id_obat = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedObatId}}))
            Dim stokAkhir As Integer = stokAwal

            Select Case jenis
                Case "Masuk"
                    stokAkhir = stokAwal + qty
                Case "Keluar"
                    If qty > stokAwal Then
                        MessageBox.Show($"Stok tidak mencukupi! Stok tersedia saat ini hanya {stokAwal}.", "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    stokAkhir = stokAwal - qty
                Case "Penyesuaian"
                    stokAkhir = qty
            End Select

            DatabaseHelper.ExecuteNonQuery("UPDATE obat SET stok = @st, updated_at = @upd WHERE id_obat = @id;", New Dictionary(Of String, Object) From {
                {"@st", stokAkhir},
                {"@upd", nowStr},
                {"@id", _selectedObatId}
            })

            DatabaseHelper.ExecuteNonQuery("
INSERT INTO riwayat_stok_obat (id_obat, tanggal, jenis_transaksi, jumlah, stok_sebelum, stok_sesudah, referensi, keterangan, petugas)
VALUES (@id, @tgl, @jns, @jml, @old, @new, @ref, @ket, @pet);", New Dictionary(Of String, Object) From {
                {"@id", _selectedObatId},
                {"@tgl", nowStr},
                {"@jns", jenis},
                {"@jml", qty},
                {"@old", stokAwal},
                {"@new", stokAkhir},
                {"@ref", $"MUT-{DateTime.Now:yyyyMMddHHmm}"},
                {"@ket", ket},
                {"@pet", SessionManager.NamaLengkap}
            })

            MessageBox.Show($"Mutasi '{jenis}' berhasil diproses. Stok '{txtNamaObat.Text}': {stokAwal} -> {stokAkhir}.", "Mutasi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtKetMutasi.Clear()
            numStok.Value = stokAkhir
            RefreshAll()
        Catch ex As Exception
            MessageBox.Show("Gagal memproses mutasi stok: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnSerahkanResep_Click(sender As Object, e As EventArgs) Handles btnSerahkanResep.Click
        If Not SessionManager.CanDispenseResep Then Return
        If dgvResep.CurrentRow Is Nothing OrElse dgvResep.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih baris resep pasien pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If cboObatSerah.SelectedValue Is Nothing Then
            MessageBox.Show("Tidak ada obat berstok tersedia untuk diserahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim row = dgvResep.CurrentRow
        Dim idRm = Convert.ToInt32(row.Cells("id_rm").Value)
        Dim namaPasien = Convert.ToString(row.Cells("Nama Pasien").Value)
        Dim alergi = Convert.ToString(row.Cells("Alergi Pasien").Value)
        Dim jaminan = Convert.ToString(row.Cells("Jaminan").Value)
        Dim antrean = Convert.ToString(row.Cells("Antrean").Value)

        Dim drv = TryCast(cboObatSerah.SelectedItem, DataRowView)
        If drv Is Nothing Then Return
        Dim idObat = Convert.ToInt32(drv("id_obat"))
        Dim namaObat = Convert.ToString(drv("nama_obat"))
        Dim stokSaatIni = Convert.ToInt32(drv("stok"))
        Dim hargaSatuan = Convert.ToDecimal(drv("harga_satuan"))
        Dim qty = CInt(numQtySerah.Value)

        If qty > stokSaatIni Then
            MessageBox.Show($"Stok '{namaObat}' hanya tersisa {stokSaatIni}. Kurangi jumlah penyerahan.", "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Peringatan keselamatan pasien jika ada riwayat alergi
        If Not String.IsNullOrWhiteSpace(alergi) AndAlso Not String.Equals(alergi.Trim(), "Tidak Ada", StringComparison.OrdinalIgnoreCase) Then
            Dim confirmAlergi = MessageBox.Show(
                $"PERHATIAN ALERGI PASIEN!" & Environment.NewLine &
                $"Pasien {namaPasien} memiliki riwayat alergi: {alergi}." & Environment.NewLine & Environment.NewLine &
                $"Pastikan '{namaObat}' ({qty} unit) aman diberikan. Lanjutkan penyerahan?",
                "Verifikasi Keselamatan Pasien",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
            If confirmAlergi <> DialogResult.Yes Then Return
        End If

        Dim nowStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Dim stokBaru = stokSaatIni - qty
        Dim subtotalObat As Decimal = If(jaminan = "BPJS Kesehatan", 0D, hargaSatuan * qty)

        Try
            ' 1. Potong stok obat
            DatabaseHelper.ExecuteNonQuery("UPDATE obat SET stok = @st, updated_at = @upd WHERE id_obat = @id;", New Dictionary(Of String, Object) From {
                {"@st", stokBaru},
                {"@upd", nowStr},
                {"@id", idObat}
            })

            ' 2. Catat riwayat mutasi keluar
            DatabaseHelper.ExecuteNonQuery("
INSERT INTO riwayat_stok_obat (id_obat, tanggal, jenis_transaksi, jumlah, stok_sebelum, stok_sesudah, referensi, keterangan, petugas)
VALUES (@id, @tgl, 'Keluar', @jml, @old, @new, @ref, @ket, @pet);", New Dictionary(Of String, Object) From {
                {"@id", idObat},
                {"@tgl", nowStr},
                {"@jml", qty},
                {"@old", stokSaatIni},
                {"@new", stokBaru},
                {"@ref", $"RESEP-{antrean}"},
                {"@ket", $"Penyerahan resep pasien {namaPasien}"},
                {"@pet", SessionManager.NamaLengkap}
            })

            ' 3. Perbarui status resep & biaya obat di rekam_medis
            DatabaseHelper.ExecuteNonQuery("
UPDATE rekam_medis
SET status_resep = 'Diserahkan',
    biaya_obat = biaya_obat + @addObat,
    total_bayar = total_bayar + @addObat
WHERE id_rm = @idRm;", New Dictionary(Of String, Object) From {
                {"@addObat", subtotalObat},
                {"@idRm", idRm}
            })

            MessageBox.Show($"Obat '{namaObat}' ({qty} unit) berhasil diserahkan ke {namaPasien}. Stok tersisa: {stokBaru}.",
                            "Penyerahan Resep Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RefreshAll()
        Catch ex As Exception
            MessageBox.Show("Gagal memproses penyerahan resep: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnRefreshResep_Click(sender As Object, e As EventArgs) Handles btnRefreshResep.Click
        RefreshAll()
    End Sub

    Private Sub BtnLihatObat_Click(sender As Object, e As EventArgs) Handles btnLihatObat.Click
        ShowSelectedObatDetail()
    End Sub

    Private Sub DgvObat_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvObat.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedObatDetail()
    End Sub

    Private Sub ShowSelectedObatDetail()
        If dgvObat.CurrentRow Is Nothing OrElse dgvObat.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih data obat pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvObat.CurrentRow
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Kode Obat", Convert.ToString(r.Cells("Kode").Value)),
            New KeyValuePair(Of String, String)("Nama Obat", Convert.ToString(r.Cells("Nama Obat").Value)),
            New KeyValuePair(Of String, String)("Kategori", Convert.ToString(r.Cells("Kategori").Value)),
            New KeyValuePair(Of String, String)("Satuan", Convert.ToString(r.Cells("Satuan").Value)),
            New KeyValuePair(Of String, String)("Stok Tersedia", $"{r.Cells("Stok").Value} {r.Cells("Satuan").Value}"),
            New KeyValuePair(Of String, String)("Stok Minimum", $"{r.Cells("Min. Stok").Value} {r.Cells("Satuan").Value}"),
            New KeyValuePair(Of String, String)("Status Stok", Convert.ToString(r.Cells("Status Stok").Value)),
            New KeyValuePair(Of String, String)("Harga Satuan", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Harga Satuan").Value))),
            New KeyValuePair(Of String, String)("Tanggal Kedaluwarsa", Convert.ToString(r.Cells("Kedaluwarsa").Value)),
            New KeyValuePair(Of String, String)("Lokasi Rak", Convert.ToString(r.Cells("Rak").Value)),
            New KeyValuePair(Of String, String)("Status Item", Convert.ToString(r.Cells("Status").Value)),
            New KeyValuePair(Of String, String)("Keterangan", Convert.ToString(r.Cells("keterangan").Value))
        }
        Using frm As New FormDetailData("Detail Stok Obat", $"{r.Cells("Kode").Value} — {r.Cells("Nama Obat").Value}", details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BtnLihatResep_Click(sender As Object, e As EventArgs) Handles btnLihatResep.Click
        If dgvResep.CurrentRow Is Nothing OrElse dgvResep.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih data resep pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvResep.CurrentRow
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Tanggal Periksa", Convert.ToString(r.Cells("Tanggal").Value)),
            New KeyValuePair(Of String, String)("No. Antrean", Convert.ToString(r.Cells("Antrean").Value)),
            New KeyValuePair(Of String, String)("No. RM", Convert.ToString(r.Cells("No. RM").Value)),
            New KeyValuePair(Of String, String)("Nama Pasien", Convert.ToString(r.Cells("Nama Pasien").Value)),
            New KeyValuePair(Of String, String)("Riwayat Alergi", Convert.ToString(r.Cells("Alergi Pasien").Value)),
            New KeyValuePair(Of String, String)("Dokter Pemeriksa", Convert.ToString(r.Cells("Dokter").Value)),
            New KeyValuePair(Of String, String)("Diagnosis", Convert.ToString(r.Cells("Diagnosis").Value)),
            New KeyValuePair(Of String, String)("Resep Obat", Convert.ToString(r.Cells("Resep Obat").Value)),
            New KeyValuePair(Of String, String)("Jenis Jaminan", Convert.ToString(r.Cells("Jaminan").Value)),
            New KeyValuePair(Of String, String)("Status Resep", Convert.ToString(r.Cells("Status Resep").Value))
        }
        Using frm As New FormDetailData("Detail Resep Farmasi", $"{r.Cells("Antrean").Value} — {r.Cells("Nama Pasien").Value}", details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BtnCsvObat_Click(sender As Object, e As EventArgs) Handles btnCsvObat.Click
        UiTheme.ExportDataGridViewToCsv(dgvObat, $"Stok_Obat_Klinik_{Date.Today:yyyyMMdd}.csv")
    End Sub

    Private Sub BtnPdfObat_Click(sender As Object, e As EventArgs) Handles btnPdfObat.Click
        Dim summary As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Total Jenis Obat", lblKpiJenis.Text),
            New KeyValuePair(Of String, String)("Total Unit Stok", lblKpiUnit.Text),
            New KeyValuePair(Of String, String)("Stok Menipis / Habis", lblKpiMenipis.Text),
            New KeyValuePair(Of String, String)("Resep Menunggu", lblKpiResep.Text)
        }
        Dim cols As New List(Of Tuple(Of String, String, Double, String)) From {
            Tuple.Create("Kode", "Kode", 62.0, "TEXT"),
            Tuple.Create("Nama Obat", "Nama Obat", 170.0, "TEXT"),
            Tuple.Create("Kategori", "Kategori", 118.0, "TEXT"),
            Tuple.Create("Satuan", "Satuan", 56.0, "TEXT"),
            Tuple.Create("Stok", "Stok", 48.0, "INT"),
            Tuple.Create("Min. Stok", "Min.", 48.0, "INT"),
            Tuple.Create("Harga Satuan", "Harga", 82.0, "RUPIAH"),
            Tuple.Create("Kedaluwarsa", "Kedaluwarsa", 76.0, "TEXT"),
            Tuple.Create("Rak", "Rak", 54.0, "TEXT"),
            Tuple.Create("Status Stok", "Status", 66.0, "TEXT")
        }
        PdfExporter.ExportTableToPdf(
            Me,
            $"Laporan_Stok_Obat_{Date.Today:yyyyMMdd}.pdf",
            "Laporan Inventaris & Stok Obat",
            $"Tanggal Cetak: {DateTime.Now:dd MMM yyyy HH:mm}  |  Petugas: {SessionManager.NamaLengkap} ({SessionManager.Role})",
            summary,
            _obatTable,
            cols)
    End Sub

    Private Sub DgvObat_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvObat.CellClick
        If e.RowIndex < 0 OrElse dgvObat.Rows(e.RowIndex).IsNewRow Then Return
        Dim r = dgvObat.Rows(e.RowIndex)
        _selectedObatId = Convert.ToInt32(r.Cells("id_obat").Value)
        txtKodeObat.Text = Convert.ToString(r.Cells("Kode").Value)
        txtNamaObat.Text = Convert.ToString(r.Cells("Nama Obat").Value)

        Dim kat = Convert.ToString(r.Cells("Kategori").Value)
        If cboKategori.Items.Contains(kat) Then cboKategori.SelectedItem = kat
        Dim sat = Convert.ToString(r.Cells("Satuan").Value)
        If cboSatuan.Items.Contains(sat) Then cboSatuan.SelectedItem = sat

        numStok.Value = Math.Clamp(Convert.ToDecimal(r.Cells("Stok").Value), numStok.Minimum, numStok.Maximum)
        numStokMin.Value = Math.Clamp(Convert.ToDecimal(r.Cells("Min. Stok").Value), numStokMin.Minimum, numStokMin.Maximum)
        numHarga.Value = Math.Clamp(Convert.ToDecimal(r.Cells("Harga Satuan").Value), numHarga.Minimum, numHarga.Maximum)

        Dim expDate As Date
        If Date.TryParse(Convert.ToString(r.Cells("Kedaluwarsa").Value), expDate) Then
            dtpKedaluwarsa.Value = expDate
        End If
        txtLokasiRak.Text = Convert.ToString(r.Cells("Rak").Value)
        txtKeterangan.Text = Convert.ToString(r.Cells("keterangan").Value)
        chkAktif.Checked = (Convert.ToInt32(r.Cells("aktif").Value) = 1)
    End Sub

    Private Sub DgvObat_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvObat.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing Then Return
        Dim colName = dgvObat.Columns(e.ColumnIndex).Name
        If colName = "Status Stok" OrElse colName = "Status" Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub DgvResep_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvResep.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvResep.Columns(e.ColumnIndex).Name = "Status Resep" Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub DgvRiwayat_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRiwayat.CellFormatting
        If e.RowIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvRiwayat.Columns(e.ColumnIndex).Name = "Jenis" Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub
End Class
