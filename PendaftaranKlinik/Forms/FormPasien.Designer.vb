<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPasien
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
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnBaru = New System.Windows.Forms.Button()
        Me.txtNoJaminan = New System.Windows.Forms.TextBox()
        Me.lblNoJaminan = New System.Windows.Forms.Label()
        Me.cboJaminan = New System.Windows.Forms.ComboBox()
        Me.lblJaminan = New System.Windows.Forms.Label()
        Me.txtAlergi = New System.Windows.Forms.TextBox()
        Me.lblAlergi = New System.Windows.Forms.Label()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.lblAlamat = New System.Windows.Forms.Label()
        Me.txtNoHp = New System.Windows.Forms.TextBox()
        Me.lblHp = New System.Windows.Forms.Label()
        Me.cboGolDarah = New System.Windows.Forms.ComboBox()
        Me.lblGol = New System.Windows.Forms.Label()
        Me.rbPerempuan = New System.Windows.Forms.RadioButton()
        Me.rbLaki = New System.Windows.Forms.RadioButton()
        Me.lblJk = New System.Windows.Forms.Label()
        Me.dtpTglLahir = New System.Windows.Forms.DateTimePicker()
        Me.lblTglLahir = New System.Windows.Forms.Label()
        Me.txtTempatLahir = New System.Windows.Forms.TextBox()
        Me.lblTempat = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.txtNik = New System.Windows.Forms.TextBox()
        Me.lblNik = New System.Windows.Forms.Label()
        Me.txtNoRM = New System.Windows.Forms.TextBox()
        Me.lblNoRM = New System.Windows.Forms.Label()
        Me.lblFormHeader = New System.Windows.Forms.Label()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvPasien = New System.Windows.Forms.DataGridView()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.btnCsv = New System.Windows.Forms.Button()
        Me.btnLihat = New System.Windows.Forms.Button()
        Me.cboFilterJaminan = New System.Windows.Forms.ComboBox()
        Me.lblFilter = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlTop.SuspendLayout()
        Me.pnlFormCard.SuspendLayout()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvPasien, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlTop.Size = New System.Drawing.Size(1360, 68)
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.5!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTitle.Location = New System.Drawing.Point(24, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(600, 36)
        Me.lblTitle.Text = "Master Data Pasien & Rekam Medis"
        Me.lblTitle.UseMnemonic = False
        '
        'pnlFormCard
        '
        Me.pnlFormCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pnlFormCard.AutoScroll = True
        Me.pnlFormCard.BackColor = System.Drawing.Color.White
        Me.pnlFormCard.Controls.Add(Me.btnHapus)
        Me.pnlFormCard.Controls.Add(Me.btnUbah)
        Me.pnlFormCard.Controls.Add(Me.btnSimpan)
        Me.pnlFormCard.Controls.Add(Me.btnBaru)
        Me.pnlFormCard.Controls.Add(Me.txtNoJaminan)
        Me.pnlFormCard.Controls.Add(Me.lblNoJaminan)
        Me.pnlFormCard.Controls.Add(Me.cboJaminan)
        Me.pnlFormCard.Controls.Add(Me.lblJaminan)
        Me.pnlFormCard.Controls.Add(Me.txtAlergi)
        Me.pnlFormCard.Controls.Add(Me.lblAlergi)
        Me.pnlFormCard.Controls.Add(Me.txtAlamat)
        Me.pnlFormCard.Controls.Add(Me.lblAlamat)
        Me.pnlFormCard.Controls.Add(Me.txtNoHp)
        Me.pnlFormCard.Controls.Add(Me.lblHp)
        Me.pnlFormCard.Controls.Add(Me.cboGolDarah)
        Me.pnlFormCard.Controls.Add(Me.lblGol)
        Me.pnlFormCard.Controls.Add(Me.rbPerempuan)
        Me.pnlFormCard.Controls.Add(Me.rbLaki)
        Me.pnlFormCard.Controls.Add(Me.lblJk)
        Me.pnlFormCard.Controls.Add(Me.dtpTglLahir)
        Me.pnlFormCard.Controls.Add(Me.lblTglLahir)
        Me.pnlFormCard.Controls.Add(Me.txtTempatLahir)
        Me.pnlFormCard.Controls.Add(Me.lblTempat)
        Me.pnlFormCard.Controls.Add(Me.txtNama)
        Me.pnlFormCard.Controls.Add(Me.lblNama)
        Me.pnlFormCard.Controls.Add(Me.txtNik)
        Me.pnlFormCard.Controls.Add(Me.lblNik)
        Me.pnlFormCard.Controls.Add(Me.txtNoRM)
        Me.pnlFormCard.Controls.Add(Me.lblNoRM)
        Me.pnlFormCard.Controls.Add(Me.lblFormHeader)
        Me.pnlFormCard.Location = New System.Drawing.Point(20, 86)
        Me.pnlFormCard.Name = "pnlFormCard"
        Me.pnlFormCard.Size = New System.Drawing.Size(476, 654)
        '
        'lblFormHeader
        '
        Me.lblFormHeader.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormHeader.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblFormHeader.Location = New System.Drawing.Point(20, 16)
        Me.lblFormHeader.Name = "lblFormHeader"
        Me.lblFormHeader.Size = New System.Drawing.Size(320, 28)
        Me.lblFormHeader.Text = "Formulir Biodata Pasien"
        '
        'lblNoRM
        '
        Me.lblNoRM.Location = New System.Drawing.Point(20, 60)
        Me.lblNoRM.Name = "lblNoRM"
        Me.lblNoRM.Size = New System.Drawing.Size(150, 26)
        Me.lblNoRM.Text = "No. Rekam Medis"
        '
        'txtNoRM
        '
        Me.txtNoRM.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.txtNoRM.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.txtNoRM.Location = New System.Drawing.Point(176, 56)
        Me.txtNoRM.Name = "txtNoRM"
        Me.txtNoRM.ReadOnly = True
        Me.txtNoRM.Size = New System.Drawing.Size(272, 27)
        '
        'lblNik
        '
        Me.lblNik.Location = New System.Drawing.Point(20, 102)
        Me.lblNik.Name = "lblNik"
        Me.lblNik.Size = New System.Drawing.Size(150, 26)
        Me.lblNik.Text = "NIK (16 Digit) *"
        '
        'txtNik
        '
        Me.txtNik.Location = New System.Drawing.Point(176, 98)
        Me.txtNik.MaxLength = 16
        Me.txtNik.Name = "txtNik"
        Me.txtNik.Size = New System.Drawing.Size(272, 27)
        '
        'lblNama
        '
        Me.lblNama.Location = New System.Drawing.Point(20, 144)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Size = New System.Drawing.Size(150, 26)
        Me.lblNama.Text = "Nama Lengkap *"
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(176, 140)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(272, 27)
        '
        'lblTempat
        '
        Me.lblTempat.Location = New System.Drawing.Point(20, 186)
        Me.lblTempat.Name = "lblTempat"
        Me.lblTempat.Size = New System.Drawing.Size(150, 26)
        Me.lblTempat.Text = "Tempat Lahir"
        '
        'txtTempatLahir
        '
        Me.txtTempatLahir.Location = New System.Drawing.Point(176, 182)
        Me.txtTempatLahir.Name = "txtTempatLahir"
        Me.txtTempatLahir.Size = New System.Drawing.Size(272, 27)
        '
        'lblTglLahir
        '
        Me.lblTglLahir.Location = New System.Drawing.Point(20, 228)
        Me.lblTglLahir.Name = "lblTglLahir"
        Me.lblTglLahir.Size = New System.Drawing.Size(150, 26)
        Me.lblTglLahir.Text = "Tanggal Lahir *"
        '
        'dtpTglLahir
        '
        Me.dtpTglLahir.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpTglLahir.Location = New System.Drawing.Point(176, 224)
        Me.dtpTglLahir.Name = "dtpTglLahir"
        Me.dtpTglLahir.Size = New System.Drawing.Size(272, 27)
        '
        'lblJk
        '
        Me.lblJk.Location = New System.Drawing.Point(20, 270)
        Me.lblJk.Name = "lblJk"
        Me.lblJk.Size = New System.Drawing.Size(150, 26)
        Me.lblJk.Text = "Jenis Kelamin *"
        '
        'rbLaki
        '
        Me.rbLaki.AutoSize = True
        Me.rbLaki.Checked = True
        Me.rbLaki.Location = New System.Drawing.Point(176, 268)
        Me.rbLaki.Name = "rbLaki"
        Me.rbLaki.Size = New System.Drawing.Size(88, 24)
        Me.rbLaki.TabStop = True
        Me.rbLaki.Text = "Laki-laki"
        Me.rbLaki.UseVisualStyleBackColor = True
        '
        'rbPerempuan
        '
        Me.rbPerempuan.AutoSize = True
        Me.rbPerempuan.Location = New System.Drawing.Point(280, 268)
        Me.rbPerempuan.Name = "rbPerempuan"
        Me.rbPerempuan.Size = New System.Drawing.Size(108, 24)
        Me.rbPerempuan.Text = "Perempuan"
        Me.rbPerempuan.UseVisualStyleBackColor = True
        '
        'lblGol
        '
        Me.lblGol.Location = New System.Drawing.Point(20, 312)
        Me.lblGol.Name = "lblGol"
        Me.lblGol.Size = New System.Drawing.Size(150, 26)
        Me.lblGol.Text = "Golongan Darah"
        '
        'cboGolDarah
        '
        Me.cboGolDarah.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGolDarah.Items.AddRange(New Object() {"-", "A", "B", "AB", "O"})
        Me.cboGolDarah.Location = New System.Drawing.Point(176, 308)
        Me.cboGolDarah.Name = "cboGolDarah"
        Me.cboGolDarah.Size = New System.Drawing.Size(272, 28)
        '
        'lblHp
        '
        Me.lblHp.Location = New System.Drawing.Point(20, 354)
        Me.lblHp.Name = "lblHp"
        Me.lblHp.Size = New System.Drawing.Size(150, 26)
        Me.lblHp.Text = "No. Telepon/HP *"
        '
        'txtNoHp
        '
        Me.txtNoHp.Location = New System.Drawing.Point(176, 350)
        Me.txtNoHp.MaxLength = 16
        Me.txtNoHp.Name = "txtNoHp"
        Me.txtNoHp.Size = New System.Drawing.Size(272, 27)
        '
        'lblAlamat
        '
        Me.lblAlamat.Location = New System.Drawing.Point(20, 396)
        Me.lblAlamat.Name = "lblAlamat"
        Me.lblAlamat.Size = New System.Drawing.Size(150, 26)
        Me.lblAlamat.Text = "Alamat Lengkap *"
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(176, 392)
        Me.txtAlamat.Multiline = True
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(272, 58)
        '
        'lblAlergi
        '
        Me.lblAlergi.Location = New System.Drawing.Point(20, 466)
        Me.lblAlergi.Name = "lblAlergi"
        Me.lblAlergi.Size = New System.Drawing.Size(150, 26)
        Me.lblAlergi.Text = "Riwayat Alergi"
        '
        'txtAlergi
        '
        Me.txtAlergi.Location = New System.Drawing.Point(176, 462)
        Me.txtAlergi.Name = "txtAlergi"
        Me.txtAlergi.Size = New System.Drawing.Size(272, 27)
        Me.txtAlergi.Text = "Tidak Ada"
        '
        'lblJaminan
        '
        Me.lblJaminan.Location = New System.Drawing.Point(20, 508)
        Me.lblJaminan.Name = "lblJaminan"
        Me.lblJaminan.Size = New System.Drawing.Size(150, 26)
        Me.lblJaminan.Text = "Jenis Jaminan *"
        '
        'cboJaminan
        '
        Me.cboJaminan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboJaminan.Items.AddRange(New Object() {"Umum", "BPJS Kesehatan", "Asuransi Swasta"})
        Me.cboJaminan.Location = New System.Drawing.Point(176, 504)
        Me.cboJaminan.Name = "cboJaminan"
        Me.cboJaminan.Size = New System.Drawing.Size(272, 28)
        '
        'lblNoJaminan
        '
        Me.lblNoJaminan.Location = New System.Drawing.Point(20, 550)
        Me.lblNoJaminan.Name = "lblNoJaminan"
        Me.lblNoJaminan.Size = New System.Drawing.Size(150, 26)
        Me.lblNoJaminan.Text = "No. Kartu Jaminan"
        '
        'txtNoJaminan
        '
        Me.txtNoJaminan.Enabled = False
        Me.txtNoJaminan.Location = New System.Drawing.Point(176, 546)
        Me.txtNoJaminan.Name = "txtNoJaminan"
        Me.txtNoJaminan.Size = New System.Drawing.Size(272, 27)
        '
        'btnBaru
        '
        Me.btnBaru.Location = New System.Drawing.Point(20, 596)
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(98, 40)
        Me.btnBaru.Text = "Baru"
        '
        'btnSimpan
        '
        Me.btnSimpan.Location = New System.Drawing.Point(126, 596)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(106, 40)
        Me.btnSimpan.Text = "Simpan"
        '
        'btnUbah
        '
        Me.btnUbah.Location = New System.Drawing.Point(240, 596)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(98, 40)
        Me.btnUbah.Text = "Ubah"
        '
        'btnHapus
        '
        Me.btnHapus.Location = New System.Drawing.Point(346, 596)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(102, 40)
        Me.btnHapus.Text = "Hapus"
        '
        'pnlGridCard
        '
        Me.pnlGridCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlGridCard.BackColor = System.Drawing.Color.White
        Me.pnlGridCard.Controls.Add(Me.dgvPasien)
        Me.pnlGridCard.Controls.Add(Me.lblJumlah)
        Me.pnlGridCard.Controls.Add(Me.btnCsv)
        Me.pnlGridCard.Controls.Add(Me.btnLihat)
        Me.pnlGridCard.Controls.Add(Me.cboFilterJaminan)
        Me.pnlGridCard.Controls.Add(Me.lblFilter)
        Me.pnlGridCard.Controls.Add(Me.txtCari)
        Me.pnlGridCard.Controls.Add(Me.lblCari)
        Me.pnlGridCard.Location = New System.Drawing.Point(512, 86)
        Me.pnlGridCard.Name = "pnlGridCard"
        Me.pnlGridCard.Size = New System.Drawing.Size(828, 654)
        '
        'lblCari
        '
        Me.lblCari.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblCari.Location = New System.Drawing.Point(18, 22)
        Me.lblCari.Name = "lblCari"
        Me.lblCari.Size = New System.Drawing.Size(46, 24)
        Me.lblCari.Text = "Cari:"
        '
        'txtCari
        '
        Me.txtCari.Location = New System.Drawing.Point(68, 19)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.PlaceholderText = "No. RM / NIK / Nama / HP..."
        Me.txtCari.Size = New System.Drawing.Size(210, 27)
        '
        'lblFilter
        '
        Me.lblFilter.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblFilter.Location = New System.Drawing.Point(290, 22)
        Me.lblFilter.Name = "lblFilter"
        Me.lblFilter.Size = New System.Drawing.Size(76, 24)
        Me.lblFilter.Text = "Jaminan:"
        '
        'cboFilterJaminan
        '
        Me.cboFilterJaminan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterJaminan.Items.AddRange(New Object() {"Semua", "Umum", "BPJS Kesehatan", "Asuransi Swasta"})
        Me.cboFilterJaminan.Location = New System.Drawing.Point(370, 19)
        Me.cboFilterJaminan.Name = "cboFilterJaminan"
        Me.cboFilterJaminan.Size = New System.Drawing.Size(156, 28)
        '
        'btnLihat
        '
        Me.btnLihat.Location = New System.Drawing.Point(538, 14)
        Me.btnLihat.Name = "btnLihat"
        Me.btnLihat.Size = New System.Drawing.Size(124, 38)
        Me.btnLihat.Text = "Lihat Detail"
        '
        'btnCsv
        '
        Me.btnCsv.Location = New System.Drawing.Point(670, 14)
        Me.btnCsv.Name = "btnCsv"
        Me.btnCsv.Size = New System.Drawing.Size(124, 38)
        Me.btnCsv.Text = "Ekspor CSV"
        '
        'lblJumlah
        '
        Me.lblJumlah.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblJumlah.Location = New System.Drawing.Point(18, 60)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.Size = New System.Drawing.Size(240, 22)
        Me.lblJumlah.Text = "0 pasien"
        '
        'dgvPasien
        '
        Me.dgvPasien.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPasien.Location = New System.Drawing.Point(18, 88)
        Me.dgvPasien.Name = "dgvPasien"
        Me.dgvPasien.Size = New System.Drawing.Size(792, 548)
        '
        'errProvider
        '
        Me.errProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errProvider.ContainerControl = Me
        '
        'FormPasien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(245, 247, 251)
        Me.ClientSize = New System.Drawing.Size(1360, 760)
        Me.Controls.Add(Me.pnlGridCard)
        Me.Controls.Add(Me.pnlFormCard)
        Me.Controls.Add(Me.pnlTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.MinimumSize = New System.Drawing.Size(1180, 680)
        Me.Name = "FormPasien"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Master Data Pasien — Klinik Sehat Sentosa"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlFormCard.ResumeLayout(False)
        Me.pnlFormCard.PerformLayout()
        Me.pnlGridCard.ResumeLayout(False)
        Me.pnlGridCard.PerformLayout()
        CType(Me.dgvPasien, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlFormCard As System.Windows.Forms.Panel
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnBaru As System.Windows.Forms.Button
    Friend WithEvents txtNoJaminan As System.Windows.Forms.TextBox
    Friend WithEvents lblNoJaminan As System.Windows.Forms.Label
    Friend WithEvents cboJaminan As System.Windows.Forms.ComboBox
    Friend WithEvents lblJaminan As System.Windows.Forms.Label
    Friend WithEvents txtAlergi As System.Windows.Forms.TextBox
    Friend WithEvents lblAlergi As System.Windows.Forms.Label
    Friend WithEvents txtAlamat As System.Windows.Forms.TextBox
    Friend WithEvents lblAlamat As System.Windows.Forms.Label
    Friend WithEvents txtNoHp As System.Windows.Forms.TextBox
    Friend WithEvents lblHp As System.Windows.Forms.Label
    Friend WithEvents cboGolDarah As System.Windows.Forms.ComboBox
    Friend WithEvents lblGol As System.Windows.Forms.Label
    Friend WithEvents rbPerempuan As System.Windows.Forms.RadioButton
    Friend WithEvents rbLaki As System.Windows.Forms.RadioButton
    Friend WithEvents lblJk As System.Windows.Forms.Label
    Friend WithEvents dtpTglLahir As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTglLahir As System.Windows.Forms.Label
    Friend WithEvents txtTempatLahir As System.Windows.Forms.TextBox
    Friend WithEvents lblTempat As System.Windows.Forms.Label
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents txtNik As System.Windows.Forms.TextBox
    Friend WithEvents lblNik As System.Windows.Forms.Label
    Friend WithEvents txtNoRM As System.Windows.Forms.TextBox
    Friend WithEvents lblNoRM As System.Windows.Forms.Label
    Friend WithEvents lblFormHeader As System.Windows.Forms.Label
    Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
    Friend WithEvents dgvPasien As System.Windows.Forms.DataGridView
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents btnCsv As System.Windows.Forms.Button
    Friend WithEvents btnLihat As System.Windows.Forms.Button
    Friend WithEvents cboFilterJaminan As System.Windows.Forms.ComboBox
    Friend WithEvents lblFilter As System.Windows.Forms.Label
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents lblCari As System.Windows.Forms.Label
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
End Class
