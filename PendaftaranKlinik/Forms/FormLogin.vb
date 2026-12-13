Public Class FormLogin
    Public Sub New()
        InitializeComponent()
        ApplyModernStyling()
    End Sub

    Private Sub ApplyModernStyling()
        UiTheme.ApplyModernFormTheme(Me)
        UiTheme.StylePrimaryButton(btnMasuk)
        UiTheme.StyleSecondaryButton(btnKeluar)
        UiTheme.ApplyRoundedCorners(lblBadge, 10)
        UiTheme.ApplyRoundedCorners(pnlDemo, 10)
    End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            DatabaseHelper.InitializeDatabase()
        Catch ex As Exception
            MessageBox.Show("Gagal menginisialisasi database lokal:" & Environment.NewLine & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChkShowPass_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPass.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPass.Checked
    End Sub

    Private Sub BtnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        errProvider.Clear()
        Dim user = txtUsername.Text.Trim()
        Dim pass = txtPassword.Text

        If String.IsNullOrWhiteSpace(user) Then
            errProvider.SetError(txtUsername, "Username wajib diisi.")
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(pass) Then
            errProvider.SetError(txtPassword, "Password wajib diisi.")
            txtPassword.Focus()
            Return
        End If

        Try
            Dim sql = "SELECT id_user, username, nama_lengkap, role, aktif FROM users WHERE LOWER(username) = LOWER(@u) AND password_hash = @p LIMIT 1;"
            Dim dt = DatabaseHelper.ExecuteDataTable(sql, New Dictionary(Of String, Object) From {
                {"@u", user},
                {"@p", DatabaseHelper.HashPassword(pass)}
            })

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Username atau password tidak sesuai. Silakan periksa kembali.",
                                "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.SelectAll()
                txtPassword.Focus()
                Return
            End If

            Dim row = dt.Rows(0)
            If Convert.ToInt32(row("aktif")) = 0 Then
                MessageBox.Show("Akun ini berstatus nonaktif. Hubungi Administrator klinik.",
                                "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            SessionManager.SetSession(
                Convert.ToInt32(row("id_user")),
                Convert.ToString(row("username")),
                Convert.ToString(row("nama_lengkap")),
                Convert.ToString(row("role"))
            )

            Dim frmUtama As New FormUtama()
            frmUtama.Show()
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat proses login: " & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim res = MessageBox.Show("Apakah Anda yakin ingin keluar dari aplikasi?",
                                  "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If res = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
