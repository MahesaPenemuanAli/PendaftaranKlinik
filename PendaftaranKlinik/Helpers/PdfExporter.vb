Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>
''' Generator PDF 1.4 murni (tanpa PrintPreviewDialog / Windows Print Spooler)
''' sehingga proses ekspor laporan & tiket antrean berlangsung instan dan tidak pernah membuat laptop freeze.
''' </summary>
Public NotInheritable Class PdfExporter
    Private Sub New()
    End Sub

    Public Shared Sub ExportTableToPdf(
        owner As IWin32Window,
        defaultFileName As String,
        reportTitle As String,
        subtitle As String,
        summaryItems As List(Of KeyValuePair(Of String, String)),
        table As DataTable,
        columnSpecs As List(Of Tuple(Of String, String, Double, String)))

        If table Is Nothing OrElse table.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk diekspor ke PDF.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Dokumen PDF (*.pdf)|*.pdf"
            sfd.FileName = defaultFileName
            sfd.Title = "Simpan Laporan PDF"

            If sfd.ShowDialog(owner) <> DialogResult.OK Then Return

            Try
                Dim pdfBytes = BuildLandscapeTablePdf(reportTitle, subtitle, summaryItems, table, columnSpecs)
                File.WriteAllBytes(sfd.FileName, pdfBytes)

                Dim openRes = MessageBox.Show(
                    "Laporan PDF berhasil disimpan ke:" & Environment.NewLine & sfd.FileName & Environment.NewLine & Environment.NewLine & "Buka file PDF sekarang?",
                    "Ekspor PDF Berhasil",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information)

                If openRes = DialogResult.Yes Then
                    Try
                        Process.Start(New ProcessStartInfo(sfd.FileName) With {.UseShellExecute = True})
                    Catch
                    End Try
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal mengekspor PDF: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Public Shared Sub ExportQueueTicketToPdf(
        owner As IWin32Window,
        noAntrean As String,
        noDaftar As String,
        waktuDaftar As String,
        pasien As String,
        poliklinik As String,
        dokter As String,
        jaminan As String)

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Dokumen PDF (*.pdf)|*.pdf"
            sfd.FileName = $"Tiket_Antrean_{noAntrean}_{Date.Today:yyyyMMdd}.pdf"
            sfd.Title = "Simpan Tiket Antrean PDF"

            If sfd.ShowDialog(owner) <> DialogResult.OK Then Return

            Try
                Dim pdfBytes = BuildQueueTicketPdf(noAntrean, noDaftar, waktuDaftar, pasien, poliklinik, dokter, jaminan)
                File.WriteAllBytes(sfd.FileName, pdfBytes)

                Dim openRes = MessageBox.Show(
                    "Tiket antrean PDF berhasil disimpan ke:" & Environment.NewLine & sfd.FileName & Environment.NewLine & Environment.NewLine & "Buka file PDF sekarang?",
                    "Tiket Antrean Berhasil Disimpan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information)

                If openRes = DialogResult.Yes Then
                    Try
                        Process.Start(New ProcessStartInfo(sfd.FileName) With {.UseShellExecute = True})
                    Catch
                    End Try
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal menyimpan tiket antrean PDF: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Shared Function BuildLandscapeTablePdf(
        reportTitle As String,
        subtitle As String,
        summaryItems As List(Of KeyValuePair(Of String, String)),
        table As DataTable,
        columnSpecs As List(Of Tuple(Of String, String, Double, String))) As Byte()

        ' A4 Landscape: 842 x 595 pt
        Const pageW As Double = 842.0
        Const pageH As Double = 595.0
        Const marginL As Double = 32.0
        Const marginR As Double = 32.0
        Const marginB As Double = 36.0
        Dim contentW As Double = pageW - marginL - marginR

        ' Normalisasi lebar kolom agar selalu pas dengan contentW
        Dim totalSpecW As Double = columnSpecs.Sum(Function(c) c.Item3)
        Dim scaledWidths As New List(Of Double)()
        For Each spec In columnSpecs
            scaledWidths.Add((spec.Item3 / totalSpecW) * contentW)
        Next

        ' Hitung pembagian halaman
        Const rowH As Double = 20.0
        Const headerH As Double = 24.0
        Dim firstPageTableTop As Double = pageH - 148.0
        If summaryItems Is Nothing OrElse summaryItems.Count = 0 Then
            firstPageTableTop = pageH - 104.0
        End If
        Dim nextPageTableTop As Double = pageH - 84.0

        Dim pagesRows As New List(Of List(Of DataRow))()
        Dim currentRowIdx As Integer = 0

        While currentRowIdx < table.Rows.Count
            Dim isFirst = (pagesRows.Count = 0)
            Dim startY = If(isFirst, firstPageTableTop, nextPageTableTop) - headerH
            Dim availableH = startY - (marginB + 22.0)
            Dim maxRows = Math.Max(1, CInt(Math.Floor(availableH / rowH)))

            Dim pageBatch As New List(Of DataRow)()
            For i As Integer = 0 To maxRows - 1
                If currentRowIdx >= table.Rows.Count Then Exit For
                pageBatch.Add(table.Rows(currentRowIdx))
                currentRowIdx += 1
            Next
            pagesRows.Add(pageBatch)
        End While

        If pagesRows.Count = 0 Then
            pagesRows.Add(New List(Of DataRow)())
        End If

        Dim pageStreams As New List(Of String)()
        Dim totalPages As Integer = pagesRows.Count

        For pIdx As Integer = 0 To totalPages - 1
            Dim sb As New StringBuilder()
            Dim isFirstPage = (pIdx = 0)

            ' Header Banner Teal Gelap
            DrawFilledRect(sb, marginL, pageH - 72.0, contentW, 44.0, 0.051, 0.58, 0.533)
            DrawText(sb, "KLINIK SEHAT SENTOSA — " & reportTitle.ToUpperInvariant(), marginL + 12.0, pageH - 46.0, 12.5, True, 1.0, 1.0, 1.0)
            DrawText(sb, subtitle, marginL + 12.0, pageH - 63.0, 8.5, False, 0.9, 0.98, 0.97)

            Dim tableTopY As Double = nextPageTableTop

            ' Kartu Ringkasan KPI (Hanya di halaman 1)
            If isFirstPage AndAlso summaryItems IsNot Nothing AndAlso summaryItems.Count > 0 Then
                Dim gap As Double = 10.0
                Dim cardW As Double = (contentW - (gap * (summaryItems.Count - 1))) / summaryItems.Count
                Dim cardY As Double = pageH - 134.0
                Const cardH As Double = 48.0

                For i As Integer = 0 To summaryItems.Count - 1
                    Dim cx = marginL + i * (cardW + gap)
                    DrawFilledRect(sb, cx, cardY, cardW, cardH, 0.96, 0.97, 0.99)
                    DrawStrokeRect(sb, cx, cardY, cardW, cardH, 0.88, 0.91, 0.94, 0.7)
                    DrawFilledRect(sb, cx, cardY, 4.0, cardH, 0.051, 0.58, 0.533)
                    DrawText(sb, TruncateText(summaryItems(i).Key.ToUpperInvariant(), cardW - 18.0, 7.5), cx + 10.0, cardY + 33.0, 7.5, True, 0.39, 0.45, 0.54)
                    DrawText(sb, TruncateText(summaryItems(i).Value, cardW - 18.0, 11.5), cx + 10.0, cardY + 12.0, 11.5, True, 0.06, 0.09, 0.16)
                Next
                tableTopY = firstPageTableTop
            End If

            ' Header Tabel
            Dim hdrY As Double = tableTopY - headerH
            DrawFilledRect(sb, marginL, hdrY, contentW, headerH, 0.06, 0.12, 0.22)
            Dim x As Double = marginL
            For cIdx As Integer = 0 To columnSpecs.Count - 1
                Dim colW = scaledWidths(cIdx)
                Dim hdrText = TruncateText(columnSpecs(cIdx).Item2, colW - 8.0, 8.2)
                DrawText(sb, hdrText, x + 4.0, hdrY + 8.0, 8.2, True, 1.0, 1.0, 1.0)
                x += colW
            Next

            ' Baris Data
            Dim y As Double = hdrY
            Dim batch = pagesRows(pIdx)
            For rIdx As Integer = 0 To batch.Count - 1
                Dim row = batch(rIdx)
                y -= rowH

                If rIdx Mod 2 = 1 Then
                    DrawFilledRect(sb, marginL, y, contentW, rowH, 0.975, 0.985, 0.995)
                End If
                DrawLine(sb, marginL, y, marginL + contentW, y, 0.89, 0.91, 0.94, 0.5)

                x = marginL
                For cIdx As Integer = 0 To columnSpecs.Count - 1
                    Dim spec = columnSpecs(cIdx)
                    Dim colW = scaledWidths(cIdx)
                    Dim colKey = spec.Item1
                    Dim fmt = spec.Item4

                    Dim rawVal As Object = If(table.Columns.Contains(colKey), row(colKey), "")
                    Dim cellText As String = FormatCellValue(rawVal, fmt)
                    Dim safeText = TruncateText(cellText, colW - 8.0, 8.0)

                    DrawText(sb, safeText, x + 4.0, y + 6.5, 8.0, False, 0.12, 0.16, 0.23)
                    x += colW
                Next
            Next

            ' Garis bingkai luar tabel
            DrawStrokeRect(sb, marginL, y, contentW, tableTopY - y, 0.85, 0.88, 0.92, 0.7)

            ' Footer
            DrawLine(sb, marginL, marginB + 8.0, marginL + contentW, marginB + 8.0, 0.85, 0.88, 0.92, 0.5)
            DrawText(sb, $"Dicetak oleh: {SessionManager.NamaLengkap} ({SessionManager.Role})  |  {DateTime.Now:dd/MM/yyyy HH:mm}", marginL, marginB - 4.0, 8.0, False, 0.4, 0.46, 0.55)
            DrawText(sb, $"Halaman {pIdx + 1} dari {totalPages}", pageW - marginR - 78.0, marginB - 4.0, 8.0, True, 0.2, 0.25, 0.33)

            pageStreams.Add(sb.ToString())
        Next

        Return AssemblePdfDocument(pageStreams, pageW, pageH)
    End Function

    Private Shared Function BuildQueueTicketPdf(
        noAntrean As String,
        noDaftar As String,
        waktuDaftar As String,
        pasien As String,
        poliklinik As String,
        dokter As String,
        jaminan As String) As Byte()

        ' A5 Portrait: 420 x 595 pt
        Const pageW As Double = 420.0
        Const pageH As Double = 595.0
        Const cardX As Double = 40.0
        Const cardW As Double = 340.0
        Const cardY As Double = 110.0
        Const cardH As Double = 430.0

        Dim sb As New StringBuilder()
        DrawFilledRect(sb, cardX, cardY, cardW, cardH, 1.0, 1.0, 1.0)
        DrawStrokeRect(sb, cardX, cardY, cardW, cardH, 0.051, 0.58, 0.533, 1.5)

        ' Top Header
        DrawFilledRect(sb, cardX, cardY + cardH - 64.0, cardW, 64.0, 0.051, 0.58, 0.533)
        DrawText(sb, "KLINIK SEHAT SENTOSA", cardX + 86.0, cardY + cardH - 30.0, 14.0, True, 1.0, 1.0, 1.0)
        DrawText(sb, "Jl. Kesehatan Raya No. 10, Medan | (061) 821-4500", cardX + 54.0, cardY + cardH - 49.0, 8.5, False, 0.9, 0.98, 0.97)

        ' Queue Box
        DrawFilledRect(sb, cardX + 24.0, cardY + cardH - 166.0, cardW - 48.0, 82.0, 0.94, 0.99, 0.98)
        DrawStrokeRect(sb, cardX + 24.0, cardY + cardH - 166.0, cardW - 48.0, 82.0, 0.6, 0.88, 0.84, 0.8)
        DrawText(sb, "NOMOR ANTREAN POLIKLINIK", cardX + 96.0, cardY + cardH - 104.0, 9.5, True, 0.06, 0.46, 0.43)
        DrawText(sb, noAntrean, cardX + 106.0, cardY + cardH - 148.0, 28.0, True, 0.051, 0.58, 0.533)

        ' Details
        Dim y As Double = cardY + cardH - 196.0
        Dim rows As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("No. Daftar", noDaftar),
            New KeyValuePair(Of String, String)("Waktu", waktuDaftar),
            New KeyValuePair(Of String, String)("Pasien", pasien),
            New KeyValuePair(Of String, String)("Poliklinik", poliklinik),
            New KeyValuePair(Of String, String)("Dokter", dokter),
            New KeyValuePair(Of String, String)("Jaminan", jaminan)
        }

        For Each kvp In rows
            DrawText(sb, kvp.Key, cardX + 24.0, y, 9.5, True, 0.35, 0.42, 0.52)
            DrawText(sb, ": " & TruncateText(kvp.Value, 215.0, 9.5), cardX + 102.0, y, 9.5, False, 0.08, 0.12, 0.2)
            y -= 24.0
        Next

        DrawLine(sb, cardX + 24.0, cardY + 56.0, cardX + cardW - 24.0, cardY + 56.0, 0.82, 0.86, 0.9, 0.7)
        DrawText(sb, "Harap menunggu hingga nomor Anda dipanggil.", cardX + 68.0, cardY + 34.0, 9.0, False, 0.4, 0.46, 0.55)
        DrawText(sb, "Semoga Lekas Sembuh — Terima Kasih", cardX + 78.0, cardY + 16.0, 9.5, True, 0.051, 0.58, 0.533)

        Return AssemblePdfDocument(New List(Of String) From {sb.ToString()}, pageW, pageH)
    End Function

    Private Shared Function FormatCellValue(rawVal As Object, fmt As String) As String
        If rawVal Is Nothing OrElse IsDBNull(rawVal) Then Return "-"
        If String.Equals(fmt, "RUPIAH", StringComparison.OrdinalIgnoreCase) Then
            Dim decVal As Decimal = 0D
            If Decimal.TryParse(Convert.ToString(rawVal), decVal) Then
                Return UiTheme.FormatRupiah(decVal)
            End If
        ElseIf String.Equals(fmt, "INT", StringComparison.OrdinalIgnoreCase) Then
            Dim intVal As Long = 0
            If Long.TryParse(Convert.ToString(rawVal), intVal) Then
                Return intVal.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))
            End If
        End If
        Dim s = Convert.ToString(rawVal)
        Return If(String.IsNullOrWhiteSpace(s), "-", s)
    End Function

    Private Shared Function TruncateText(text As String, maxWidthPt As Double, fontSize As Double) As String
        Dim cleaned = SanitizePdfText(text)
        Dim approxCharW = fontSize * 0.52
        Dim maxChars = Math.Max(4, CInt(Math.Floor(maxWidthPt / approxCharW)))
        If cleaned.Length <= maxChars Then Return cleaned
        Return cleaned.Substring(0, Math.Max(1, maxChars - 3)) & "..."
    End Function

    Private Shared Function SanitizePdfText(input As String) As String
        If String.IsNullOrEmpty(input) Then Return ""
        Dim sb As New StringBuilder(input.Length)
        For Each ch As Char In input
            If ch = ChrW(8212) OrElse ch = ChrW(8211) Then
                sb.Append("-"c)
            ElseIf ch = ChrW(8226) Then
                sb.Append("*"c)
            ElseIf ch = vbCr OrElse ch = vbLf OrElse ch = vbTab Then
                sb.Append(" "c)
            ElseIf AscW(ch) >= 32 AndAlso AscW(ch) <= 126 Then
                sb.Append(ch)
            ElseIf AscW(ch) >= 160 AndAlso AscW(ch) <= 255 Then
                sb.Append(ch)
            End If
        Next
        Return sb.ToString()
    End Function

    Private Shared Function EscapePdfLiteral(text As String) As String
        Return SanitizePdfText(text).Replace("\", "\\").Replace("(", "\(").Replace(")", "\)")
    End Function

    Private Shared Function FmtNum(v As Double) As String
        Return v.ToString("0.###", CultureInfo.InvariantCulture)
    End Function

    Private Shared Sub DrawFilledRect(sb As StringBuilder, x As Double, y As Double, w As Double, h As Double, r As Double, g As Double, b As Double)
        sb.AppendLine($"{FmtNum(r)} {FmtNum(g)} {FmtNum(b)} rg {FmtNum(x)} {FmtNum(y)} {FmtNum(w)} {FmtNum(h)} re f")
    End Sub

    Private Shared Sub DrawStrokeRect(sb As StringBuilder, x As Double, y As Double, w As Double, h As Double, r As Double, g As Double, b As Double, lineW As Double)
        sb.AppendLine($"{FmtNum(lineW)} w {FmtNum(r)} {FmtNum(g)} {FmtNum(b)} RG {FmtNum(x)} {FmtNum(y)} {FmtNum(w)} {FmtNum(h)} re S")
    End Sub

    Private Shared Sub DrawLine(sb As StringBuilder, x1 As Double, y1 As Double, x2 As Double, y2 As Double, r As Double, g As Double, b As Double, lineW As Double)
        sb.AppendLine($"{FmtNum(lineW)} w {FmtNum(r)} {FmtNum(g)} {FmtNum(b)} RG {FmtNum(x1)} {FmtNum(y1)} m {FmtNum(x2)} {FmtNum(y2)} l S")
    End Sub

    Private Shared Sub DrawText(sb As StringBuilder, text As String, x As Double, y As Double, size As Double, bold As Boolean, r As Double, g As Double, b As Double)
        Dim fontRef = If(bold, "/F2", "/F1")
        sb.AppendLine($"BT {fontRef} {FmtNum(size)} Tf {FmtNum(r)} {FmtNum(g)} {FmtNum(b)} rg {FmtNum(x)} {FmtNum(y)} Td ({EscapePdfLiteral(text)}) Tj ET")
    End Sub

    Private Shared Function AssemblePdfDocument(pageStreams As List(Of String), pageW As Double, pageH As Double) As Byte()
        Dim enc = Encoding.GetEncoding(28591) ' ISO-8859-1 / WinAnsi compatible
        Using ms As New MemoryStream()
            Dim offsets As New List(Of Long)()

            Dim writeAscii = Sub(s As String)
                                 Dim b = enc.GetBytes(s)
                                 ms.Write(b, 0, b.Length)
                             End Sub

            writeAscii("%PDF-1.4" & vbLf & "%" & ChrW(226) & ChrW(227) & ChrW(207) & ChrW(211) & vbLf)

            ' Object 1: Catalog
            ' Object 2: Pages
            ' Object 3: Font Regular (Helvetica)
            ' Object 4: Font Bold (Helvetica-Bold)
            ' Object 5..: Page + Content pairs
            Dim firstPageObjId As Integer = 5
            Dim kidsRefs As New List(Of String)()
            For i As Integer = 0 To pageStreams.Count - 1
                kidsRefs.Add($"{firstPageObjId + (i * 2)} 0 R")
            Next

            offsets.Add(ms.Position)
            writeAscii("1 0 obj" & vbLf & "<< /Type /Catalog /Pages 2 0 R >>" & vbLf & "endobj" & vbLf)

            offsets.Add(ms.Position)
            writeAscii($"2 0 obj" & vbLf & $"<< /Type /Pages /Kids [{String.Join(" ", kidsRefs)}] /Count {pageStreams.Count} >>" & vbLf & "endobj" & vbLf)

            offsets.Add(ms.Position)
            writeAscii("3 0 obj" & vbLf & "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>" & vbLf & "endobj" & vbLf)

            offsets.Add(ms.Position)
            writeAscii("4 0 obj" & vbLf & "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>" & vbLf & "endobj" & vbLf)

            For i As Integer = 0 To pageStreams.Count - 1
                Dim pageObjId = firstPageObjId + (i * 2)
                Dim contentObjId = pageObjId + 1
                Dim streamBytes = enc.GetBytes(pageStreams(i))

                offsets.Add(ms.Position)
                writeAscii($"{pageObjId} 0 obj" & vbLf &
                           $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {FmtNum(pageW)} {FmtNum(pageH)}] " &
                           $"/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {contentObjId} 0 R >>" & vbLf &
                           "endobj" & vbLf)

                offsets.Add(ms.Position)
                writeAscii($"{contentObjId} 0 obj" & vbLf & $"<< /Length {streamBytes.Length} >>" & vbLf & "stream" & vbLf)
                ms.Write(streamBytes, 0, streamBytes.Length)
                writeAscii(vbLf & "endstream" & vbLf & "endobj" & vbLf)
            Next

            Dim xrefPos = ms.Position
            writeAscii($"xref" & vbLf & $"0 {offsets.Count + 1}" & vbLf)
            writeAscii("0000000000 65535 f " & vbLf)
            For Each off In offsets
                writeAscii(off.ToString("D10", CultureInfo.InvariantCulture) & " 00000 n " & vbLf)
            Next

            writeAscii("trailer" & vbLf & $"<< /Size {offsets.Count + 1} /Root 1 0 R >>" & vbLf &
                       "startxref" & vbLf & xrefPos.ToString(CultureInfo.InvariantCulture) & vbLf & "%%EOF")

            Return ms.ToArray()
        End Using
    End Function
End Class
