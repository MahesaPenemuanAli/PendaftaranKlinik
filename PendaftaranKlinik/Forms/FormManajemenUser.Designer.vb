<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormManajemenUser
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlFormCard = New System.Windows.Forms.Panel()
        Me.lblRoleInfo = New System.Windows.Forms.Label()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnBaru = New System.Windows.Forms.Button()
        Me.chkAktif = New System.Windows.Forms.CheckBox()
        Me.cboRole = New System.Windows.Forms.ComboBox()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvUsers = New System.Windows.Forms.DataGridView()
        Me.btnLihat = New System.Windows.Forms.Button()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlTop.SuspendLayout()
        Me.pnlFormCard.SuspendLayout()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.White
        Me.pnlTop.Controls.Add(Me.lblTitle)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(1160, 68)
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.5!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTitle.Location = New System.Drawing.Point(24, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(580, 36)
        Me.lblTitle.Text = "Manajemen Pengguna & Hak Akses Klinik"
        Me.lblTitle.UseMnemonic = False
        '
        'pnlFormCard
        '
        Me.pnlFormCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pnlFormCard.BackColor = System.Drawing.Color.White
        Me.pnlFormCard.Controls.Add(Me.lblRoleInfo)
        Me.pnlFormCard.Controls.Add(Me.btnHapus)
        Me.pnlFormCard.Controls.Add(Me.btnUbah)
        Me.pnlFormCard.Controls.Add(Me.btnSimpan)
        Me.pnlFormCard.Controls.Add(Me.btnBaru)
        Me.pnlFormCard.Controls.Add(Me.chkAktif)
        Me.pnlFormCard.Controls.Add(Me.cboRole)
        Me.pnlFormCard.Controls.Add(Me.lblRole)
        Me.pnlFormCard.Controls.Add(Me.txtPassword)
        Me.pnlFormCard.Controls.Add(Me.lblPassword)
        Me.pnlFormCard.Controls.Add(Me.txtNama)
        Me.pnlFormCard.Controls.Add(Me.lblNama)
        Me.pnlFormCard.Controls.Add(Me.txtUsername)
        Me.pnlFormCard.Controls.Add(Me.lblUsername)
        Me.pnlFormCard.Controls.Add(Me.lblFormTitle)
        Me.pnlFormCard.Location = New System.Drawing.Point(20, 86)
        Me.pnlFormCard.Name = "pnlFormCard"
        Me.pnlFormCard.Size = New System.Drawing.Size(446, 534)
        '
        'lblFormTitle
        '
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblFormTitle.Location = New System.Drawing.Point(20, 18)
        Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.Size = New System.Drawing.Size(340, 28)
        Me.lblFormTitle.Text = "Formulir Akun Petugas"
        '
        'lblUsername
        '
        Me.lblUsername.Location = New System.Drawing.Point(20, 68)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(136, 26)
        Me.lblUsername.Text = "Username *"
        '
        'txtUsername
        '
        Me.txtUsername.Location = New System.Drawing.Point(164, 64)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(258, 27)
        '
        'lblNama
        '
        Me.lblNama.Location = New System.Drawing.Point(20, 116)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Size = New System.Drawing.Size(136, 26)
        Me.lblNama.Text = "Nama Lengkap *"
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(164, 112)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(258, 27)
        '
        'lblPassword
        '
        Me.lblPassword.Location = New System.Drawing.Point(20, 164)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(136, 26)
        Me.lblPassword.Text = "Password"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(164, 160)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PlaceholderText = "Kosongkan jika tidak diubah"
        Me.txtPassword.Size = New System.Drawing.Size(258, 27)
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'lblRole
        '
        Me.lblRole.Location = New System.Drawing.Point(20, 212)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(136, 26)
        Me.lblRole.Text = "Role Akses *"
        '
        'cboRole
        '
        Me.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRole.Items.AddRange(New Object() {"Admin", "Petugas Loket", "Dokter", "Apoteker"})
        Me.cboRole.Location = New System.Drawing.Point(164, 208)
        Me.cboRole.Name = "cboRole"
        Me.cboRole.Size = New System.Drawing.Size(258, 28)
        '
        'chkAktif
        '
        Me.chkAktif.AutoSize = True
        Me.chkAktif.Checked = True
        Me.chkAktif.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAktif.Location = New System.Drawing.Point(164, 256)
        Me.chkAktif.Name = "chkAktif"
        Me.chkAktif.Text = "Akun Aktif"
        Me.chkAktif.UseVisualStyleBackColor = True
        '
        'lblRoleInfo
        '
        Me.lblRoleInfo.BackColor = System.Drawing.Color.FromArgb(240, 253, 250)
        Me.lblRoleInfo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblRoleInfo.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblRoleInfo.Location = New System.Drawing.Point(20, 300)
        Me.lblRoleInfo.Name = "lblRoleInfo"
        Me.lblRoleInfo.Padding = New System.Windows.Forms.Padding(10)
        Me.lblRoleInfo.Size = New System.Drawing.Size(404, 140)
        Me.lblRoleInfo.Text = "Ringkasan hak akses role akan tampil di sini."
        '
        'btnBaru
        '
        Me.btnBaru.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnBaru.Location = New System.Drawing.Point(20, 474)
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(94, 40)
        Me.btnBaru.Text = "Baru"
        '
        'btnSimpan
        '
        Me.btnSimpan.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSimpan.Location = New System.Drawing.Point(122, 474)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(98, 40)
        Me.btnSimpan.Text = "Simpan"
        '
        'btnUbah
        '
        Me.btnUbah.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUbah.Location = New System.Drawing.Point(228, 474)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(94, 40)
        Me.btnUbah.Text = "Ubah"
        '
        'btnHapus
        '
        Me.btnHapus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnHapus.Location = New System.Drawing.Point(330, 474)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(94, 40)
        Me.btnHapus.Text = "Hapus"
        '
        'pnlGridCard
        '
        Me.pnlGridCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlGridCard.BackColor = System.Drawing.Color.White
        Me.pnlGridCard.Controls.Add(Me.dgvUsers)
        Me.pnlGridCard.Controls.Add(Me.btnLihat)
        Me.pnlGridCard.Location = New System.Drawing.Point(482, 86)
        Me.pnlGridCard.Name = "pnlGridCard"
        Me.pnlGridCard.Size = New System.Drawing.Size(658, 534)
        '
        'btnLihat
        '
        Me.btnLihat.Location = New System.Drawing.Point(18, 16)
        Me.btnLihat.Name = "btnLihat"
        Me.btnLihat.Size = New System.Drawing.Size(126, 38)
        Me.btnLihat.Text = "Lihat Detail"
        '
        'dgvUsers
        '
        Me.dgvUsers.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvUsers.Location = New System.Drawing.Point(18, 66)
        Me.dgvUsers.Name = "dgvUsers"
        Me.dgvUsers.Size = New System.Drawing.Size(622, 450)
        '
        'errProvider
        '
        Me.errProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errProvider.ContainerControl = Me
        '
        'FormManajemenUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 251)
        Me.ClientSize = New System.Drawing.Size(1160, 640)
        Me.Controls.Add(Me.pnlGridCard)
        Me.Controls.Add(Me.pnlFormCard)
        Me.Controls.Add(Me.pnlTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.MinimumSize = New System.Drawing.Size(980, 560)
        Me.Name = "FormManajemenUser"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Manajemen Pengguna — Klinik Sehat Sentosa"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlFormCard.ResumeLayout(False)
        Me.pnlFormCard.PerformLayout()
        Me.pnlGridCard.ResumeLayout(False)
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlFormCard As System.Windows.Forms.Panel
    Friend WithEvents lblRoleInfo As System.Windows.Forms.Label
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnBaru As System.Windows.Forms.Button
    Friend WithEvents chkAktif As System.Windows.Forms.CheckBox
    Friend WithEvents cboRole As System.Windows.Forms.ComboBox
    Friend WithEvents lblRole As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents lblFormTitle As System.Windows.Forms.Label
    Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
    Friend WithEvents dgvUsers As System.Windows.Forms.DataGridView
    Friend WithEvents btnLihat As System.Windows.Forms.Button
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
End Class
