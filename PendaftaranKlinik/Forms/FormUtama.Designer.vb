<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormUtama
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
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnMenuUser = New System.Windows.Forms.Button()
        Me.btnMenuLaporan = New System.Windows.Forms.Button()
        Me.btnMenuDokterPoli = New System.Windows.Forms.Button()
        Me.btnMenuStokObat = New System.Windows.Forms.Button()
        Me.btnMenuRekamMedis = New System.Windows.Forms.Button()
        Me.btnMenuPasien = New System.Windows.Forms.Button()
        Me.btnMenuPendaftaran = New System.Windows.Forms.Button()
        Me.btnMenuDashboard = New System.Windows.Forms.Button()
        Me.pnlBrand = New System.Windows.Forms.Panel()
        Me.lblBrandSub = New System.Windows.Forms.Label()
        Me.lblBrandTitle = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.btnQuickDaftar = New System.Windows.Forms.Button()
        Me.lblClock = New System.Windows.Forms.Label()
        Me.lblUserInfo = New System.Windows.Forms.Label()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlKpi1 = New System.Windows.Forms.Panel()
        Me.lblKpi1Sub = New System.Windows.Forms.Label()
        Me.lblKpiPasien = New System.Windows.Forms.Label()
        Me.lblKpi1Title = New System.Windows.Forms.Label()
        Me.pnlKpi1Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi2 = New System.Windows.Forms.Panel()
        Me.lblKpi2Sub = New System.Windows.Forms.Label()
        Me.lblKpiKunjungan = New System.Windows.Forms.Label()
        Me.lblKpi2Title = New System.Windows.Forms.Label()
        Me.pnlKpi2Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi3 = New System.Windows.Forms.Panel()
        Me.lblKpi3Sub = New System.Windows.Forms.Label()
        Me.lblKpiAntrean = New System.Windows.Forms.Label()
        Me.lblKpi3Title = New System.Windows.Forms.Label()
        Me.pnlKpi3Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi4 = New System.Windows.Forms.Panel()
        Me.lblKpi4Sub = New System.Windows.Forms.Label()
        Me.lblKpiPendapatan = New System.Windows.Forms.Label()
        Me.lblKpi4Title = New System.Windows.Forms.Label()
        Me.pnlKpi4Bar = New System.Windows.Forms.Panel()
        Me.pnlQueueCard = New System.Windows.Forms.Panel()
        Me.dgvAntreanHariIni = New System.Windows.Forms.DataGridView()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnBukaRm = New System.Windows.Forms.Button()
        Me.btnPeriksa = New System.Windows.Forms.Button()
        Me.btnPanggil = New System.Windows.Forms.Button()
        Me.btnLihatAntrean = New System.Windows.Forms.Button()
        Me.lblQueueTitle = New System.Windows.Forms.Label()
        Me.pnlPoliCard = New System.Windows.Forms.Panel()
        Me.dgvRekapPoli = New System.Windows.Forms.DataGridView()
        Me.lblPoliTitle = New System.Windows.Forms.Label()
        Me.clockTimer = New System.Windows.Forms.Timer(Me.components)
        Me.pnlSidebar.SuspendLayout()
        Me.pnlBrand.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        Me.pnlKpi1.SuspendLayout()
        Me.pnlKpi2.SuspendLayout()
        Me.pnlKpi3.SuspendLayout()
        Me.pnlKpi4.SuspendLayout()
        Me.pnlQueueCard.SuspendLayout()
        CType(Me.dgvAntreanHariIni, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPoliCard.SuspendLayout()
        CType(Me.dgvRekapPoli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.pnlSidebar.Controls.Add(Me.btnExit)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnMenuUser)
        Me.pnlSidebar.Controls.Add(Me.btnMenuLaporan)
        Me.pnlSidebar.Controls.Add(Me.btnMenuDokterPoli)
        Me.pnlSidebar.Controls.Add(Me.btnMenuStokObat)
        Me.pnlSidebar.Controls.Add(Me.btnMenuRekamMedis)
        Me.pnlSidebar.Controls.Add(Me.btnMenuPasien)
        Me.pnlSidebar.Controls.Add(Me.btnMenuPendaftaran)
        Me.pnlSidebar.Controls.Add(Me.btnMenuDashboard)
        Me.pnlSidebar.Controls.Add(Me.pnlBrand)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(268, 780)
        '
        'pnlBrand
        '
        Me.pnlBrand.BackColor = System.Drawing.Color.FromArgb(22, 33, 56)
        Me.pnlBrand.Controls.Add(Me.lblBrandSub)
        Me.pnlBrand.Controls.Add(Me.lblBrandTitle)
        Me.pnlBrand.Location = New System.Drawing.Point(0, 0)
        Me.pnlBrand.Name = "pnlBrand"
        Me.pnlBrand.Size = New System.Drawing.Size(268, 92)
        '
        'lblBrandTitle
        '
        Me.lblBrandTitle.Font = New System.Drawing.Font("Segoe UI", 13.5!, System.Drawing.FontStyle.Bold)
        Me.lblBrandTitle.ForeColor = System.Drawing.Color.FromArgb(94, 234, 212)
        Me.lblBrandTitle.Location = New System.Drawing.Point(20, 18)
        Me.lblBrandTitle.Name = "lblBrandTitle"
        Me.lblBrandTitle.Size = New System.Drawing.Size(232, 30)
        Me.lblBrandTitle.Text = "+ KLINIK SEHAT"
        Me.lblBrandTitle.UseMnemonic = False
        '
        'lblBrandSub
        '
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblBrandSub.Location = New System.Drawing.Point(22, 50)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(230, 24)
        Me.lblBrandSub.Text = "Sistem Klinik & Farmasi"
        Me.lblBrandSub.UseMnemonic = False
        '
        'btnMenuDashboard
        '
        Me.btnMenuDashboard.BackColor = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnMenuDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuDashboard.FlatAppearance.BorderSize = 0
        Me.btnMenuDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenuDashboard.ForeColor = System.Drawing.Color.White
        Me.btnMenuDashboard.Location = New System.Drawing.Point(14, 112)
        Me.btnMenuDashboard.Name = "btnMenuDashboard"
        Me.btnMenuDashboard.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuDashboard.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuDashboard.Text = "Dashboard Ringkasan"
        Me.btnMenuDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuDashboard.UseMnemonic = False
        Me.btnMenuDashboard.UseVisualStyleBackColor = False
        '
        'btnMenuPendaftaran
        '
        Me.btnMenuPendaftaran.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnMenuPendaftaran.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPendaftaran.FlatAppearance.BorderSize = 0
        Me.btnMenuPendaftaran.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPendaftaran.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenuPendaftaran.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenuPendaftaran.Location = New System.Drawing.Point(14, 162)
        Me.btnMenuPendaftaran.Name = "btnMenuPendaftaran"
        Me.btnMenuPendaftaran.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuPendaftaran.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuPendaftaran.Text = "Pendaftaran & Antrean"
        Me.btnMenuPendaftaran.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPendaftaran.UseMnemonic = False
        Me.btnMenuPendaftaran.UseVisualStyleBackColor = False
        '
        'btnMenuPasien
        '
        Me.btnMenuPasien.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnMenuPasien.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPasien.FlatAppearance.BorderSize = 0
        Me.btnMenuPasien.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPasien.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenuPasien.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenuPasien.Location = New System.Drawing.Point(14, 212)
        Me.btnMenuPasien.Name = "btnMenuPasien"
        Me.btnMenuPasien.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuPasien.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuPasien.Text = "Data Pasien (RM)"
        Me.btnMenuPasien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPasien.UseMnemonic = False
        Me.btnMenuPasien.UseVisualStyleBackColor = False
        '
        'btnMenuRekamMedis
        '
        Me.btnMenuRekamMedis.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnMenuRekamMedis.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuRekamMedis.FlatAppearance.BorderSize = 0
        Me.btnMenuRekamMedis.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuRekamMedis.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenuRekamMedis.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenuRekamMedis.Location = New System.Drawing.Point(14, 262)
        Me.btnMenuRekamMedis.Name = "btnMenuRekamMedis"
        Me.btnMenuRekamMedis.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuRekamMedis.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuRekamMedis.Text = "Rekam Medis & Billing"
        Me.btnMenuRekamMedis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuRekamMedis.UseMnemonic = False
        Me.btnMenuRekamMedis.UseVisualStyleBackColor = False
        '
        'btnMenuStokObat
        '
        Me.btnMenuStokObat.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnMenuStokObat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuStokObat.FlatAppearance.BorderSize = 0
        Me.btnMenuStokObat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuStokObat.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenuStokObat.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenuStokObat.Location = New System.Drawing.Point(14, 312)
        Me.btnMenuStokObat.Name = "btnMenuStokObat"
        Me.btnMenuStokObat.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuStokObat.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuStokObat.Text = "Stok Obat & Farmasi"
        Me.btnMenuStokObat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuStokObat.UseMnemonic = False
        Me.btnMenuStokObat.UseVisualStyleBackColor = False
        '
        'btnMenuDokterPoli
        '
        Me.btnMenuDokterPoli.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnMenuDokterPoli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuDokterPoli.FlatAppearance.BorderSize = 0
        Me.btnMenuDokterPoli.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuDokterPoli.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenuDokterPoli.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenuDokterPoli.Location = New System.Drawing.Point(14, 362)
        Me.btnMenuDokterPoli.Name = "btnMenuDokterPoli"
        Me.btnMenuDokterPoli.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuDokterPoli.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuDokterPoli.Text = "Poliklinik & Dokter"
        Me.btnMenuDokterPoli.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuDokterPoli.UseMnemonic = False
        Me.btnMenuDokterPoli.UseVisualStyleBackColor = False
        '
        'btnMenuLaporan
        '
        Me.btnMenuLaporan.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnMenuLaporan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuLaporan.FlatAppearance.BorderSize = 0
        Me.btnMenuLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuLaporan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenuLaporan.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenuLaporan.Location = New System.Drawing.Point(14, 412)
        Me.btnMenuLaporan.Name = "btnMenuLaporan"
        Me.btnMenuLaporan.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuLaporan.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuLaporan.Text = "Laporan PDF & CSV"
        Me.btnMenuLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuLaporan.UseMnemonic = False
        Me.btnMenuLaporan.UseVisualStyleBackColor = False
        '
        'btnMenuUser
        '
        Me.btnMenuUser.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnMenuUser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuUser.FlatAppearance.BorderSize = 0
        Me.btnMenuUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuUser.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenuUser.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenuUser.Location = New System.Drawing.Point(14, 462)
        Me.btnMenuUser.Name = "btnMenuUser"
        Me.btnMenuUser.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.btnMenuUser.Size = New System.Drawing.Size(240, 44)
        Me.btnMenuUser.Text = "Manajemen Pengguna"
        Me.btnMenuUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuUser.UseMnemonic = False
        Me.btnMenuUser.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(14, 672)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(240, 40)
        Me.btnLogout.Text = "Ganti Akun / Logout"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnLogout.UseMnemonic = False
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.BackColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.btnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(127, 29, 29)
        Me.btnExit.FlatAppearance.BorderSize = 1
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnExit.ForeColor = System.Drawing.Color.FromArgb(252, 165, 165)
        Me.btnExit.Location = New System.Drawing.Point(14, 722)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(240, 40)
        Me.btnExit.Text = "Keluar Aplikasi"
        Me.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnExit.UseMnemonic = False
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.btnQuickDaftar)
        Me.pnlHeader.Controls.Add(Me.lblClock)
        Me.pnlHeader.Controls.Add(Me.lblUserInfo)
        Me.pnlHeader.Controls.Add(Me.lblPageTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(268, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1112, 90)
        '
        'lblPageTitle
        '
        Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPageTitle.Location = New System.Drawing.Point(24, 14)
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Size = New System.Drawing.Size(480, 34)
        Me.lblPageTitle.Text = "Dashboard Operasional Klinik"
        Me.lblPageTitle.UseMnemonic = False
        '
        'lblUserInfo
        '
        Me.lblUserInfo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblUserInfo.Location = New System.Drawing.Point(26, 52)
        Me.lblUserInfo.Name = "lblUserInfo"
        Me.lblUserInfo.Size = New System.Drawing.Size(560, 24)
        Me.lblUserInfo.Text = "Petugas: Administrator"
        Me.lblUserInfo.UseMnemonic = False
        '
        'lblClock
        '
        Me.lblClock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblClock.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblClock.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblClock.Location = New System.Drawing.Point(620, 32)
        Me.lblClock.Name = "lblClock"
        Me.lblClock.Size = New System.Drawing.Size(260, 26)
        Me.lblClock.Text = "Rabu, 25 Nov 2026 09:00"
        Me.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnQuickDaftar
        '
        Me.btnQuickDaftar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnQuickDaftar.Location = New System.Drawing.Point(896, 22)
        Me.btnQuickDaftar.Name = "btnQuickDaftar"
        Me.btnQuickDaftar.Size = New System.Drawing.Size(192, 44)
        Me.btnQuickDaftar.Text = "+ Pendaftaran Baru"
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(244, 247, 251)
        Me.pnlContent.Controls.Add(Me.pnlPoliCard)
        Me.pnlContent.Controls.Add(Me.pnlQueueCard)
        Me.pnlContent.Controls.Add(Me.pnlKpi4)
        Me.pnlContent.Controls.Add(Me.pnlKpi3)
        Me.pnlContent.Controls.Add(Me.pnlKpi2)
        Me.pnlContent.Controls.Add(Me.pnlKpi1)
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(268, 90)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(1112, 690)
        '
        'pnlKpi1
        '
        Me.pnlKpi1.BackColor = System.Drawing.Color.White
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Sub)
        Me.pnlKpi1.Controls.Add(Me.lblKpiPasien)
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Title)
        Me.pnlKpi1.Controls.Add(Me.pnlKpi1Bar)
        Me.pnlKpi1.Location = New System.Drawing.Point(24, 20)
        Me.pnlKpi1.Name = "pnlKpi1"
        Me.pnlKpi1.Size = New System.Drawing.Size(254, 114)
        '
        'pnlKpi1Bar
        '
        Me.pnlKpi1Bar.BackColor = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.pnlKpi1Bar.Location = New System.Drawing.Point(0, 14)
        Me.pnlKpi1Bar.Name = "pnlKpi1Bar"
        Me.pnlKpi1Bar.Size = New System.Drawing.Size(5, 86)
        '
        'lblKpi1Title
        '
        Me.lblKpi1Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi1Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi1Title.Name = "lblKpi1Title"
        Me.lblKpi1Title.Size = New System.Drawing.Size(220, 22)
        Me.lblKpi1Title.Text = "TOTAL PASIEN"
        '
        'lblKpiPasien
        '
        Me.lblKpiPasien.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiPasien.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiPasien.Location = New System.Drawing.Point(18, 38)
        Me.lblKpiPasien.Name = "lblKpiPasien"
        Me.lblKpiPasien.Size = New System.Drawing.Size(222, 42)
        Me.lblKpiPasien.Text = "0"
        '
        'lblKpi1Sub
        '
        Me.lblKpi1Sub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblKpi1Sub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblKpi1Sub.Location = New System.Drawing.Point(20, 84)
        Me.lblKpi1Sub.Name = "lblKpi1Sub"
        Me.lblKpi1Sub.Size = New System.Drawing.Size(220, 20)
        Me.lblKpi1Sub.Text = "Pasien aktif terdaftar"
        '
        'pnlKpi2
        '
        Me.pnlKpi2.BackColor = System.Drawing.Color.White
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Sub)
        Me.pnlKpi2.Controls.Add(Me.lblKpiKunjungan)
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Title)
        Me.pnlKpi2.Controls.Add(Me.pnlKpi2Bar)
        Me.pnlKpi2.Location = New System.Drawing.Point(294, 20)
        Me.pnlKpi2.Name = "pnlKpi2"
        Me.pnlKpi2.Size = New System.Drawing.Size(254, 114)
        '
        'pnlKpi2Bar
        '
        Me.pnlKpi2Bar.BackColor = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.pnlKpi2Bar.Location = New System.Drawing.Point(0, 14)
        Me.pnlKpi2Bar.Name = "pnlKpi2Bar"
        Me.pnlKpi2Bar.Size = New System.Drawing.Size(5, 86)
        '
        'lblKpi2Title
        '
        Me.lblKpi2Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi2Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi2Title.Name = "lblKpi2Title"
        Me.lblKpi2Title.Size = New System.Drawing.Size(220, 22)
        Me.lblKpi2Title.Text = "KUNJUNGAN HARI INI"
        '
        'lblKpiKunjungan
        '
        Me.lblKpiKunjungan.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiKunjungan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiKunjungan.Location = New System.Drawing.Point(18, 38)
        Me.lblKpiKunjungan.Name = "lblKpiKunjungan"
        Me.lblKpiKunjungan.Size = New System.Drawing.Size(222, 42)
        Me.lblKpiKunjungan.Text = "0"
        '
        'lblKpi2Sub
        '
        Me.lblKpi2Sub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblKpi2Sub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblKpi2Sub.Location = New System.Drawing.Point(20, 84)
        Me.lblKpi2Sub.Name = "lblKpi2Sub"
        Me.lblKpi2Sub.Size = New System.Drawing.Size(220, 20)
        Me.lblKpi2Sub.Text = "Rawat jalan hari ini"
        '
        'pnlKpi3
        '
        Me.pnlKpi3.BackColor = System.Drawing.Color.White
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Sub)
        Me.pnlKpi3.Controls.Add(Me.lblKpiAntrean)
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Title)
        Me.pnlKpi3.Controls.Add(Me.pnlKpi3Bar)
        Me.pnlKpi3.Location = New System.Drawing.Point(564, 20)
        Me.pnlKpi3.Name = "pnlKpi3"
        Me.pnlKpi3.Size = New System.Drawing.Size(254, 114)
        '
        'pnlKpi3Bar
        '
        Me.pnlKpi3Bar.BackColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.pnlKpi3Bar.Location = New System.Drawing.Point(0, 14)
        Me.pnlKpi3Bar.Name = "pnlKpi3Bar"
        Me.pnlKpi3Bar.Size = New System.Drawing.Size(5, 86)
        '
        'lblKpi3Title
        '
        Me.lblKpi3Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi3Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi3Title.Name = "lblKpi3Title"
        Me.lblKpi3Title.Size = New System.Drawing.Size(220, 22)
        Me.lblKpi3Title.Text = "ANTREAN AKTIF"
        '
        'lblKpiAntrean
        '
        Me.lblKpiAntrean.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiAntrean.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiAntrean.Location = New System.Drawing.Point(18, 38)
        Me.lblKpiAntrean.Name = "lblKpiAntrean"
        Me.lblKpiAntrean.Size = New System.Drawing.Size(222, 42)
        Me.lblKpiAntrean.Text = "0"
        '
        'lblKpi3Sub
        '
        Me.lblKpi3Sub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblKpi3Sub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblKpi3Sub.Location = New System.Drawing.Point(20, 84)
        Me.lblKpi3Sub.Name = "lblKpi3Sub"
        Me.lblKpi3Sub.Size = New System.Drawing.Size(220, 20)
        Me.lblKpi3Sub.Text = "Menunggu & sedang diperiksa"
        '
        'pnlKpi4
        '
        Me.pnlKpi4.BackColor = System.Drawing.Color.White
        Me.pnlKpi4.Controls.Add(Me.lblKpi4Sub)
        Me.pnlKpi4.Controls.Add(Me.lblKpiPendapatan)
        Me.pnlKpi4.Controls.Add(Me.lblKpi4Title)
        Me.pnlKpi4.Controls.Add(Me.pnlKpi4Bar)
        Me.pnlKpi4.Location = New System.Drawing.Point(834, 20)
        Me.pnlKpi4.Name = "pnlKpi4"
        Me.pnlKpi4.Size = New System.Drawing.Size(254, 114)
        '
        'pnlKpi4Bar
        '
        Me.pnlKpi4Bar.BackColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.pnlKpi4Bar.Location = New System.Drawing.Point(0, 14)
        Me.pnlKpi4Bar.Name = "pnlKpi4Bar"
        Me.pnlKpi4Bar.Size = New System.Drawing.Size(5, 86)
        '
        'lblKpi4Title
        '
        Me.lblKpi4Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi4Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi4Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi4Title.Name = "lblKpi4Title"
        Me.lblKpi4Title.Size = New System.Drawing.Size(220, 22)
        Me.lblKpi4Title.Text = "PENDAPATAN HARI INI"
        '
        'lblKpiPendapatan
        '
        Me.lblKpiPendapatan.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiPendapatan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiPendapatan.Location = New System.Drawing.Point(18, 40)
        Me.lblKpiPendapatan.Name = "lblKpiPendapatan"
        Me.lblKpiPendapatan.Size = New System.Drawing.Size(226, 38)
        Me.lblKpiPendapatan.Text = "Rp 0"
        '
        'lblKpi4Sub
        '
        Me.lblKpi4Sub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblKpi4Sub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblKpi4Sub.Location = New System.Drawing.Point(20, 84)
        Me.lblKpi4Sub.Name = "lblKpi4Sub"
        Me.lblKpi4Sub.Size = New System.Drawing.Size(220, 20)
        Me.lblKpi4Sub.Text = "Total pendaftaran & tindakan"
        '
        'pnlQueueCard
        '
        Me.pnlQueueCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlQueueCard.BackColor = System.Drawing.Color.White
        Me.pnlQueueCard.Controls.Add(Me.dgvAntreanHariIni)
        Me.pnlQueueCard.Controls.Add(Me.btnRefresh)
        Me.pnlQueueCard.Controls.Add(Me.btnBukaRm)
        Me.pnlQueueCard.Controls.Add(Me.btnPeriksa)
        Me.pnlQueueCard.Controls.Add(Me.btnPanggil)
        Me.pnlQueueCard.Controls.Add(Me.btnLihatAntrean)
        Me.pnlQueueCard.Controls.Add(Me.lblQueueTitle)
        Me.pnlQueueCard.Location = New System.Drawing.Point(24, 152)
        Me.pnlQueueCard.Name = "pnlQueueCard"
        Me.pnlQueueCard.Size = New System.Drawing.Size(726, 514)
        '
        'lblQueueTitle
        '
        Me.lblQueueTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblQueueTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblQueueTitle.Location = New System.Drawing.Point(18, 16)
        Me.lblQueueTitle.Name = "lblQueueTitle"
        Me.lblQueueTitle.Size = New System.Drawing.Size(420, 28)
        Me.lblQueueTitle.Text = "Antrean Hari Ini"
        '
        'btnLihatAntrean
        '
        Me.btnLihatAntrean.Location = New System.Drawing.Point(18, 52)
        Me.btnLihatAntrean.Name = "btnLihatAntrean"
        Me.btnLihatAntrean.Size = New System.Drawing.Size(124, 38)
        Me.btnLihatAntrean.Text = "Lihat Detail"
        '
        'btnPanggil
        '
        Me.btnPanggil.Location = New System.Drawing.Point(150, 52)
        Me.btnPanggil.Name = "btnPanggil"
        Me.btnPanggil.Size = New System.Drawing.Size(102, 38)
        Me.btnPanggil.Text = "Panggil"
        '
        'btnPeriksa
        '
        Me.btnPeriksa.Location = New System.Drawing.Point(260, 52)
        Me.btnPeriksa.Name = "btnPeriksa"
        Me.btnPeriksa.Size = New System.Drawing.Size(102, 38)
        Me.btnPeriksa.Text = "Periksa"
        '
        'btnBukaRm
        '
        Me.btnBukaRm.Location = New System.Drawing.Point(370, 52)
        Me.btnBukaRm.Name = "btnBukaRm"
        Me.btnBukaRm.Size = New System.Drawing.Size(142, 38)
        Me.btnBukaRm.Text = "Rekam Medis"
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(520, 52)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(102, 38)
        Me.btnRefresh.Text = "Refresh"
        '
        'dgvAntreanHariIni
        '
        Me.dgvAntreanHariIni.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvAntreanHariIni.Location = New System.Drawing.Point(18, 102)
        Me.dgvAntreanHariIni.Name = "dgvAntreanHariIni"
        Me.dgvAntreanHariIni.Size = New System.Drawing.Size(690, 394)
        '
        'pnlPoliCard
        '
        Me.pnlPoliCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPoliCard.BackColor = System.Drawing.Color.White
        Me.pnlPoliCard.Controls.Add(Me.dgvRekapPoli)
        Me.pnlPoliCard.Controls.Add(Me.lblPoliTitle)
        Me.pnlPoliCard.Location = New System.Drawing.Point(768, 152)
        Me.pnlPoliCard.Name = "pnlPoliCard"
        Me.pnlPoliCard.Size = New System.Drawing.Size(320, 514)
        '
        'lblPoliTitle
        '
        Me.lblPoliTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblPoliTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPoliTitle.Location = New System.Drawing.Point(18, 16)
        Me.lblPoliTitle.Name = "lblPoliTitle"
        Me.lblPoliTitle.Size = New System.Drawing.Size(284, 28)
        Me.lblPoliTitle.Text = "Ringkasan Per Poliklinik"
        '
        'dgvRekapPoli
        '
        Me.dgvRekapPoli.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRekapPoli.Location = New System.Drawing.Point(18, 56)
        Me.dgvRekapPoli.Name = "dgvRekapPoli"
        Me.dgvRekapPoli.Size = New System.Drawing.Size(284, 440)
        '
        'clockTimer
        '
        Me.clockTimer.Enabled = True
        Me.clockTimer.Interval = 1000
        '
        'FormUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 251)
        Me.ClientSize = New System.Drawing.Size(1380, 780)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.MinimumSize = New System.Drawing.Size(1180, 700)
        Me.Name = "FormUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Klinik Sehat Sentosa — Dashboard Operasional"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlContent.ResumeLayout(False)
        Me.pnlKpi1.ResumeLayout(False)
        Me.pnlKpi2.ResumeLayout(False)
        Me.pnlKpi3.ResumeLayout(False)
        Me.pnlKpi4.ResumeLayout(False)
        Me.pnlQueueCard.ResumeLayout(False)
        CType(Me.dgvAntreanHariIni, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPoliCard.ResumeLayout(False)
        CType(Me.dgvRekapPoli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents btnMenuUser As System.Windows.Forms.Button
    Friend WithEvents btnMenuLaporan As System.Windows.Forms.Button
    Friend WithEvents btnMenuDokterPoli As System.Windows.Forms.Button
    Friend WithEvents btnMenuStokObat As System.Windows.Forms.Button
    Friend WithEvents btnMenuRekamMedis As System.Windows.Forms.Button
    Friend WithEvents btnMenuPasien As System.Windows.Forms.Button
    Friend WithEvents btnMenuPendaftaran As System.Windows.Forms.Button
    Friend WithEvents btnMenuDashboard As System.Windows.Forms.Button
    Friend WithEvents pnlBrand As System.Windows.Forms.Panel
    Friend WithEvents lblBrandSub As System.Windows.Forms.Label
    Friend WithEvents lblBrandTitle As System.Windows.Forms.Label
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents btnQuickDaftar As System.Windows.Forms.Button
    Friend WithEvents lblClock As System.Windows.Forms.Label
    Friend WithEvents lblUserInfo As System.Windows.Forms.Label
    Friend WithEvents lblPageTitle As System.Windows.Forms.Label
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi1 As System.Windows.Forms.Panel
    Friend WithEvents lblKpi1Sub As System.Windows.Forms.Label
    Friend WithEvents lblKpiPasien As System.Windows.Forms.Label
    Friend WithEvents lblKpi1Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi1Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi2 As System.Windows.Forms.Panel
    Friend WithEvents lblKpi2Sub As System.Windows.Forms.Label
    Friend WithEvents lblKpiKunjungan As System.Windows.Forms.Label
    Friend WithEvents lblKpi2Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi2Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi3 As System.Windows.Forms.Panel
    Friend WithEvents lblKpi3Sub As System.Windows.Forms.Label
    Friend WithEvents lblKpiAntrean As System.Windows.Forms.Label
    Friend WithEvents lblKpi3Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi3Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi4 As System.Windows.Forms.Panel
    Friend WithEvents lblKpi4Sub As System.Windows.Forms.Label
    Friend WithEvents lblKpiPendapatan As System.Windows.Forms.Label
    Friend WithEvents lblKpi4Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi4Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlQueueCard As System.Windows.Forms.Panel
    Friend WithEvents dgvAntreanHariIni As System.Windows.Forms.DataGridView
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnBukaRm As System.Windows.Forms.Button
    Friend WithEvents btnPeriksa As System.Windows.Forms.Button
    Friend WithEvents btnPanggil As System.Windows.Forms.Button
    Friend WithEvents btnLihatAntrean As System.Windows.Forms.Button
    Friend WithEvents lblQueueTitle As System.Windows.Forms.Label
    Friend WithEvents pnlPoliCard As System.Windows.Forms.Panel
    Friend WithEvents dgvRekapPoli As System.Windows.Forms.DataGridView
    Friend WithEvents lblPoliTitle As System.Windows.Forms.Label
    Friend WithEvents clockTimer As System.Windows.Forms.Timer
End Class
