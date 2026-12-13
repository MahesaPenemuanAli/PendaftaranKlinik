<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRekamMedis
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
        Me.txtCatatan = New System.Windows.Forms.TextBox()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.cboStatusBayar = New System.Windows.Forms.ComboBox()
        Me.lblTotalBayar = New System.Windows.Forms.Label()
        Me.lblTotalTitle = New System.Windows.Forms.Label()
        Me.numBiayaObat = New System.Windows.Forms.NumericUpDown()
        Me.numBiayaTindakan = New System.Windows.Forms.NumericUpDown()
        Me.lblBiaya = New System.Windows.Forms.Label()
        Me.txtResep = New System.Windows.Forms.TextBox()
        Me.lblResep = New System.Windows.Forms.Label()
        Me.txtTindakan = New System.Windows.Forms.TextBox()
        Me.lblTindakan = New System.Windows.Forms.Label()
        Me.txtDiagnosis = New System.Windows.Forms.TextBox()
        Me.lblDiagnosis = New System.Windows.Forms.Label()
        Me.numBerat = New System.Windows.Forms.NumericUpDown()
        Me.numSuhu = New System.Windows.Forms.NumericUpDown()
        Me.txtTekananDarah = New System.Windows.Forms.TextBox()
        Me.lblVital = New System.Windows.Forms.Label()
        Me.lblInfoPasien = New System.Windows.Forms.Label()
        Me.cboKunjungan = New System.Windows.Forms.ComboBox()
        Me.lblKunjungan = New System.Windows.Forms.Label()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvRm = New System.Windows.Forms.DataGridView()
        Me.btnLihat = New System.Windows.Forms.Button()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlTop.SuspendLayout()
        Me.pnlFormCard.SuspendLayout()
        CType(Me.numBiayaObat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numBiayaTindakan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numBerat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numSuhu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvRm, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Size = New System.Drawing.Size(640, 36)
        Me.lblTitle.Text = "Pemeriksaan Dokter, Rekam Medis & Billing"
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
        Me.pnlFormCard.Controls.Add(Me.txtCatatan)
        Me.pnlFormCard.Controls.Add(Me.lblCatatan)
        Me.pnlFormCard.Controls.Add(Me.cboStatusBayar)
        Me.pnlFormCard.Controls.Add(Me.lblTotalBayar)
        Me.pnlFormCard.Controls.Add(Me.lblTotalTitle)
        Me.pnlFormCard.Controls.Add(Me.numBiayaObat)
        Me.pnlFormCard.Controls.Add(Me.numBiayaTindakan)
        Me.pnlFormCard.Controls.Add(Me.lblBiaya)
        Me.pnlFormCard.Controls.Add(Me.txtResep)
        Me.pnlFormCard.Controls.Add(Me.lblResep)
        Me.pnlFormCard.Controls.Add(Me.txtTindakan)
        Me.pnlFormCard.Controls.Add(Me.lblTindakan)
        Me.pnlFormCard.Controls.Add(Me.txtDiagnosis)
        Me.pnlFormCard.Controls.Add(Me.lblDiagnosis)
        Me.pnlFormCard.Controls.Add(Me.numBerat)
        Me.pnlFormCard.Controls.Add(Me.numSuhu)
        Me.pnlFormCard.Controls.Add(Me.txtTekananDarah)
        Me.pnlFormCard.Controls.Add(Me.lblVital)
        Me.pnlFormCard.Controls.Add(Me.lblInfoPasien)
        Me.pnlFormCard.Controls.Add(Me.cboKunjungan)
        Me.pnlFormCard.Controls.Add(Me.lblKunjungan)
        Me.pnlFormCard.Controls.Add(Me.lblFormTitle)
        Me.pnlFormCard.Location = New System.Drawing.Point(20, 86)
        Me.pnlFormCard.Name = "pnlFormCard"
        Me.pnlFormCard.Size = New System.Drawing.Size(514, 654)
        '
        'lblFormTitle
        '
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblFormTitle.Location = New System.Drawing.Point(20, 16)
        Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.Size = New System.Drawing.Size(420, 28)
        Me.lblFormTitle.Text = "Catatan Pemeriksaan & Rincian Biaya"
        Me.lblFormTitle.UseMnemonic = False
        '
        'lblKunjungan
        '
        Me.lblKunjungan.Location = New System.Drawing.Point(20, 60)
        Me.lblKunjungan.Name = "lblKunjungan"
        Me.lblKunjungan.Size = New System.Drawing.Size(142, 26)
        Me.lblKunjungan.Text = "Kunjungan *"
        '
        'cboKunjungan
        '
        Me.cboKunjungan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKunjungan.Location = New System.Drawing.Point(168, 56)
        Me.cboKunjungan.Name = "cboKunjungan"
        Me.cboKunjungan.Size = New System.Drawing.Size(322, 28)
        '
        'lblInfoPasien
        '
        Me.lblInfoPasien.BackColor = System.Drawing.Color.FromArgb(240, 253, 250)
        Me.lblInfoPasien.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblInfoPasien.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblInfoPasien.Location = New System.Drawing.Point(20, 96)
        Me.lblInfoPasien.Name = "lblInfoPasien"
        Me.lblInfoPasien.Padding = New System.Windows.Forms.Padding(10, 6, 10, 6)
        Me.lblInfoPasien.Size = New System.Drawing.Size(470, 52)
        Me.lblInfoPasien.Text = "Pilih kunjungan untuk melihat keluhan dan info jaminan pasien."
        '
        'lblVital
        '
        Me.lblVital.Location = New System.Drawing.Point(20, 164)
        Me.lblVital.Name = "lblVital"
        Me.lblVital.Size = New System.Drawing.Size(142, 26)
        Me.lblVital.Text = "Tensi / Suhu / BB"
        '
        'txtTekananDarah
        '
        Me.txtTekananDarah.Location = New System.Drawing.Point(168, 160)
        Me.txtTekananDarah.Name = "txtTekananDarah"
        Me.txtTekananDarah.Size = New System.Drawing.Size(116, 27)
        Me.txtTekananDarah.Text = "120/80"
        '
        'numSuhu
        '
        Me.numSuhu.DecimalPlaces = 1
        Me.numSuhu.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.numSuhu.Location = New System.Drawing.Point(294, 160)
        Me.numSuhu.Maximum = New Decimal(New Integer() {43, 0, 0, 0})
        Me.numSuhu.Minimum = New Decimal(New Integer() {34, 0, 0, 0})
        Me.numSuhu.Name = "numSuhu"
        Me.numSuhu.Size = New System.Drawing.Size(92, 27)
        Me.numSuhu.Value = New Decimal(New Integer() {366, 0, 0, 65536})
        '
        'numBerat
        '
        Me.numBerat.Location = New System.Drawing.Point(396, 160)
        Me.numBerat.Maximum = New Decimal(New Integer() {250, 0, 0, 0})
        Me.numBerat.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.numBerat.Name = "numBerat"
        Me.numBerat.Size = New System.Drawing.Size(94, 27)
        Me.numBerat.Value = New Decimal(New Integer() {60, 0, 0, 0})
        '
        'lblDiagnosis
        '
        Me.lblDiagnosis.Location = New System.Drawing.Point(20, 206)
        Me.lblDiagnosis.Name = "lblDiagnosis"
        Me.lblDiagnosis.Size = New System.Drawing.Size(142, 26)
        Me.lblDiagnosis.Text = "Diagnosis *"
        '
        'txtDiagnosis
        '
        Me.txtDiagnosis.Location = New System.Drawing.Point(168, 202)
        Me.txtDiagnosis.Name = "txtDiagnosis"
        Me.txtDiagnosis.PlaceholderText = "Mis: ISPA Akut (J06.9)"
        Me.txtDiagnosis.Size = New System.Drawing.Size(322, 27)
        '
        'lblTindakan
        '
        Me.lblTindakan.Location = New System.Drawing.Point(20, 248)
        Me.lblTindakan.Name = "lblTindakan"
        Me.lblTindakan.Size = New System.Drawing.Size(142, 26)
        Me.lblTindakan.Text = "Tindakan *"
        '
        'txtTindakan
        '
        Me.txtTindakan.Location = New System.Drawing.Point(168, 244)
        Me.txtTindakan.Multiline = True
        Me.txtTindakan.Name = "txtTindakan"
        Me.txtTindakan.Size = New System.Drawing.Size(322, 56)
        '
        'lblResep
        '
        Me.lblResep.Location = New System.Drawing.Point(20, 316)
        Me.lblResep.Name = "lblResep"
        Me.lblResep.Size = New System.Drawing.Size(142, 26)
        Me.lblResep.Text = "Resep Obat"
        '
        'txtResep
        '
        Me.txtResep.Location = New System.Drawing.Point(168, 312)
        Me.txtResep.Multiline = True
        Me.txtResep.Name = "txtResep"
        Me.txtResep.Size = New System.Drawing.Size(322, 58)
        '
        'lblBiaya
        '
        Me.lblBiaya.Location = New System.Drawing.Point(20, 388)
        Me.lblBiaya.Name = "lblBiaya"
        Me.lblBiaya.Size = New System.Drawing.Size(142, 26)
        Me.lblBiaya.Text = "Tindakan / Obat"
        '
        'numBiayaTindakan
        '
        Me.numBiayaTindakan.Increment = New Decimal(New Integer() {5000, 0, 0, 0})
        Me.numBiayaTindakan.Location = New System.Drawing.Point(168, 384)
        Me.numBiayaTindakan.Maximum = New Decimal(New Integer() {50000000, 0, 0, 0})
        Me.numBiayaTindakan.Name = "numBiayaTindakan"
        Me.numBiayaTindakan.Size = New System.Drawing.Size(156, 27)
        Me.numBiayaTindakan.ThousandsSeparator = True
        '
        'numBiayaObat
        '
        Me.numBiayaObat.Increment = New Decimal(New Integer() {5000, 0, 0, 0})
        Me.numBiayaObat.Location = New System.Drawing.Point(334, 384)
        Me.numBiayaObat.Maximum = New Decimal(New Integer() {50000000, 0, 0, 0})
        Me.numBiayaObat.Name = "numBiayaObat"
        Me.numBiayaObat.Size = New System.Drawing.Size(156, 27)
        Me.numBiayaObat.ThousandsSeparator = True
        '
        'lblTotalTitle
        '
        Me.lblTotalTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalTitle.Location = New System.Drawing.Point(20, 430)
        Me.lblTotalTitle.Name = "lblTotalTitle"
        Me.lblTotalTitle.Size = New System.Drawing.Size(142, 26)
        Me.lblTotalTitle.Text = "Total / Status"
        '
        'lblTotalBayar
        '
        Me.lblTotalBayar.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalBayar.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.lblTotalBayar.Location = New System.Drawing.Point(168, 426)
        Me.lblTotalBayar.Name = "lblTotalBayar"
        Me.lblTotalBayar.Size = New System.Drawing.Size(160, 30)
        Me.lblTotalBayar.Text = "Rp 0"
        '
        'cboStatusBayar
        '
        Me.cboStatusBayar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatusBayar.Items.AddRange(New Object() {"Lunas", "Belum Lunas"})
        Me.cboStatusBayar.Location = New System.Drawing.Point(334, 426)
        Me.cboStatusBayar.Name = "cboStatusBayar"
        Me.cboStatusBayar.Size = New System.Drawing.Size(156, 28)
        '
        'lblCatatan
        '
        Me.lblCatatan.Location = New System.Drawing.Point(20, 472)
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.Size = New System.Drawing.Size(142, 26)
        Me.lblCatatan.Text = "Catatan Dokter"
        '
        'txtCatatan
        '
        Me.txtCatatan.Location = New System.Drawing.Point(168, 468)
        Me.txtCatatan.Multiline = True
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.Size = New System.Drawing.Size(322, 56)
        '
        'btnBaru
        '
        Me.btnBaru.Location = New System.Drawing.Point(20, 544)
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(92, 40)
        Me.btnBaru.Text = "Reset"
        '
        'btnSimpan
        '
        Me.btnSimpan.Location = New System.Drawing.Point(120, 544)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(166, 40)
        Me.btnSimpan.Text = "Simpan & Selesai"
        '
        'btnUbah
        '
        Me.btnUbah.Location = New System.Drawing.Point(294, 544)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(94, 40)
        Me.btnUbah.Text = "Ubah"
        '
        'btnHapus
        '
        Me.btnHapus.Location = New System.Drawing.Point(396, 544)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(94, 40)
        Me.btnHapus.Text = "Hapus"
        '
        'pnlGridCard
        '
        Me.pnlGridCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlGridCard.BackColor = System.Drawing.Color.White
        Me.pnlGridCard.Controls.Add(Me.dgvRm)
        Me.pnlGridCard.Controls.Add(Me.btnLihat)
        Me.pnlGridCard.Controls.Add(Me.txtCari)
        Me.pnlGridCard.Controls.Add(Me.lblCari)
        Me.pnlGridCard.Location = New System.Drawing.Point(550, 86)
        Me.pnlGridCard.Name = "pnlGridCard"
        Me.pnlGridCard.Size = New System.Drawing.Size(790, 654)
        '
        'lblCari
        '
        Me.lblCari.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblCari.Location = New System.Drawing.Point(18, 22)
        Me.lblCari.Name = "lblCari"
        Me.lblCari.Size = New System.Drawing.Size(148, 24)
        Me.lblCari.Text = "Cari Rekam Medis:"
        '
        'txtCari
        '
        Me.txtCari.Location = New System.Drawing.Point(172, 18)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.PlaceholderText = "No. RM / Pasien / Diagnosis / Dokter..."
        Me.txtCari.Size = New System.Drawing.Size(286, 27)
        '
        'btnLihat
        '
        Me.btnLihat.Location = New System.Drawing.Point(470, 14)
        Me.btnLihat.Name = "btnLihat"
        Me.btnLihat.Size = New System.Drawing.Size(124, 38)
        Me.btnLihat.Text = "Lihat Detail"
        '
        'dgvRm
        '
        Me.dgvRm.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRm.Location = New System.Drawing.Point(18, 66)
        Me.dgvRm.Name = "dgvRm"
        Me.dgvRm.Size = New System.Drawing.Size(754, 570)
        '
        'errProvider
        '
        Me.errProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errProvider.ContainerControl = Me
        '
        'FormRekamMedis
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
        Me.Name = "FormRekamMedis"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Rekam Medis & Billing — Klinik Sehat Sentosa"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlFormCard.ResumeLayout(False)
        Me.pnlFormCard.PerformLayout()
        CType(Me.numBiayaObat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numBiayaTindakan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numBerat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numSuhu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridCard.ResumeLayout(False)
        Me.pnlGridCard.PerformLayout()
        CType(Me.dgvRm, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents txtCatatan As System.Windows.Forms.TextBox
    Friend WithEvents lblCatatan As System.Windows.Forms.Label
    Friend WithEvents cboStatusBayar As System.Windows.Forms.ComboBox
    Friend WithEvents lblTotalBayar As System.Windows.Forms.Label
    Friend WithEvents lblTotalTitle As System.Windows.Forms.Label
    Friend WithEvents numBiayaObat As System.Windows.Forms.NumericUpDown
    Friend WithEvents numBiayaTindakan As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblBiaya As System.Windows.Forms.Label
    Friend WithEvents txtResep As System.Windows.Forms.TextBox
    Friend WithEvents lblResep As System.Windows.Forms.Label
    Friend WithEvents txtTindakan As System.Windows.Forms.TextBox
    Friend WithEvents lblTindakan As System.Windows.Forms.Label
    Friend WithEvents txtDiagnosis As System.Windows.Forms.TextBox
    Friend WithEvents lblDiagnosis As System.Windows.Forms.Label
    Friend WithEvents numBerat As System.Windows.Forms.NumericUpDown
    Friend WithEvents numSuhu As System.Windows.Forms.NumericUpDown
    Friend WithEvents txtTekananDarah As System.Windows.Forms.TextBox
    Friend WithEvents lblVital As System.Windows.Forms.Label
    Friend WithEvents lblInfoPasien As System.Windows.Forms.Label
    Friend WithEvents cboKunjungan As System.Windows.Forms.ComboBox
    Friend WithEvents lblKunjungan As System.Windows.Forms.Label
    Friend WithEvents lblFormTitle As System.Windows.Forms.Label
    Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
    Friend WithEvents dgvRm As System.Windows.Forms.DataGridView
    Friend WithEvents btnLihat As System.Windows.Forms.Button
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents lblCari As System.Windows.Forms.Label
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
End Class
