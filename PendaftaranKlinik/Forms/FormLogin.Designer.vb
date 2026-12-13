<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        components = New ComponentModel.Container()
        pnlLeft = New Panel()
        pnlDemo = New Panel()
        lblDemoList = New Label()
        lblDemoTitle = New Label()
        lblTagline = New Label()
        lblClinicName = New Label()
        lblBadge = New Label()
        pnlRight = New Panel()
        lblFooter = New Label()
        btnKeluar = New Button()
        btnMasuk = New Button()
        chkShowPass = New CheckBox()
        txtPassword = New TextBox()
        lblPass = New Label()
        txtUsername = New TextBox()
        lblUser = New Label()
        lblSub = New Label()
        lblHeading = New Label()
        errProvider = New ErrorProvider(components)
        pnlLeft.SuspendLayout()
        pnlDemo.SuspendLayout()
        pnlRight.SuspendLayout()
        CType(errProvider, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlLeft
        ' 
        pnlLeft.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        pnlLeft.Controls.Add(pnlDemo)
        pnlLeft.Controls.Add(lblTagline)
        pnlLeft.Controls.Add(lblClinicName)
        pnlLeft.Controls.Add(lblBadge)
        pnlLeft.Location = New Point(0, 0)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Size = New Size(380, 560)
        pnlLeft.TabIndex = 0
        ' 
        ' pnlDemo
        ' 
        pnlDemo.BackColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        pnlDemo.Controls.Add(lblDemoList)
        pnlDemo.Controls.Add(lblDemoTitle)
        pnlDemo.Location = New Point(28, 356)
        pnlDemo.Name = "pnlDemo"
        pnlDemo.Size = New Size(324, 168)
        pnlDemo.TabIndex = 0
        ' 
        ' lblDemoList
        ' 
        lblDemoList.Font = New Font("Consolas", 9.5F)
        lblDemoList.ForeColor = Color.White
        lblDemoList.Location = New Point(16, 44)
        lblDemoList.Name = "lblDemoList"
        lblDemoList.Size = New Size(292, 110)
        lblDemoList.TabIndex = 0
        lblDemoList.Text = "Admin    : admin / admin123" & vbCrLf & "Loket    : loket / loket123" & vbCrLf & "Dokter   : dokter / dokter123" & vbCrLf & "Apoteker : apoteker / apotek123"
        lblDemoList.UseMnemonic = False
        ' 
        ' lblDemoTitle
        ' 
        lblDemoTitle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDemoTitle.ForeColor = Color.FromArgb(CByte(94), CByte(234), CByte(212))
        lblDemoTitle.Location = New Point(16, 14)
        lblDemoTitle.Name = "lblDemoTitle"
        lblDemoTitle.Size = New Size(292, 24)
        lblDemoTitle.TabIndex = 1
        lblDemoTitle.Text = "AKUN DEMO (4 ROLE KLINIK)"
        lblDemoTitle.UseMnemonic = False
        ' 
        ' lblTagline
        ' 
        lblTagline.Font = New Font("Segoe UI", 10.0F)
        lblTagline.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblTagline.Location = New Point(28, 162)
        lblTagline.Name = "lblTagline"
        lblTagline.Size = New Size(324, 96)
        lblTagline.TabIndex = 1
        lblTagline.Text = "Sistem Informasi Pendaftaran Pasien, Antrean Poliklinik, Rekam Medis, Stok Obat Farmasi, dan Pelaporan PDF Terpadu."
        lblTagline.UseMnemonic = False
        ' 
        ' lblClinicName
        ' 
        lblClinicName.Font = New Font("Segoe UI", 17.5F, FontStyle.Bold)
        lblClinicName.ForeColor = Color.White
        lblClinicName.Location = New Point(28, 110)
        lblClinicName.Name = "lblClinicName"
        lblClinicName.Size = New Size(324, 42)
        lblClinicName.TabIndex = 2
        lblClinicName.Text = "Klinik Sehat Sentosa"
        lblClinicName.UseMnemonic = False
        ' 
        ' lblBadge
        ' 
        lblBadge.BackColor = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        lblBadge.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblBadge.ForeColor = Color.White
        lblBadge.Location = New Point(28, 38)
        lblBadge.Name = "lblBadge"
        lblBadge.Size = New Size(324, 52)
        lblBadge.TabIndex = 3
        lblBadge.Text = "+  KLINIK SEHAT"
        lblBadge.TextAlign = ContentAlignment.MiddleCenter
        lblBadge.UseMnemonic = False
        ' 
        ' pnlRight
        ' 
        pnlRight.BackColor = Color.White
        pnlRight.Controls.Add(lblFooter)
        pnlRight.Controls.Add(btnKeluar)
        pnlRight.Controls.Add(btnMasuk)
        pnlRight.Controls.Add(chkShowPass)
        pnlRight.Controls.Add(txtPassword)
        pnlRight.Controls.Add(lblPass)
        pnlRight.Controls.Add(txtUsername)
        pnlRight.Controls.Add(lblUser)
        pnlRight.Controls.Add(lblSub)
        pnlRight.Controls.Add(lblHeading)
        pnlRight.Location = New Point(380, 0)
        pnlRight.Name = "pnlRight"
        pnlRight.Size = New Size(500, 560)
        pnlRight.TabIndex = 1
        ' 
        ' lblFooter
        ' 
        lblFooter.Font = New Font("Segoe UI", 9.0F)
        lblFooter.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblFooter.Location = New Point(44, 496)
        lblFooter.Name = "lblFooter"
        lblFooter.Size = New Size(410, 26)
        lblFooter.TabIndex = 0
        lblFooter.Text = "Database lokal SQLite & hak akses RBAC aktif otomatis."
        ' 
        ' btnKeluar
        ' 
        btnKeluar.BackColor = Color.White
        btnKeluar.Cursor = Cursors.Hand
        btnKeluar.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnKeluar.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        btnKeluar.Location = New Point(300, 366)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(136, 46)
        btnKeluar.TabIndex = 4
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = False
        ' 
        ' btnMasuk
        ' 
        btnMasuk.BackColor = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        btnMasuk.Cursor = Cursors.Hand
        btnMasuk.FlatAppearance.BorderSize = 0
        btnMasuk.FlatStyle = FlatStyle.Flat
        btnMasuk.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnMasuk.ForeColor = Color.White
        btnMasuk.Location = New Point(44, 366)
        btnMasuk.Name = "btnMasuk"
        btnMasuk.Size = New Size(242, 46)
        btnMasuk.TabIndex = 3
        btnMasuk.Text = "Masuk"
        btnMasuk.UseVisualStyleBackColor = False
        ' 
        ' chkShowPass
        ' 
        chkShowPass.AutoSize = True
        chkShowPass.Font = New Font("Segoe UI", 9.5F)
        chkShowPass.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        chkShowPass.Location = New Point(44, 314)
        chkShowPass.Name = "chkShowPass"
        chkShowPass.Size = New Size(146, 21)
        chkShowPass.TabIndex = 2
        chkShowPass.Text = "Tampilkan password"
        chkShowPass.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Segoe UI", 11.0F)
        txtPassword.Location = New Point(44, 266)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(392, 27)
        txtPassword.TabIndex = 1
        txtPassword.Text = "admin123"
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPass
        ' 
        lblPass.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblPass.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblPass.Location = New Point(44, 236)
        lblPass.Name = "lblPass"
        lblPass.Size = New Size(410, 26)
        lblPass.TabIndex = 5
        lblPass.Text = "Password"
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Font = New Font("Segoe UI", 11.0F)
        txtUsername.Location = New Point(44, 198)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(392, 27)
        txtUsername.TabIndex = 0
        txtUsername.Text = "admin"
        ' 
        ' lblUser
        ' 
        lblUser.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblUser.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblUser.Location = New Point(44, 168)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(410, 26)
        lblUser.TabIndex = 6
        lblUser.Text = "Username"
        ' 
        ' lblSub
        ' 
        lblSub.Font = New Font("Segoe UI", 10.0F)
        lblSub.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSub.Location = New Point(44, 86)
        lblSub.Name = "lblSub"
        lblSub.Size = New Size(410, 44)
        lblSub.TabIndex = 7
        lblSub.Text = "Masukkan akun petugas klinik Anda untuk mengakses layanan sesuai hak akses."
        ' 
        ' lblHeading
        ' 
        lblHeading.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblHeading.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblHeading.Location = New Point(44, 42)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(410, 40)
        lblHeading.TabIndex = 8
        lblHeading.Text = "Masuk ke Aplikasi"
        ' 
        ' errProvider
        ' 
        errProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink
        errProvider.ContainerControl = Me
        ' 
        ' FormLogin
        ' 
        AcceptButton = btnMasuk
        AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(880, 560)
        Controls.Add(pnlRight)
        Controls.Add(pnlLeft)
        Font = New Font("Segoe UI", 10.5F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login — Klinik Sehat Sentosa"
        pnlLeft.ResumeLayout(False)
        pnlDemo.ResumeLayout(False)
        pnlRight.ResumeLayout(False)
        pnlRight.PerformLayout()
        CType(errProvider, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents pnlDemo As System.Windows.Forms.Panel
    Friend WithEvents lblDemoList As System.Windows.Forms.Label
    Friend WithEvents lblDemoTitle As System.Windows.Forms.Label
    Friend WithEvents lblTagline As System.Windows.Forms.Label
    Friend WithEvents lblClinicName As System.Windows.Forms.Label
    Friend WithEvents lblBadge As System.Windows.Forms.Label
    Friend WithEvents pnlRight As System.Windows.Forms.Panel
    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblSub As System.Windows.Forms.Label
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPass As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents chkShowPass As System.Windows.Forms.CheckBox
    Friend WithEvents btnMasuk As System.Windows.Forms.Button
    Friend WithEvents btnKeluar As System.Windows.Forms.Button
    Friend WithEvents lblFooter As System.Windows.Forms.Label
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
End Class
