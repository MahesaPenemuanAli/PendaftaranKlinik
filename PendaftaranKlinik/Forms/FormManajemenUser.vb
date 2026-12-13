Public Class FormManajemenUser
    Private _selectedId As Integer = 0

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
        UiTheme.StyleSecondaryButton(btnLihat)
        UiTheme.StyleDataGridView(dgvUsers)
        UiTheme.ApplyCardBorder(pnlFormCard)
        UiTheme.ApplyCardBorder(pnlGridCard)
        UiTheme.ApplyRoundedCorners(lblRoleInfo, 8)

        AddHandler pnlTop.Paint, Sub(s, e)
                                     Using p As New Pen(UiTheme.BorderGray, 1)
                                         e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1)
                                     End Using
                                 End Sub
    End Sub

    Private Sub FormManajemenUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboRole.SelectedIndex = 1
        UpdateRoleDescription()
        LoadData()
    End Sub

    Private Sub CboRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboRole.SelectedIndexChanged
        UpdateRoleDescription()
    End Sub

    Private Sub UpdateRoleDescription()
        Dim selectedRole = If(cboRole.SelectedItem IsNot Nothing, cboRole.SelectedItem.ToString(), "")
        lblRoleInfo.Text = $"Hak Akses {selectedRole}:" & Environment.NewLine & SessionManager.GetRoleDescription(selectedRole)
    End Sub

    Private Sub BtnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        ResetForm()
    End Sub

    Private Sub BtnLihat_Click(sender As Object, e As EventArgs) Handles btnLihat.Click
        ShowSelectedUserDetail()
    End Sub

    Private Sub DgvUsers_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellDoubleClick
        If e.RowIndex >= 0 Then ShowSelectedUserDetail()
    End Sub

    Private Sub ShowSelectedUserDetail()
        If dgvUsers.CurrentRow Is Nothing OrElse dgvUsers.CurrentRow.IsNewRow Then
            MessageBox.Show("Pilih akun pengguna pada tabel terlebih dahulu untuk melihat detailnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim r = dgvUsers.CurrentRow
        Dim roleStr = Convert.ToString(r.Cells("Role").Value)
        Dim details As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Username", Convert.ToString(r.Cells("Username").Value)),
            New KeyValuePair(Of String, String)("Nama Lengkap", Convert.ToString(r.Cells("Nama Lengkap").Value)),
            New KeyValuePair(Of String, String)("Role Akses", roleStr),
            New KeyValuePair(Of String, String)("Kewenangan", SessionManager.GetRoleDescription(roleStr)),
            New KeyValuePair(Of String, String)("Status Akun", Convert.ToString(r.Cells("Status").Value)),
            New KeyValuePair(Of String, String)("Tanggal Dibuat", Convert.ToString(r.Cells("Dibuat").Value))
        }
        Using frm As New FormDetailData("Detail Akun Pengguna", Convert.ToString(r.Cells("Nama Lengkap").Value), details)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub DgvUsers_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvUsers.CellFormatting
        If e.RowIndex >= 0 AndAlso dgvUsers.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            UiTheme.StyleStatusCell(e, e.Value.ToString())
        End If
    End Sub

    Private Sub LoadData()
        Dim sql = "
SELECT id_user,
       username AS 'Username',
       nama_lengkap AS 'Nama Lengkap',
       role AS 'Role',
       CASE WHEN aktif = 1 THEN 'Aktif' ELSE 'Nonaktif' END AS 'Status',
       created_at AS 'Dibuat',
       aktif
FROM users
ORDER BY id_user ASC;"
        dgvUsers.DataSource = DatabaseHelper.ExecuteDataTable(sql)
        For Each col In {"id_user", "aktif"}
            If dgvUsers.Columns.Contains(col) Then dgvUsers.Columns(col).Visible = False
        Next
        UiTheme.PolishGridColumns(dgvUsers)
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        errProvider.Clear()
        txtUsername.Clear()
        txtNama.Clear()
        txtPassword.Clear()
        cboRole.SelectedIndex = 1
        chkAktif.Checked = True
        UpdateRoleDescription()
        txtUsername.Focus()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If _selectedId > 0 Then
            MessageBox.Show("Klik 'Ubah' untuk memperbarui akun atau klik 'Baru' untuk menambah akun baru.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        errProvider.Clear()
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then errProvider.SetError(txtUsername, "Username wajib diisi.") : Return
        If String.IsNullOrWhiteSpace(txtNama.Text) Then errProvider.SetError(txtNama, "Nama lengkap wajib diisi.") : Return
        If txtPassword.Text.Length < 4 Then errProvider.SetError(txtPassword, "Password minimal 4 karakter.") : Return

        Dim dup = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM users WHERE LOWER(username) = LOWER(@u);", New Dictionary(Of String, Object) From {{"@u", txtUsername.Text.Trim()}}))
        If dup > 0 Then
            MessageBox.Show("Username sudah digunakan.", "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO users (username, password_hash, nama_lengkap, role, aktif, created_at) VALUES (@u, @p, @n, @r, @a, @c);",
            New Dictionary(Of String, Object) From {
                {"@u", txtUsername.Text.Trim()},
                {"@p", DatabaseHelper.HashPassword(txtPassword.Text)},
                {"@n", txtNama.Text.Trim()},
                {"@r", cboRole.SelectedItem.ToString()},
                {"@a", If(chkAktif.Checked, 1, 0)},
                {"@c", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}
            })
        MessageBox.Show("Akun pengguna baru berhasil ditambahkan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetForm()
        LoadData()
    End Sub

    Private Sub BtnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih pengguna dari tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        errProvider.Clear()
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then errProvider.SetError(txtUsername, "Username wajib diisi.") : Return
        If String.IsNullOrWhiteSpace(txtNama.Text) Then errProvider.SetError(txtNama, "Nama lengkap wajib diisi.") : Return

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE users SET username = @u, nama_lengkap = @n, role = @r, aktif = @a WHERE id_user = @id;",
                New Dictionary(Of String, Object) From {
                    {"@u", txtUsername.Text.Trim()},
                    {"@n", txtNama.Text.Trim()},
                    {"@r", cboRole.SelectedItem.ToString()},
                    {"@a", If(chkAktif.Checked, 1, 0)},
                    {"@id", _selectedId}
                })
        Else
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE users SET username = @u, password_hash = @p, nama_lengkap = @n, role = @r, aktif = @a WHERE id_user = @id;",
                New Dictionary(Of String, Object) From {
                    {"@u", txtUsername.Text.Trim()},
                    {"@p", DatabaseHelper.HashPassword(txtPassword.Text)},
                    {"@n", txtNama.Text.Trim()},
                    {"@r", cboRole.SelectedItem.ToString()},
                    {"@a", If(chkAktif.Checked, 1, 0)},
                    {"@id", _selectedId}
                })
        End If
        MessageBox.Show("Data pengguna berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetForm()
        LoadData()
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedId = 0 Then
            MessageBox.Show("Pilih pengguna yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If _selectedId = SessionManager.IdUser Then
            MessageBox.Show("Anda tidak dapat menghapus akun yang sedang digunakan untuk login.", "Aksi Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show($"Yakin ingin menghapus akun '{txtUsername.Text}'?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        DatabaseHelper.ExecuteNonQuery("DELETE FROM users WHERE id_user = @id;", New Dictionary(Of String, Object) From {{"@id", _selectedId}})
        MessageBox.Show("Akun pengguna berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetForm()
        LoadData()
    End Sub

    Private Sub DgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex < 0 OrElse dgvUsers.Rows(e.RowIndex).IsNewRow Then Return
        Dim r = dgvUsers.Rows(e.RowIndex)
        _selectedId = Convert.ToInt32(r.Cells("id_user").Value)
        txtUsername.Text = Convert.ToString(r.Cells("Username").Value)
        txtNama.Text = Convert.ToString(r.Cells("Nama Lengkap").Value)
        txtPassword.Clear()
        Dim rl = Convert.ToString(r.Cells("Role").Value)
        If cboRole.Items.Contains(rl) Then cboRole.SelectedItem = rl
        chkAktif.Checked = (Convert.ToInt32(r.Cells("aktif").Value) = 1)
        UpdateRoleDescription()
    End Sub
End Class
