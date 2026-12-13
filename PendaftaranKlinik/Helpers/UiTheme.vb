Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Reflection
Imports System.Text

Public NotInheritable Class UiTheme
    Private Sub New()
    End Sub

    Private Shared _touchpadFilterInstalled As Boolean = False

    ' Palet Warna Medis Modern & Harmonis (Slate Navy + Medical Teal + Soft Surface)
    Public Shared ReadOnly PrimaryTeal As Color = Color.FromArgb(13, 148, 136)       ' #0D9488
    Public Shared ReadOnly PrimaryDark As Color = Color.FromArgb(15, 118, 110)       ' #0F766E
    Public Shared ReadOnly PrimarySoft As Color = Color.FromArgb(240, 253, 250)      ' #F0FDFA
    Public Shared ReadOnly PrimaryBorder As Color = Color.FromArgb(153, 246, 228)    ' #99F6E4
    Public Shared ReadOnly SidebarNavy As Color = Color.FromArgb(15, 23, 42)         ' #0F172A
    Public Shared ReadOnly SidebarBrandBg As Color = Color.FromArgb(22, 33, 56)      ' #162138
    Public Shared ReadOnly SidebarHover As Color = Color.FromArgb(30, 41, 59)        ' #1E293B
    Public Shared ReadOnly SidebarText As Color = Color.FromArgb(203, 213, 225)      ' #CBD5E1
    Public Shared ReadOnly CanvasBg As Color = Color.FromArgb(244, 247, 251)         ' #F4F7FB
    Public Shared ReadOnly CardBg As Color = Color.White
    Public Shared ReadOnly InputBg As Color = Color.FromArgb(248, 250, 252)          ' #F8FAFC
    Public Shared ReadOnly InputFocusBg As Color = Color.White
    Public Shared ReadOnly HeaderGridBg As Color = Color.FromArgb(241, 245, 249)     ' #F1F5F9
    Public Shared ReadOnly RowHoverBg As Color = Color.FromArgb(240, 253, 250)       ' #F0FDFA
    Public Shared ReadOnly RowSelectBg As Color = Color.FromArgb(204, 251, 241)      ' #CCFBF1
    Public Shared ReadOnly BorderGray As Color = Color.FromArgb(226, 232, 240)       ' #E2E8F0
    Public Shared ReadOnly ButtonBorder As Color = Color.FromArgb(203, 213, 225)     ' #CBD5E1
    Public Shared ReadOnly TextDark As Color = Color.FromArgb(15, 23, 42)            ' #0F172A
    Public Shared ReadOnly TextBody As Color = Color.FromArgb(51, 65, 85)            ' #334155
    Public Shared ReadOnly TextMuted As Color = Color.FromArgb(100, 116, 139)        ' #64748B
    Public Shared ReadOnly DangerSoft As Color = Color.FromArgb(254, 242, 242)       ' #FEF2F2
    Public Shared ReadOnly DangerBorder As Color = Color.FromArgb(254, 202, 202)     ' #FECACA
    Public Shared ReadOnly DangerText As Color = Color.FromArgb(185, 28, 28)         ' #B91C1C
    Public Shared ReadOnly WarningSoft As Color = Color.FromArgb(255, 251, 235)      ' #FFFBEB
    Public Shared ReadOnly WarningText As Color = Color.FromArgb(180, 83, 9)         ' #B45309
    Public Shared ReadOnly WarningBorder As Color = Color.FromArgb(253, 230, 138)    ' #FDE68A

    Public Shared ReadOnly FontBody As New Font("Segoe UI", 10.5F, FontStyle.Regular)
    Public Shared ReadOnly FontBodyBold As New Font("Segoe UI", 10.0F, FontStyle.Bold)
    Public Shared ReadOnly FontGridHeader As New Font("Segoe UI", 9.5F, FontStyle.Bold)
    Public Shared ReadOnly FontBadge As New Font("Segoe UI", 8.5F, FontStyle.Bold)

    Public Shared Sub EnsureTouchpadScrollEnabled()
        If _touchpadFilterInstalled Then Return
        Application.AddMessageFilter(New TouchpadScrollFilter())
        _touchpadFilterInstalled = True
    End Sub

    Public Shared Sub EnableDoubleBuffering(ctrl As Control)
        Try
            Dim prop = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
            If prop IsNot Nothing Then
                prop.SetValue(ctrl, True, Nothing)
            End If
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Menerapkan tema modern secara rekursif pada seluruh kontrol bawaan Visual Studio
    ''' (TextBox, ComboBox, NumericUpDown, DateTimePicker, CheckBox, RadioButton, TabControl)
    ''' serta mengaktifkan dukungan scroll 2 jari touchpad.
    ''' </summary>
    Public Shared Sub ApplyModernFormTheme(frm As Form)
        EnsureTouchpadScrollEnabled()
        EnableDoubleBuffering(frm)
        StyleControlsRecursive(frm)
    End Sub

    Private Shared Sub StyleControlsRecursive(parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is TextBox Then
                StyleTextBox(DirectCast(ctrl, TextBox))
            ElseIf TypeOf ctrl Is ComboBox Then
                StyleComboBox(DirectCast(ctrl, ComboBox))
            ElseIf TypeOf ctrl Is NumericUpDown Then
                StyleNumericUpDown(DirectCast(ctrl, NumericUpDown))
            ElseIf TypeOf ctrl Is DateTimePicker Then
                StyleDateTimePicker(DirectCast(ctrl, DateTimePicker))
            ElseIf TypeOf ctrl Is CheckBox Then
                Dim chk = DirectCast(ctrl, CheckBox)
                chk.Cursor = Cursors.Hand
                chk.ForeColor = TextBody
            ElseIf TypeOf ctrl Is RadioButton Then
                Dim rb = DirectCast(ctrl, RadioButton)
                rb.Cursor = Cursors.Hand
                rb.ForeColor = TextBody
            ElseIf TypeOf ctrl Is TabControl Then
                StyleTabControl(DirectCast(ctrl, TabControl))
            End If

            If ctrl.HasChildren Then
                StyleControlsRecursive(ctrl)
            End If
        Next
    End Sub

    Private Shared Sub StyleTextBox(tb As TextBox)
        tb.BorderStyle = BorderStyle.FixedSingle
        If Not tb.ReadOnly Then
            tb.BackColor = InputBg
            tb.ForeColor = TextDark
            AddHandler tb.Enter, Sub(s, e)
                                     tb.BackColor = InputFocusBg
                                 End Sub
            AddHandler tb.Leave, Sub(s, e)
                                     tb.BackColor = InputBg
                                 End Sub
        Else
            tb.BackColor = HeaderGridBg
            tb.ForeColor = TextBody
        End If
    End Sub

    Private Shared Sub StyleComboBox(cbo As ComboBox)
        cbo.FlatStyle = FlatStyle.Flat
        cbo.BackColor = Color.White
        cbo.ForeColor = TextDark
    End Sub

    Private Shared Sub StyleNumericUpDown(num As NumericUpDown)
        num.BorderStyle = BorderStyle.FixedSingle
        num.BackColor = InputBg
        num.ForeColor = TextDark
    End Sub

    Private Shared Sub StyleDateTimePicker(dtp As DateTimePicker)
        dtp.CalendarMonthBackground = Color.White
        dtp.CalendarTitleBackColor = PrimaryTeal
        dtp.CalendarTitleForeColor = Color.White
        dtp.CalendarForeColor = TextDark
    End Sub

    ''' <summary>
    ''' Mengubah TabControl bawaan Visual Studio menjadi tampilan tab modern bergaya web
    ''' dengan garis aksen teal aktif dan tipografi bersih.
    ''' </summary>
    Public Shared Sub StyleTabControl(tc As TabControl)
        EnableDoubleBuffering(tc)
        tc.DrawMode = TabDrawMode.OwnerDrawFixed
        tc.SizeMode = TabSizeMode.Fixed
        tc.ItemSize = New Size(220, 42)
        tc.Padding = New Point(16, 8)

        AddHandler tc.DrawItem, Sub(s, e)
                                    Dim g = e.Graphics
                                    g.SmoothingMode = SmoothingMode.AntiAlias
                                    Dim tabRect = tc.GetTabRect(e.Index)
                                    Dim isSelected = (e.Index = tc.SelectedIndex)

                                    Using bgBrush As New SolidBrush(If(isSelected, Color.White, HeaderGridBg))
                                        g.FillRectangle(bgBrush, tabRect)
                                    End Using

                                    If isSelected Then
                                        Using accentBrush As New SolidBrush(PrimaryTeal)
                                            g.FillRectangle(accentBrush, tabRect.Left, tabRect.Bottom - 3, tabRect.Width, 3)
                                        End Using
                                    Else
                                        Using borderPen As New Pen(BorderGray, 1)
                                            g.DrawLine(borderPen, tabRect.Left, tabRect.Bottom - 1, tabRect.Right, tabRect.Bottom - 1)
                                        End Using
                                    End If

                                    Dim tabText = tc.TabPages(e.Index).Text
                                    Dim textColor = If(isSelected, PrimaryDark, TextMuted)
                                    Dim textFont = If(isSelected, FontBodyBold, FontBody)
                                    TextRenderer.DrawText(g, tabText, textFont, tabRect, textColor,
                                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
                                End Sub
    End Sub

    Private Shared Sub ConfigureButtonCommon(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.Font = FontBodyBold
        btn.Cursor = Cursors.Hand
        btn.TextAlign = ContentAlignment.MiddleCenter
        btn.UseMnemonic = False
        btn.UseVisualStyleBackColor = False
    End Sub

    Public Shared Sub ApplyRoundedCorners(ctrl As Control, radius As Integer)
        Dim updateRegion = Sub()
                               If ctrl.Width <= radius * 2 OrElse ctrl.Height <= radius * 2 Then Return
                               Using path = CreateRoundedRect(New Rectangle(0, 0, ctrl.Width, ctrl.Height), radius)
                                   ctrl.Region = New Region(path)
                               End Using
                           End Sub
        updateRegion()
        AddHandler ctrl.SizeChanged, Sub(s, e) updateRegion()
    End Sub

    Public Shared Sub StylePrimaryButton(btn As Button)
        ConfigureButtonCommon(btn)
        btn.BackColor = PrimaryTeal
        btn.ForeColor = Color.White
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = PrimaryDark
        btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89)
    End Sub

    Public Shared Sub StyleSecondaryButton(btn As Button)
        ConfigureButtonCommon(btn)
        btn.BackColor = Color.White
        btn.ForeColor = TextDark
        btn.FlatAppearance.BorderColor = ButtonBorder
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.MouseOverBackColor = HeaderGridBg
        btn.FlatAppearance.MouseDownBackColor = BorderGray
    End Sub

    Public Shared Sub StyleSoftTealButton(btn As Button)
        ConfigureButtonCommon(btn)
        btn.BackColor = PrimarySoft
        btn.ForeColor = PrimaryDark
        btn.FlatAppearance.BorderColor = PrimaryBorder
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(204, 251, 241)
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

        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersHeight = 44
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersDefaultCellStyle.BackColor = HeaderGridBg
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextBody
        dgv.ColumnHeadersDefaultCellStyle.Font = FontGridHeader
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(12, 0, 12, 0)
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderGridBg
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextBody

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

        ' Efek hover lembut pada baris tabel
        AddHandler dgv.CellMouseEnter, Sub(s, e)
                                           If e.RowIndex >= 0 AndAlso e.RowIndex < dgv.Rows.Count Then
                                               dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = RowHoverBg
                                           End If
                                       End Sub
        AddHandler dgv.CellMouseLeave, Sub(s, e)
                                           If e.RowIndex >= 0 AndAlso e.RowIndex < dgv.Rows.Count Then
                                               dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.Empty
                                           End If
                                       End Sub
    End Sub

    Public Shared Sub PolishGridColumns(dgv As DataGridView)
        If dgv.Columns.Count = 0 Then Return
        Dim centerCols = {"Antrean", "Jam", "Tanggal", "Status", "Status Bayar", "Status Stok", "Status Resep", "Jenis", "JK", "Gol. Darah", "Kode", "Total", "Aktif", "Selesai", "Stok", "Min. Stok", "Satuan", "Jumlah", "Kedaluwarsa"}
        Dim rightCols = {"Tarif Daftar", "Biaya Daftar", "Tindakan & Obat", "Total Bayar", "Harga Satuan"}

        For Each col As DataGridViewColumn In dgv.Columns
            If Not col.Visible Then Continue For
            col.MinimumWidth = 90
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
            Case "menunggu", "menunggu farmasi", "menipis", "penyesuaian"
                e.CellStyle.BackColor = Color.FromArgb(254, 243, 199)
                e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14)
                e.CellStyle.SelectionBackColor = Color.FromArgb(253, 230, 138)
                e.CellStyle.SelectionForeColor = Color.FromArgb(120, 53, 15)
                e.CellStyle.Font = FontBodyBold
            Case "dipanggil", "masuk"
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
            Case "selesai", "lunas", "aktif", "tersedia", "diserahkan"
                e.CellStyle.BackColor = Color.FromArgb(209, 250, 229)
                e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70)
                e.CellStyle.SelectionBackColor = Color.FromArgb(167, 243, 208)
                e.CellStyle.SelectionForeColor = Color.FromArgb(6, 95, 70)
                e.CellStyle.Font = FontBodyBold
            Case "batal", "belum lunas", "nonaktif", "habis", "keluar", "kedaluwarsa"
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27)
                e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202)
                e.CellStyle.SelectionForeColor = Color.FromArgb(153, 27, 27)
                e.CellStyle.Font = FontBodyBold
            Case "tidak ada resep"
                e.CellStyle.BackColor = HeaderGridBg
                e.CellStyle.ForeColor = TextMuted
                e.CellStyle.Font = FontBody
        End Select
    End Sub

    Public Shared Sub ApplyCardBorder(pnl As Panel)
        EnableDoubleBuffering(pnl)
        AddHandler pnl.Paint, Sub(s, e)
                                  e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                  Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
                                  Using path = CreateRoundedRect(rect, 10),
                                        p As New Pen(BorderGray, 1)
                                      e.Graphics.DrawPath(p, path)
                                  End Using
                              End Sub
        AddHandler pnl.Resize, Sub(s, e) pnl.Invalidate()
    End Sub

    ''' <summary>
    ''' Mengatur ulang lebar dan posisi kartu KPI secara responsif mengikuti lebar jendela/panel.
    ''' </summary>
    Public Shared Sub LayoutHorizontalCards(container As Control, cards As Panel(), leftMargin As Integer, rightMargin As Integer, topY As Integer, gap As Integer)
        If container Is Nothing OrElse cards Is Nothing OrElse cards.Length = 0 Then Return
        Dim availWidth = container.ClientSize.Width - leftMargin - rightMargin - (gap * (cards.Length - 1))
        If availWidth < 200 Then Return
        Dim cardW = availWidth \ cards.Length
        Dim x = leftMargin
        For i As Integer = 0 To cards.Length - 1
            Dim w = If(i = cards.Length - 1, (container.ClientSize.Width - rightMargin) - x, cardW)
            cards(i).SetBounds(x, topY, Math.Max(140, w), cards(i).Height)
            x += w + gap
        Next
    End Sub

    Public Shared Function CreateRoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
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
