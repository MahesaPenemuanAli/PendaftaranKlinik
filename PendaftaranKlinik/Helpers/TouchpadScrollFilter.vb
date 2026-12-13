Imports System.Runtime.InteropServices

''' <summary>
''' Filter pesan Windows global untuk mendukung gulir (scroll) dua jari touchpad yang halus
''' baik vertikal (atas-bawah) maupun horizontal (kanan-kiri) pada DataGridView dan Panel AutoScroll.
''' </summary>
Public Class TouchpadScrollFilter
    Implements IMessageFilter

    Private Const WM_MOUSEWHEEL As Integer = &H20A
    Private Const WM_MOUSEHWHEEL As Integer = &H20E

    Private _vAccum As Integer = 0
    Private _hAccum As Integer = 0
    Private _lastTargetHandle As IntPtr = IntPtr.Zero

    <StructLayout(LayoutKind.Sequential)>
    Private Structure NativePoint
        Public X As Integer
        Public Y As Integer
    End Structure

    <DllImport("user32.dll")>
    Private Shared Function WindowFromPoint(pt As NativePoint) As IntPtr
    End Function

    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        If m.Msg <> WM_MOUSEWHEEL AndAlso m.Msg <> WM_MOUSEHWHEEL Then
            Return False
        End If

        Dim hiWord As Integer = CInt((m.WParam.ToInt64() >> 16) And &HFFFFL)
        Dim rawDelta As Integer = If(hiWord > 32767, hiWord - 65536, hiWord)
        If rawDelta = 0 Then Return False

        Dim cursorPos = Cursor.Position
        Dim pt As New NativePoint With {.X = cursorPos.X, .Y = cursorPos.Y}
        Dim hWnd = WindowFromPoint(pt)
        If hWnd = IntPtr.Zero Then Return False

        Dim ctrl = Control.FromHandle(hWnd)
        If ctrl Is Nothing Then
            ctrl = Control.FromChildHandle(hWnd)
        End If
        If ctrl Is Nothing Then Return False

        ' Jangan membajak scroll saat ComboBox sedang membuka dropdown
        Dim cbo = TryCast(ctrl, ComboBox)
        If cbo IsNot Nothing AndAlso cbo.DroppedDown Then
            Return False
        End If

        ' Jangan membajak scroll pada TextBox multiline yang punya scrollbar sendiri saat scroll vertikal
        Dim tb = TryCast(ctrl, TextBoxBase)
        If tb IsNot Nothing AndAlso tb.Multiline AndAlso m.Msg = WM_MOUSEWHEEL Then
            Return False
        End If

        ' Shift + Vertical Wheel diperlakukan sebagai Horizontal Scroll
        Dim isHorizontal As Boolean = (m.Msg = WM_MOUSEHWHEEL) OrElse ((Control.ModifierKeys And Keys.Shift) = Keys.Shift)
        ' Pada WM_MOUSEHWHEEL, nilai delta positif = geser ke kanan; pada Shift+Wheel, delta positif = geser ke kiri
        Dim hDelta As Integer = If(m.Msg = WM_MOUSEHWHEEL, rawDelta, -rawDelta)

        Dim target = FindScrollTarget(ctrl, isHorizontal)
        If target Is Nothing Then Return False

        If target.Handle <> _lastTargetHandle Then
            _vAccum = 0
            _hAccum = 0
            _lastTargetHandle = target.Handle
        End If

        Dim dgv = TryCast(target, DataGridView)
        If dgv IsNot Nothing Then
            If isHorizontal Then
                Return ScrollDataGridViewHorizontal(dgv, hDelta)
            Else
                Return ScrollDataGridViewVertical(dgv, rawDelta)
            End If
        End If

        Dim sc = TryCast(target, ScrollableControl)
        If sc IsNot Nothing Then
            If isHorizontal Then
                Return ScrollContainerHorizontal(sc, hDelta)
            Else
                Return ScrollContainerVertical(sc, rawDelta)
            End If
        End If

        Return False
    End Function

    Private Function FindScrollTarget(startCtrl As Control, isHorizontal As Boolean) As Control
        Dim current As Control = startCtrl
        While current IsNot Nothing
            Dim dgv = TryCast(current, DataGridView)
            If dgv IsNot Nothing Then
                If isHorizontal Then
                    If CanDataGridViewScrollHorizontal(dgv) Then Return dgv
                Else
                    If CanDataGridViewScrollVertical(dgv) Then Return dgv
                End If
            Else
                Dim sc = TryCast(current, ScrollableControl)
                If sc IsNot Nothing AndAlso sc.AutoScroll Then
                    If isHorizontal Then
                        If sc.HorizontalScroll.Visible OrElse sc.DisplayRectangle.Width > sc.ClientSize.Width Then
                            Return sc
                        End If
                    Else
                        If sc.VerticalScroll.Visible OrElse sc.DisplayRectangle.Height > sc.ClientSize.Height Then
                            Return sc
                        End If
                    End If
                End If
            End If
            current = current.Parent
        End While
        Return Nothing
    End Function

    Private Function CanDataGridViewScrollVertical(dgv As DataGridView) As Boolean
        If dgv.RowCount <= 0 Then Return False
        Return dgv.DisplayedRowCount(False) < dgv.RowCount
    End Function

    Private Function CanDataGridViewScrollHorizontal(dgv As DataGridView) As Boolean
        If dgv.Columns.Count = 0 Then Return False
        Dim totalWidth As Integer = dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible)
        Dim viewWidth As Integer = dgv.DisplayRectangle.Width
        If dgv.RowHeadersVisible Then viewWidth -= dgv.RowHeadersWidth
        Return totalWidth > viewWidth
    End Function

    Private Function ScrollDataGridViewVertical(dgv As DataGridView, delta As Integer) As Boolean
        If dgv.RowCount = 0 Then Return False
        _vAccum += delta

        ' Sensitivitas halus untuk Precision Touchpad (40 unit = 1 baris)
        Const stepThreshold As Integer = 40
        Dim rowSteps As Integer = _vAccum \ stepThreshold
        If rowSteps = 0 Then Return True
        _vAccum -= rowSteps * stepThreshold

        Dim currentTop As Integer = Math.Max(0, dgv.FirstDisplayedScrollingRowIndex)
        Dim nextTop As Integer = currentTop - rowSteps
        nextTop = Math.Max(0, Math.Min(dgv.RowCount - 1, nextTop))

        Try
            If nextTop <> currentTop Then
                dgv.FirstDisplayedScrollingRowIndex = nextTop
            End If
        Catch
        End Try
        Return True
    End Function

    Private Function ScrollDataGridViewHorizontal(dgv As DataGridView, delta As Integer) As Boolean
        Dim totalWidth As Integer = dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible)
        Dim viewWidth As Integer = dgv.DisplayRectangle.Width
        If dgv.RowHeadersVisible Then viewWidth -= dgv.RowHeadersWidth
        Dim maxOffset As Integer = Math.Max(0, totalWidth - viewWidth)
        If maxOffset <= 0 Then Return False

        _hAccum += delta
        ' Konversi delta touchpad menjadi piksel halus (48 piksel per 120 delta)
        Dim pixelStep As Integer = CInt(Math.Truncate(_hAccum * 0.45))
        If pixelStep = 0 Then Return True
        _hAccum -= CInt(Math.Truncate(pixelStep / 0.45))

        Dim nextOffset As Integer = Math.Max(0, Math.Min(maxOffset, dgv.HorizontalScrollingOffset + pixelStep))
        Try
            dgv.HorizontalScrollingOffset = nextOffset
        Catch
        End Try
        Return True
    End Function

    Private Function ScrollContainerVertical(sc As ScrollableControl, delta As Integer) As Boolean
        Dim maxVal As Integer = Math.Max(0, sc.DisplayRectangle.Height - sc.ClientSize.Height)
        If maxVal <= 0 Then Return False

        Dim pixelStep As Integer = CInt(Math.Round(-delta * 0.45))
        If pixelStep = 0 Then pixelStep = If(delta > 0, -12, 12)

        Dim currentY As Integer = -sc.AutoScrollPosition.Y
        Dim nextY As Integer = Math.Max(0, Math.Min(maxVal, currentY + pixelStep))
        Dim currentX As Integer = -sc.AutoScrollPosition.X
        sc.AutoScrollPosition = New System.Drawing.Point(currentX, nextY)
        Return True
    End Function

    Private Function ScrollContainerHorizontal(sc As ScrollableControl, delta As Integer) As Boolean
        Dim maxVal As Integer = Math.Max(0, sc.DisplayRectangle.Width - sc.ClientSize.Width)
        If maxVal <= 0 Then Return False

        Dim pixelStep As Integer = CInt(Math.Round(delta * 0.45))
        If pixelStep = 0 Then pixelStep = If(delta > 0, 12, -12)

        Dim currentX As Integer = -sc.AutoScrollPosition.X
        Dim nextX As Integer = Math.Max(0, Math.Min(maxVal, currentX + pixelStep))
        Dim currentY As Integer = -sc.AutoScrollPosition.Y
        sc.AutoScrollPosition = New System.Drawing.Point(nextX, currentY)
        Return True
    End Function
End Class
