Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Reflection
Imports System.Text

Public NotInheritable Class UiTheme
    Private Sub New()
    End Sub

    ' Palet Warna Medis Modern & Harmonis (2-Tone Slate + Medical Teal)
    Public Shared ReadOnly PrimaryTeal As Color = Color.FromArgb(13, 148, 136)       ' #0D9488
    Public Shared ReadOnly PrimaryDark As Color = Color.FromArgb(15, 118, 110)       ' #0F766E
    Public Shared ReadOnly PrimarySoft As Color = Color.FromArgb(240, 253, 250)      ' #F0FDFA
    Public Shared ReadOnly SidebarNavy As Color = Color.FromArgb(15, 23, 42)         ' #0F172A
    Public Shared ReadOnly SidebarBrandBg As Color = Color.FromArgb(22, 33, 56)      ' #162138
    Public Shared ReadOnly SidebarHover As Color = Color.FromArgb(30, 41, 59)        ' #1E293B
    Public Shared ReadOnly SidebarText As Color = Color.FromArgb(203, 213, 225)      ' #CBD5E1
    Public Shared ReadOnly CanvasBg As Color = Color.FromArgb(245, 247, 251)         ' #F5F7FB
    Public Shared ReadOnly CardBg As Color = Color.White
    Public Shared ReadOnly HeaderGridBg As Color = Color.FromArgb(241, 245, 249)     ' #F1F5F9
    Public Shared ReadOnly RowSelectBg As Color = Color.FromArgb(226, 232, 240)      ' #E2E8F0
    Public Shared ReadOnly BorderGray As Color = Color.FromArgb(226, 232, 240)       ' #E2E8F0
    Public Shared ReadOnly ButtonBorder As Color = Color.FromArgb(203, 213, 225)     ' #CBD5E1
    Public Shared ReadOnly TextDark As Color = Color.FromArgb(15, 23, 42)            ' #0F172A
    Public Shared ReadOnly TextBody As Color = Color.FromArgb(51, 65, 85)            ' #334155
    Public Shared ReadOnly TextMuted As Color = Color.FromArgb(100, 116, 139)        ' #64748B
    Public Shared ReadOnly DangerSoft As Color = Color.FromArgb(254, 242, 242)       ' #FEF2F2
    Public Shared ReadOnly DangerBorder As Color = Color.FromArgb(254, 202, 202)     ' #FECACA
    Public Shared ReadOnly DangerText As Color = Color.FromArgb(185, 28, 28)         ' #B91C1C

    Public Shared ReadOnly FontBody As New Font("Segoe UI", 10.5F, FontStyle.Regular)
    Public Shared ReadOnly FontBodyBold As New Font("Segoe UI", 10.0F, FontStyle.Bold)
    Public Shared ReadOnly FontGridHeader As New Font("Segoe UI", 10.0F, FontStyle.Bold)

    Public Shared Sub EnableDoubleBuffering(ctrl As Control)
        Try
            Dim prop = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
            If prop IsNot Nothing Then
                prop.SetValue(ctrl, True, Nothing)
            End If
        Catch
        End Try
    End Sub

    Private Shared Sub ConfigureButtonCommon(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.Font = FontBodyBold
        btn.Cursor = Cursors.Hand
        btn.TextAlign = ContentAlignment.MiddleCenter
        btn.UseMnemonic = False
        btn.UseVisualStyleBackColor = False
    End Sub

    Public Shared Sub StylePrimaryButton(btn As Button)
        ConfigureButtonCommon(btn)
        btn.BackColor = PrimaryTeal
        btn.ForeColor = Color.White
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = PrimaryDark
    End Sub

    Public Shared Sub StyleSecondaryButton(btn As Button)
        ConfigureButtonCommon(btn)
        btn.BackColor = Color.White
        btn.ForeColor = TextDark
        btn.FlatAppearance.BorderColor = ButtonBorder
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.MouseOverBackColor = HeaderGridBg
    End Sub

    Public Shared Sub StyleSoftTealButton(btn As Button)
        StyleSecondaryButton(btn)
    End Sub

    Public Shared Sub StyleDangerButton(btn As Button)
        ConfigureButtonCommon(btn)
        btn.BackColor = DangerSoft
        btn.ForeColor = DangerText
        btn.FlatAppearance.BorderColor = DangerBorder
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226)
    End Sub

    Public Shared Sub StyleDataGridView(dgv As DataGridView)
        EnableDoubleBuffering(dgv)
        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = BorderGray
        dgv.RowHeadersVisible = False
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.ReadOnly = True
        dgv.MultiSelect = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.ScrollBars = ScrollBars.Both
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        dgv.EnableHeadersVisualStyles = False

        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        dgv.ColumnHeadersHeight = 46
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersDefaultCellStyle.BackColor = HeaderGridBg
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextDark
        dgv.ColumnHeadersDefaultCellStyle.Font = FontGridHeader
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(12, 0, 12, 0)
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderGridBg
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextDark

        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.ForeColor = TextDark
        dgv.DefaultCellStyle.Font = FontBody
        dgv.DefaultCellStyle.SelectionBackColor = RowSelectBg
        dgv.DefaultCellStyle.SelectionForeColor = TextDark
        dgv.DefaultCellStyle.Padding = New Padding(12, 6, 12, 6)
        dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 254)
        dgv.RowTemplate.Height = 42
    End Sub

    Public Shared Sub PolishGridColumns(dgv As DataGridView)
        If dgv.Columns.Count = 0 Then Return
        Dim centerCols = {"Antrean", "Jam", "Tanggal", "Status", "Status Bayar", "JK", "Gol. Darah", "Kode", "Total", "Aktif", "Selesai"}
        Dim rightCols = {"Tarif Daftar", "Biaya Daftar", "Tindakan & Obat", "Total Bayar"}

        For Each col As DataGridViewColumn In dgv.Columns
            If Not col.Visible Then Continue For
            col.MinimumWidth = 96
            If centerCols.Contains(col.Name) Then
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            ElseIf rightCols.Contains(col.Name) Then
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
                col.DefaultCellStyle.Format = "N0"
            End If
        Next
    End Sub

    Public Shared Sub StyleStatusCell(e As DataGridViewCellFormattingEventArgs, statusText As String)
        If String.IsNullOrWhiteSpace(statusText) Then Return
        e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Select Case statusText.Trim().ToLowerInvariant()
            Case "menunggu"
                e.CellStyle.BackColor = Color.FromArgb(254, 243, 199)
                e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14)
                e.CellStyle.SelectionBackColor = Color.FromArgb(253, 230, 138)
                e.CellStyle.SelectionForeColor = Color.FromArgb(120, 53, 15)
                e.CellStyle.Font = FontBodyBold
            Case "dipanggil"
                e.CellStyle.BackColor = Color.FromArgb(224, 242, 254)
                e.CellStyle.ForeColor = Color.FromArgb(7, 89, 133)
                e.CellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253)
                e.CellStyle.SelectionForeColor = Color.FromArgb(7, 89, 133)
                e.CellStyle.Font = FontBodyBold
            Case "diperiksa"
                e.CellStyle.BackColor = Color.FromArgb(237, 233, 254)
                e.CellStyle.ForeColor = Color.FromArgb(91, 33, 182)
                e.CellStyle.SelectionBackColor = Color.FromArgb(221, 214, 254)
                e.CellStyle.SelectionForeColor = Color.FromArgb(91, 33, 182)
                e.CellStyle.Font = FontBodyBold
            Case "selesai", "lunas", "aktif"
                e.CellStyle.BackColor = Color.FromArgb(209, 250, 229)
                e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70)
                e.CellStyle.SelectionBackColor = Color.FromArgb(167, 243, 208)
                e.CellStyle.SelectionForeColor = Color.FromArgb(6, 95, 70)
                e.CellStyle.Font = FontBodyBold
            Case "batal", "belum lunas", "nonaktif"
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27)
                e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202)
                e.CellStyle.SelectionForeColor = Color.FromArgb(153, 27, 27)
                e.CellStyle.Font = FontBodyBold
        End Select
    End Sub

    Public Shared Sub ApplyCardBorder(pnl As Panel)
        EnableDoubleBuffering(pnl)
        AddHandler pnl.Paint, Sub(s, e)
                                  e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                  Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
                                  Using path = CreateRoundedRect(rect, 8),
                                        p As New Pen(BorderGray, 1)
                                      e.Graphics.DrawPath(p, path)
                                  End Using
                              End Sub
    End Sub

    Private Shared Function CreateRoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d = radius * 2
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Public Shared Function FormatRupiah(amount As Decimal) As String
        Return "Rp " & amount.ToString("N0", Globalization.CultureInfo.GetCultureInfo("id-ID"))
    End Function

    Public Shared Sub ExportDataGridViewToCsv(dgv As DataGridView, defaultFileName As String)
        If dgv.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk diekspor ke CSV.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "File CSV (*.csv)|*.csv"
            sfd.FileName = defaultFileName
            sfd.Title = "Simpan Ekspor Data CSV"

            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Try
                Dim sb As New StringBuilder()
                Dim visibleCols As New List(Of DataGridViewColumn)()
                For Each col As DataGridViewColumn In dgv.Columns
                    If col.Visible Then visibleCols.Add(col)
                Next

                sb.AppendLine(String.Join(",", visibleCols.Select(Function(c) EscapeCsv(c.HeaderText))))

                For Each row As DataGridViewRow In dgv.Rows
                    If row.IsNewRow Then Continue For
                    Dim values As New List(Of String)()
                    For Each col As DataGridViewColumn In visibleCols
                        Dim val = If(row.Cells(col.Index).Value Is Nothing OrElse IsDBNull(row.Cells(col.Index).Value), "", row.Cells(col.Index).Value.ToString())
                        values.Add(EscapeCsv(val))
                    Next
                    sb.AppendLine(String.Join(",", values))
                Next

                File.WriteAllText(sfd.FileName, sb.ToString(), New UTF8Encoding(True))
                MessageBox.Show("Data berhasil diekspor ke:" & Environment.NewLine & sfd.FileName, "Ekspor CSV Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal mengekspor CSV: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Shared Function EscapeCsv(value As String) As String
        If value Is Nothing Then Return """"""
        Dim escaped = value.Replace("""", """""")
        If escaped.Contains(","c) OrElse escaped.Contains(""""c) OrElse escaped.Contains(vbCr) OrElse escaped.Contains(vbLf) Then
            Return """" & escaped & """"
        End If
        Return escaped
    End Function
End Class
