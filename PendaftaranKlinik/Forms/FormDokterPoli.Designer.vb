<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDokterPoli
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
        Me.tabControl = New System.Windows.Forms.TabControl()
        Me.tabPoli = New System.Windows.Forms.TabPage()
        Me.pnlPoliGrid = New System.Windows.Forms.Panel()
        Me.dgvPoli = New System.Windows.Forms.DataGridView()
        Me.btnLihatPoli = New System.Windows.Forms.Button()
        Me.txtCariPoli = New System.Windows.Forms.TextBox()
        Me.lblCariPoli = New System.Windows.Forms.Label()
        Me.pnlPoliForm = New System.Windows.Forms.Panel()
        Me.btnHapusPoli = New System.Windows.Forms.Button()
        Me.btnUbahPoli = New System.Windows.Forms.Button()
        Me.btnSimpanPoli = New System.Windows.Forms.Button()
        Me.btnBaruPoli = New System.Windows.Forms.Button()
        Me.chkPoliAktif = New System.Windows.Forms.CheckBox()
        Me.txtKetPoli = New System.Windows.Forms.TextBox()
        Me.lblKetPoli = New System.Windows.Forms.Label()
        Me.numTarifPoli = New System.Windows.Forms.NumericUpDown()
        Me.lblTarifPoli = New System.Windows.Forms.Label()
        Me.txtNamaPoli = New System.Windows.Forms.TextBox()
        Me.lblNamaPoli = New System.Windows.Forms.Label()
        Me.txtKodePoli = New System.Windows.Forms.TextBox()
        Me.lblKodePoli = New System.Windows.Forms.Label()
        Me.lblPoliFormHeader = New System.Windows.Forms.Label()
        Me.tabDokter = New System.Windows.Forms.TabPage()
        Me.pnlDokGrid = New System.Windows.Forms.Panel()
        Me.dgvDokter = New System.Windows.Forms.DataGridView()
        Me.btnLihatDok = New System.Windows.Forms.Button()
        Me.cboFilterPoli = New System.Windows.Forms.ComboBox()
        Me.lblFilterPoli = New System.Windows.Forms.Label()
        Me.txtCariDokter = New System.Windows.Forms.TextBox()
        Me.lblCariDok = New System.Windows.Forms.Label()
        Me.pnlDokForm = New System.Windows.Forms.Panel()
        Me.btnHapusDok = New System.Windows.Forms.Button()
        Me.btnUbahDok = New System.Windows.Forms.Button()
        Me.btnSimpanDok = New System.Windows.Forms.Button()
        Me.btnBaruDok = New System.Windows.Forms.Button()
        Me.chkDokterAktif = New System.Windows.Forms.CheckBox()
        Me.txtHpDokter = New System.Windows.Forms.TextBox()
        Me.lblHpDok = New System.Windows.Forms.Label()
        Me.txtJadwal = New System.Windows.Forms.TextBox()
        Me.lblJadwal = New System.Windows.Forms.Label()
        Me.cboPoliDokter = New System.Windows.Forms.ComboBox()
        Me.lblPoliDok = New System.Windows.Forms.Label()
        Me.txtSpesialis = New System.Windows.Forms.TextBox()
        Me.lblSpesialis = New System.Windows.Forms.Label()
        Me.txtNamaDokter = New System.Windows.Forms.TextBox()
        Me.lblNamaDok = New System.Windows.Forms.Label()
        Me.txtKodeDokter = New System.Windows.Forms.TextBox()
        Me.lblKodeDok = New System.Windows.Forms.Label()
        Me.lblDokFormHeader = New System.Windows.Forms.Label()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlTop.SuspendLayout()
        Me.tabControl.SuspendLayout()
        Me.tabPoli.SuspendLayout()
        Me.pnlPoliGrid.SuspendLayout()
        CType(Me.dgvPoli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPoliForm.SuspendLayout()
        CType(Me.numTarifPoli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabDokter.SuspendLayout()
        Me.pnlDokGrid.SuspendLayout()
        CType(Me.dgvDokter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDokForm.SuspendLayout()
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
        Me.pnlTop.Size = New System.Drawing.Size(1300, 68)
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.5!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTitle.Location = New System.Drawing.Point(24, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(560, 36)
        Me.lblTitle.Text = "Master Data Poliklinik & Dokter"
        Me.lblTitle.UseMnemonic = False
        '
        'tabControl
        '
        Me.tabControl.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tabControl.Controls.Add(Me.tabPoli)
        Me.tabControl.Controls.Add(Me.tabDokter)
        Me.tabControl.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.tabControl.Location = New System.Drawing.Point(18, 84)
        Me.tabControl.Name = "tabControl"
        Me.tabControl.Padding = New System.Drawing.Point(18, 10)
        Me.tabControl.Size = New System.Drawing.Size(1264, 618)
        '
        'tabPoli
        '
        Me.tabPoli.BackColor = System.Drawing.Color.FromArgb(245, 247, 251)
        Me.tabPoli.Controls.Add(Me.pnlPoliGrid)
        Me.tabPoli.Controls.Add(Me.pnlPoliForm)
        Me.tabPoli.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tabPoli.Name = "tabPoli"
        Me.tabPoli.Text = "Data Poliklinik"
        '
        'pnlPoliForm
        '
        Me.pnlPoliForm.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pnlPoliForm.BackColor = System.Drawing.Color.White
        Me.pnlPoliForm.Controls.Add(Me.btnHapusPoli)
        Me.pnlPoliForm.Controls.Add(Me.btnUbahPoli)
        Me.pnlPoliForm.Controls.Add(Me.btnSimpanPoli)
        Me.pnlPoliForm.Controls.Add(Me.btnBaruPoli)
        Me.pnlPoliForm.Controls.Add(Me.chkPoliAktif)
        Me.pnlPoliForm.Controls.Add(Me.txtKetPoli)
        Me.pnlPoliForm.Controls.Add(Me.lblKetPoli)
        Me.pnlPoliForm.Controls.Add(Me.numTarifPoli)
        Me.pnlPoliForm.Controls.Add(Me.lblTarifPoli)
        Me.pnlPoliForm.Controls.Add(Me.txtNamaPoli)
        Me.pnlPoliForm.Controls.Add(Me.lblNamaPoli)
        Me.pnlPoliForm.Controls.Add(Me.txtKodePoli)
        Me.pnlPoliForm.Controls.Add(Me.lblKodePoli)
        Me.pnlPoliForm.Controls.Add(Me.lblPoliFormHeader)
        Me.pnlPoliForm.Location = New System.Drawing.Point(14, 14)
        Me.pnlPoliForm.Name = "pnlPoliForm"
        Me.pnlPoliForm.Size = New System.Drawing.Size(446, 548)
        '
        'lblPoliFormHeader
        '
        Me.lblPoliFormHeader.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPoliFormHeader.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblPoliFormHeader.Location = New System.Drawing.Point(20, 18)
        Me.lblPoliFormHeader.Name = "lblPoliFormHeader"
        Me.lblPoliFormHeader.Size = New System.Drawing.Size(320, 28)
        Me.lblPoliFormHeader.Text = "Formulir Poliklinik"
        '
        'lblKodePoli
        '
        Me.lblKodePoli.Location = New System.Drawing.Point(20, 66)
        Me.lblKodePoli.Name = "lblKodePoli"
        Me.lblKodePoli.Size = New System.Drawing.Size(140, 26)
        Me.lblKodePoli.Text = "Kode Poli *"
        '
        'txtKodePoli
        '
        Me.txtKodePoli.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtKodePoli.Location = New System.Drawing.Point(168, 62)
        Me.txtKodePoli.MaxLength = 6
        Me.txtKodePoli.Name = "txtKodePoli"
        Me.txtKodePoli.Size = New System.Drawing.Size(254, 27)
        '
        'lblNamaPoli
        '
        Me.lblNamaPoli.Location = New System.Drawing.Point(20, 112)
        Me.lblNamaPoli.Name = "lblNamaPoli"
        Me.lblNamaPoli.Size = New System.Drawing.Size(140, 26)
        Me.lblNamaPoli.Text = "Nama Poli *"
        '
        'txtNamaPoli
        '
        Me.txtNamaPoli.Location = New System.Drawing.Point(168, 108)
        Me.txtNamaPoli.Name = "txtNamaPoli"
        Me.txtNamaPoli.Size = New System.Drawing.Size(254, 27)
        '
        'lblTarifPoli
        '
        Me.lblTarifPoli.Location = New System.Drawing.Point(20, 158)
        Me.lblTarifPoli.Name = "lblTarifPoli"
        Me.lblTarifPoli.Size = New System.Drawing.Size(140, 26)
        Me.lblTarifPoli.Text = "Tarif Daftar (Rp)"
        '
        'numTarifPoli
        '
        Me.numTarifPoli.Increment = New Decimal(New Integer() {5000, 0, 0, 0})
        Me.numTarifPoli.Location = New System.Drawing.Point(168, 154)
        Me.numTarifPoli.Maximum = New Decimal(New Integer() {5000000, 0, 0, 0})
        Me.numTarifPoli.Name = "numTarifPoli"
        Me.numTarifPoli.Size = New System.Drawing.Size(254, 27)
        Me.numTarifPoli.ThousandsSeparator = True
        Me.numTarifPoli.Value = New Decimal(New Integer() {50000, 0, 0, 0})
        '
        'lblKetPoli
        '
        Me.lblKetPoli.Location = New System.Drawing.Point(20, 204)
        Me.lblKetPoli.Name = "lblKetPoli"
        Me.lblKetPoli.Size = New System.Drawing.Size(140, 26)
        Me.lblKetPoli.Text = "Keterangan"
        '
        'txtKetPoli
        '
        Me.txtKetPoli.Location = New System.Drawing.Point(168, 200)
        Me.txtKetPoli.Multiline = True
        Me.txtKetPoli.Name = "txtKetPoli"
        Me.txtKetPoli.Size = New System.Drawing.Size(254, 86)
        '
        'chkPoliAktif
        '
        Me.chkPoliAktif.AutoSize = True
        Me.chkPoliAktif.Checked = True
        Me.chkPoliAktif.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkPoliAktif.Location = New System.Drawing.Point(168, 304)
        Me.chkPoliAktif.Name = "chkPoliAktif"
        Me.chkPoliAktif.Text = "Poliklinik Aktif Beroperasi"
        Me.chkPoliAktif.UseVisualStyleBackColor = True
        '
        'btnBaruPoli
        '
        Me.btnBaruPoli.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnBaruPoli.Location = New System.Drawing.Point(20, 488)
        Me.btnBaruPoli.Name = "btnBaruPoli"
        Me.btnBaruPoli.Size = New System.Drawing.Size(94, 40)
        Me.btnBaruPoli.Text = "Baru"
        '
        'btnSimpanPoli
        '
        Me.btnSimpanPoli.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSimpanPoli.Location = New System.Drawing.Point(122, 488)
        Me.btnSimpanPoli.Name = "btnSimpanPoli"
        Me.btnSimpanPoli.Size = New System.Drawing.Size(98, 40)
        Me.btnSimpanPoli.Text = "Simpan"
        '
        'btnUbahPoli
        '
        Me.btnUbahPoli.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUbahPoli.Location = New System.Drawing.Point(228, 488)
        Me.btnUbahPoli.Name = "btnUbahPoli"
        Me.btnUbahPoli.Size = New System.Drawing.Size(94, 40)
        Me.btnUbahPoli.Text = "Ubah"
        '
        'btnHapusPoli
        '
        Me.btnHapusPoli.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnHapusPoli.Location = New System.Drawing.Point(330, 488)
        Me.btnHapusPoli.Name = "btnHapusPoli"
        Me.btnHapusPoli.Size = New System.Drawing.Size(94, 40)
        Me.btnHapusPoli.Text = "Hapus"
        '
        'pnlPoliGrid
        '
        Me.pnlPoliGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPoliGrid.BackColor = System.Drawing.Color.White
        Me.pnlPoliGrid.Controls.Add(Me.dgvPoli)
        Me.pnlPoliGrid.Controls.Add(Me.btnLihatPoli)
        Me.pnlPoliGrid.Controls.Add(Me.txtCariPoli)
        Me.pnlPoliGrid.Controls.Add(Me.lblCariPoli)
        Me.pnlPoliGrid.Location = New System.Drawing.Point(476, 14)
        Me.pnlPoliGrid.Name = "pnlPoliGrid"
        Me.pnlPoliGrid.Size = New System.Drawing.Size(766, 548)
        '
        'lblCariPoli
        '
        Me.lblCariPoli.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblCariPoli.Location = New System.Drawing.Point(18, 22)
        Me.lblCariPoli.Name = "lblCariPoli"
        Me.lblCariPoli.Size = New System.Drawing.Size(118, 24)
        Me.lblCariPoli.Text = "Cari Poliklinik:"
        '
        'txtCariPoli
        '
        Me.txtCariPoli.Location = New System.Drawing.Point(142, 18)
        Me.txtCariPoli.Name = "txtCariPoli"
        Me.txtCariPoli.PlaceholderText = "Kode atau nama poliklinik..."
        Me.txtCariPoli.Size = New System.Drawing.Size(270, 27)
        '
        'btnLihatPoli
        '
        Me.btnLihatPoli.Location = New System.Drawing.Point(426, 14)
        Me.btnLihatPoli.Name = "btnLihatPoli"
        Me.btnLihatPoli.Size = New System.Drawing.Size(124, 38)
        Me.btnLihatPoli.Text = "Lihat Detail"
        '
        'dgvPoli
        '
        Me.dgvPoli.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPoli.Location = New System.Drawing.Point(18, 66)
        Me.dgvPoli.Name = "dgvPoli"
        Me.dgvPoli.Size = New System.Drawing.Size(730, 464)
        '
        'tabDokter
        '
        Me.tabDokter.BackColor = System.Drawing.Color.FromArgb(245, 247, 251)
        Me.tabDokter.Controls.Add(Me.pnlDokGrid)
        Me.tabDokter.Controls.Add(Me.pnlDokForm)
        Me.tabDokter.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.tabDokter.Name = "tabDokter"
        Me.tabDokter.Text = "Data Dokter & Jadwal"
        '
        'pnlDokForm
        '
        Me.pnlDokForm.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pnlDokForm.BackColor = System.Drawing.Color.White
        Me.pnlDokForm.Controls.Add(Me.btnHapusDok)
        Me.pnlDokForm.Controls.Add(Me.btnUbahDok)
        Me.pnlDokForm.Controls.Add(Me.btnSimpanDok)
        Me.pnlDokForm.Controls.Add(Me.btnBaruDok)
        Me.pnlDokForm.Controls.Add(Me.chkDokterAktif)
        Me.pnlDokForm.Controls.Add(Me.txtHpDokter)
        Me.pnlDokForm.Controls.Add(Me.lblHpDok)
        Me.pnlDokForm.Controls.Add(Me.txtJadwal)
        Me.pnlDokForm.Controls.Add(Me.lblJadwal)
        Me.pnlDokForm.Controls.Add(Me.cboPoliDokter)
        Me.pnlDokForm.Controls.Add(Me.lblPoliDok)
        Me.pnlDokForm.Controls.Add(Me.txtSpesialis)
        Me.pnlDokForm.Controls.Add(Me.lblSpesialis)
        Me.pnlDokForm.Controls.Add(Me.txtNamaDokter)
        Me.pnlDokForm.Controls.Add(Me.lblNamaDok)
        Me.pnlDokForm.Controls.Add(Me.txtKodeDokter)
        Me.pnlDokForm.Controls.Add(Me.lblKodeDok)
        Me.pnlDokForm.Controls.Add(Me.lblDokFormHeader)
        Me.pnlDokForm.Location = New System.Drawing.Point(14, 14)
        Me.pnlDokForm.Name = "pnlDokForm"
        Me.pnlDokForm.Size = New System.Drawing.Size(446, 548)
        '
        'lblDokFormHeader
        '
        Me.lblDokFormHeader.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblDokFormHeader.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110)
        Me.lblDokFormHeader.Location = New System.Drawing.Point(20, 18)
        Me.lblDokFormHeader.Name = "lblDokFormHeader"
        Me.lblDokFormHeader.Size = New System.Drawing.Size(320, 28)
        Me.lblDokFormHeader.Text = "Formulir Data Dokter"
        '
        'lblKodeDok
        '
        Me.lblKodeDok.Location = New System.Drawing.Point(20, 66)
        Me.lblKodeDok.Name = "lblKodeDok"
        Me.lblKodeDok.Size = New System.Drawing.Size(140, 26)
        Me.lblKodeDok.Text = "Kode Dokter *"
        '
        'txtKodeDokter
        '
        Me.txtKodeDokter.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtKodeDokter.Location = New System.Drawing.Point(168, 62)
        Me.txtKodeDokter.Name = "txtKodeDokter"
        Me.txtKodeDokter.Size = New System.Drawing.Size(254, 27)
        '
        'lblNamaDok
        '
        Me.lblNamaDok.Location = New System.Drawing.Point(20, 112)
        Me.lblNamaDok.Name = "lblNamaDok"
        Me.lblNamaDok.Size = New System.Drawing.Size(140, 26)
        Me.lblNamaDok.Text = "Nama Dokter *"
        '
        'txtNamaDokter
        '
        Me.txtNamaDokter.Location = New System.Drawing.Point(168, 108)
        Me.txtNamaDokter.Name = "txtNamaDokter"
        Me.txtNamaDokter.Size = New System.Drawing.Size(254, 27)
        '
        'lblSpesialis
        '
        Me.lblSpesialis.Location = New System.Drawing.Point(20, 158)
        Me.lblSpesialis.Name = "lblSpesialis"
        Me.lblSpesialis.Size = New System.Drawing.Size(140, 26)
        Me.lblSpesialis.Text = "Spesialisasi *"
        '
        'txtSpesialis
        '
        Me.txtSpesialis.Location = New System.Drawing.Point(168, 154)
        Me.txtSpesialis.Name = "txtSpesialis"
        Me.txtSpesialis.Size = New System.Drawing.Size(254, 27)
        '
        'lblPoliDok
        '
        Me.lblPoliDok.Location = New System.Drawing.Point(20, 204)
        Me.lblPoliDok.Name = "lblPoliDok"
        Me.lblPoliDok.Size = New System.Drawing.Size(140, 26)
        Me.lblPoliDok.Text = "Poliklinik *"
        '
        'cboPoliDokter
        '
        Me.cboPoliDokter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPoliDokter.Location = New System.Drawing.Point(168, 200)
        Me.cboPoliDokter.Name = "cboPoliDokter"
        Me.cboPoliDokter.Size = New System.Drawing.Size(254, 28)
        '
        'lblJadwal
        '
        Me.lblJadwal.Location = New System.Drawing.Point(20, 250)
        Me.lblJadwal.Name = "lblJadwal"
        Me.lblJadwal.Size = New System.Drawing.Size(140, 26)
        Me.lblJadwal.Text = "Jadwal Praktik *"
        '
        'txtJadwal
        '
        Me.txtJadwal.Location = New System.Drawing.Point(168, 246)
        Me.txtJadwal.Name = "txtJadwal"
        Me.txtJadwal.PlaceholderText = "Senin - Jumat, 08:00 - 14:00"
        Me.txtJadwal.Size = New System.Drawing.Size(254, 27)
        '
        'lblHpDok
        '
        Me.lblHpDok.Location = New System.Drawing.Point(20, 296)
        Me.lblHpDok.Name = "lblHpDok"
        Me.lblHpDok.Size = New System.Drawing.Size(140, 26)
        Me.lblHpDok.Text = "No. Telepon/HP"
        '
        'txtHpDokter
        '
        Me.txtHpDokter.Location = New System.Drawing.Point(168, 292)
        Me.txtHpDokter.MaxLength = 16
        Me.txtHpDokter.Name = "txtHpDokter"
        Me.txtHpDokter.Size = New System.Drawing.Size(254, 27)
        '
        'chkDokterAktif
        '
        Me.chkDokterAktif.AutoSize = True
        Me.chkDokterAktif.Checked = True
        Me.chkDokterAktif.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkDokterAktif.Location = New System.Drawing.Point(168, 342)
        Me.chkDokterAktif.Name = "chkDokterAktif"
        Me.chkDokterAktif.Text = "Dokter Aktif Praktik"
        Me.chkDokterAktif.UseVisualStyleBackColor = True
        '
        'btnBaruDok
        '
        Me.btnBaruDok.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnBaruDok.Location = New System.Drawing.Point(20, 488)
        Me.btnBaruDok.Name = "btnBaruDok"
        Me.btnBaruDok.Size = New System.Drawing.Size(94, 40)
        Me.btnBaruDok.Text = "Baru"
        '
        'btnSimpanDok
        '
        Me.btnSimpanDok.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSimpanDok.Location = New System.Drawing.Point(122, 488)
        Me.btnSimpanDok.Name = "btnSimpanDok"
        Me.btnSimpanDok.Size = New System.Drawing.Size(98, 40)
        Me.btnSimpanDok.Text = "Simpan"
        '
        'btnUbahDok
        '
        Me.btnUbahDok.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUbahDok.Location = New System.Drawing.Point(228, 488)
        Me.btnUbahDok.Name = "btnUbahDok"
        Me.btnUbahDok.Size = New System.Drawing.Size(94, 40)
        Me.btnUbahDok.Text = "Ubah"
        '
        'btnHapusDok
        '
        Me.btnHapusDok.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnHapusDok.Location = New System.Drawing.Point(330, 488)
        Me.btnHapusDok.Name = "btnHapusDok"
        Me.btnHapusDok.Size = New System.Drawing.Size(94, 40)
        Me.btnHapusDok.Text = "Hapus"
        '
        'pnlDokGrid
        '
        Me.pnlDokGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlDokGrid.BackColor = System.Drawing.Color.White
        Me.pnlDokGrid.Controls.Add(Me.dgvDokter)
        Me.pnlDokGrid.Controls.Add(Me.btnLihatDok)
        Me.pnlDokGrid.Controls.Add(Me.cboFilterPoli)
        Me.pnlDokGrid.Controls.Add(Me.lblFilterPoli)
        Me.pnlDokGrid.Controls.Add(Me.txtCariDokter)
        Me.pnlDokGrid.Controls.Add(Me.lblCariDok)
        Me.pnlDokGrid.Location = New System.Drawing.Point(476, 14)
        Me.pnlDokGrid.Name = "pnlDokGrid"
        Me.pnlDokGrid.Size = New System.Drawing.Size(766, 548)
        '
        'lblCariDok
        '
        Me.lblCariDok.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblCariDok.Location = New System.Drawing.Point(18, 22)
        Me.lblCariDok.Name = "lblCariDok"
        Me.lblCariDok.Size = New System.Drawing.Size(96, 24)
        Me.lblCariDok.Text = "Cari Dokter:"
        '
        'txtCariDokter
        '
        Me.txtCariDokter.Location = New System.Drawing.Point(120, 18)
        Me.txtCariDokter.Name = "txtCariDokter"
        Me.txtCariDokter.PlaceholderText = "Nama / kode / spesialis..."
        Me.txtCariDokter.Size = New System.Drawing.Size(210, 27)
        '
        'lblFilterPoli
        '
        Me.lblFilterPoli.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblFilterPoli.Location = New System.Drawing.Point(344, 22)
        Me.lblFilterPoli.Name = "lblFilterPoli"
        Me.lblFilterPoli.Size = New System.Drawing.Size(80, 24)
        Me.lblFilterPoli.Text = "Poliklinik:"
        '
        'cboFilterPoli
        '
        Me.cboFilterPoli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterPoli.Location = New System.Drawing.Point(428, 18)
        Me.cboFilterPoli.Name = "cboFilterPoli"
        Me.cboFilterPoli.Size = New System.Drawing.Size(184, 28)
        '
        'btnLihatDok
        '
        Me.btnLihatDok.Location = New System.Drawing.Point(624, 14)
        Me.btnLihatDok.Name = "btnLihatDok"
        Me.btnLihatDok.Size = New System.Drawing.Size(124, 38)
        Me.btnLihatDok.Text = "Lihat Detail"
        '
        'dgvDokter
        '
        Me.dgvDokter.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDokter.Location = New System.Drawing.Point(18, 66)
        Me.dgvDokter.Name = "dgvDokter"
        Me.dgvDokter.Size = New System.Drawing.Size(730, 464)
        '
        'errProvider
        '
        Me.errProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errProvider.ContainerControl = Me
        '
        'FormDokterPoli
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(245, 247, 251)
        Me.ClientSize = New System.Drawing.Size(1300, 720)
        Me.Controls.Add(Me.tabControl)
        Me.Controls.Add(Me.pnlTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.MinimumSize = New System.Drawing.Size(1140, 640)
        Me.Name = "FormDokterPoli"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Master Data Poliklinik & Dokter — Klinik Sehat Sentosa"
        Me.pnlTop.ResumeLayout(False)
        Me.tabControl.ResumeLayout(False)
        Me.tabPoli.ResumeLayout(False)
        Me.pnlPoliGrid.ResumeLayout(False)
        Me.pnlPoliGrid.PerformLayout()
        CType(Me.dgvPoli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPoliForm.ResumeLayout(False)
        Me.pnlPoliForm.PerformLayout()
        CType(Me.numTarifPoli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabDokter.ResumeLayout(False)
        Me.pnlDokGrid.ResumeLayout(False)
        Me.pnlDokGrid.PerformLayout()
        CType(Me.dgvDokter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDokForm.ResumeLayout(False)
        Me.pnlDokForm.PerformLayout()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents tabControl As System.Windows.Forms.TabControl
    Friend WithEvents tabPoli As System.Windows.Forms.TabPage
    Friend WithEvents pnlPoliGrid As System.Windows.Forms.Panel
    Friend WithEvents dgvPoli As System.Windows.Forms.DataGridView
    Friend WithEvents btnLihatPoli As System.Windows.Forms.Button
    Friend WithEvents txtCariPoli As System.Windows.Forms.TextBox
    Friend WithEvents lblCariPoli As System.Windows.Forms.Label
    Friend WithEvents pnlPoliForm As System.Windows.Forms.Panel
    Friend WithEvents btnHapusPoli As System.Windows.Forms.Button
    Friend WithEvents btnUbahPoli As System.Windows.Forms.Button
    Friend WithEvents btnSimpanPoli As System.Windows.Forms.Button
    Friend WithEvents btnBaruPoli As System.Windows.Forms.Button
    Friend WithEvents chkPoliAktif As System.Windows.Forms.CheckBox
    Friend WithEvents txtKetPoli As System.Windows.Forms.TextBox
    Friend WithEvents lblKetPoli As System.Windows.Forms.Label
    Friend WithEvents numTarifPoli As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblTarifPoli As System.Windows.Forms.Label
    Friend WithEvents txtNamaPoli As System.Windows.Forms.TextBox
    Friend WithEvents lblNamaPoli As System.Windows.Forms.Label
    Friend WithEvents txtKodePoli As System.Windows.Forms.TextBox
    Friend WithEvents lblKodePoli As System.Windows.Forms.Label
    Friend WithEvents lblPoliFormHeader As System.Windows.Forms.Label
    Friend WithEvents tabDokter As System.Windows.Forms.TabPage
    Friend WithEvents pnlDokGrid As System.Windows.Forms.Panel
    Friend WithEvents dgvDokter As System.Windows.Forms.DataGridView
    Friend WithEvents btnLihatDok As System.Windows.Forms.Button
    Friend WithEvents cboFilterPoli As System.Windows.Forms.ComboBox
    Friend WithEvents lblFilterPoli As System.Windows.Forms.Label
    Friend WithEvents txtCariDokter As System.Windows.Forms.TextBox
    Friend WithEvents lblCariDok As System.Windows.Forms.Label
    Friend WithEvents pnlDokForm As System.Windows.Forms.Panel
    Friend WithEvents btnHapusDok As System.Windows.Forms.Button
    Friend WithEvents btnUbahDok As System.Windows.Forms.Button
    Friend WithEvents btnSimpanDok As System.Windows.Forms.Button
    Friend WithEvents btnBaruDok As System.Windows.Forms.Button
    Friend WithEvents chkDokterAktif As System.Windows.Forms.CheckBox
    Friend WithEvents txtHpDokter As System.Windows.Forms.TextBox
    Friend WithEvents lblHpDok As System.Windows.Forms.Label
    Friend WithEvents txtJadwal As System.Windows.Forms.TextBox
    Friend WithEvents lblJadwal As System.Windows.Forms.Label
    Friend WithEvents cboPoliDokter As System.Windows.Forms.ComboBox
    Friend WithEvents lblPoliDok As System.Windows.Forms.Label
    Friend WithEvents txtSpesialis As System.Windows.Forms.TextBox
    Friend WithEvents lblSpesialis As System.Windows.Forms.Label
    Friend WithEvents txtNamaDokter As System.Windows.Forms.TextBox
    Friend WithEvents lblNamaDok As System.Windows.Forms.Label
    Friend WithEvents txtKodeDokter As System.Windows.Forms.TextBox
    Friend WithEvents lblKodeDok As System.Windows.Forms.Label
    Friend WithEvents lblDokFormHeader As System.Windows.Forms.Label
    Friend WithEvents errProvider As System.Windows.Forms.ErrorProvider
End Class
