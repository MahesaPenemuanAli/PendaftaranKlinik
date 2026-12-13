<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormStokObat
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
        Me.lblAccessBadge = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlKpi1 = New System.Windows.Forms.Panel()
        Me.lblKpiJenis = New System.Windows.Forms.Label()
        Me.lblKpi1Title = New System.Windows.Forms.Label()
        Me.pnlKpi1Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi2 = New System.Windows.Forms.Panel()
        Me.lblKpiUnit = New System.Windows.Forms.Label()
        Me.lblKpi2Title = New System.Windows.Forms.Label()
        Me.pnlKpi2Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi3 = New System.Windows.Forms.Panel()
        Me.lblKpiMenipis = New System.Windows.Forms.Label()
        Me.lblKpi3Title = New System.Windows.Forms.Label()
        Me.pnlKpi3Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi4 = New System.Windows.Forms.Panel()
        Me.lblKpiResep = New System.Windows.Forms.Label()
        Me.lblKpi4Title = New System.Windows.Forms.Label()
        Me.pnlKpi4Bar = New System.Windows.Forms.Panel()
        Me.tabFarmasi = New System.Windows.Forms.TabControl()
        Me.tabStok = New System.Windows.Forms.TabPage()
        Me.pnlFormCard = New System.Windows.Forms.Panel()
        Me.btnProsesMutasi = New System.Windows.Forms.Button()
        Me.txtKetMutasi = New System.Windows.Forms.TextBox()
        Me.numQtyMutasi = New System.Windows.Forms.NumericUpDown()
        Me.cboJenisMutasi = New System.Windows.Forms.ComboBox()
        Me.lblMutasiTitle = New System.Windows.Forms.Label()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnBaru = New System.Windows.Forms.Button()
        Me.chkAktif = New System.Windows.Forms.CheckBox()
        Me.txtKeterangan = New System.Windows.Forms.TextBox()
        Me.lblKeterangan = New System.Windows.Forms.Label()
        Me.txtLokasiRak = New System.Windows.Forms.TextBox()
        Me.lblLokasiRak = New System.Windows.Forms.Label()
        Me.dtpKedaluwarsa = New System.Windows.Forms.DateTimePicker()
        Me.lblKedaluwarsa = New System.Windows.Forms.Label()
        Me.numHarga = New System.Windows.Forms.NumericUpDown()
        Me.lblHarga = New System.Windows.Forms.Label()
        Me.numStokMin = New System.Windows.Forms.NumericUpDown()
        Me.lblStokMin = New System.Windows.Forms.Label()
        Me.numStok = New System.Windows.Forms.NumericUpDown()
        Me.lblStok = New System.Windows.Forms.Label()
        Me.cboSatuan = New System.Windows.Forms.ComboBox()
        Me.lblSatuan = New System.Windows.Forms.Label()
        Me.cboKategori = New System.Windows.Forms.ComboBox()
        Me.lblKategori = New System.Windows.Forms.Label()
        Me.txtNamaObat = New System.Windows.Forms.TextBox()
        Me.lblNamaObat = New System.Windows.Forms.Label()
        Me.txtKodeObat = New System.Windows.Forms.TextBox()
        Me.lblKodeObat = New System.Windows.Forms.Label()
        Me.lblFormHeader = New System.Windows.Forms.Label()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvObat = New System.Windows.Forms.DataGridView()
        Me.btnPdfObat = New System.Windows.Forms.Button()
        Me.btnCsvObat = New System.Windows.Forms.Button()
        Me.btnLihatObat = New System.Windows.Forms.Button()
        Me.cboFilterStatus = New System.Windows.Forms.ComboBox()
        Me.cboFilterKategori = New System.Windows.Forms.ComboBox()
        Me.txtCariObat = New System.Windows.Forms.TextBox()
        Me.lblCariObat = New System.Windows.Forms.Label()
        Me.tabResepRiwayat = New System.Windows.Forms.TabPage()
        Me.pnlResepCard = New System.Windows.Forms.Panel()
        Me.dgvResep = New System.Windows.Forms.DataGridView()
        Me.btnRefreshResep = New System.Windows.Forms.Button()
        Me.btnLihatResep = New System.Windows.Forms.Button()
        Me.btnSerahkanResep = New System.Windows.Forms.Button()
        Me.numQtySerah = New System.Windows.Forms.NumericUpDown()
        Me.lblQtySerah = New System.Windows.Forms.Label()
        Me.cboObatSerah = New System.Windows.Forms.ComboBox()
        Me.lblObatSerah = New System.Windows.Forms.Label()
        Me.lblResepHeader = New System.Windows.Forms.Label()
        Me.pnlRiwayatCard = New System.Windows.Forms.Panel()
        Me.dgvRiwayat = New System.Windows.Forms.DataGridView()
        Me.lblRiwayatHeader = New System.Windows.Forms.Label()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlTop.SuspendLayout()
        Me.pnlKpi1.SuspendLayout()
        Me.pnlKpi2.SuspendLayout()
        Me.pnlKpi3.SuspendLayout()
        Me.pnlKpi4.SuspendLayout()
        Me.tabFarmasi.SuspendLayout()
        Me.tabStok.SuspendLayout()
        Me.pnlFormCard.SuspendLayout()
        CType(Me.numQtyMutasi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numHarga, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numStokMin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numStok, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvObat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabResepRiwayat.SuspendLayout()
        Me.pnlResepCard.SuspendLayout()
        CType(Me.dgvResep, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numQtySerah, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRiwayatCard.SuspendLayout()
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.White
        Me.pnlTop.Controls.Add(Me.lblAccessBadge)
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
        Me.lblTitle.Size = New System.Drawing.Size(660, 36)
        Me.lblTitle.Text = "Manajemen Stok Obat & Instalasi Farmasi"
        Me.lblTitle.UseMnemonic = False
        '
        'lblAccessBadge
        '
        Me.lblAccessBadge.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblAccessBadge.BackColor = System.Drawing.Color.FromArgb(240, 253, 250)
        Me.lblAccessBadge.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblAccessBadge.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblAccessBadge.Location = New System.Drawing.Point(980, 18)
        Me.lblAccessBadge.Name = "lblAccessBadge"
        Me.lblAccessBadge.Size = New System.Drawing.Size(356, 32)
        Me.lblAccessBadge.Text = "Akses Penuh Farmasi (Apoteker / Admin)"
        Me.lblAccessBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblAccessBadge.UseMnemonic = False
        '
        'pnlKpi1
        '
        Me.pnlKpi1.BackColor = System.Drawing.Color.White
        Me.pnlKpi1.Controls.Add(Me.lblKpiJenis)
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Title)
        Me.pnlKpi1.Controls.Add(Me.pnlKpi1Bar)
        Me.pnlKpi1.Location = New System.Drawing.Point(20, 82)
        Me.pnlKpi1.Name = "pnlKpi1"
        Me.pnlKpi1.Size = New System.Drawing.Size(316, 86)
        '
        'pnlKpi1Bar
        '
        Me.pnlKpi1Bar.BackColor = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.pnlKpi1Bar.Location = New System.Drawing.Point(0, 10)
        Me.pnlKpi1Bar.Name = "pnlKpi1Bar"
        Me.pnlKpi1Bar.Size = New System.Drawing.Size(5, 66)
        '
        'lblKpi1Title
        '
        Me.lblKpi1Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi1Title.Location = New System.Drawing.Point(18, 10)
        Me.lblKpi1Title.Name = "lblKpi1Title"
        Me.lblKpi1Title.Size = New System.Drawing.Size(280, 20)
        Me.lblKpi1Title.Text = "TOTAL JENIS OBAT"
        '
        'lblKpiJenis
        '
        Me.lblKpiJenis.Font = New System.Drawing.Font("Segoe UI", 19.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiJenis.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiJenis.Location = New System.Drawing.Point(16, 34)
        Me.lblKpiJenis.Name = "lblKpiJenis"
        Me.lblKpiJenis.Size = New System.Drawing.Size(280, 38)
        Me.lblKpiJenis.Text = "0"
        '
        'pnlKpi2
        '
        Me.pnlKpi2.BackColor = System.Drawing.Color.White
        Me.pnlKpi2.Controls.Add(Me.lblKpiUnit)
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Title)
        Me.pnlKpi2.Controls.Add(Me.pnlKpi2Bar)
        Me.pnlKpi2.Location = New System.Drawing.Point(354, 82)
        Me.pnlKpi2.Name = "pnlKpi2"
        Me.pnlKpi2.Size = New System.Drawing.Size(316, 86)
        '
        'pnlKpi2Bar
        '
        Me.pnlKpi2Bar.BackColor = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.pnlKpi2Bar.Location = New System.Drawing.Point(0, 10)
        Me.pnlKpi2Bar.Name = "pnlKpi2Bar"
        Me.pnlKpi2Bar.Size = New System.Drawing.Size(5, 66)
        '
        'lblKpi2Title
        '
        Me.lblKpi2Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi2Title.Location = New System.Drawing.Point(18, 10)
        Me.lblKpi2Title.Name = "lblKpi2Title"
        Me.lblKpi2Title.Size = New System.Drawing.Size(280, 20)
        Me.lblKpi2Title.Text = "TOTAL UNIT STOK"
        '
        'lblKpiUnit
        '
        Me.lblKpiUnit.Font = New System.Drawing.Font("Segoe UI", 19.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiUnit.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiUnit.Location = New System.Drawing.Point(16, 34)
        Me.lblKpiUnit.Name = "lblKpiUnit"
        Me.lblKpiUnit.Size = New System.Drawing.Size(280, 38)
        Me.lblKpiUnit.Text = "0"
        '
        'pnlKpi3
        '
        Me.pnlKpi3.BackColor = System.Drawing.Color.White
        Me.pnlKpi3.Controls.Add(Me.lblKpiMenipis)
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Title)
        Me.pnlKpi3.Controls.Add(Me.pnlKpi3Bar)
        Me.pnlKpi3.Location = New System.Drawing.Point(688, 82)
        Me.pnlKpi3.Name = "pnlKpi3"
        Me.pnlKpi3.Size = New System.Drawing.Size(316, 86)
        '
        'pnlKpi3Bar
        '
        Me.pnlKpi3Bar.BackColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.pnlKpi3Bar.Location = New System.Drawing.Point(0, 10)
        Me.pnlKpi3Bar.Name = "pnlKpi3Bar"
        Me.pnlKpi3Bar.Size = New System.Drawing.Size(5, 66)
        '
        'lblKpi3Title
        '
        Me.lblKpi3Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi3Title.Location = New System.Drawing.Point(18, 10)
        Me.lblKpi3Title.Name = "lblKpi3Title"
        Me.lblKpi3Title.Size = New System.Drawing.Size(280, 20)
        Me.lblKpi3Title.Text = "STOK MENIPIS / HABIS"
        '
        'lblKpiMenipis
        '
        Me.lblKpiMenipis.Font = New System.Drawing.Font("Segoe UI", 19.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiMenipis.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9)
        Me.lblKpiMenipis.Location = New System.Drawing.Point(16, 34)
        Me.lblKpiMenipis.Name = "lblKpiMenipis"
        Me.lblKpiMenipis.Size = New System.Drawing.Size(280, 38)
        Me.lblKpiMenipis.Text = "0"
        '
        'pnlKpi4
        '
        Me.pnlKpi4.BackColor = System.Drawing.Color.White
        Me.pnlKpi4.Controls.Add(Me.lblKpiResep)
        Me.pnlKpi4.Controls.Add(Me.lblKpi4Title)
        Me.pnlKpi4.Controls.Add(Me.pnlKpi4Bar)
        Me.pnlKpi4.Location = New System.Drawing.Point(1022, 82)
        Me.pnlKpi4.Name = "pnlKpi4"
        Me.pnlKpi4.Size = New System.Drawing.Size(318, 86)
        '
        'pnlKpi4Bar
        '
        Me.pnlKpi4Bar.BackColor = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.pnlKpi4Bar.Location = New System.Drawing.Point(0, 10)
        Me.pnlKpi4Bar.Name = "pnlKpi4Bar"
        Me.pnlKpi4Bar.Size = New System.Drawing.Size(5, 66)
        '
        'lblKpi4Title
        '
        Me.lblKpi4Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblKpi4Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi4Title.Location = New System.Drawing.Point(18, 10)
        Me.lblKpi4Title.Name = "lblKpi4Title"
        Me.lblKpi4Title.Size = New System.Drawing.Size(280, 20)
        Me.lblKpi4Title.Text = "RESEP MENUNGGU FARMASI"
        '
        'lblKpiResep
        '
        Me.lblKpiResep.Font = New System.Drawing.Font("Segoe UI", 19.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiResep.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiResep.Location = New System.Drawing.Point(16, 34)
        Me.lblKpiResep.Name = "lblKpiResep"
        Me.lblKpiResep.Size = New System.Drawing.Size(280, 38)
        Me.lblKpiResep.Text = "0"
        '
        'tabFarmasi
        '
        Me.tabFarmasi.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tabFarmasi.Controls.Add(Me.tabStok)
        Me.tabFarmasi.Controls.Add(Me.tabResepRiwayat)
        Me.tabFarmasi.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tabFarmasi.Location = New System.Drawing.Point(20, 180)
        Me.tabFarmasi.Name = "tabFarmasi"
        Me.tabFarmasi.Size = New System.Drawing.Size(1320, 566)
        '
        'tabStok
        '
        Me.tabStok.BackColor = System.Drawing.Color.FromArgb(244, 247, 251)
        Me.tabStok.Controls.Add(Me.pnlGridCard)
        Me.tabStok.Controls.Add(Me.pnlFormCard)
        Me.tabStok.Location = New System.Drawing.Point(4, 46)
        Me.tabStok.Name = "tabStok"
        Me.tabStok.Size = New System.Drawing.Size(1312, 516)
        Me.tabStok.Text = "Master & Stok Obat"
        '
        'pnlFormCard
        '
        Me.pnlFormCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pnlFormCard.AutoScroll = True
        Me.pnlFormCard.BackColor = System.Drawing.Color.White
        Me.pnlFormCard.Controls.Add(Me.btnProsesMutasi)
        Me.pnlFormCard.Controls.Add(Me.txtKetMutasi)
        Me.pnlFormCard.Controls.Add(Me.numQtyMutasi)
        Me.pnlFormCard.Controls.Add(Me.cboJenisMutasi)
        Me.pnlFormCard.Controls.Add(Me.lblMutasiTitle)
        Me.pnlFormCard.Controls.Add(Me.btnHapus)
        Me.pnlFormCard.Controls.Add(Me.btnUbah)
        Me.pnlFormCard.Controls.Add(Me.btnSimpan)
        Me.pnlFormCard.Controls.Add(Me.btnBaru)
        Me.pnlFormCard.Controls.Add(Me.chkAktif)
        Me.pnlFormCard.Controls.Add(Me.txtKeterangan)
        Me.pnlFormCard.Controls.Add(Me.lblKeterangan)
        Me.pnlFormCard.Controls.Add(Me.txtLokasiRak)
        Me.pnlFormCard.Controls.Add(Me.lblLokasiRak)
        Me.pnlFormCard.Controls.Add(Me.dtpKedaluwarsa)
        Me.pnlFormCard.Controls.Add(Me.lblKedaluwarsa)
        Me.pnlFormCard.Controls.Add(Me.numHarga)
        Me.pnlFormCard.Controls.Add(Me.lblHarga)
        Me.pnlFormCard.Controls.Add(Me.numStokMin)
        Me.pnlFormCard.Controls.Add(Me.lblStokMin)
        Me.pnlFormCard.Controls.Add(Me.numStok)
        Me.pnlFormCard.Controls.Add(Me.lblStok)
        Me.pnlFormCard.Controls.Add(Me.cboSatuan)
        Me.pnlFormCard.Controls.Add(Me.lblSatuan)
        Me.pnlFormCard.Controls.Add(Me.cboKategori)
        Me.pnlFormCard.Controls.Add(Me.lblKategori)
        Me.pnlFormCard.Controls.Add(Me.txtNamaObat)
        Me.pnlFormCard.Controls.Add(Me.lblNamaObat)
        Me.pnlFormCard.Controls.Add(Me.txtKodeObat)
        Me.pnlFormCard.Controls.Add(Me.lblKodeObat)
        Me.pnlFormCard.Controls.Add(Me.lblFormHeader)
        Me.pnlFormCard.Location = New System.Drawing.Point(8, 10)
        Me.pnlFormCard.Name = "pnlFormCard"
        Me.pnlFormCard.Size = New System.Drawing.Size(458, 496)
        '
        'lblFormHeader
        '
        Me.lblFormHeader.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblFormHeader.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblFormHeader.Location = New System.Drawing.Point(16, 14)
        Me.lblFormHeader.Name = "lblFormHeader"
        Me.lblFormHeader.Size = New System.Drawing.Size(400, 26)
        Me.lblFormHeader.Text = "Formulir Master Obat"
        '
        'lblKodeObat
        '
        Me.lblKodeObat.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKodeObat.Location = New System.Drawing.Point(16, 52)
        Me.lblKodeObat.Name = "lblKodeObat"
        Me.lblKodeObat.Size = New System.Drawing.Size(128, 24)
        Me.lblKodeObat.Text = "Kode Obat *"
        '
        'txtKodeObat
        '
        Me.txtKodeObat.Location = New System.Drawing.Point(150, 48)
        Me.txtKodeObat.Name = "txtKodeObat"
        Me.txtKodeObat.ReadOnly = True
        Me.txtKodeObat.Size = New System.Drawing.Size(276, 27)
        '
        'lblNamaObat
        '
        Me.lblNamaObat.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNamaObat.Location = New System.Drawing.Point(16, 88)
        Me.lblNamaObat.Name = "lblNamaObat"
        Me.lblNamaObat.Size = New System.Drawing.Size(128, 24)
        Me.lblNamaObat.Text = "Nama Obat *"
        '
        'txtNamaObat
        '
        Me.txtNamaObat.Location = New System.Drawing.Point(150, 84)
        Me.txtNamaObat.Name = "txtNamaObat"
        Me.txtNamaObat.Size = New System.Drawing.Size(276, 27)
        '
        'lblKategori
        '
        Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKategori.Location = New System.Drawing.Point(16, 124)
        Me.lblKategori.Name = "lblKategori"
        Me.lblKategori.Size = New System.Drawing.Size(128, 24)
        Me.lblKategori.Text = "Kategori *"
        '
        'cboKategori
        '
        Me.cboKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKategori.Items.AddRange(New Object() {"Analgesik / Antipiretik", "Antibiotik", "Obat Pernapasan", "Obat Saluran Cerna", "Kardiovaskular", "Antihistamin", "Tetes Mata / Telinga", "Vitamin & Suplemen", "Lainnya"})
        Me.cboKategori.Location = New System.Drawing.Point(150, 120)
        Me.cboKategori.Name = "cboKategori"
        Me.cboKategori.Size = New System.Drawing.Size(276, 28)
        '
        'lblSatuan
        '
        Me.lblSatuan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSatuan.Location = New System.Drawing.Point(16, 160)
        Me.lblSatuan.Name = "lblSatuan"
        Me.lblSatuan.Size = New System.Drawing.Size(128, 24)
        Me.lblSatuan.Text = "Satuan *"
        '
        'cboSatuan
        '
        Me.cboSatuan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSatuan.Items.AddRange(New Object() {"Strip", "Tablet", "Kapsul", "Botol", "Sachet", "Tube", "Ampul", "Box"})
        Me.cboSatuan.Location = New System.Drawing.Point(150, 156)
        Me.cboSatuan.Name = "cboSatuan"
        Me.cboSatuan.Size = New System.Drawing.Size(276, 28)
        '
        'lblStok
        '
        Me.lblStok.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStok.Location = New System.Drawing.Point(16, 196)
        Me.lblStok.Name = "lblStok"
        Me.lblStok.Size = New System.Drawing.Size(128, 24)
        Me.lblStok.Text = "Stok / Min. Stok"
        '
        'numStok
        '
        Me.numStok.Location = New System.Drawing.Point(150, 192)
        Me.numStok.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.numStok.Name = "numStok"
        Me.numStok.Size = New System.Drawing.Size(130, 27)
        '
        'lblStokMin
        '
        Me.lblStokMin.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStokMin.Location = New System.Drawing.Point(284, 196)
        Me.lblStokMin.Name = "lblStokMin"
        Me.lblStokMin.Size = New System.Drawing.Size(36, 24)
        Me.lblStokMin.Text = "Min:"
        '
        'numStokMin
        '
        Me.numStokMin.Location = New System.Drawing.Point(322, 192)
        Me.numStokMin.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        Me.numStokMin.Name = "numStokMin"
        Me.numStokMin.Size = New System.Drawing.Size(104, 27)
        Me.numStokMin.Value = New Decimal(New Integer() {15, 0, 0, 0})
        '
        'lblHarga
        '
        Me.lblHarga.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblHarga.Location = New System.Drawing.Point(16, 232)
        Me.lblHarga.Name = "lblHarga"
        Me.lblHarga.Size = New System.Drawing.Size(128, 24)
        Me.lblHarga.Text = "Harga Satuan"
        '
        'numHarga
        '
        Me.numHarga.Increment = New Decimal(New Integer() {500, 0, 0, 0})
        Me.numHarga.Location = New System.Drawing.Point(150, 228)
        Me.numHarga.Maximum = New Decimal(New Integer() {10000000, 0, 0, 0})
        Me.numHarga.Name = "numHarga"
        Me.numHarga.Size = New System.Drawing.Size(276, 27)
        Me.numHarga.ThousandsSeparator = True
        '
        'lblKedaluwarsa
        '
        Me.lblKedaluwarsa.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKedaluwarsa.Location = New System.Drawing.Point(16, 268)
        Me.lblKedaluwarsa.Name = "lblKedaluwarsa"
        Me.lblKedaluwarsa.Size = New System.Drawing.Size(128, 24)
        Me.lblKedaluwarsa.Text = "Kedaluwarsa"
        '
        'dtpKedaluwarsa
        '
        Me.dtpKedaluwarsa.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpKedaluwarsa.Location = New System.Drawing.Point(150, 264)
        Me.dtpKedaluwarsa.Name = "dtpKedaluwarsa"
        Me.dtpKedaluwarsa.Size = New System.Drawing.Size(142, 27)
        '
        'lblLokasiRak
        '
        Me.lblLokasiRak.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblLokasiRak.Location = New System.Drawing.Point(298, 268)
        Me.lblLokasiRak.Name = "lblLokasiRak"
        Me.lblLokasiRak.Size = New System.Drawing.Size(38, 24)
        Me.lblLokasiRak.Text = "Rak:"
        '
        'txtLokasiRak
        '
        Me.txtLokasiRak.Location = New System.Drawing.Point(338, 264)
        Me.txtLokasiRak.Name = "txtLokasiRak"
        Me.txtLokasiRak.Size = New System.Drawing.Size(88, 27)
        '
        'lblKeterangan
        '
        Me.lblKeterangan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblKeterangan.Location = New System.Drawing.Point(16, 304)
        Me.lblKeterangan.Name = "lblKeterangan"
        Me.lblKeterangan.Size = New System.Drawing.Size(128, 24)
        Me.lblKeterangan.Text = "Keterangan"
        '
        'txtKeterangan
        '
        Me.txtKeterangan.Location = New System.Drawing.Point(150, 300)
        Me.txtKeterangan.Multiline = True
        Me.txtKeterangan.Name = "txtKeterangan"
        Me.txtKeterangan.Size = New System.Drawing.Size(276, 48)
        '
        'chkAktif
        '
        Me.chkAktif.AutoSize = True
        Me.chkAktif.Checked = True
        Me.chkAktif.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAktif.Location = New System.Drawing.Point(150, 356)
        Me.chkAktif.Name = "chkAktif"
        Me.chkAktif.Text = "Obat Aktif / Tersedia untuk Resep"
        Me.chkAktif.UseVisualStyleBackColor = True
        '
        'btnBaru
        '
        Me.btnBaru.Location = New System.Drawing.Point(16, 388)
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(96, 36)
        Me.btnBaru.Text = "Baru"
        '
        'btnSimpan
        '
        Me.btnSimpan.Location = New System.Drawing.Point(120, 388)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(98, 36)
        Me.btnSimpan.Text = "Simpan"
        '
        'btnUbah
        '
        Me.btnUbah.Location = New System.Drawing.Point(226, 388)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(96, 36)
        Me.btnUbah.Text = "Ubah"
        '
        'btnHapus
        '
        Me.btnHapus.Location = New System.Drawing.Point(330, 388)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(96, 36)
        Me.btnHapus.Text = "Hapus"
        '
        'lblMutasiTitle
        '
        Me.lblMutasiTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblMutasiTitle.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblMutasiTitle.Location = New System.Drawing.Point(16, 438)
        Me.lblMutasiTitle.Name = "lblMutasiTitle"
        Me.lblMutasiTitle.Size = New System.Drawing.Size(400, 24)
        Me.lblMutasiTitle.Text = "Restok / Mutasi Cepat (Pilih Obat dari Tabel)"
        '
        'cboJenisMutasi
        '
        Me.cboJenisMutasi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboJenisMutasi.Items.AddRange(New Object() {"Masuk", "Keluar", "Penyesuaian"})
        Me.cboJenisMutasi.Location = New System.Drawing.Point(16, 466)
        Me.cboJenisMutasi.Name = "cboJenisMutasi"
        Me.cboJenisMutasi.Size = New System.Drawing.Size(134, 28)
        '
        'numQtyMutasi
        '
        Me.numQtyMutasi.Location = New System.Drawing.Point(158, 466)
        Me.numQtyMutasi.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        Me.numQtyMutasi.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numQtyMutasi.Name = "numQtyMutasi"
        Me.numQtyMutasi.Size = New System.Drawing.Size(88, 27)
        Me.numQtyMutasi.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        'txtKetMutasi
        '
        Me.txtKetMutasi.Location = New System.Drawing.Point(16, 502)
        Me.txtKetMutasi.Name = "txtKetMutasi"
        Me.txtKetMutasi.PlaceholderText = "Catatan restok / no. faktur / alasan penyesuaian..."
        Me.txtKetMutasi.Size = New System.Drawing.Size(410, 27)
        '
        'btnProsesMutasi
        '
        Me.btnProsesMutasi.Location = New System.Drawing.Point(254, 464)
        Me.btnProsesMutasi.Name = "btnProsesMutasi"
        Me.btnProsesMutasi.Size = New System.Drawing.Size(172, 32)
        Me.btnProsesMutasi.Text = "Proses Mutasi Stok"
        '
        'pnlGridCard
        '
        Me.pnlGridCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlGridCard.BackColor = System.Drawing.Color.White
        Me.pnlGridCard.Controls.Add(Me.dgvObat)
        Me.pnlGridCard.Controls.Add(Me.btnPdfObat)
        Me.pnlGridCard.Controls.Add(Me.btnCsvObat)
        Me.pnlGridCard.Controls.Add(Me.btnLihatObat)
        Me.pnlGridCard.Controls.Add(Me.cboFilterStatus)
        Me.pnlGridCard.Controls.Add(Me.cboFilterKategori)
        Me.pnlGridCard.Controls.Add(Me.txtCariObat)
        Me.pnlGridCard.Controls.Add(Me.lblCariObat)
        Me.pnlGridCard.Location = New System.Drawing.Point(480, 10)
        Me.pnlGridCard.Name = "pnlGridCard"
        Me.pnlGridCard.Size = New System.Drawing.Size(824, 496)
        '
        'lblCariObat
        '
        Me.lblCariObat.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCariObat.Location = New System.Drawing.Point(16, 18)
        Me.lblCariObat.Name = "lblCariObat"
        Me.lblCariObat.Size = New System.Drawing.Size(46, 24)
        Me.lblCariObat.Text = "Cari:"
        '
        'txtCariObat
        '
        Me.txtCariObat.Location = New System.Drawing.Point(64, 14)
        Me.txtCariObat.Name = "txtCariObat"
        Me.txtCariObat.PlaceholderText = "Kode, nama obat, atau rak..."
        Me.txtCariObat.Size = New System.Drawing.Size(218, 27)
        '
        'cboFilterKategori
        '
        Me.cboFilterKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterKategori.Items.AddRange(New Object() {"Semua Kategori", "Analgesik / Antipiretik", "Antibiotik", "Obat Pernapasan", "Obat Saluran Cerna", "Kardiovaskular", "Antihistamin", "Tetes Mata / Telinga", "Vitamin & Suplemen", "Lainnya"})
        Me.cboFilterKategori.Location = New System.Drawing.Point(290, 14)
        Me.cboFilterKategori.Name = "cboFilterKategori"
        Me.cboFilterKategori.Size = New System.Drawing.Size(176, 28)
        '
        'cboFilterStatus
        '
        Me.cboFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterStatus.Items.AddRange(New Object() {"Semua Status", "Tersedia", "Menipis", "Habis", "Kedaluwarsa <= 30 Hari"})
        Me.cboFilterStatus.Location = New System.Drawing.Point(474, 14)
        Me.cboFilterStatus.Name = "cboFilterStatus"
        Me.cboFilterStatus.Size = New System.Drawing.Size(180, 28)
        '
        'btnLihatObat
        '
        Me.btnLihatObat.Location = New System.Drawing.Point(16, 52)
        Me.btnLihatObat.Name = "btnLihatObat"
        Me.btnLihatObat.Size = New System.Drawing.Size(124, 34)
        Me.btnLihatObat.Text = "Lihat Detail"
        '
        'btnCsvObat
        '
        Me.btnCsvObat.Location = New System.Drawing.Point(148, 52)
        Me.btnCsvObat.Name = "btnCsvObat"
        Me.btnCsvObat.Size = New System.Drawing.Size(124, 34)
        Me.btnCsvObat.Text = "Ekspor CSV"
        '
        'btnPdfObat
        '
        Me.btnPdfObat.Location = New System.Drawing.Point(280, 52)
        Me.btnPdfObat.Name = "btnPdfObat"
        Me.btnPdfObat.Size = New System.Drawing.Size(148, 34)
        Me.btnPdfObat.Text = "Ekspor PDF Stok"
        '
        'dgvObat
        '
        Me.dgvObat.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvObat.Location = New System.Drawing.Point(16, 96)
        Me.dgvObat.Name = "dgvObat"
        Me.dgvObat.Size = New System.Drawing.Size(792, 384)
        '
        'tabResepRiwayat
        '
        Me.tabResepRiwayat.BackColor = System.Drawing.Color.FromArgb(244, 247, 251)
        Me.tabResepRiwayat.Controls.Add(Me.pnlRiwayatCard)
        Me.tabResepRiwayat.Controls.Add(Me.pnlResepCard)
        Me.tabResepRiwayat.Location = New System.Drawing.Point(4, 46)
        Me.tabResepRiwayat.Name = "tabResepRiwayat"
        Me.tabResepRiwayat.Size = New System.Drawing.Size(1312, 516)
        Me.tabResepRiwayat.Text = "Antrean Resep & Mutasi"
        '
        'pnlResepCard
        '
        Me.pnlResepCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlResepCard.BackColor = System.Drawing.Color.White
        Me.pnlResepCard.Controls.Add(Me.dgvResep)
        Me.pnlResepCard.Controls.Add(Me.btnRefreshResep)
        Me.pnlResepCard.Controls.Add(Me.btnLihatResep)
        Me.pnlResepCard.Controls.Add(Me.btnSerahkanResep)
        Me.pnlResepCard.Controls.Add(Me.numQtySerah)
        Me.pnlResepCard.Controls.Add(Me.lblQtySerah)
        Me.pnlResepCard.Controls.Add(Me.cboObatSerah)
        Me.pnlResepCard.Controls.Add(Me.lblObatSerah)
        Me.pnlResepCard.Controls.Add(Me.lblResepHeader)
        Me.pnlResepCard.Location = New System.Drawing.Point(8, 10)
        Me.pnlResepCard.Name = "pnlResepCard"
        Me.pnlResepCard.Size = New System.Drawing.Size(1296, 260)
        '
        'lblResepHeader
        '
        Me.lblResepHeader.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblResepHeader.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblResepHeader.Location = New System.Drawing.Point(16, 12)
        Me.lblResepHeader.Name = "lblResepHeader"
        Me.lblResepHeader.Size = New System.Drawing.Size(440, 26)
        Me.lblResepHeader.Text = "Antrean Resep Dokter & Penyerahan Obat"
        '
        'lblObatSerah
        '
        Me.lblObatSerah.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblObatSerah.Location = New System.Drawing.Point(16, 48)
        Me.lblObatSerah.Name = "lblObatSerah"
        Me.lblObatSerah.Size = New System.Drawing.Size(92, 24)
        Me.lblObatSerah.Text = "Ambil Obat:"
        '
        'cboObatSerah
        '
        Me.cboObatSerah.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboObatSerah.Location = New System.Drawing.Point(112, 44)
        Me.cboObatSerah.Name = "cboObatSerah"
        Me.cboObatSerah.Size = New System.Drawing.Size(340, 28)
        '
        'lblQtySerah
        '
        Me.lblQtySerah.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblQtySerah.Location = New System.Drawing.Point(464, 48)
        Me.lblQtySerah.Name = "lblQtySerah"
        Me.lblQtySerah.Size = New System.Drawing.Size(42, 24)
        Me.lblQtySerah.Text = "Qty:"
        '
        'numQtySerah
        '
        Me.numQtySerah.Location = New System.Drawing.Point(510, 44)
        Me.numQtySerah.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.numQtySerah.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numQtySerah.Name = "numQtySerah"
        Me.numQtySerah.Size = New System.Drawing.Size(76, 27)
        Me.numQtySerah.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'btnSerahkanResep
        '
        Me.btnSerahkanResep.Location = New System.Drawing.Point(598, 40)
        Me.btnSerahkanResep.Name = "btnSerahkanResep"
        Me.btnSerahkanResep.Size = New System.Drawing.Size(218, 34)
        Me.btnSerahkanResep.Text = "Serahkan & Potong Stok"
        '
        'btnLihatResep
        '
        Me.btnLihatResep.Location = New System.Drawing.Point(826, 40)
        Me.btnLihatResep.Name = "btnLihatResep"
        Me.btnLihatResep.Size = New System.Drawing.Size(124, 34)
        Me.btnLihatResep.Text = "Lihat Detail"
        '
        'btnRefreshResep
        '
        Me.btnRefreshResep.Location = New System.Drawing.Point(958, 40)
        Me.btnRefreshResep.Name = "btnRefreshResep"
        Me.btnRefreshResep.Size = New System.Drawing.Size(102, 34)
        Me.btnRefreshResep.Text = "Refresh"
        '
        'dgvResep
        '
        Me.dgvResep.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvResep.Location = New System.Drawing.Point(16, 86)
        Me.dgvResep.Name = "dgvResep"
        Me.dgvResep.Size = New System.Drawing.Size(1264, 160)
        '
        'pnlRiwayatCard
        '
        Me.pnlRiwayatCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlRiwayatCard.BackColor = System.Drawing.Color.White
        Me.pnlRiwayatCard.Controls.Add(Me.dgvRiwayat)
        Me.pnlRiwayatCard.Controls.Add(Me.lblRiwayatHeader)
        Me.pnlRiwayatCard.Location = New System.Drawing.Point(8, 282)
        Me.pnlRiwayatCard.Name = "pnlRiwayatCard"
        Me.pnlRiwayatCard.Size = New System.Drawing.Size(1296, 224)
        '
        'lblRiwayatHeader
        '
        Me.lblRiwayatHeader.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblRiwayatHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblRiwayatHeader.Location = New System.Drawing.Point(16, 12)
        Me.lblRiwayatHeader.Name = "lblRiwayatHeader"
        Me.lblRiwayatHeader.Size = New System.Drawing.Size(440, 26)
        Me.lblRiwayatHeader.Text = "Riwayat Mutasi Stok Obat (Masuk / Keluar / Penyesuaian)"
        '
        'dgvRiwayat
        '
        Me.dgvRiwayat.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRiwayat.Location = New System.Drawing.Point(16, 46)
        Me.dgvRiwayat.Name = "dgvRiwayat"
        Me.dgvRiwayat.Size = New System.Drawing.Size(1264, 164)
        '
        'errProvider
        '
        Me.errProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errProvider.ContainerControl = Me
        '
        'FormStokObat
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 251)
        Me.ClientSize = New System.Drawing.Size(1360, 760)
        Me.Controls.Add(Me.tabFarmasi)
        Me.Controls.Add(Me.pnlKpi4)
        Me.Controls.Add(Me.pnlKpi3)
        Me.Controls.Add(Me.pnlKpi2)
        Me.Controls.Add(Me.pnlKpi1)
        Me.Controls.Add(Me.pnlTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.MinimumSize = New System.Drawing.Size(1180, 680)
        Me.Name = "FormStokObat"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Stok Obat & Farmasi — Klinik Sehat Sentosa"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlKpi1.ResumeLayout(False)
        Me.pnlKpi2.ResumeLayout(False)
        Me.pnlKpi3.ResumeLayout(False)
        Me.pnlKpi4.ResumeLayout(False)
        Me.tabFarmasi.ResumeLayout(False)
        Me.tabStok.ResumeLayout(False)
        Me.pnlFormCard.ResumeLayout(False)
        Me.pnlFormCard.PerformLayout()
        CType(Me.numQtyMutasi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numHarga, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numStokMin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numStok, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridCard.ResumeLayout(False)
        Me.pnlGridCard.PerformLayout()
        CType(Me.dgvObat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabResepRiwayat.ResumeLayout(False)
        Me.pnlResepCard.ResumeLayout(False)
        CType(Me.dgvResep, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numQtySerah, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRiwayatCard.ResumeLayout(False)
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblAccessBadge As System.Windows.Forms.Label
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlKpi1 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiJenis As System.Windows.Forms.Label
    Friend WithEvents lblKpi1Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi1Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi2 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiUnit As System.Windows.Forms.Label
    Friend WithEvents lblKpi2Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi2Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi3 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiMenipis As System.Windows.Forms.Label
    Friend WithEvents lblKpi3Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi3Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi4 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiResep As System.Windows.Forms.Label
    Friend WithEvents lblKpi4Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi4Bar As System.Windows.Forms.Panel
    Friend WithEvents tabFarmasi As System.Windows.Forms.TabControl
    Friend WithEvents tabStok As System.Windows.Forms.TabPage
    Friend WithEvents pnlFormCard As System.Windows.Forms.Panel
    Friend WithEvents btnProsesMutasi As System.Windows.Forms.Button
    Friend WithEvents txtKetMutasi As System.Windows.Forms.TextBox
    Friend WithEvents numQtyMutasi As System.Windows.Forms.NumericUpDown
    Friend WithEvents cboJenisMutasi As System.Windows.Forms.ComboBox
    Friend WithEvents lblMutasiTitle As System.Windows.Forms.Label
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnBaru As System.Windows.Forms.Button
    Friend WithEvents chkAktif As System.Windows.Forms.CheckBox
    Friend WithEvents txtKeterangan As System.Windows.Forms.TextBox
    Friend WithEvents lblKeterangan As System.Windows.Forms.Label
    Friend WithEvents txtLokasiRak As System.Windows.Forms.TextBox
    Friend WithEvents lblLokasiRak As System.Windows.Forms.Label
    Friend WithEvents dtpKedaluwarsa As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblKedaluwarsa As System.Windows.Forms.Label
    Friend WithEvents numHarga As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblHarga As System.Windows.Forms.Label
    Friend WithEvents numStokMin As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblStokMin As System.Windows.Forms.Label
    Friend WithEvents numStok As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblStok As System.Windows.Forms.Label
    Friend WithEvents cboSatuan As System.Windows.Forms.ComboBox
    Friend WithEvents lblSatuan As System.Windows.Forms.Label
    Friend WithEvents cboKategori As System.Windows.Forms.ComboBox
    Friend WithEvents lblKategori As System.Windows.Forms.Label
    Friend WithEvents txtNamaObat As System.Windows.Forms.TextBox
    Friend WithEvents lblNamaObat As System.Windows.Forms.Label
    Friend WithEvents txtKodeObat As System.Windows.Forms.TextBox
    Friend WithEvents lblKodeObat As System.Windows.Forms.Label
    Friend WithEvents lblFormHeader As System.Windows.Forms.Label
    Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
    Friend WithEvents dgvObat As System.Windows.Forms.DataGridView
    Friend WithEvents btnPdfObat As System.Windows.Forms.Button
    Friend WithEvents btnCsvObat As System.Windows.Forms.Button
    Friend WithEvents btnLihatObat As System.Windows.Forms.Button
    Friend WithEvents cboFilterStatus As System.Windows.Forms.ComboBox
    Friend WithEvents cboFilterKategori As System.Windows.Forms.ComboBox
    Friend WithEvents txtCariObat As System.Windows.Forms.TextBox
    Friend WithEvents lblCariObat As System.Windows.Forms.Label
    Friend WithEvents tabResepRiwayat As System.Windows.Forms.TabPage
    Friend WithEvents pnlResepCard As System.Windows.Forms.Panel
    Friend WithEvents dgvResep As System.Windows.Forms.DataGridView
    Friend WithEvents btnRefreshResep As System.Windows.Forms.Button
    Friend WithEvents btnLihatResep As System.Windows.Forms.Button
    Friend WithEvents btnSerahkanResep As System.Windows.Forms.Button
    Friend WithEvents numQtySerah As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblQtySerah As System.Windows.Forms.Label
    Friend WithEvents cboObatSerah As System.Windows.Forms.ComboBox
    Friend WithEvents lblObatSerah As System.Windows.Forms.Label
    Friend WithEvents lblResepHeader As System.Windows.Forms.Label
    Friend WithEvents pnlRiwayatCard As System.Windows.Forms.Panel
    Friend WithEvents dgvRiwayat As System.Windows.Forms.DataGridView
    Friend WithEvents lblRiwayatHeader As System.Windows.Forms.Label
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
End Class
