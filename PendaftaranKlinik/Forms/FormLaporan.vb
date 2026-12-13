Public Class FormLaporan
    Private _reportTable As DataTable

    Public Sub New()
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.ApplyModernFormTheme(Me)
        UiTheme.StyleSoftTealButton(btnTerapkan)
        UiTheme.StyleSecondaryButton(btnLihat)
        UiTheme.StyleSecondaryButton(btnCsv)
        UiTheme.StylePrimaryButton(btnCetak)
        UiTheme.StyleDataGridView(dgvLaporan)

        UiTheme.ApplyCardBorder(pnlFilterCard)
        UiTheme.ApplyCardBorder(pnlKpi1)
        UiTheme.ApplyCardBorder(pnlKpi2)
        UiTheme.ApplyCardBorder(pnlKpi3)
        UiTheme.ApplyCardBorder(pnlKpi4)
        UiTheme.ApplyCardBorder(pnlGridCard)

        AddHandler pnlTop.Paint, Sub(s, e)
                                     Using p As New Pen(UiTheme.BorderGray, 1)
                                         e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1)
                                     End Using
                                 End Sub
    End Sub

    Private Sub FormLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpDari.Value = Date.Today.AddDays(-30)
        dtpSampai.Value = Date.Today
        cboStatus.SelectedIndex = 0
        cboJenisBayar.SelectedIndex = 0

        Dim dtPoli = DatabaseHelper.ExecuteDataTable("SELECT id_poli, nama_poli FROM poliklinik ORDER BY nama_poli ASC;")
        Dim rowAll = dtPoli.NewRow()
        rowAll("id_poli") = 0
        rowAll("nama_poli") = "Semua Poliklinik"
        dtPoli.Rows.InsertAt(rowAll, 0)
        cboPoli.DisplayMember = "nama_poli"
        cboPoli.ValueMember = "id_poli"
        cboPoli.DataSource = dtPoli

        LoadReport()
        LayoutResponsiveCards()
    End Sub

    Private Sub FormLaporan_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        LayoutResponsiveCards()
    End Sub

    Private Sub LayoutResponsiveCards()
        If Me.ClientSize.Width < 400 OrElse pnlFilterCard Is Nothing Then Return

        ' Susun baris kontrol filter agar label tidak pernah terpotong atau tertimpa pada skala DPI tinggi
        Dim x As Integer = 18
        Dim rowY As Integer = 18
        Dim lblOffsetY As Integer = 3
        Dim gapCtrl As Integer = 6
        Dim gapGroup As Integer = 14

        lblDari.Location = New Point(x, rowY + lblOffsetY)
        x = lblDari.Right + gapCtrl
        dtpDari.Location = New Point(x, rowY)
        x = dtpDari.Right + gapGroup

        lblSampai.Location = New Point(x, rowY + lblOffsetY)
        x = lblSampai.Right + gapCtrl
        dtpSampai.Location = New Point(x, rowY)
        x = dtpSampai.Right + gapGroup

        lblPoli.Location = New Point(x, rowY + lblOffsetY)
        x = lblPoli.Right + gapCtrl
        cboPoli.Location = New Point(x, rowY)
        x = cboPoli.Right + gapGroup

        lblStatus.Location = New Point(x, rowY + lblOffsetY)
        x = lblStatus.Right + gapCtrl
        cboStatus.Location = New Point(x, rowY)
        x = cboStatus.Right + gapGroup

        lblBayar.Location = New Point(x, rowY + lblOffsetY)
        x = lblBayar.Right + gapCtrl
        Dim bayarWidth = Math.Max(140, Math.Min(210, pnlFilterCard.ClientSize.Width - x - 18))
        cboJenisBayar.SetBounds(x, rowY, bayarWidth, cboJenisBayar.Height)

        Dim btnY = Math.Max(dtpDari.Bottom, cboPoli.Bottom) + 14
        Dim bx As Integer = 18
        For Each b In {btnTerapkan, btnLihat, btnCsv, btnCetak}
            b.Location = New Point(bx, btnY)
            bx = b.Right + 10
        Next

        Dim neededFilterH = btnTerapkan.Bottom + 16
        pnlFilterCard.SetBounds(20, pnlTop.Bottom + 16, Math.Max(400, Me.ClientSize.Width - 40), neededFilterH)

        ' Posisikan kartu KPI tepat di bawah pnlFilterCard, lalu pnlGridCard tepat di bawah kartu KPI
        Dim kpiTop = pnlFilterCard.Bottom + 16
        UiTheme.LayoutHorizontalCards(Me, {pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4}, 20, 20, kpiTop, 16)

        Dim gridTop = pnlKpi1.Bottom + 16
        Dim gridH = Math.Max(200, Me.ClientSize.Height - gridTop - 20)
        pnlGridCard.SetBounds(20, gridTop, Math.Max(400, Me.ClientSize.Width - 40), gridH)
    End Sub

    Private Sub BtnTerapkan_Click(sender As Object, e As EventArgs) Handles btnTerapkan.Click
        LoadReport()
    End Sub

    Private Sub BtnCsv_Click(sender As Object, e As EventArgs) Handles btnCsv.Click
        UiTheme.ExportDataGridViewToCsv(dgvLaporan, $"Laporan_Klinik_{dtpDari.Value:yyyyMMdd}_{dtpSampai.Value:yyyyMMdd}.csv")
    End Sub

    Private Sub BtnLihat_Click(sender As Object, e As EventArgs) Handles btnLihat.Click
        ShowSelectedReportDetail()
    End Sub

    Private Sub DgvLaporan_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLaporan.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedReportDetail()
    End Sub

    Private Sub ShowSelectedReportDetail()
        If dgvLaporan.CurrentRow Is Nothing OrElse dgvLaporan.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih baris laporan pada tabel terlebih dahulu untuk melihat detailnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvLaporan.CurrentRow
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Tanggal Kunjungan", Convert.ToString(r.Cells("Tanggal").Value)),
            New KeyValuePair(Of String, String)("No. Pendaftaran", Convert.ToString(r.Cells("No. Daftar").Value)),
            New KeyValuePair(Of String, String)("No. Antrean", Convert.ToString(r.Cells("Antrean").Value)),
            New KeyValuePair(Of String, String)("No. Rekam Medis", Convert.ToString(r.Cells("No. RM").Value)),
            New KeyValuePair(Of String, String)("Nama Pasien", Convert.ToString(r.Cells("Nama Pasien").Value)),
            New KeyValuePair(Of String, String)("Poliklinik", Convert.ToString(r.Cells("Poliklinik").Value)),
            New KeyValuePair(Of String, String)("Dokter", Convert.ToString(r.Cells("Dokter").Value)),
            New KeyValuePair(Of String, String)("Jenis Jaminan", Convert.ToString(r.Cells("Jaminan").Value)),
            New KeyValuePair(Of String, String)("Status Kunjungan", Convert.ToString(r.Cells("Status").Value))
        }
        If Not SessionManager.IsLoket Then
            details.Add(New KeyValuePair(Of String, String)("Diagnosis", Convert.ToString(r.Cells("Diagnosis").Value)))
        End If
        details.Add(New KeyValuePair(Of String, String)("Biaya Pendaftaran", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Biaya Daftar").Value))))
        details.Add(New KeyValuePair(Of String, String)("Biaya Tindakan & Obat", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Tindakan & Obat").Value))))
        details.Add(New KeyValuePair(Of String, String)("Total Bayar", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Total Bayar").Value))))

        Using frm As New FormDetailData("Detail Laporan Kunjungan", $"{r.Cells("No. Daftar").Value} — {r.Cells("Nama Pasien").Value}", details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub DgvLaporan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvLaporan.CellFormatting
        If e.RowIndex >= 0 AndAlso dgvLaporan.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub LoadReport()
        If dtpDari.Value.Date > dtpSampai.Value.Date Then
            MessageBox.Show("Tanggal 'Dari' tidak boleh lebih besar dari tanggal 'Sampai'.", "Validasi Tanggal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim sql = "
SELECT p.tanggal_kunjungan AS 'Tanggal',
       p.no_pendaftaran AS 'No. Daftar',
       p.no_antrean AS 'Antrean',
       ps.no_rm AS 'No. RM',
       ps.nama_lengkap AS 'Nama Pasien',
       pl.nama_poli AS 'Poliklinik',
       d.nama_dokter AS 'Dokter',
       p.jenis_bayar AS 'Jaminan',
       p.status_antrean AS 'Status',
       COALESCE(rm.diagnosis, '-') AS 'Diagnosis',
       p.biaya_daftar AS 'Biaya Daftar',
       COALESCE(rm.biaya_tindakan, 0) + COALESCE(rm.biaya_obat, 0) AS 'Tindakan & Obat',
       CASE WHEN rm.id_rm IS NOT NULL THEN rm.total_bayar ELSE p.biaya_daftar END AS 'Total Bayar'
FROM pendaftaran p
INNER JOIN pasien ps ON ps.id_pasien = p.id_pasien
INNER JOIN poliklinik pl ON pl.id_poli = p.id_poli
INNER JOIN dokter d ON d.id_dokter = p.id_dokter
LEFT JOIN rekam_medis rm ON rm.id_daftar = p.id_daftar
WHERE p.tanggal_kunjungan BETWEEN @dari AND @sampai"

            Dim prm As New Dictionary(Of String, Object) From {
                {"@dari", dtpDari.Value.ToString("yyyy-MM-dd")},
                {"@sampai", dtpSampai.Value.ToString("yyyy-MM-dd")}
            }

            If cboPoli.SelectedValue IsNot Nothing AndAlso Not TypeOf cboPoli.SelectedValue Is DataRowView Then
                Dim idPoli = Convert.ToInt32(cboPoli.SelectedValue)
                If idPoli > 0 Then
                    sql &= " AND p.id_poli = @ip"
                    prm.Add("@ip", idPoli)
                End If
            End If

            If cboStatus.SelectedItem IsNot Nothing AndAlso cboStatus.SelectedItem.ToString() <> "Semua" Then
                sql &= " AND p.status_antrean = @st"
                prm.Add("@st", cboStatus.SelectedItem.ToString())
            End If

            If cboJenisBayar.SelectedItem IsNot Nothing AndAlso cboJenisBayar.SelectedItem.ToString() <> "Semua" Then
                sql &= " AND p.jenis_bayar = @jb"
                prm.Add("@jb", cboJenisBayar.SelectedItem.ToString())
            End If

            sql &= " ORDER BY p.tanggal_kunjungan DESC, p.id_daftar DESC;"
            _reportTable = DatabaseHelper.ExecuteDataTable(sql, prm)
            dgvLaporan.DataSource = _reportTable

            ' Kerahasiaan medis: Petugas Loket tidak melihat kolom Diagnosis
            If dgvLaporan.Columns.Contains("Diagnosis") Then
                dgvLaporan.Columns("Diagnosis").Visible = Not SessionManager.IsLoket
            End If

            UiTheme.PolishGridColumns(dgvLaporan)

            Dim totalKunjungan = _reportTable.Rows.Count
            Dim totalSelesai As Integer = 0
            Dim totalBpjs As Integer = 0
            Dim totalPendapatan As Decimal = 0D

            For Each r As DataRow In _reportTable.Rows
                Dim st = Convert.ToString(r("Status"))
                Dim jb = Convert.ToString(r("Jaminan"))
                If st = "Selesai" Then totalSelesai += 1
                If jb = "BPJS Kesehatan" Then totalBpjs += 1
                If st <> "Batal" Then totalPendapatan += Convert.ToDecimal(r("Total Bayar"))
            Next

            lblKpiTotal.Text = totalKunjungan.ToString("N0")
            lblKpiSelesai.Text = totalSelesai.ToString("N0")
            lblKpiBpjs.Text = totalBpjs.ToString("N0")
            lblKpiPendapatan.Text = UiTheme.FormatRupiah(totalPendapatan)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat laporan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Ekspor langsung ke file PDF murni (tanpa PrintPreviewDialog / Windows Print Spooler)
    ''' sehingga cepat, stabil, dan tidak pernah membuat laptop freeze.
    ''' </summary>
    Private Sub BtnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
        If _reportTable Is Nothing OrElse _reportTable.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data laporan untuk diekspor ke PDF.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim summary As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Total Kunjungan", lblKpiTotal.Text),
            New KeyValuePair(Of String, String)("Selesai Diperiksa", lblKpiSelesai.Text),
            New KeyValuePair(Of String, String)("Pasien BPJS", lblKpiBpjs.Text),
            New KeyValuePair(Of String, String)("Total Pendapatan", lblKpiPendapatan.Text)
        }

        Dim cols As New List(Of Tuple(Of String, String, Double, String)) From {
            Tuple.Create("Tanggal", "Tanggal", 64.0, "TEXT"),
            Tuple.Create("Antrean", "Antrean", 56.0, "TEXT"),
            Tuple.Create("Nama Pasien", "Nama Pasien", 125.0, "TEXT"),
            Tuple.Create("Poliklinik", "Poliklinik", 96.0, "TEXT"),
            Tuple.Create("Dokter", "Dokter", 112.0, "TEXT"),
            Tuple.Create("Jaminan", "Jaminan", 82.0, "TEXT"),
            Tuple.Create("Status", "Status", 62.0, "TEXT")
        }

        If Not SessionManager.IsLoket Then
            cols.Add(Tuple.Create("Diagnosis", "Diagnosis", 112.0, "TEXT"))
        End If
        cols.Add(Tuple.Create("Total Bayar", "Total Bayar", 78.0, "RUPIAH"))

        PdfExporter.ExportTableToPdf(
            Me,
            $"Laporan_Kunjungan_Klinik_{dtpDari.Value:yyyyMMdd}_{dtpSampai.Value:yyyyMMdd}.pdf",
            "Laporan Kunjungan & Pendapatan",
            $"Periode: {dtpDari.Value:dd MMM yyyy} s/d {dtpSampai.Value:dd MMM yyyy}  |  Poli: {cboPoli.Text}  |  Status: {cboStatus.Text}",
            summary,
            _reportTable,
            cols)
    End Sub
End Class
