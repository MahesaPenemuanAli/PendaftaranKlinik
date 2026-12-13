Public Class FormDetailData
    Public Sub New()
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Public Sub New(title As String, subtitle As String, details As List(Of KeyValuePair(Of String, String)))
        Me.New()
        lblTitle.Text = title
        lblSubtitle.Text = subtitle
        Me.Text = title & " — Klinik Sehat Sentosa"

        Dim dt As New DataTable()
        dt.Columns.Add("Informasi", GetType(String))
        dt.Columns.Add("Detail", GetType(String))

        For Each kvp In details
            Dim val = If(String.IsNullOrWhiteSpace(kvp.Value), "-", kvp.Value)
            dt.Rows.Add(kvp.Key, val)
        Next

        dgvDetail.DataSource = dt
        If dgvDetail.Columns.Count >= 2 Then
            dgvDetail.Columns(0).Width = 200
            dgvDetail.Columns(0).DefaultCellStyle.Font = UiTheme.FontBodyBold
            dgvDetail.Columns(0).DefaultCellStyle.ForeColor = UiTheme.TextBody
            dgvDetail.Columns(1).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            dgvDetail.Columns(1).DefaultCellStyle.WrapMode = DataGridViewTriState.True
        End If
        dgvDetail.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.EnableDoubleBuffering(Me)
        UiTheme.StylePrimaryButton(btnTutup)
        UiTheme.StyleDataGridView(dgvDetail)
        dgvDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        UiTheme.ApplyCardBorder(pnlCard)

        AddHandler pnlHeader.Paint, Sub(s, e)
                                        Using p As New Pen(UiTheme.BorderGray, 1)
                                            e.Graphics.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
                                        End Using
                                    End Sub
        AddHandler pnlFooter.Paint, Sub(s, e)
                                        Using p As New Pen(UiTheme.BorderGray, 1)
                                            e.Graphics.DrawLine(p, 0, 0, pnlFooter.Width, 0)
                                        End Using
                                    End Sub
    End Sub

    Private Sub BtnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub
End Class
