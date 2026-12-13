<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLaporan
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
        Me.pnlFilterCard = New System.Windows.Forms.Panel()
        Me.btnCetak = New System.Windows.Forms.Button()
        Me.btnCsv = New System.Windows.Forms.Button()
        Me.btnLihat = New System.Windows.Forms.Button()
        Me.btnTerapkan = New System.Windows.Forms.Button()
        Me.cboJenisBayar = New System.Windows.Forms.ComboBox()
        Me.lblBayar = New System.Windows.Forms.Label()
        Me.cboStatus = New System.Windows.Forms.ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cboPoli = New System.Windows.Forms.ComboBox()
        Me.lblPoli = New System.Windows.Forms.Label()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.lblDari = New System.Windows.Forms.Label()
        Me.pnlKpi1 = New System.Windows.Forms.Panel()
        Me.lblKpiTotal = New System.Windows.Forms.Label()
        Me.lblKpi1Title = New System.Windows.Forms.Label()
        Me.pnlKpi1Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi2 = New System.Windows.Forms.Panel()
        Me.lblKpiSelesai = New System.Windows.Forms.Label()
        Me.lblKpi2Title = New System.Windows.Forms.Label()
        Me.pnlKpi2Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi3 = New System.Windows.Forms.Panel()
        Me.lblKpiBpjs = New System.Windows.Forms.Label()
        Me.lblKpi3Title = New System.Windows.Forms.Label()
        Me.pnlKpi3Bar = New System.Windows.Forms.Panel()
        Me.pnlKpi4 = New System.Windows.Forms.Panel()
        Me.lblKpiPendapatan = New System.Windows.Forms.Label()
        Me.lblKpi4Title = New System.Windows.Forms.Label()
        Me.pnlKpi4Bar = New System.Windows.Forms.Panel()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        Me.pnlTop.SuspendLayout()
        Me.pnlFilterCard.SuspendLayout()
        Me.pnlKpi1.SuspendLayout()
        Me.pnlKpi2.SuspendLayout()
        Me.pnlKpi3.SuspendLayout()
        Me.pnlKpi4.SuspendLayout()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Size = New System.Drawing.Size(760, 36)
        Me.lblTitle.Text = "Laporan Kunjungan, Rekap Pendapatan & Ekspor PDF / CSV"
        Me.lblTitle.UseMnemonic = False
        '
        'pnlFilterCard
        '
        Me.pnlFilterCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFilterCard.BackColor = System.Drawing.Color.White
        Me.pnlFilterCard.Controls.Add(Me.btnCetak)
        Me.pnlFilterCard.Controls.Add(Me.btnCsv)
        Me.pnlFilterCard.Controls.Add(Me.btnLihat)
        Me.pnlFilterCard.Controls.Add(Me.btnTerapkan)
        Me.pnlFilterCard.Controls.Add(Me.cboJenisBayar)
        Me.pnlFilterCard.Controls.Add(Me.lblBayar)
        Me.pnlFilterCard.Controls.Add(Me.cboStatus)
        Me.pnlFilterCard.Controls.Add(Me.lblStatus)
        Me.pnlFilterCard.Controls.Add(Me.cboPoli)
        Me.pnlFilterCard.Controls.Add(Me.lblPoli)
        Me.pnlFilterCard.Controls.Add(Me.dtpSampai)
        Me.pnlFilterCard.Controls.Add(Me.lblSampai)
        Me.pnlFilterCard.Controls.Add(Me.dtpDari)
        Me.pnlFilterCard.Controls.Add(Me.lblDari)
        Me.pnlFilterCard.Location = New System.Drawing.Point(20, 86)
        Me.pnlFilterCard.Name = "pnlFilterCard"
        Me.pnlFilterCard.Size = New System.Drawing.Size(1320, 114)
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblDari.Location = New System.Drawing.Point(18, 20)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Size = New System.Drawing.Size(46, 24)
        Me.lblDari.Text = "Dari:"
        '
        'dtpDari
        '
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDari.Location = New System.Drawing.Point(68, 17)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(136, 27)
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblSampai.Location = New System.Drawing.Point(218, 20)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(40, 24)
        Me.lblSampai.Text = "s/d:"
        '
        'dtpSampai
        '
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpSampai.Location = New System.Drawing.Point(262, 17)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(136, 27)
        '
        'lblPoli
        '
        Me.lblPoli.AutoSize = True
        Me.lblPoli.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPoli.Location = New System.Drawing.Point(416, 20)
        Me.lblPoli.Name = "lblPoli"
        Me.lblPoli.Size = New System.Drawing.Size(44, 24)
        Me.lblPoli.Text = "Poli:"
        '
        'cboPoli
        '
        Me.cboPoli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPoli.Location = New System.Drawing.Point(464, 17)
        Me.cboPoli.Name = "cboPoli"
        Me.cboPoli.Size = New System.Drawing.Size(174, 28)
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.Location = New System.Drawing.Point(654, 20)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(64, 24)
        Me.lblStatus.Text = "Status:"
        '
        'cboStatus
        '
        Me.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatus.Items.AddRange(New Object() {"Semua", "Menunggu", "Dipanggil", "Diperiksa", "Selesai", "Batal"})
        Me.cboStatus.Location = New System.Drawing.Point(722, 17)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.Size = New System.Drawing.Size(134, 28)
        '
        'lblBayar
        '
        Me.lblBayar.AutoSize = True
        Me.lblBayar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblBayar.Location = New System.Drawing.Point(874, 20)
        Me.lblBayar.Name = "lblBayar"
        Me.lblBayar.Size = New System.Drawing.Size(76, 24)
        Me.lblBayar.Text = "Jaminan:"
        '
        'cboJenisBayar
        '
        Me.cboJenisBayar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboJenisBayar.Items.AddRange(New Object() {"Semua", "Umum", "BPJS Kesehatan", "Asuransi Swasta"})
        Me.cboJenisBayar.Location = New System.Drawing.Point(954, 17)
        Me.cboJenisBayar.Name = "cboJenisBayar"
        Me.cboJenisBayar.Size = New System.Drawing.Size(166, 28)
        '
        'btnTerapkan
        '
        Me.btnTerapkan.Location = New System.Drawing.Point(18, 60)
        Me.btnTerapkan.Name = "btnTerapkan"
        Me.btnTerapkan.Size = New System.Drawing.Size(124, 38)
        Me.btnTerapkan.Text = "Tampilkan"
        '
        'btnLihat
        '
        Me.btnLihat.Location = New System.Drawing.Point(152, 60)
        Me.btnLihat.Name = "btnLihat"
        Me.btnLihat.Size = New System.Drawing.Size(126, 38)
        Me.btnLihat.Text = "Lihat Detail"
        '
        'btnCsv
        '
        Me.btnCsv.Location = New System.Drawing.Point(288, 60)
        Me.btnCsv.Name = "btnCsv"
        Me.btnCsv.Size = New System.Drawing.Size(126, 38)
        Me.btnCsv.Text = "Ekspor CSV"
        '
        'btnCetak
        '
        Me.btnCetak.Location = New System.Drawing.Point(424, 60)
        Me.btnCetak.Name = "btnCetak"
        Me.btnCetak.Size = New System.Drawing.Size(156, 38)
        Me.btnCetak.Text = "Ekspor PDF"
        '
        'pnlKpi1
        '
        Me.pnlKpi1.BackColor = System.Drawing.Color.White
        Me.pnlKpi1.Controls.Add(Me.lblKpiTotal)
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Title)
        Me.pnlKpi1.Controls.Add(Me.pnlKpi1Bar)
        Me.pnlKpi1.Location = New System.Drawing.Point(20, 216)
        Me.pnlKpi1.Name = "pnlKpi1"
        Me.pnlKpi1.Size = New System.Drawing.Size(316, 102)
        '
        'pnlKpi1Bar
        '
        Me.pnlKpi1Bar.BackColor = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.pnlKpi1Bar.Location = New System.Drawing.Point(0, 12)
        Me.pnlKpi1Bar.Name = "pnlKpi1Bar"
        Me.pnlKpi1Bar.Size = New System.Drawing.Size(5, 78)
        '
        'lblKpi1Title
        '
        Me.lblKpi1Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi1Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi1Title.Name = "lblKpi1Title"
        Me.lblKpi1Title.Size = New System.Drawing.Size(276, 22)
        Me.lblKpi1Title.Text = "TOTAL KUNJUNGAN"
        '
        'lblKpiTotal
        '
        Me.lblKpiTotal.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiTotal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiTotal.Location = New System.Drawing.Point(18, 42)
        Me.lblKpiTotal.Name = "lblKpiTotal"
        Me.lblKpiTotal.Size = New System.Drawing.Size(280, 42)
        Me.lblKpiTotal.Text = "0"
        '
        'pnlKpi2
        '
        Me.pnlKpi2.BackColor = System.Drawing.Color.White
        Me.pnlKpi2.Controls.Add(Me.lblKpiSelesai)
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Title)
        Me.pnlKpi2.Controls.Add(Me.pnlKpi2Bar)
        Me.pnlKpi2.Location = New System.Drawing.Point(354, 216)
        Me.pnlKpi2.Name = "pnlKpi2"
        Me.pnlKpi2.Size = New System.Drawing.Size(316, 102)
        '
        'pnlKpi2Bar
        '
        Me.pnlKpi2Bar.BackColor = System.Drawing.Color.FromArgb(14, 165, 233)
        Me.pnlKpi2Bar.Location = New System.Drawing.Point(0, 12)
        Me.pnlKpi2Bar.Name = "pnlKpi2Bar"
        Me.pnlKpi2Bar.Size = New System.Drawing.Size(5, 78)
        '
        'lblKpi2Title
        '
        Me.lblKpi2Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi2Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi2Title.Name = "lblKpi2Title"
        Me.lblKpi2Title.Size = New System.Drawing.Size(276, 22)
        Me.lblKpi2Title.Text = "SELESAI DIPERIKSA"
        '
        'lblKpiSelesai
        '
        Me.lblKpiSelesai.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiSelesai.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiSelesai.Location = New System.Drawing.Point(18, 42)
        Me.lblKpiSelesai.Name = "lblKpiSelesai"
        Me.lblKpiSelesai.Size = New System.Drawing.Size(280, 42)
        Me.lblKpiSelesai.Text = "0"
        '
        'pnlKpi3
        '
        Me.pnlKpi3.BackColor = System.Drawing.Color.White
        Me.pnlKpi3.Controls.Add(Me.lblKpiBpjs)
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Title)
        Me.pnlKpi3.Controls.Add(Me.pnlKpi3Bar)
        Me.pnlKpi3.Location = New System.Drawing.Point(688, 216)
        Me.pnlKpi3.Name = "pnlKpi3"
        Me.pnlKpi3.Size = New System.Drawing.Size(316, 102)
        '
        'pnlKpi3Bar
        '
        Me.pnlKpi3Bar.BackColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.pnlKpi3Bar.Location = New System.Drawing.Point(0, 12)
        Me.pnlKpi3Bar.Name = "pnlKpi3Bar"
        Me.pnlKpi3Bar.Size = New System.Drawing.Size(5, 78)
        '
        'lblKpi3Title
        '
        Me.lblKpi3Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi3Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi3Title.Name = "lblKpi3Title"
        Me.lblKpi3Title.Size = New System.Drawing.Size(276, 22)
        Me.lblKpi3Title.Text = "PASIEN BPJS"
        '
        'lblKpiBpjs
        '
        Me.lblKpiBpjs.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiBpjs.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiBpjs.Location = New System.Drawing.Point(18, 42)
        Me.lblKpiBpjs.Name = "lblKpiBpjs"
        Me.lblKpiBpjs.Size = New System.Drawing.Size(280, 42)
        Me.lblKpiBpjs.Text = "0"
        '
        'pnlKpi4
        '
        Me.pnlKpi4.BackColor = System.Drawing.Color.White
        Me.pnlKpi4.Controls.Add(Me.lblKpiPendapatan)
        Me.pnlKpi4.Controls.Add(Me.lblKpi4Title)
        Me.pnlKpi4.Controls.Add(Me.pnlKpi4Bar)
        Me.pnlKpi4.Location = New System.Drawing.Point(1022, 216)
        Me.pnlKpi4.Name = "pnlKpi4"
        Me.pnlKpi4.Size = New System.Drawing.Size(318, 102)
        '
        'pnlKpi4Bar
        '
        Me.pnlKpi4Bar.BackColor = System.Drawing.Color.FromArgb(16, 185, 129)
        Me.pnlKpi4Bar.Location = New System.Drawing.Point(0, 12)
        Me.pnlKpi4Bar.Name = "pnlKpi4Bar"
        Me.pnlKpi4Bar.Size = New System.Drawing.Size(5, 78)
        '
        'lblKpi4Title
        '
        Me.lblKpi4Title.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpi4Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKpi4Title.Location = New System.Drawing.Point(20, 14)
        Me.lblKpi4Title.Name = "lblKpi4Title"
        Me.lblKpi4Title.Size = New System.Drawing.Size(276, 22)
        Me.lblKpi4Title.Text = "TOTAL PENDAPATAN"
        '
        'lblKpiPendapatan
        '
        Me.lblKpiPendapatan.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblKpiPendapatan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblKpiPendapatan.Location = New System.Drawing.Point(18, 44)
        Me.lblKpiPendapatan.Name = "lblKpiPendapatan"
        Me.lblKpiPendapatan.Size = New System.Drawing.Size(284, 40)
        Me.lblKpiPendapatan.Text = "Rp 0"
        '
        'pnlGridCard
        '
        Me.pnlGridCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlGridCard.BackColor = System.Drawing.Color.White
        Me.pnlGridCard.Controls.Add(Me.dgvLaporan)
        Me.pnlGridCard.Location = New System.Drawing.Point(20, 334)
        Me.pnlGridCard.Name = "pnlGridCard"
        Me.pnlGridCard.Size = New System.Drawing.Size(1320, 408)
        '
        'dgvLaporan
        '
        Me.dgvLaporan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLaporan.Location = New System.Drawing.Point(18, 18)
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.Size = New System.Drawing.Size(1284, 372)
        '
        'FormLaporan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 251)
        Me.ClientSize = New System.Drawing.Size(1360, 760)
        Me.Controls.Add(Me.pnlGridCard)
        Me.Controls.Add(Me.pnlKpi4)
        Me.Controls.Add(Me.pnlKpi3)
        Me.Controls.Add(Me.pnlKpi2)
        Me.Controls.Add(Me.pnlKpi1)
        Me.Controls.Add(Me.pnlFilterCard)
        Me.Controls.Add(Me.pnlTop)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.MinimumSize = New System.Drawing.Size(1180, 680)
        Me.Name = "FormLaporan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Laporan & Ekspor PDF — Klinik Sehat Sentosa"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlFilterCard.ResumeLayout(False)
        Me.pnlKpi1.ResumeLayout(False)
        Me.pnlKpi2.ResumeLayout(False)
        Me.pnlKpi3.ResumeLayout(False)
        Me.pnlKpi4.ResumeLayout(False)
        Me.pnlGridCard.ResumeLayout(False)
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlFilterCard As System.Windows.Forms.Panel
    Friend WithEvents btnCetak As System.Windows.Forms.Button
    Friend WithEvents btnCsv As System.Windows.Forms.Button
    Friend WithEvents btnLihat As System.Windows.Forms.Button
    Friend WithEvents btnTerapkan As System.Windows.Forms.Button
    Friend WithEvents cboJenisBayar As System.Windows.Forms.ComboBox
    Friend WithEvents lblBayar As System.Windows.Forms.Label
    Friend WithEvents cboStatus As System.Windows.Forms.ComboBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cboPoli As System.Windows.Forms.ComboBox
    Friend WithEvents lblPoli As System.Windows.Forms.Label
    Friend WithEvents dtpSampai As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai As System.Windows.Forms.Label
    Friend WithEvents dtpDari As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDari As System.Windows.Forms.Label
    Friend WithEvents pnlKpi1 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiTotal As System.Windows.Forms.Label
    Friend WithEvents lblKpi1Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi1Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi2 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiSelesai As System.Windows.Forms.Label
    Friend WithEvents lblKpi2Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi2Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi3 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiBpjs As System.Windows.Forms.Label
    Friend WithEvents lblKpi3Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi3Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlKpi4 As System.Windows.Forms.Panel
    Friend WithEvents lblKpiPendapatan As System.Windows.Forms.Label
    Friend WithEvents lblKpi4Title As System.Windows.Forms.Label
    Friend WithEvents pnlKpi4Bar As System.Windows.Forms.Panel
    Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
    Friend WithEvents dgvLaporan As System.Windows.Forms.DataGridView
End Class
