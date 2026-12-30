<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblVersion = New System.Windows.Forms.Label()
        Me.pnlSide = New System.Windows.Forms.Panel()
        Me.pnlCleaner = New System.Windows.Forms.Panel()
        Me.pnlRamTile = New System.Windows.Forms.Panel()
        Me.lblPercent = New System.Windows.Forms.Label()
        Me.lblRam = New System.Windows.Forms.Label()
        Me.grpItems = New System.Windows.Forms.GroupBox()
        Me.flpItems = New System.Windows.Forms.FlowLayoutPanel()
        Me.grpActivity = New System.Windows.Forms.GroupBox()
        Me.txtLog = New System.Windows.Forms.TextBox()
        Me.pnlSettings = New System.Windows.Forms.Panel()
        Me.grpMemory = New System.Windows.Forms.GroupBox()
        Me.lblAbove = New System.Windows.Forms.Label()
        Me.numAbove = New System.Windows.Forms.NumericUpDown()
        Me.lblEvery = New System.Windows.Forms.Label()
        Me.numEvery = New System.Windows.Forms.NumericUpDown()
        Me.lblStartup = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.pnlAbout = New System.Windows.Forms.Panel()
        Me.btnUpdate = New SimplePCCleaner.TileButton()
        Me.lblUpdate = New System.Windows.Forms.Label()
        Me.lblAbout = New System.Windows.Forms.Label()
        Me.lblAuthor = New System.Windows.Forms.Label()
        Me.pnlAdvanced = New System.Windows.Forms.Panel()
        Me.lblToolsHead = New System.Windows.Forms.Label()
        Me.flpTools = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblRegHead = New System.Windows.Forms.Label()
        Me.flpRegistry = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblAdvHead = New System.Windows.Forms.Label()
        Me.txtAdvLog = New System.Windows.Forms.TextBox()
        Me.pnlStartup = New System.Windows.Forms.Panel()
        Me.lblAppsHead = New System.Windows.Forms.Label()
        Me.lblStartStatus = New System.Windows.Forms.Label()
        Me.flpStartup = New System.Windows.Forms.FlowLayoutPanel()
        Me.grpApps = New System.Windows.Forms.GroupBox()
        Me.navServices = New SimplePCCleaner.NavButton()
        Me.pnlServices = New System.Windows.Forms.Panel()
        Me.lblServicesHead = New System.Windows.Forms.Label()
        Me.lblServiceStatus = New System.Windows.Forms.Label()
        Me.grpServices = New System.Windows.Forms.GroupBox()
        Me.flpServices = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnServiceRefresh = New SimplePCCleaner.TileButton()
        Me.btnServiceBackup = New SimplePCCleaner.TileButton()
        Me.btnServiceRestore = New SimplePCCleaner.TileButton()
        Me.tmrRam = New System.Windows.Forms.Timer(Me.components)
        Me.navCleaner = New SimplePCCleaner.NavButton()
        Me.navAdvanced = New SimplePCCleaner.NavButton()
        Me.navStartup = New SimplePCCleaner.NavButton()
        Me.navSettings = New SimplePCCleaner.NavButton()
        Me.navAbout = New SimplePCCleaner.NavButton()
        Me.barRam = New SimplePCCleaner.UsageBar()
        Me.btnScan = New SimplePCCleaner.TileButton()
        Me.btnClean = New SimplePCCleaner.TileButton()
        Me.btnRam = New SimplePCCleaner.TileButton()
        Me.btnRun = New SimplePCCleaner.TileButton()
        Me.btnRegScan = New SimplePCCleaner.TileButton()
        Me.btnRegClean = New SimplePCCleaner.TileButton()
        Me.btnRegRestore = New SimplePCCleaner.TileButton()
        Me.btnStartRefresh = New SimplePCCleaner.TileButton()
        Me.btnStartBackups = New SimplePCCleaner.TileButton()
        Me.chkAbove = New SimplePCCleaner.ToggleSwitch()
        Me.chkEvery = New SimplePCCleaner.ToggleSwitch()
        Me.chkStartup = New SimplePCCleaner.ToggleSwitch()
        Me.btnApply = New SimplePCCleaner.TileButton()
        Me.pnlTop.SuspendLayout()
        Me.pnlSide.SuspendLayout()
        Me.pnlCleaner.SuspendLayout()
        Me.pnlRamTile.SuspendLayout()
        Me.grpItems.SuspendLayout()
        Me.grpActivity.SuspendLayout()
        Me.pnlSettings.SuspendLayout()
        Me.grpMemory.SuspendLayout()
        CType(Me.numAbove, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numEvery, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAbout.SuspendLayout()
        Me.pnlAdvanced.SuspendLayout()
        Me.pnlStartup.SuspendLayout()
        Me.grpApps.SuspendLayout()
        Me.pnlServices.SuspendLayout()
        Me.grpServices.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblBrand
        '
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI Light", 20.0!)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBrand.Location = New System.Drawing.Point(12, 9)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(320, 42)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "Simple PC Cleaner"
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.pnlTop.Controls.Add(Me.lblBrand)
        Me.pnlTop.Controls.Add(Me.lblVersion)
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(920, 64)
        Me.pnlTop.TabIndex = 0
        '
        'lblVersion
        '
        Me.lblVersion.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVersion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.lblVersion.Location = New System.Drawing.Point(660, 22)
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New System.Drawing.Size(230, 24)
        Me.lblVersion.TabIndex = 30
        Me.lblVersion.Text = "Version 1.0.2.0"
        Me.lblVersion.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'pnlSide
        '
        Me.pnlSide.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.pnlSide.Controls.Add(Me.navCleaner)
        Me.pnlSide.Controls.Add(Me.navAdvanced)
        Me.pnlSide.Controls.Add(Me.navStartup)
        Me.pnlSide.Controls.Add(Me.navServices)
        Me.pnlSide.Controls.Add(Me.navSettings)
        Me.pnlSide.Controls.Add(Me.navAbout)
        Me.pnlSide.Location = New System.Drawing.Point(0, 64)
        Me.pnlSide.Name = "pnlSide"
        Me.pnlSide.Size = New System.Drawing.Size(160, 436)
        Me.pnlSide.TabIndex = 1
        '
        'pnlCleaner
        '
        Me.pnlCleaner.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlCleaner.Controls.Add(Me.pnlRamTile)
        Me.pnlCleaner.Controls.Add(Me.btnScan)
        Me.pnlCleaner.Controls.Add(Me.btnClean)
        Me.pnlCleaner.Controls.Add(Me.btnRam)
        Me.pnlCleaner.Controls.Add(Me.grpItems)
        Me.pnlCleaner.Controls.Add(Me.grpActivity)
        Me.pnlCleaner.Location = New System.Drawing.Point(160, 76)
        Me.pnlCleaner.Name = "pnlCleaner"
        Me.pnlCleaner.Size = New System.Drawing.Size(760, 416)
        Me.pnlCleaner.TabIndex = 4
        '
        'pnlRamTile
        '
        Me.pnlRamTile.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.pnlRamTile.Controls.Add(Me.lblPercent)
        Me.pnlRamTile.Controls.Add(Me.lblRam)
        Me.pnlRamTile.Controls.Add(Me.barRam)
        Me.pnlRamTile.Location = New System.Drawing.Point(40, 6)
        Me.pnlRamTile.Name = "pnlRamTile"
        Me.pnlRamTile.Size = New System.Drawing.Size(220, 150)
        Me.pnlRamTile.TabIndex = 7
        '
        'lblPercent
        '
        Me.lblPercent.Font = New System.Drawing.Font("Segoe UI Light", 40.0!)
        Me.lblPercent.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblPercent.Location = New System.Drawing.Point(0, 5)
        Me.lblPercent.Name = "lblPercent"
        Me.lblPercent.Size = New System.Drawing.Size(206, 72)
        Me.lblPercent.TabIndex = 8
        Me.lblPercent.Text = "0%"
        '
        'lblRam
        '
        Me.lblRam.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblRam.Location = New System.Drawing.Point(12, 82)
        Me.lblRam.Name = "lblRam"
        Me.lblRam.Size = New System.Drawing.Size(204, 42)
        Me.lblRam.TabIndex = 9
        Me.lblRam.Text = "RAM in use"
        '
        'grpItems
        '
        Me.grpItems.Controls.Add(Me.flpItems)
        Me.grpItems.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.grpItems.Location = New System.Drawing.Point(34, 166)
        Me.grpItems.Name = "grpItems"
        Me.grpItems.Size = New System.Drawing.Size(428, 242)
        Me.grpItems.TabIndex = 14
        Me.grpItems.TabStop = False
        Me.grpItems.Text = "Items to Clean"
        '
        'flpItems
        '
        Me.flpItems.AutoScroll = True
        Me.flpItems.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpItems.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.flpItems.Location = New System.Drawing.Point(6, 38)
        Me.flpItems.Name = "flpItems"
        Me.flpItems.Size = New System.Drawing.Size(420, 196)
        Me.flpItems.TabIndex = 15
        Me.flpItems.WrapContents = False
        '
        'grpActivity
        '
        Me.grpActivity.Controls.Add(Me.txtLog)
        Me.grpActivity.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.grpActivity.Location = New System.Drawing.Point(468, 166)
        Me.grpActivity.Name = "grpActivity"
        Me.grpActivity.Size = New System.Drawing.Size(258, 242)
        Me.grpActivity.TabIndex = 16
        Me.grpActivity.TabStop = False
        Me.grpActivity.Text = "Activity"
        '
        'txtLog
        '
        Me.txtLog.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtLog.Font = New System.Drawing.Font("Consolas", 9.0!)
        Me.txtLog.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtLog.Location = New System.Drawing.Point(6, 38)
        Me.txtLog.Multiline = True
        Me.txtLog.Name = "txtLog"
        Me.txtLog.ReadOnly = True
        Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtLog.Size = New System.Drawing.Size(245, 194)
        Me.txtLog.TabIndex = 17
        '
        'pnlSettings
        '
        Me.pnlSettings.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlSettings.Controls.Add(Me.grpMemory)
        Me.pnlSettings.Controls.Add(Me.lblStartup)
        Me.pnlSettings.Controls.Add(Me.chkStartup)
        Me.pnlSettings.Controls.Add(Me.btnApply)
        Me.pnlSettings.Controls.Add(Me.lblStatus)
        Me.pnlSettings.Location = New System.Drawing.Point(160, 76)
        Me.pnlSettings.Name = "pnlSettings"
        Me.pnlSettings.Size = New System.Drawing.Size(760, 416)
        Me.pnlSettings.TabIndex = 5
        Me.pnlSettings.Visible = False
        '
        'grpMemory
        '
        Me.grpMemory.Controls.Add(Me.lblAbove)
        Me.grpMemory.Controls.Add(Me.chkAbove)
        Me.grpMemory.Controls.Add(Me.numAbove)
        Me.grpMemory.Controls.Add(Me.lblEvery)
        Me.grpMemory.Controls.Add(Me.chkEvery)
        Me.grpMemory.Controls.Add(Me.numEvery)
        Me.grpMemory.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.grpMemory.Location = New System.Drawing.Point(40, 6)
        Me.grpMemory.Name = "grpMemory"
        Me.grpMemory.Size = New System.Drawing.Size(360, 232)
        Me.grpMemory.TabIndex = 18
        Me.grpMemory.TabStop = False
        Me.grpMemory.Text = "Memory Management"
        '
        'lblAbove
        '
        Me.lblAbove.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblAbove.Location = New System.Drawing.Point(16, 30)
        Me.lblAbove.Name = "lblAbove"
        Me.lblAbove.Size = New System.Drawing.Size(320, 22)
        Me.lblAbove.TabIndex = 19
        Me.lblAbove.Text = "Free up RAM when above: (%)"
        '
        'numAbove
        '
        Me.numAbove.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.numAbove.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.numAbove.Location = New System.Drawing.Point(18, 88)
        Me.numAbove.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        Me.numAbove.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.numAbove.Name = "numAbove"
        Me.numAbove.Size = New System.Drawing.Size(100, 27)
        Me.numAbove.TabIndex = 21
        Me.numAbove.Value = New Decimal(New Integer() {80, 0, 0, 0})
        '
        'lblEvery
        '
        Me.lblEvery.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblEvery.Location = New System.Drawing.Point(16, 132)
        Me.lblEvery.Name = "lblEvery"
        Me.lblEvery.Size = New System.Drawing.Size(320, 22)
        Me.lblEvery.TabIndex = 22
        Me.lblEvery.Text = "Free up RAM every: (min.)"
        '
        'numEvery
        '
        Me.numEvery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.numEvery.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.numEvery.Location = New System.Drawing.Point(18, 190)
        Me.numEvery.Maximum = New Decimal(New Integer() {1440, 0, 0, 0})
        Me.numEvery.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numEvery.Name = "numEvery"
        Me.numEvery.Size = New System.Drawing.Size(100, 27)
        Me.numEvery.TabIndex = 24
        Me.numEvery.Value = New Decimal(New Integer() {30, 0, 0, 0})
        '
        'lblStartup
        '
        Me.lblStartup.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblStartup.Location = New System.Drawing.Point(38, 252)
        Me.lblStartup.Name = "lblStartup"
        Me.lblStartup.Size = New System.Drawing.Size(480, 22)
        Me.lblStartup.TabIndex = 32
        Me.lblStartup.Text = "Load on system startup"
        '
        'lblStatus
        '
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(38, 378)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(640, 24)
        Me.lblStatus.TabIndex = 35
        '
        'pnlAbout
        '
        Me.pnlAbout.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlAbout.Controls.Add(Me.btnUpdate)
        Me.pnlAbout.Controls.Add(Me.lblUpdate)
        Me.pnlAbout.Controls.Add(Me.lblAbout)
        Me.pnlAbout.Controls.Add(Me.lblAuthor)
        Me.pnlAbout.Location = New System.Drawing.Point(160, 76)
        Me.pnlAbout.Name = "pnlAbout"
        Me.pnlAbout.Size = New System.Drawing.Size(760, 416)
        Me.pnlAbout.TabIndex = 6
        Me.pnlAbout.Visible = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.Font = New System.Drawing.Font("Segoe UI Light", 14.0!)
        Me.btnUpdate.Location = New System.Drawing.Point(40, 6)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(220, 150)
        Me.btnUpdate.Symbol = SimplePCCleaner.TileIcon.Update
        Me.btnUpdate.TabIndex = 27
        Me.btnUpdate.Text = "Check for update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'lblUpdate
        '
        Me.lblUpdate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblUpdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblUpdate.Location = New System.Drawing.Point(280, 110)
        Me.lblUpdate.Name = "lblUpdate"
        Me.lblUpdate.Size = New System.Drawing.Size(430, 46)
        Me.lblUpdate.TabIndex = 28
        '
        'lblAbout
        '
        Me.lblAbout.Font = New System.Drawing.Font("Segoe UI Light", 12.0!)
        Me.lblAbout.Location = New System.Drawing.Point(280, 6)
        Me.lblAbout.Name = "lblAbout"
        Me.lblAbout.Size = New System.Drawing.Size(430, 60)
        Me.lblAbout.TabIndex = 29
        Me.lblAbout.Text = "Simple PC Cleaner is an app that removes junk files and frees up RAM to help your" & _
    " PC run better."
        '
        'lblAuthor
        '
        Me.lblAuthor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAuthor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblAuthor.Location = New System.Drawing.Point(280, 82)
        Me.lblAuthor.Name = "lblAuthor"
        Me.lblAuthor.Size = New System.Drawing.Size(430, 24)
        Me.lblAuthor.TabIndex = 31
        Me.lblAuthor.Text = "Developer: onyx2843"
        '
        'pnlAdvanced
        '
        Me.pnlAdvanced.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlAdvanced.Controls.Add(Me.lblToolsHead)
        Me.pnlAdvanced.Controls.Add(Me.flpTools)
        Me.pnlAdvanced.Controls.Add(Me.btnRun)
        Me.pnlAdvanced.Controls.Add(Me.lblRegHead)
        Me.pnlAdvanced.Controls.Add(Me.flpRegistry)
        Me.pnlAdvanced.Controls.Add(Me.btnRegScan)
        Me.pnlAdvanced.Controls.Add(Me.btnRegClean)
        Me.pnlAdvanced.Controls.Add(Me.btnRegRestore)
        Me.pnlAdvanced.Controls.Add(Me.lblAdvHead)
        Me.pnlAdvanced.Controls.Add(Me.txtAdvLog)
        Me.pnlAdvanced.Location = New System.Drawing.Point(160, 76)
        Me.pnlAdvanced.Name = "pnlAdvanced"
        Me.pnlAdvanced.Size = New System.Drawing.Size(760, 416)
        Me.pnlAdvanced.TabIndex = 34
        Me.pnlAdvanced.Visible = False
        '
        'lblToolsHead
        '
        Me.lblToolsHead.Font = New System.Drawing.Font("Segoe UI Light", 16.0!)
        Me.lblToolsHead.Location = New System.Drawing.Point(36, 6)
        Me.lblToolsHead.Name = "lblToolsHead"
        Me.lblToolsHead.Size = New System.Drawing.Size(320, 32)
        Me.lblToolsHead.TabIndex = 35
        Me.lblToolsHead.Text = "Tools and Browsers"
        '
        'flpTools
        '
        Me.flpTools.AutoScroll = True
        Me.flpTools.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpTools.Location = New System.Drawing.Point(40, 42)
        Me.flpTools.Name = "flpTools"
        Me.flpTools.Size = New System.Drawing.Size(320, 200)
        Me.flpTools.TabIndex = 36
        Me.flpTools.WrapContents = False
        '
        'lblRegHead
        '
        Me.lblRegHead.Font = New System.Drawing.Font("Segoe UI Light", 16.0!)
        Me.lblRegHead.Location = New System.Drawing.Point(378, 6)
        Me.lblRegHead.Name = "lblRegHead"
        Me.lblRegHead.Size = New System.Drawing.Size(340, 32)
        Me.lblRegHead.TabIndex = 42
        Me.lblRegHead.Text = "Registry Cleanup"
        '
        'flpRegistry
        '
        Me.flpRegistry.AutoScroll = True
        Me.flpRegistry.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpRegistry.Location = New System.Drawing.Point(382, 42)
        Me.flpRegistry.Name = "flpRegistry"
        Me.flpRegistry.Size = New System.Drawing.Size(337, 302)
        Me.flpRegistry.TabIndex = 43
        Me.flpRegistry.WrapContents = False
        '
        'lblAdvHead
        '
        Me.lblAdvHead.Font = New System.Drawing.Font("Segoe UI Light", 16.0!)
        Me.lblAdvHead.Location = New System.Drawing.Point(36, 298)
        Me.lblAdvHead.Name = "lblAdvHead"
        Me.lblAdvHead.Size = New System.Drawing.Size(320, 32)
        Me.lblAdvHead.TabIndex = 40
        Me.lblAdvHead.Text = "Activity"
        '
        'txtAdvLog
        '
        Me.txtAdvLog.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtAdvLog.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtAdvLog.Font = New System.Drawing.Font("Consolas", 9.0!)
        Me.txtAdvLog.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtAdvLog.Location = New System.Drawing.Point(40, 332)
        Me.txtAdvLog.Multiline = True
        Me.txtAdvLog.Name = "txtAdvLog"
        Me.txtAdvLog.ReadOnly = True
        Me.txtAdvLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtAdvLog.Size = New System.Drawing.Size(320, 68)
        Me.txtAdvLog.TabIndex = 41
        '
        'pnlStartup
        '
        Me.pnlStartup.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlStartup.Controls.Add(Me.lblAppsHead)
        Me.pnlStartup.Controls.Add(Me.lblStartStatus)
        Me.pnlStartup.Controls.Add(Me.grpApps)
        Me.pnlStartup.Controls.Add(Me.btnStartRefresh)
        Me.pnlStartup.Controls.Add(Me.btnStartBackups)
        Me.pnlStartup.Location = New System.Drawing.Point(160, 76)
        Me.pnlStartup.Name = "pnlStartup"
        Me.pnlStartup.Size = New System.Drawing.Size(760, 416)
        Me.pnlStartup.TabIndex = 48
        Me.pnlStartup.Visible = False
        '
        'lblAppsHead
        '
        Me.lblAppsHead.Font = New System.Drawing.Font("Segoe UI Light", 16.0!)
        Me.lblAppsHead.Location = New System.Drawing.Point(36, 6)
        Me.lblAppsHead.Name = "lblAppsHead"
        Me.lblAppsHead.Size = New System.Drawing.Size(320, 32)
        Me.lblAppsHead.TabIndex = 49
        Me.lblAppsHead.Text = "Startup Apps"
        '
        'lblStartStatus
        '
        Me.lblStartStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblStartStatus.Location = New System.Drawing.Point(38, 40)
        Me.lblStartStatus.Name = "lblStartStatus"
        Me.lblStartStatus.Size = New System.Drawing.Size(680, 20)
        Me.lblStartStatus.TabIndex = 50
        '
        'flpStartup
        '
        Me.flpStartup.AutoScroll = True
        Me.flpStartup.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.flpStartup.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpStartup.Location = New System.Drawing.Point(12, 24)
        Me.flpStartup.Name = "flpStartup"
        Me.flpStartup.Size = New System.Drawing.Size(670, 252)
        Me.flpStartup.TabIndex = 51
        Me.flpStartup.WrapContents = False
        '
        'grpApps
        '
        Me.grpApps.Controls.Add(Me.flpStartup)
        Me.grpApps.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.grpApps.Location = New System.Drawing.Point(34, 64)
        Me.grpApps.Name = "grpApps"
        Me.grpApps.Size = New System.Drawing.Size(692, 284)
        Me.grpApps.TabIndex = 54
        Me.grpApps.TabStop = False
        Me.grpApps.Text = "Applications"
        '
        'navServices
        '
        Me.navServices.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navServices.Font = New System.Drawing.Font("Segoe UI Light", 20.0!)
        Me.navServices.Location = New System.Drawing.Point(0, 150)
        Me.navServices.Name = "navServices"
        Me.navServices.Size = New System.Drawing.Size(160, 40)
        Me.navServices.TabIndex = 55
        Me.navServices.Text = "services"
        '
        'pnlServices
        '
        Me.pnlServices.Controls.Add(Me.lblServicesHead)
        Me.pnlServices.Controls.Add(Me.lblServiceStatus)
        Me.pnlServices.Controls.Add(Me.grpServices)
        Me.pnlServices.Controls.Add(Me.btnServiceRefresh)
        Me.pnlServices.Controls.Add(Me.btnServiceBackup)
        Me.pnlServices.Controls.Add(Me.btnServiceRestore)
        Me.pnlServices.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlServices.Location = New System.Drawing.Point(160, 76)
        Me.pnlServices.Name = "pnlServices"
        Me.pnlServices.Size = New System.Drawing.Size(760, 416)
        Me.pnlServices.TabIndex = 56
        Me.pnlServices.Visible = False
        '
        'lblServicesHead
        '
        Me.lblServicesHead.Font = New System.Drawing.Font("Segoe UI Light", 16.0!)
        Me.lblServicesHead.Location = New System.Drawing.Point(36, 6)
        Me.lblServicesHead.Name = "lblServicesHead"
        Me.lblServicesHead.Size = New System.Drawing.Size(320, 32)
        Me.lblServicesHead.TabIndex = 57
        Me.lblServicesHead.Text = "Optional Services"
        '
        'lblServiceStatus
        '
        Me.lblServiceStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.lblServiceStatus.Location = New System.Drawing.Point(38, 40)
        Me.lblServiceStatus.Name = "lblServiceStatus"
        Me.lblServiceStatus.Size = New System.Drawing.Size(680, 20)
        Me.lblServiceStatus.TabIndex = 58
        '
        'grpServices
        '
        Me.grpServices.Controls.Add(Me.flpServices)
        Me.grpServices.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.grpServices.Location = New System.Drawing.Point(34, 64)
        Me.grpServices.Name = "grpServices"
        Me.grpServices.Size = New System.Drawing.Size(692, 284)
        Me.grpServices.TabIndex = 59
        Me.grpServices.TabStop = False
        Me.grpServices.Text = "Services"
        '
        'flpServices
        '
        Me.flpServices.AutoScroll = True
        Me.flpServices.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpServices.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.flpServices.Location = New System.Drawing.Point(12, 24)
        Me.flpServices.Name = "flpServices"
        Me.flpServices.Size = New System.Drawing.Size(670, 252)
        Me.flpServices.TabIndex = 60
        Me.flpServices.WrapContents = False
        '
        'btnServiceRefresh
        '
        Me.btnServiceRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(135, Byte), Integer))
        Me.btnServiceRefresh.Centered = True
        Me.btnServiceRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnServiceRefresh.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnServiceRefresh.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnServiceRefresh.Location = New System.Drawing.Point(40, 354)
        Me.btnServiceRefresh.Name = "btnServiceRefresh"
        Me.btnServiceRefresh.Size = New System.Drawing.Size(145, 42)
        Me.btnServiceRefresh.TabIndex = 61
        Me.btnServiceRefresh.Text = "Refresh"
        Me.btnServiceRefresh.UseVisualStyleBackColor = False
        '
        'btnServiceBackup
        '
        Me.btnServiceBackup.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnServiceBackup.Centered = True
        Me.btnServiceBackup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnServiceBackup.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnServiceBackup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnServiceBackup.Location = New System.Drawing.Point(193, 354)
        Me.btnServiceBackup.Name = "btnServiceBackup"
        Me.btnServiceBackup.Size = New System.Drawing.Size(145, 42)
        Me.btnServiceBackup.TabIndex = 62
        Me.btnServiceBackup.Text = "Backup"
        Me.btnServiceBackup.UseVisualStyleBackColor = False
        '
        'btnServiceRestore
        '
        Me.btnServiceRestore.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(16, Byte), Integer))
        Me.btnServiceRestore.Centered = True
        Me.btnServiceRestore.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnServiceRestore.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnServiceRestore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnServiceRestore.Location = New System.Drawing.Point(346, 354)
        Me.btnServiceRestore.Name = "btnServiceRestore"
        Me.btnServiceRestore.Size = New System.Drawing.Size(145, 42)
        Me.btnServiceRestore.TabIndex = 63
        Me.btnServiceRestore.Text = "Restore"
        Me.btnServiceRestore.UseVisualStyleBackColor = False
        '
        'tmrRam
        '
        Me.tmrRam.Interval = 2000
        '
        'navCleaner
        '
        Me.navCleaner.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navCleaner.Font = New System.Drawing.Font("Segoe UI Light", 20.0!)
        Me.navCleaner.Location = New System.Drawing.Point(0, 6)
        Me.navCleaner.Name = "navCleaner"
        Me.navCleaner.Size = New System.Drawing.Size(160, 40)
        Me.navCleaner.TabIndex = 1
        Me.navCleaner.Text = "cleaner"
        '
        'navAdvanced
        '
        Me.navAdvanced.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navAdvanced.Font = New System.Drawing.Font("Segoe UI Light", 20.0!)
        Me.navAdvanced.Location = New System.Drawing.Point(0, 54)
        Me.navAdvanced.Name = "navAdvanced"
        Me.navAdvanced.Size = New System.Drawing.Size(160, 40)
        Me.navAdvanced.TabIndex = 33
        Me.navAdvanced.Text = "advanced"
        '
        'navStartup
        '
        Me.navStartup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navStartup.Font = New System.Drawing.Font("Segoe UI Light", 20.0!)
        Me.navStartup.Location = New System.Drawing.Point(0, 102)
        Me.navStartup.Name = "navStartup"
        Me.navStartup.Size = New System.Drawing.Size(160, 40)
        Me.navStartup.TabIndex = 47
        Me.navStartup.Text = "startup"
        '
        'navSettings
        '
        Me.navSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navSettings.Font = New System.Drawing.Font("Segoe UI Light", 20.0!)
        Me.navSettings.Location = New System.Drawing.Point(0, 198)
        Me.navSettings.Name = "navSettings"
        Me.navSettings.Size = New System.Drawing.Size(160, 40)
        Me.navSettings.TabIndex = 2
        Me.navSettings.Text = "settings"
        '
        'navAbout
        '
        Me.navAbout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.navAbout.Font = New System.Drawing.Font("Segoe UI Light", 20.0!)
        Me.navAbout.Location = New System.Drawing.Point(0, 246)
        Me.navAbout.Name = "navAbout"
        Me.navAbout.Size = New System.Drawing.Size(160, 40)
        Me.navAbout.TabIndex = 3
        Me.navAbout.Text = "about"
        '
        'barRam
        '
        Me.barRam.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.barRam.BarColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.barRam.Location = New System.Drawing.Point(12, 132)
        Me.barRam.Name = "barRam"
        Me.barRam.Size = New System.Drawing.Size(196, 6)
        Me.barRam.TabIndex = 10
        '
        'btnScan
        '
        Me.btnScan.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(135, Byte), Integer))
        Me.btnScan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnScan.Font = New System.Drawing.Font("Segoe UI Light", 14.0!)
        Me.btnScan.Location = New System.Drawing.Point(268, 6)
        Me.btnScan.Name = "btnScan"
        Me.btnScan.Size = New System.Drawing.Size(145, 150)
        Me.btnScan.TabIndex = 11
        Me.btnScan.Text = "Scan"
        Me.btnScan.UseVisualStyleBackColor = False
        '
        'btnClean
        '
        Me.btnClean.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnClean.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClean.Font = New System.Drawing.Font("Segoe UI Light", 14.0!)
        Me.btnClean.Location = New System.Drawing.Point(421, 6)
        Me.btnClean.Name = "btnClean"
        Me.btnClean.Size = New System.Drawing.Size(145, 150)
        Me.btnClean.TabIndex = 12
        Me.btnClean.Text = "Clean junk"
        Me.btnClean.UseVisualStyleBackColor = False
        '
        'btnRam
        '
        Me.btnRam.BackColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnRam.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRam.Font = New System.Drawing.Font("Segoe UI Light", 14.0!)
        Me.btnRam.Location = New System.Drawing.Point(574, 6)
        Me.btnRam.Name = "btnRam"
        Me.btnRam.Size = New System.Drawing.Size(145, 150)
        Me.btnRam.TabIndex = 13
        Me.btnRam.Text = "Free up RAM"
        Me.btnRam.UseVisualStyleBackColor = False
        '
        'btnRun
        '
        Me.btnRun.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnRun.Centered = True
        Me.btnRun.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRun.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnRun.Location = New System.Drawing.Point(40, 250)
        Me.btnRun.Name = "btnRun"
        Me.btnRun.Size = New System.Drawing.Size(145, 42)
        Me.btnRun.TabIndex = 37
        Me.btnRun.Text = "Run"
        Me.btnRun.UseVisualStyleBackColor = False
        '
        'btnRegScan
        '
        Me.btnRegScan.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(135, Byte), Integer))
        Me.btnRegScan.Centered = True
        Me.btnRegScan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRegScan.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnRegScan.Location = New System.Drawing.Point(382, 354)
        Me.btnRegScan.Name = "btnRegScan"
        Me.btnRegScan.Size = New System.Drawing.Size(108, 42)
        Me.btnRegScan.TabIndex = 44
        Me.btnRegScan.Text = "Scan"
        Me.btnRegScan.UseVisualStyleBackColor = False
        '
        'btnRegClean
        '
        Me.btnRegClean.BackColor = System.Drawing.Color.FromArgb(CType(CType(218, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnRegClean.Centered = True
        Me.btnRegClean.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRegClean.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnRegClean.Location = New System.Drawing.Point(497, 354)
        Me.btnRegClean.Name = "btnRegClean"
        Me.btnRegClean.Size = New System.Drawing.Size(108, 42)
        Me.btnRegClean.TabIndex = 45
        Me.btnRegClean.Text = "Clean"
        Me.btnRegClean.UseVisualStyleBackColor = False
        '
        'btnRegRestore
        '
        Me.btnRegRestore.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnRegRestore.Centered = True
        Me.btnRegRestore.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRegRestore.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnRegRestore.Location = New System.Drawing.Point(612, 354)
        Me.btnRegRestore.Name = "btnRegRestore"
        Me.btnRegRestore.Size = New System.Drawing.Size(108, 42)
        Me.btnRegRestore.TabIndex = 46
        Me.btnRegRestore.Text = "Restore"
        Me.btnRegRestore.UseVisualStyleBackColor = False
        '
        'btnStartRefresh
        '
        Me.btnStartRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(135, Byte), Integer))
        Me.btnStartRefresh.Centered = True
        Me.btnStartRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStartRefresh.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnStartRefresh.Location = New System.Drawing.Point(40, 354)
        Me.btnStartRefresh.Name = "btnStartRefresh"
        Me.btnStartRefresh.Size = New System.Drawing.Size(145, 42)
        Me.btnStartRefresh.TabIndex = 52
        Me.btnStartRefresh.Text = "Refresh"
        Me.btnStartRefresh.UseVisualStyleBackColor = False
        '
        'btnStartBackups
        '
        Me.btnStartBackups.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnStartBackups.Centered = True
        Me.btnStartBackups.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStartBackups.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnStartBackups.Location = New System.Drawing.Point(193, 354)
        Me.btnStartBackups.Name = "btnStartBackups"
        Me.btnStartBackups.Size = New System.Drawing.Size(145, 42)
        Me.btnStartBackups.TabIndex = 53
        Me.btnStartBackups.Text = "Backups"
        Me.btnStartBackups.UseVisualStyleBackColor = False
        '
        'chkAbove
        '
        Me.chkAbove.AccessibleName = "Free up RAM when above: (%)"
        Me.chkAbove.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkAbove.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkAbove.Location = New System.Drawing.Point(18, 56)
        Me.chkAbove.Name = "chkAbove"
        Me.chkAbove.Size = New System.Drawing.Size(130, 24)
        Me.chkAbove.TabIndex = 20
        '
        'chkEvery
        '
        Me.chkEvery.AccessibleName = "Free up RAM every: (min.)"
        Me.chkEvery.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkEvery.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkEvery.Location = New System.Drawing.Point(18, 158)
        Me.chkEvery.Name = "chkEvery"
        Me.chkEvery.Size = New System.Drawing.Size(130, 24)
        Me.chkEvery.TabIndex = 23
        '
        'chkStartup
        '
        Me.chkStartup.AccessibleName = "Load on system startup"
        Me.chkStartup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkStartup.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkStartup.Location = New System.Drawing.Point(40, 278)
        Me.chkStartup.Name = "chkStartup"
        Me.chkStartup.Size = New System.Drawing.Size(130, 24)
        Me.chkStartup.TabIndex = 33
        '
        'btnApply
        '
        Me.btnApply.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(114, Byte), Integer), CType(CType(198, Byte), Integer))
        Me.btnApply.Centered = True
        Me.btnApply.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnApply.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnApply.Location = New System.Drawing.Point(40, 322)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(145, 42)
        Me.btnApply.TabIndex = 34
        Me.btnApply.Text = "Apply"
        Me.btnApply.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(920, 500)
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.pnlSide)
        Me.Controls.Add(Me.pnlCleaner)
        Me.Controls.Add(Me.pnlAdvanced)
        Me.Controls.Add(Me.pnlStartup)
        Me.Controls.Add(Me.pnlServices)
        Me.Controls.Add(Me.pnlSettings)
        Me.Controls.Add(Me.pnlAbout)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Simple PC Cleaner"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlSide.ResumeLayout(False)
        Me.pnlCleaner.ResumeLayout(False)
        Me.pnlCleaner.PerformLayout()
        Me.pnlRamTile.ResumeLayout(False)
        Me.grpItems.ResumeLayout(False)
        Me.grpActivity.ResumeLayout(False)
        Me.grpActivity.PerformLayout()
        Me.pnlSettings.ResumeLayout(False)
        Me.grpMemory.ResumeLayout(False)
        CType(Me.numAbove, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numEvery, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAbout.ResumeLayout(False)
        Me.pnlAdvanced.ResumeLayout(False)
        Me.pnlAdvanced.PerformLayout()
        Me.pnlStartup.ResumeLayout(False)
        Me.grpApps.ResumeLayout(False)
        Me.pnlServices.ResumeLayout(False)
        Me.grpServices.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents navCleaner As NavButton
    Friend WithEvents navSettings As NavButton
    Friend WithEvents navAbout As NavButton
    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents pnlSide As System.Windows.Forms.Panel
    Friend WithEvents pnlCleaner As System.Windows.Forms.Panel
    Friend WithEvents pnlSettings As System.Windows.Forms.Panel
    Friend WithEvents pnlAbout As System.Windows.Forms.Panel
    Friend WithEvents pnlRamTile As System.Windows.Forms.Panel
    Friend WithEvents lblPercent As System.Windows.Forms.Label
    Friend WithEvents lblRam As System.Windows.Forms.Label
    Friend WithEvents barRam As UsageBar
    Friend WithEvents btnScan As TileButton
    Friend WithEvents btnClean As TileButton
    Friend WithEvents btnRam As TileButton
    Friend WithEvents grpItems As System.Windows.Forms.GroupBox
    Friend WithEvents flpItems As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents grpActivity As System.Windows.Forms.GroupBox
    Friend WithEvents txtLog As System.Windows.Forms.TextBox
    Friend WithEvents grpMemory As System.Windows.Forms.GroupBox
    Friend WithEvents lblAbove As System.Windows.Forms.Label
    Friend WithEvents chkAbove As ToggleSwitch
    Friend WithEvents numAbove As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblEvery As System.Windows.Forms.Label
    Friend WithEvents chkEvery As ToggleSwitch
    Friend WithEvents numEvery As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblStartup As System.Windows.Forms.Label
    Friend WithEvents chkStartup As ToggleSwitch
    Friend WithEvents btnApply As TileButton
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnUpdate As TileButton
    Friend WithEvents lblUpdate As System.Windows.Forms.Label
    Friend WithEvents lblAbout As System.Windows.Forms.Label
    Friend WithEvents lblVersion As System.Windows.Forms.Label
    Friend WithEvents lblAuthor As System.Windows.Forms.Label
    Friend WithEvents navAdvanced As NavButton
    Friend WithEvents pnlAdvanced As System.Windows.Forms.Panel
    Friend WithEvents lblAdvHead As System.Windows.Forms.Label
    Friend WithEvents txtAdvLog As System.Windows.Forms.TextBox
    Friend WithEvents lblToolsHead As System.Windows.Forms.Label
    Friend WithEvents flpTools As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnRun As TileButton
    Friend WithEvents lblRegHead As System.Windows.Forms.Label
    Friend WithEvents flpRegistry As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnRegScan As TileButton
    Friend WithEvents btnRegClean As TileButton
    Friend WithEvents btnRegRestore As TileButton
    Friend WithEvents navStartup As NavButton
    Friend WithEvents pnlStartup As System.Windows.Forms.Panel
    Friend WithEvents lblAppsHead As System.Windows.Forms.Label
    Friend WithEvents lblStartStatus As System.Windows.Forms.Label
    Friend WithEvents flpStartup As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnStartRefresh As TileButton
    Friend WithEvents btnStartBackups As TileButton
    Friend WithEvents grpApps As System.Windows.Forms.GroupBox
    Friend WithEvents navServices As NavButton
    Friend WithEvents pnlServices As System.Windows.Forms.Panel
    Friend WithEvents lblServicesHead As System.Windows.Forms.Label
    Friend WithEvents lblServiceStatus As System.Windows.Forms.Label
    Friend WithEvents grpServices As System.Windows.Forms.GroupBox
    Friend WithEvents flpServices As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnServiceRefresh As TileButton
    Friend WithEvents btnServiceBackup As TileButton
    Friend WithEvents btnServiceRestore As TileButton
    Friend WithEvents tmrRam As System.Windows.Forms.Timer

End Class
