<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPendaftaran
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
        pnlTop = New Panel()
        lblTitle = New Label()
        pnlFormCard = New Panel()
        btnRekamMedis = New Button()
        btnCetakTiket = New Button()
        btnLihat = New Button()
        btnHapus = New Button()
        btnUbah = New Button()
        btnSimpan = New Button()
        btnBaru = New Button()
        txtKeluhan = New TextBox()
        lblKeluhan = New Label()
        numBiayaDaftar = New NumericUpDown()
        cboJenisBayar = New ComboBox()
        lblJenisBayar = New Label()
        cboDokter = New ComboBox()
        lblDokter = New Label()
        cboPoli = New ComboBox()
        lblPoli = New Label()
        btnPasienBaru = New Button()
        cboPasien = New ComboBox()
        lblPasien = New Label()
        cboStatus = New ComboBox()
        lblStatus = New Label()
        dtpTanggal = New DateTimePicker()
        lblTanggal = New Label()
        txtNoAntrean = New TextBox()
        lblNoAntrean = New Label()
        txtNoDaftar = New TextBox()
        lblNoDaftar = New Label()
        lblFormTitle = New Label()
        pnlGridCard = New Panel()
        dgvDaftar = New DataGridView()
        txtCari = New TextBox()
        lblCari = New Label()
        cboFilterStatus = New ComboBox()
        lblFilterStatus = New Label()
        cboFilterPoli = New ComboBox()
        lblFilterPoli = New Label()
        dtpFilterTanggal = New DateTimePicker()
        chkFilterTanggal = New CheckBox()
        errProvider = New ErrorProvider(components)
        pnlTop.SuspendLayout()
        pnlFormCard.SuspendLayout()
        CType(numBiayaDaftar, ComponentModel.ISupportInitialize).BeginInit()
        pnlGridCard.SuspendLayout()
        CType(dgvDaftar, ComponentModel.ISupportInitialize).BeginInit()
        CType(errProvider, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTop
        ' 
        pnlTop.BackColor = Color.White
        pnlTop.Controls.Add(lblTitle)
        pnlTop.Dock = DockStyle.Top
        pnlTop.Location = New Point(0, 0)
        pnlTop.Name = "pnlTop"
        pnlTop.Size = New Size(1360, 68)
        pnlTop.TabIndex = 2
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblTitle.Location = New Point(24, 16)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(700, 52)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Pendaftaran Kunjungan & Manajemen Antrean Klinik"
        lblTitle.UseMnemonic = False
        ' 
        ' pnlFormCard
        ' 
        pnlFormCard.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlFormCard.BackColor = Color.White
        pnlFormCard.Controls.Add(btnRekamMedis)
        pnlFormCard.Controls.Add(btnCetakTiket)
        pnlFormCard.Controls.Add(btnLihat)
        pnlFormCard.Controls.Add(btnHapus)
        pnlFormCard.Controls.Add(btnUbah)
        pnlFormCard.Controls.Add(btnSimpan)
        pnlFormCard.Controls.Add(btnBaru)
        pnlFormCard.Controls.Add(txtKeluhan)
        pnlFormCard.Controls.Add(lblKeluhan)
        pnlFormCard.Controls.Add(numBiayaDaftar)
        pnlFormCard.Controls.Add(cboJenisBayar)
        pnlFormCard.Controls.Add(lblJenisBayar)
        pnlFormCard.Controls.Add(cboDokter)
        pnlFormCard.Controls.Add(lblDokter)
        pnlFormCard.Controls.Add(cboPoli)
        pnlFormCard.Controls.Add(lblPoli)
        pnlFormCard.Controls.Add(btnPasienBaru)
        pnlFormCard.Controls.Add(cboPasien)
        pnlFormCard.Controls.Add(lblPasien)
        pnlFormCard.Controls.Add(cboStatus)
        pnlFormCard.Controls.Add(lblStatus)
        pnlFormCard.Controls.Add(dtpTanggal)
        pnlFormCard.Controls.Add(lblTanggal)
        pnlFormCard.Controls.Add(txtNoAntrean)
        pnlFormCard.Controls.Add(lblNoAntrean)
        pnlFormCard.Controls.Add(txtNoDaftar)
        pnlFormCard.Controls.Add(lblNoDaftar)
        pnlFormCard.Controls.Add(lblFormTitle)
        pnlFormCard.Location = New Point(20, 86)
        pnlFormCard.Name = "pnlFormCard"
        pnlFormCard.Size = New Size(1320, 294)
        pnlFormCard.TabIndex = 1
        ' 
        ' btnRekamMedis
        ' 
        btnRekamMedis.Location = New Point(952, 236)
        btnRekamMedis.Name = "btnRekamMedis"
        btnRekamMedis.Size = New Size(162, 40)
        btnRekamMedis.TabIndex = 0
        btnRekamMedis.Text = "Isi Rekam Medis"
        ' 
        ' btnCetakTiket
        ' 
        btnCetakTiket.Location = New Point(762, 236)
        btnCetakTiket.Name = "btnCetakTiket"
        btnCetakTiket.Size = New Size(180, 40)
        btnCetakTiket.TabIndex = 1
        btnCetakTiket.Text = "Cetak Tiket Antrean"
        ' 
        ' btnLihat
        ' 
        btnLihat.Location = New Point(626, 236)
        btnLihat.Name = "btnLihat"
        btnLihat.Size = New Size(126, 40)
        btnLihat.TabIndex = 2
        btnLihat.Text = "Lihat Detail"
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(508, 236)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(102, 40)
        btnHapus.TabIndex = 3
        btnHapus.Text = "Hapus"
        ' 
        ' btnUbah
        ' 
        btnUbah.Location = New Point(330, 236)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(168, 40)
        btnUbah.TabIndex = 4
        btnUbah.Text = "Simpan Perubahan"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(154, 236)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(166, 40)
        btnSimpan.TabIndex = 5
        btnSimpan.Text = "Daftarkan Pasien"
        ' 
        ' btnBaru
        ' 
        btnBaru.Location = New Point(20, 236)
        btnBaru.Name = "btnBaru"
        btnBaru.Size = New Size(124, 40)
        btnBaru.TabIndex = 6
        btnBaru.Text = "Baru / Reset"
        ' 
        ' txtKeluhan
        ' 
        txtKeluhan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtKeluhan.Location = New Point(952, 86)
        txtKeluhan.Multiline = True
        txtKeluhan.Name = "txtKeluhan"
        txtKeluhan.PlaceholderText = "Tuliskan keluhan utama pasien..."
        txtKeluhan.Size = New Size(346, 128)
        txtKeluhan.TabIndex = 7
        ' 
        ' lblKeluhan
        ' 
        lblKeluhan.Location = New Point(952, 56)
        lblKeluhan.Name = "lblKeluhan"
        lblKeluhan.Size = New Size(200, 24)
        lblKeluhan.TabIndex = 8
        lblKeluhan.Text = "Keluhan Utama *"
        ' 
        ' numBiayaDaftar
        ' 
        numBiayaDaftar.Increment = New Decimal(New Integer() {5000, 0, 0, 0})
        numBiayaDaftar.Location = New Point(770, 186)
        numBiayaDaftar.Maximum = New Decimal(New Integer() {5000000, 0, 0, 0})
        numBiayaDaftar.Name = "numBiayaDaftar"
        numBiayaDaftar.Size = New Size(156, 35)
        numBiayaDaftar.TabIndex = 9
        numBiayaDaftar.ThousandsSeparator = True
        ' 
        ' cboJenisBayar
        ' 
        cboJenisBayar.DropDownStyle = ComboBoxStyle.DropDownList
        cboJenisBayar.Items.AddRange(New Object() {"Umum", "BPJS Kesehatan", "Asuransi Swasta"})
        cboJenisBayar.Location = New Point(542, 186)
        cboJenisBayar.Name = "cboJenisBayar"
        cboJenisBayar.Size = New Size(218, 38)
        cboJenisBayar.TabIndex = 10
        ' 
        ' lblJenisBayar
        ' 
        lblJenisBayar.Location = New Point(406, 190)
        lblJenisBayar.Name = "lblJenisBayar"
        lblJenisBayar.Size = New Size(130, 26)
        lblJenisBayar.TabIndex = 11
        lblJenisBayar.Text = "Jaminan / Biaya"
        ' 
        ' cboDokter
        ' 
        cboDokter.DropDownStyle = ComboBoxStyle.DropDownList
        cboDokter.Location = New Point(542, 142)
        cboDokter.Name = "cboDokter"
        cboDokter.Size = New Size(384, 38)
        cboDokter.TabIndex = 12
        ' 
        ' lblDokter
        ' 
        lblDokter.Location = New Point(406, 146)
        lblDokter.Name = "lblDokter"
        lblDokter.Size = New Size(130, 26)
        lblDokter.TabIndex = 13
        lblDokter.Text = "Dokter Tujuan *"
        ' 
        ' cboPoli
        ' 
        cboPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cboPoli.Location = New Point(542, 98)
        cboPoli.Name = "cboPoli"
        cboPoli.Size = New Size(384, 38)
        cboPoli.TabIndex = 14
        ' 
        ' lblPoli
        ' 
        lblPoli.Location = New Point(406, 102)
        lblPoli.Name = "lblPoli"
        lblPoli.Size = New Size(130, 26)
        lblPoli.TabIndex = 15
        lblPoli.Text = "Poliklinik *"
        ' 
        ' btnPasienBaru
        ' 
        btnPasienBaru.Location = New Point(838, 52)
        btnPasienBaru.Name = "btnPasienBaru"
        btnPasienBaru.Size = New Size(88, 32)
        btnPasienBaru.TabIndex = 16
        btnPasienBaru.Text = "+ Baru"
        ' 
        ' cboPasien
        ' 
        cboPasien.DropDownStyle = ComboBoxStyle.DropDownList
        cboPasien.Location = New Point(542, 54)
        cboPasien.Name = "cboPasien"
        cboPasien.Size = New Size(288, 38)
        cboPasien.TabIndex = 17
        ' 
        ' lblPasien
        ' 
        lblPasien.Location = New Point(406, 58)
        lblPasien.Name = "lblPasien"
        lblPasien.Size = New Size(130, 26)
        lblPasien.TabIndex = 18
        lblPasien.Text = "Pilih Pasien *"
        ' 
        ' cboStatus
        ' 
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboStatus.Items.AddRange(New Object() {"Menunggu", "Dipanggil", "Diperiksa", "Selesai", "Batal"})
        cboStatus.Location = New Point(162, 186)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(218, 38)
        cboStatus.TabIndex = 19
        ' 
        ' lblStatus
        ' 
        lblStatus.Location = New Point(20, 190)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(136, 26)
        lblStatus.TabIndex = 20
        lblStatus.Text = "Status Antrean"
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.Format = DateTimePickerFormat.Short
        dtpTanggal.Location = New Point(162, 142)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(218, 35)
        dtpTanggal.TabIndex = 21
        ' 
        ' lblTanggal
        ' 
        lblTanggal.Location = New Point(20, 146)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(136, 26)
        lblTanggal.TabIndex = 22
        lblTanggal.Text = "Tgl Kunjungan *"
        ' 
        ' txtNoAntrean
        ' 
        txtNoAntrean.BackColor = Color.FromArgb(CByte(240), CByte(253), CByte(250))
        txtNoAntrean.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        txtNoAntrean.ForeColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        txtNoAntrean.Location = New Point(162, 98)
        txtNoAntrean.Name = "txtNoAntrean"
        txtNoAntrean.ReadOnly = True
        txtNoAntrean.Size = New Size(218, 35)
        txtNoAntrean.TabIndex = 23
        ' 
        ' lblNoAntrean
        ' 
        lblNoAntrean.Location = New Point(20, 102)
        lblNoAntrean.Name = "lblNoAntrean"
        lblNoAntrean.Size = New Size(136, 26)
        lblNoAntrean.TabIndex = 24
        lblNoAntrean.Text = "No. Antrean"
        ' 
        ' txtNoDaftar
        ' 
        txtNoDaftar.BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtNoDaftar.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        txtNoDaftar.Location = New Point(162, 54)
        txtNoDaftar.Name = "txtNoDaftar"
        txtNoDaftar.ReadOnly = True
        txtNoDaftar.Size = New Size(218, 34)
        txtNoDaftar.TabIndex = 25
        ' 
        ' lblNoDaftar
        ' 
        lblNoDaftar.Location = New Point(20, 58)
        lblNoDaftar.Name = "lblNoDaftar"
        lblNoDaftar.Size = New Size(136, 26)
        lblNoDaftar.TabIndex = 26
        lblNoDaftar.Text = "No. Pendaftaran"
        ' 
        ' lblFormTitle
        ' 
        lblFormTitle.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblFormTitle.ForeColor = Color.FromArgb(CByte(15), CByte(118), CByte(110))
        lblFormTitle.Location = New Point(20, 14)
        lblFormTitle.Name = "lblFormTitle"
        lblFormTitle.Size = New Size(440, 28)
        lblFormTitle.TabIndex = 27
        lblFormTitle.Text = "Formulir Pendaftaran Pasien Rawat Jalan"
        ' 
        ' pnlGridCard
        ' 
        pnlGridCard.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlGridCard.BackColor = Color.White
        pnlGridCard.Controls.Add(dgvDaftar)
        pnlGridCard.Controls.Add(txtCari)
        pnlGridCard.Controls.Add(lblCari)
        pnlGridCard.Controls.Add(cboFilterStatus)
        pnlGridCard.Controls.Add(lblFilterStatus)
        pnlGridCard.Controls.Add(cboFilterPoli)
        pnlGridCard.Controls.Add(lblFilterPoli)
        pnlGridCard.Controls.Add(dtpFilterTanggal)
        pnlGridCard.Controls.Add(chkFilterTanggal)
        pnlGridCard.Location = New Point(20, 396)
        pnlGridCard.Name = "pnlGridCard"
        pnlGridCard.Size = New Size(1320, 366)
        pnlGridCard.TabIndex = 0
        ' 
        ' dgvDaftar
        ' 
        dgvDaftar.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvDaftar.ColumnHeadersHeight = 34
        dgvDaftar.Location = New Point(18, 61)
        dgvDaftar.Name = "dgvDaftar"
        dgvDaftar.RowHeadersWidth = 62
        dgvDaftar.Size = New Size(1284, 287)
        dgvDaftar.TabIndex = 0
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(805, 17)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Antrean / No. RM / Pasien / Dokter..."
        txtCari.Size = New Size(284, 35)
        txtCari.TabIndex = 1
        ' 
        ' lblCari
        ' 
        lblCari.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblCari.Location = New Point(736, 20)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(46, 32)
        lblCari.TabIndex = 2
        lblCari.Text = "Cari:"
        ' 
        ' cboFilterStatus
        ' 
        cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Dipanggil", "Diperiksa", "Selesai", "Batal"})
        cboFilterStatus.Location = New Point(582, 17)
        cboFilterStatus.Name = "cboFilterStatus"
        cboFilterStatus.Size = New Size(136, 38)
        cboFilterStatus.TabIndex = 3
        ' 
        ' lblFilterStatus
        ' 
        lblFilterStatus.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblFilterStatus.Location = New Point(512, 20)
        lblFilterStatus.Name = "lblFilterStatus"
        lblFilterStatus.Size = New Size(64, 32)
        lblFilterStatus.TabIndex = 4
        lblFilterStatus.Text = "Status:"
        ' 
        ' cboFilterPoli
        ' 
        cboFilterPoli.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterPoli.Location = New Point(318, 17)
        cboFilterPoli.Name = "cboFilterPoli"
        cboFilterPoli.Size = New Size(176, 38)
        cboFilterPoli.TabIndex = 5
        ' 
        ' lblFilterPoli
        ' 
        lblFilterPoli.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblFilterPoli.Location = New Point(268, 20)
        lblFilterPoli.Name = "lblFilterPoli"
        lblFilterPoli.Size = New Size(44, 24)
        lblFilterPoli.TabIndex = 6
        lblFilterPoli.Text = "Poli:"
        ' 
        ' dtpFilterTanggal
        ' 
        dtpFilterTanggal.Format = DateTimePickerFormat.Short
        dtpFilterTanggal.Location = New Point(110, 17)
        dtpFilterTanggal.Name = "dtpFilterTanggal"
        dtpFilterTanggal.Size = New Size(140, 35)
        dtpFilterTanggal.TabIndex = 7
        ' 
        ' chkFilterTanggal
        ' 
        chkFilterTanggal.AutoSize = True
        chkFilterTanggal.Checked = True
        chkFilterTanggal.CheckState = CheckState.Checked
        chkFilterTanggal.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        chkFilterTanggal.Location = New Point(18, 20)
        chkFilterTanggal.Name = "chkFilterTanggal"
        chkFilterTanggal.Size = New Size(117, 32)
        chkFilterTanggal.TabIndex = 8
        chkFilterTanggal.Text = "Tanggal:"
        ' 
        ' errProvider
        ' 
        errProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink
        errProvider.ContainerControl = Me
        ' 
        ' FormPendaftaran
        ' 
        AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        ClientSize = New Size(1360, 780)
        Controls.Add(pnlGridCard)
        Controls.Add(pnlFormCard)
        Controls.Add(pnlTop)
        Font = New Font("Segoe UI", 10.5F)
        MinimumSize = New Size(1180, 700)
        Name = "FormPendaftaran"
        StartPosition = FormStartPosition.CenterParent
        Text = "Pendaftaran Kunjungan & Antrean — Klinik Sehat Sentosa"
        pnlTop.ResumeLayout(False)
        pnlFormCard.ResumeLayout(False)
        pnlFormCard.PerformLayout()
        CType(numBiayaDaftar, ComponentModel.ISupportInitialize).EndInit()
        pnlGridCard.ResumeLayout(False)
        pnlGridCard.PerformLayout()
        CType(dgvDaftar, ComponentModel.ISupportInitialize).EndInit()
        CType(errProvider, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlFormCard As System.Windows.Forms.Panel
    Friend WithEvents btnRekamMedis As System.Windows.Forms.Button
    Friend WithEvents btnCetakTiket As System.Windows.Forms.Button
    Friend WithEvents btnLihat As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnBaru As System.Windows.Forms.Button
    Friend WithEvents txtKeluhan As System.Windows.Forms.TextBox
    Friend WithEvents lblKeluhan As System.Windows.Forms.Label
    Friend WithEvents numBiayaDaftar As System.Windows.Forms.NumericUpDown
    Friend WithEvents cboJenisBayar As System.Windows.Forms.ComboBox
    Friend WithEvents lblJenisBayar As System.Windows.Forms.Label
    Friend WithEvents cboDokter As System.Windows.Forms.ComboBox
    Friend WithEvents lblDokter As System.Windows.Forms.Label
    Friend WithEvents cboPoli As System.Windows.Forms.ComboBox
    Friend WithEvents lblPoli As System.Windows.Forms.Label
    Friend WithEvents btnPasienBaru As System.Windows.Forms.Button
    Friend WithEvents cboPasien As System.Windows.Forms.ComboBox
    Friend WithEvents lblPasien As System.Windows.Forms.Label
    Friend WithEvents cboStatus As System.Windows.Forms.ComboBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents dtpTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTanggal As System.Windows.Forms.Label
    Friend WithEvents txtNoAntrean As System.Windows.Forms.TextBox
    Friend WithEvents lblNoAntrean As System.Windows.Forms.Label
    Friend WithEvents txtNoDaftar As System.Windows.Forms.TextBox
    Friend WithEvents lblNoDaftar As System.Windows.Forms.Label
    Friend WithEvents lblFormTitle As System.Windows.Forms.Label
    Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
    Friend WithEvents dgvDaftar As System.Windows.Forms.DataGridView
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents lblCari As System.Windows.Forms.Label
    Friend WithEvents cboFilterStatus As System.Windows.Forms.ComboBox
    Friend WithEvents lblFilterStatus As System.Windows.Forms.Label
    Friend WithEvents cboFilterPoli As System.Windows.Forms.ComboBox
    Friend WithEvents lblFilterPoli As System.Windows.Forms.Label
    Friend WithEvents dtpFilterTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkFilterTanggal As System.Windows.Forms.CheckBox
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
End Class
