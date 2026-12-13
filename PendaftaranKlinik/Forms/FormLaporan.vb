Imports System.Drawing.Printing

Public Class FormLaporan
    Private _reportTable As DataTable
    Private _printRowIndex As Integer = 0

    Public Sub New()
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.EnableDoubleBuffering(Me)
        UiTheme.StylePrimaryButton(btnTerapkan)
        UiTheme.StyleSecondaryButton(btnLihat)
        UiTheme.StyleSecondaryButton(btnCsv)
        UiTheme.StyleSecondaryButton(btnCetak)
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
            New KeyValuePair(Of String, String)("Status Kunjungan", Convert.ToString(r.Cells("Status").Value)),
            New KeyValuePair(Of String, String)("Diagnosis", Convert.ToString(r.Cells("Diagnosis").Value)),
            New KeyValuePair(Of String, String)("Biaya Pendaftaran", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Biaya Daftar").Value))),
            New KeyValuePair(Of String, String)("Biaya Tindakan & Obat", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Tindakan & Obat").Value))),
            New KeyValuePair(Of String, String)("Total Bayar", UiTheme.FormatRupiah(Convert.ToDecimal(r.Cells("Total Bayar").Value)))
        }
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

    Private Sub BtnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
        If _reportTable Is Nothing OrElse _reportTable.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data laporan untuk dicetak.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        _printRowIndex = 0
        Dim doc As New PrintDocument()
        doc.DocumentName = "Laporan_Kunjungan_Klinik"
        doc.DefaultPageSettings.Landscape = True
        AddHandler doc.PrintPage, AddressOf PrintReportPage

        Using preview As New PrintPreviewDialog()
            preview.Document = doc
            preview.WindowState = FormWindowState.Maximized
            preview.ShowDialog(Me)
        End Using
    End Sub

    Private Sub PrintReportPage(sender As Object, e As PrintPageEventArgs)
        Dim g = e.Graphics
        Dim left As Integer = e.MarginBounds.Left
        Dim y As Integer = e.MarginBounds.Top

        Using fTitle As New Font("Segoe UI", 14, FontStyle.Bold),
              fSub As New Font("Segoe UI", 9, FontStyle.Regular),
              fHdr As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              fCell As New Font("Segoe UI", 8.5F, FontStyle.Regular),
              bgHdr As New SolidBrush(Color.FromArgb(15, 118, 110))

            g.DrawString("KLINIK SEHAT SENTOSA — LAPORAN KUNJUNGAN & PENDAPATAN", fTitle, Brushes.Teal, left, y)
            y += 26
            g.DrawString($"Periode: {dtpDari.Value:dd MMM yyyy} s/d {dtpSampai.Value:dd MMM yyyy}  |  Dicetak oleh: {SessionManager.NamaLengkap}  |  Tanggal Cetak: {DateTime.Now:dd/MM/yyyy HH:mm}", fSub, Brushes.DimGray, left, y)
            y += 24

            Dim colWidths = {78, 72, 145, 115, 130, 95, 72, 140, 88}
            Dim colNames = {"Tanggal", "Antrean", "Nama Pasien", "Poliklinik", "Dokter", "Jaminan", "Status", "Diagnosis", "Total Bayar"}

            Dim x As Integer = left
            g.FillRectangle(bgHdr, left, y, colWidths.Sum(), 24)
            For i As Integer = 0 To colNames.Length - 1
                g.DrawString(colNames(i), fHdr, Brushes.White, New RectangleF(x + 4, y + 4, colWidths(i) - 6, 18))
                x += colWidths(i)
            Next
            y += 26

            While _printRowIndex < _reportTable.Rows.Count
                If y + 24 > e.MarginBounds.Bottom - 36 Then
                    e.HasMorePages = True
                    Return
                End If

                Dim row = _reportTable.Rows(_printRowIndex)
                x = left
                For i As Integer = 0 To colNames.Length - 1
                    Dim rawVal = row(colNames(i))
                    Dim txt = If(colNames(i) = "Total Bayar", UiTheme.FormatRupiah(Convert.ToDecimal(rawVal)), Convert.ToString(rawVal))
                    g.DrawString(txt, fCell, Brushes.Black, New RectangleF(x + 4, y + 2, colWidths(i) - 6, 18))
                    x += colWidths(i)
                Next
                y += 22
                g.DrawLine(Pens.LightGray, left, y, left + colWidths.Sum(), y)
                _printRowIndex += 1
            End While

            y += 12
            g.DrawString($"Ringkasan: Total Kunjungan = {lblKpiTotal.Text}  |  Selesai = {lblKpiSelesai.Text}  |  Total Pendapatan = {lblKpiPendapatan.Text}", fHdr, Brushes.Black, left, y)
            e.HasMorePages = False
        End Using
    End Sub
End Class
