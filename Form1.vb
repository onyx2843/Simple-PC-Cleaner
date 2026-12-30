Imports System.Diagnostics
Imports System.IO
Imports System.Net
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Security.Principal
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading.Tasks
Imports Microsoft.Win32

Public Class Form1

    Private Const Developer As String = "Your Name"   ' shown on the About page
    Private Const ProfileUrl As String = "https://github.com/onyx2843"
    Private Const SourceUrl As String = "https://github.com/onyx2843/Simple-PC-Cleaner"
    Private Const RunKey As String = "Software\Microsoft\Windows\CurrentVersion\Run"
    Private Const RunName As String = "PCCleaner"   ' startup entry for this user
    Private Const AboveCooldownSeconds As Integer = 60   ' wait between "above %" cleans

    Private autoAboveOn As Boolean
    Private autoAboveLimit As Integer
    Private autoEveryOn As Boolean
    Private autoEveryMinutes As Integer
    Private nextClean As DateTime
    Private lastClean As DateTime = DateTime.MinValue
    Private isBusy As Boolean
    Private iniFile As String   ' the settings file in use; Nothing if it cannot be saved

    Private ReadOnly regTips As New ToolTip   ' full details of each registry entry
    Private regListed As Boolean   ' Scan has been clicked
    Private toolGroup As GroupBox   ' the category box being filled
    Private runResults As List(Of String)   ' messages from the current Run

    ' Tray icon
    Private trayIcon As NotifyIcon
    Private trayHandle As IntPtr        ' the drawn icon, freed when replaced
    Private trayLoad As Integer = -1    ' RAM % now drawn on the icon
    Private exiting As Boolean          ' True when the app should really close

    ' Tray clicks: 0 = nothing, 1 = show/hide, 2 = clean RAM
    Private ReadOnly cboClick As New ComboBox
    Private ReadOnly cboMiddle As New ComboBox
    Private clickAction As Integer
    Private middleAction As Integer

    Private Class CleanItem
        Public Name As String
        Public Folders As String()
        Public Pattern As String = "*"
        Public Recurse As Boolean = True
        Public MinHours As Integer = 1   ' newer files are kept
        Public Kind As String = ""       ' "" = only delete files
        Public NeedsAdmin As Boolean
        Public KeepFolders As Boolean   ' delete files only, never subfolders
        Public Extra As New List(Of CleanItem)   ' more places with their own pattern
        Public Box As SquareCheck
        Public State As Label            ' second column
    End Class

    Private Class CleanGroup
        Public Header As SquareCheck
        Public Arrow As Label
        Public Rows As New List(Of Panel)
        Public Items As New List(Of CleanItem)
        Public Expanded As Boolean = True
    End Class

    Private ReadOnly cleanGroups As New List(Of CleanGroup)

    Private Class CleanResult
        Public Bytes As Long
        Public Files As Integer
        Public Skipped As Integer
    End Class

    <StructLayout(LayoutKind.Sequential)>
    Private Structure MEMORYSTATUSEX
        Public dwLength As UInteger
        Public dwMemoryLoad As UInteger
        Public ullTotalPhys As ULong
        Public ullAvailPhys As ULong
        Public ullTotalPageFile As ULong
        Public ullAvailPageFile As ULong
        Public ullTotalVirtual As ULong
        Public ullAvailVirtual As ULong
        Public ullAvailExtendedVirtual As ULong
    End Structure

    <DllImport("kernel32.dll")>
    Private Shared Function GlobalMemoryStatusEx(ByRef buffer As MEMORYSTATUSEX) As Boolean
    End Function

    <DllImport("psapi.dll")>
    Private Shared Function EmptyWorkingSet(hProcess As IntPtr) As Boolean
    End Function

    <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SHEmptyRecycleBin(hwnd As IntPtr, rootPath As String, flags As UInteger) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function DestroyIcon(handle As IntPtr) As Boolean
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DoubleBuffered = True
        ' Restarted by an update while hidden in the tray: stay hidden
        If Environment.GetCommandLineArgs().Contains("/tray") Then Opacity = 0
        Dim local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        Dim win = Environment.GetFolderPath(Environment.SpecialFolder.Windows)

        BuildCleanList(local, win)

        AddHeading("Windows")
        AddTool("Component Cleanup (WinSxS Backup)", "component")

        AddHeading("Internet Explorer")
        AddTool("History", "ie:history")
        AddTool("Cookies", "ie:cookies")
        AddTool("index.dat files", "ie:indexdat")
        AddTool("Autofill (form data)", "ie:autofill")
        AddTool("Saved passwords", "ie:passwords")
        For Each browser In {"Chrome", "Firefox"}
            Dim prefix = browser.ToLower() & ":"
            AddHeading(browser)
            AddTool("History", prefix & "history")
            AddTool("Cookies", prefix & "cookies")
            AddTool("Autofill (form data)", prefix & "autofill")
            AddTool("Saved passwords", prefix & "passwords")
        Next

        BuildAdvancedGroups()

        If Not IsAdmin() Then Log(Tr("Not running as administrator. Some files and processes will be skipped."))

        BuildAboutPage()
        AddExitTab()
        ShowPage(pnlCleaner, navCleaner)

        btnScan.Symbol = TileIcon.Search
        btnClean.Symbol = TileIcon.Trash
        btnRam.Symbol = TileIcon.Memory

        InitClickSettings()   ' before LoadSettings, which fills them
        LoadSettings()
        ApplySettings()
        InitTray()
        InitLanguage(savedLanguage)   ' last, when every fixed text exists
        UpdateRam()
        tmrRam.Start()
    End Sub

    Private Sub navCleaner_Click(sender As Object, e As EventArgs) Handles navCleaner.Click
        ShowPage(pnlCleaner, navCleaner)
    End Sub

    Private Sub navAdvanced_Click(sender As Object, e As EventArgs) Handles navAdvanced.Click
        ShowPage(pnlAdvanced, navAdvanced)
    End Sub

    Private Sub navStartup_Click(sender As Object, e As EventArgs) Handles navStartup.Click
        ShowPage(pnlStartup, navStartup)
        LoadStartupList()
    End Sub

    Private Sub navSettings_Click(sender As Object, e As EventArgs) Handles navSettings.Click
        ShowPage(pnlSettings, navSettings)
    End Sub

    Private Sub navAbout_Click(sender As Object, e As EventArgs) Handles navAbout.Click
        ShowPage(pnlAbout, navAbout)
    End Sub

    ' Shows one page and marks its side menu item
    Private Sub ShowPage(page As Panel, active As NavButton)
        For Each p In New Panel() {pnlCleaner, pnlAdvanced, pnlStartup, pnlServices, pnlSettings, pnlAbout}
            p.Visible = p Is page
        Next
        For Each b In New NavButton() {navCleaner, navAdvanced, navStartup, navServices, navSettings, navAbout}
            b.Selected = b Is active
        Next
    End Sub

    ' A side menu item at the bottom that closes the app
    Private Sub AddExitTab()
        Dim navExit As New NavButton With {
            .Text = "exit", .Font = navAbout.Font, .Height = navAbout.Height, .Dock = DockStyle.Bottom}
        AddHandler navExit.Click, Sub()
                                      exiting = True   ' close, do not hide in the tray
                                      Close()
                                  End Sub
        pnlSide.Controls.Add(navExit)
    End Sub

    ' Adds the GitHub tiles under the About text
    Private Sub BuildAboutPage()
        Dim s = btnUpdate.Width / 220.0F   ' follows the form's DPI scaling
        AddLinkTile("GitHub profile", TileIcon.Person, Theme.TabDark, ProfileUrl,
                    "github.com/onyx2843", btnUpdate.Left, s)
        AddLinkTile("Source code", TileIcon.Code, Theme.Blue, SourceUrl,
                    "onyx2843/Simple-PC-Cleaner", btnUpdate.Left + CInt(228 * s), s)
    End Sub

    Private Sub AddLinkTile(text As String, symbol As TileIcon, back As Color, url As String,
                            caption As String, left As Integer, s As Single)
        Dim top = btnUpdate.Bottom + CInt(12 * s)
        Dim tile As New TileButton With {
            .Text = text, .Symbol = symbol, .BackColor = back, .ForeColor = Color.White,
            .Font = New Font("Segoe UI Light", 14.0F),
            .Location = New Point(left, top), .Size = New Size(CInt(220 * s), CInt(120 * s))}
        AddHandler tile.Click, Sub() OpenLink(url)
        pnlAbout.Controls.Add(tile)
        pnlAbout.Controls.Add(New Label With {
            .Text = caption, .ForeColor = Theme.Gray, .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(left, tile.Bottom + CInt(4 * s)),
            .Size = New Size(tile.Width, CInt(22 * s))})
    End Sub

    ' Opens the page in the default browser
    Private Sub OpenLink(url As String)
        Try
            Process.Start(New ProcessStartInfo(url) With {.UseShellExecute = True})
        Catch ex As Exception
            MessageBox.Show(Tr("Could not open the browser. The address is:") & Environment.NewLine & url,
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ----- Cleaner list -----

    Private Sub BuildCleanList(local As String, win As String)
        Dim data = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
        Dim wer = "Microsoft\Windows\WER\"
        flpItems.SuspendLayout()

        Dim group = AddGroup("System")
        AddItem(group, "Windows Error Report", True,
                {Path.Combine(data, wer & "ReportArchive"), Path.Combine(data, wer & "ReportQueue"),
                 Path.Combine(data, wer & "Temp"), Path.Combine(local, wer & "ReportArchive"),
                 Path.Combine(local, wer & "ReportQueue")})
        With AddItem(group, "Windows Events", True, {ToolPath("winevt\Logs")}, "events")
            .NeedsAdmin = True
            .MinHours = 0
        End With
        With AddItem(group, "Windows Update Installation History", False,
                     {Path.Combine(win, "SoftwareDistribution\DataStore")}, "updatehistory")
            .NeedsAdmin = True
            .MinHours = 0
        End With
        AddItem(group, "Damaged Appx", False, New String() {}, "appx")
        With AddItem(group, "System Restore Points (keeps newest)", False, New String() {}, "restore")
            .NeedsAdmin = True
        End With

        group = AddGroup("Cache files")
        AddItem(group, "Windows Download Cache", False, {Path.Combine(win, "SoftwareDistribution\Download")})
        AddItem(group, "Terminal Server Client Cache", True,
                {Path.Combine(local, "Microsoft\Terminal Server Client\Cache")})
        ' Temporary and download caches only: the native images are left alone
        AddItem(group, ".NET Assembly Cache", False,
                {Path.Combine(win, "assembly\temp"), Path.Combine(win, "assembly\tmp"),
                 Path.Combine(local, "assembly\dl3")})
        With AddItem(group, "Windows Prefetch Files", False, {Path.Combine(win, "Prefetch")})
            .Pattern = "*.pf"
            .Recurse = False
        End With
        With AddItem(group, "Thumbnail Cache (restarts Explorer)", False,
                     {Path.Combine(local, "Microsoft\Windows\Explorer")}, "thumbs")
            .Pattern = "thumbcache_*.db"
            .Recurse = False
            .MinHours = 0
        End With
        AddItem(group, "WinINet Web Cache", True, {Path.Combine(local, "Microsoft\Windows\INetCache")})
        With AddItem(group, "WinINet Cookies", False,
                     {Path.Combine(local, "Microsoft\Windows\INetCookies")}, "cookies")
            .MinHours = 0
        End With

        group = AddGroup("Temporary files")
        With AddItem(group, "WinSxS temp files", True, {Path.Combine(win, "WinSxS\Temp")}, "winsxs")
            .NeedsAdmin = True
            .KeepFolders = True
        End With
        With AddItem(group, "Windows log files", True, {Path.Combine(win, "Logs")})
            .NeedsAdmin = True
            .KeepFolders = True
        End With
        AddItem(group, "Temporary files", True, {Path.GetTempPath(), Path.Combine(win, "Temp")})
        AddItem(group, "Recycle Bin (permanent delete)", False, New String() {}, "recyclebin")

        With AddItem(group, "System and app dump files", False,
                     {Path.Combine(local, "CrashDumps"), Path.Combine(win, "Minidump"),
                      Path.Combine(win, "LiveKernelReports")})
            .Pattern = "*.dmp"
            .KeepFolders = True
            .Extra.Add(New CleanItem With {.Folders = {win}, .Pattern = "MEMORY.DMP", .Recurse = False})
        End With

        ' Logs and scan results only: quarantine and virus definitions are left alone
        Dim defender = Path.Combine(data, "Microsoft\Windows Defender")
        With AddItem(group, "Microsoft anti-malware leftovers", False,
                     {Path.Combine(defender, "Support"), Path.Combine(defender, "Scans\History\Results"),
                      Path.Combine(data, "Microsoft\Microsoft Antimalware\Support")})
            .NeedsAdmin = True
            .KeepFolders = True
        End With

        Dim roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        With AddItem(group, "Visual Studio log files", False,
                     {Path.Combine(Path.GetTempPath(), "VSLogs"),
                      Path.Combine(Path.GetTempPath(), "VSFeedbackIntelliCodeLogs")})
            .Extra.Add(New CleanItem With {.Folders = {Path.GetTempPath()}, .Pattern = "dd_*.log", .Recurse = False})
            .Extra.Add(New CleanItem With {.Folders = {Path.Combine(roaming, "Microsoft\VisualStudio")},
                                           .Pattern = "ActivityLog*.xml", .KeepFolders = True})
        End With

        AddItem(group, "IDM temporary files", False, {IdmDataFolder()}, "idm")

        flpItems.ResumeLayout()
        For Each entry In cleanGroups
            UpdateHeader(entry)
        Next
    End Sub

    ' Internet Download Manager keeps unfinished downloads in DwnlData
    Private Shared Function IdmDataFolder() As String
        Dim folder As String = ""
        Using key = Registry.CurrentUser.OpenSubKey("Software\DownloadManager")
            If key IsNot Nothing Then folder = ReadText(key, "TempPath")
        End Using
        If folder = "" Then
            folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "IDM")
        End If
        Return Path.Combine(folder, "DwnlData")
    End Function

    ' True while Windows still needs a restart to finish installing components
    Private Shared Function ServicingPending() As Boolean
        Using root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, MainView),
              key = root.OpenSubKey(CurrentVersionKey & "Component Based Servicing\RebootPending")
            Return key IsNot Nothing
        End Using
    End Function

    ' A row as wide as the list, leaving room for the scroll bar
    Private Function NewRow() As Panel
        Dim s = flpItems.Width / 420.0F
        Dim row As New Panel With {
            .Margin = New Padding(0),
            .Size = New Size(flpItems.Width - SystemInformation.VerticalScrollBarWidth - 2, CInt(24 * s))}
        flpItems.Controls.Add(row)
        Return row
    End Function

    Private Function AddGroup(name As String) As CleanGroup
        Dim group As New CleanGroup
        Dim row = NewRow()
        Dim s = flpItems.Width / 420.0F
        group.Arrow = New Label With {
            .Text = ChrW(&H25BE), .ForeColor = Theme.Gray, .Cursor = Cursors.Hand,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Location = New Point(0, 0), .Size = New Size(CInt(16 * s), row.Height)}
        group.Header = New SquareCheck With {
            .Text = name, .ThreeState = True, .AutoCheck = False,
            .Location = New Point(CInt(16 * s), 0), .Size = New Size(row.Width - CInt(16 * s), row.Height)}

        AddHandler group.Arrow.Click, Sub() ToggleGroup(group)
        AddHandler group.Header.Click, Sub()
                                           ' All ticked: untick all. Otherwise tick all
                                           Dim tick = Not group.Items.All(Function(x) x.Box.Checked)
                                           For Each entry In group.Items
                                               entry.Box.Checked = tick
                                           Next
                                       End Sub
        row.Controls.Add(group.Arrow)
        row.Controls.Add(group.Header)
        cleanGroups.Add(group)
        Return group
    End Function

    Private Function AddItem(group As CleanGroup, name As String, isChecked As Boolean,
                             folders As String(), Optional kind As String = "") As CleanItem
        Dim row = NewRow()
        Dim s = flpItems.Width / 420.0F
        Dim item As New CleanItem With {.Name = name, .Folders = folders, .Kind = kind}
        item.Box = New SquareCheck With {
            .Text = name, .Checked = isChecked,
            .Location = New Point(CInt(36 * s), 0), .Size = New Size(row.Width - CInt(132 * s), row.Height)}
        item.State = New Label With {
            .Text = "Need Scan", .TextAlign = ContentAlignment.MiddleLeft,
            .Location = New Point(row.Width - CInt(92 * s), 0), .Size = New Size(CInt(92 * s), row.Height)}
        AddHandler item.Box.CheckedChanged, Sub() UpdateHeader(group)

        row.Controls.Add(item.Box)
        row.Controls.Add(item.State)
        group.Rows.Add(row)
        group.Items.Add(item)
        Return item
    End Function

    Private Sub UpdateHeader(group As CleanGroup)
        Dim ticked = group.Items.Where(Function(x) x.Box.Checked).Count()
        group.Header.CheckState = If(ticked = 0, CheckState.Unchecked,
                                     If(ticked = group.Items.Count, CheckState.Checked, CheckState.Indeterminate))
    End Sub

    Private Sub ToggleGroup(group As CleanGroup)
        group.Expanded = Not group.Expanded
        group.Arrow.Text = If(group.Expanded, ChrW(&H25BE), ChrW(&H25B8)).ToString()
        For Each row In group.Rows
            row.Visible = group.Expanded
        Next
    End Sub

    Private Async Sub btnScan_Click(sender As Object, e As EventArgs) Handles btnScan.Click
        Await RunCleaner(False)
    End Sub

    Private Async Sub btnClean_Click(sender As Object, e As EventArgs) Handles btnClean.Click
        Dim kinds = SelectedItems().Select(Function(x) x.Kind).ToList()
        Dim question = Tr("Permanently delete everything in the checked items?")
        Dim gap = Environment.NewLine & Environment.NewLine
        If kinds.Contains("events") Then question &= gap & Tr("Windows Events: the history used to troubleshoot problems is erased.")
        If kinds.Contains("updatehistory") Then question &= gap & Tr("The list of installed updates in Windows Update will be emptied.")
        If kinds.Contains("appx") Then question &= gap & Tr("Damaged Appx: broken Store apps are uninstalled.")
        If kinds.Contains("restore") Then question &= gap & Tr("Older restore points and shadow copies on the Windows drive are deleted.")
        If kinds.Contains("thumbs") Then question &= gap & Tr("Explorer will restart and open folder windows will close.")
        If kinds.Contains("cookies") Then question &= gap & Tr("Cookies: you may be signed out of some websites and apps.")
        If kinds.Contains("idm") Then question &= gap & Tr("IDM: unfinished downloads can no longer be resumed.")
        If Not Confirm(question) Then Return
        Await RunCleaner(True)
    End Sub

    Private Function SelectedItems() As List(Of CleanItem)
        Return cleanGroups.SelectMany(Function(g) g.Items).Where(Function(x) x.Box.Checked).ToList()
    End Function

    Private Async Function RunCleaner(delete As Boolean) As Task
        Dim selected = SelectedItems()
        SetBusy(True)
        txtLog.Clear()
        Dim total As Long = 0

        Try
            For Each item In selected
                If delete AndAlso item.NeedsAdmin AndAlso Not IsAdmin() Then
                    item.State.Text = Tr("Needs admin")
                    Log(Tr(item.Name) & ": " & Tr("skipped, run as administrator."))
                    Continue For
                End If

                item.State.Text = Tr(If(delete, "Cleaning...", "Scanning..."))
                Dim current = item
                Dim result As New CleanResult
                Try
                    Dim note As String = Nothing   ' replaces the size when set
                    Select Case item.Kind
                        Case "recyclebin"
                            If delete Then
                                ' 7 = no confirmation, no progress window, no sound
                                Dim hr = SHEmptyRecycleBin(Me.Handle, Nothing, 7UI)
                                note = Tr(If(hr = 0, "Emptied", "Empty"))
                            Else
                                note = Tr("Not measured")
                            End If
                        Case "events"
                            If delete Then
                                note = Await Task.Run(Function() WipeEventLogs())
                            Else
                                Await Task.Run(Sub() ProcessItem(current, False, result))
                            End If
                        Case "updatehistory"
                            Await Task.Run(Sub() CleanUpdateHistory(current, delete, result))
                        Case "appx"
                            note = Await Task.Run(Function() DamagedAppx(delete))
                        Case "restore"
                            If IsAdmin() Then
                                note = Await Task.Run(Function() OldRestorePoints(delete))
                            Else
                                note = Tr("Needs admin")
                            End If
                        Case "thumbs"
                            Await Task.Run(Sub() CleanThumbnails(current, delete, result))
                        Case "cookies"
                            Await Task.Run(Sub()
                                               ProcessItem(current, delete, result)
                                               If delete Then CleanIE("cookies")
                                           End Sub)
                        Case "winsxs"
                            If delete AndAlso ServicingPending() Then
                                note = Tr("Restart first")
                            Else
                                Await Task.Run(Sub() ProcessItem(current, delete, result))
                            End If
                        Case "idm"
                            If delete AndAlso Process.GetProcessesByName("IDMan").Length > 0 Then
                                note = Tr("Close IDM")
                            Else
                                Await Task.Run(Sub() ProcessItem(current, delete, result))
                            End If
                        Case Else
                            Await Task.Run(Sub() ProcessItem(current, delete, result))
                    End Select

                    If note Is Nothing Then
                        total += result.Bytes
                        note = FormatSize(result.Bytes)
                        Log(String.Format(Tr("{0}: {1} files, {2}{3}"), Tr(item.Name), result.Files, note,
                            If(result.Skipped > 0, ", " & String.Format(Tr("{0} skipped (in use or protected)"), result.Skipped), "")))
                    Else
                        Log(Tr(item.Name) & ": " & note)
                    End If
                    item.State.Text = note
                Catch ex As Exception
                    item.State.Text = Tr("Failed")
                    Log(Tr(item.Name) & ": " & ex.Message)
                End Try
            Next
            Log("")
            Log(Tr(If(delete, "Deleted: ", "Can be freed: ")) & FormatSize(total))
        Finally
            SetBusy(False)
        End Try
    End Function

    Private Sub ProcessItem(item As CleanItem, delete As Boolean, result As CleanResult)
        For Each folder In item.Folders
            ProcessFolder(New DirectoryInfo(folder), item, delete, result)
        Next
        For Each more In item.Extra
            ProcessItem(more, delete, result)
        Next
    End Sub

    ' Windows Update keeps its database open, so the service is stopped first
    Private Sub CleanUpdateHistory(item As CleanItem, delete As Boolean, result As CleanResult)
        Dim output As String = ""
        Dim wasRunning = delete AndAlso RunTool("net.exe", "stop wuauserv", output) = 0
        Try
            ProcessItem(item, delete, result)
        Finally
            If wasRunning Then RunTool("net.exe", "start wuauserv", output)
        End Try
    End Sub

    ' Explorer keeps the thumbnail files open. Windows starts it again by itself
    Private Sub CleanThumbnails(item As CleanItem, delete As Boolean, result As CleanResult)
        If Not delete Then
            ProcessItem(item, False, result)
            Return
        End If
        Dim session = Process.GetCurrentProcess().SessionId
        Try
            For Each p In Process.GetProcessesByName("explorer")
                Using p
                    If p.SessionId = session Then
                        p.Kill()
                        p.WaitForExit(5000)
                    End If
                End Using
            Next
            ProcessItem(item, True, result)
        Finally
            Threading.Thread.Sleep(3000)
            If Not Process.GetProcessesByName("explorer").Any(Function(p) p.SessionId = session) Then
                Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"))
            End If
        End Try
    End Sub

    Private Shared Function RunPowerShell(script As String) As String
        Dim output As String = ""
        Dim encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(
            "$ProgressPreference='SilentlyContinue'; $ErrorActionPreference='Stop'; " & script))
        If RunTool("WindowsPowerShell\v1.0\powershell.exe",
                   "-NoProfile -NonInteractive -EncodedCommand " & encoded, output) <> 0 Then
            Throw New Exception(Tr("the PowerShell command failed."))
        End If
        Return output.Trim()
    End Function

    ' Store apps of this user whose files Windows reports as damaged
    Private Shared Function DamagedAppx(delete As Boolean) As String
        Dim script = "$bad = @(Get-AppxPackage | Where-Object { -not $_.IsFramework -and " &
                     "[string]$_.Status -match 'Modified|Tampered|NeedsRemediation' }); "
        If delete Then
            script &= "$n = 0; foreach ($a in $bad) { try { Remove-AppxPackage -Package $a.PackageFullName; $n++ } catch {} }; " &
                      "Write-Output ""$n $($bad.Count)"""
        Else
            script &= "Write-Output ""$($bad.Count)"""
        End If
        Dim counts = RunPowerShell(script).Split(" "c)
        Return If(delete, String.Format(Tr("{0} of {1} removed"), counts(0), counts(1)),
                  String.Format(Tr("{0} found"), counts(0)))
    End Function

    ' Every restore point on the Windows drive except the newest one
    Private Shared Function OldRestorePoints(delete As Boolean) As String
        Dim drive = Environment.GetEnvironmentVariable("SystemDrive")
        Dim script = "$v = (Get-WmiObject Win32_Volume -Filter ""DriveLetter='" & drive & "'"").DeviceID; " &
                     "$old = @(Get-WmiObject Win32_ShadowCopy | Where-Object { $_.VolumeName -eq $v } | " &
                     "Sort-Object InstallDate -Descending | Select-Object -Skip 1); "
        If delete Then
            script &= "foreach ($s in $old) { $s.Delete() }; Write-Output ""$($old.Count)"""
        Else
            script &= "Write-Output ""$($old.Count)"""
        End If
        Return String.Format(Tr(If(delete, "{0} removed", "{0} old")), RunPowerShell(script))
    End Function

    Private Sub ProcessFolder(dir As DirectoryInfo, item As CleanItem, delete As Boolean, result As CleanResult)
        Try
            ' Never follow links or junctions: they can point at your real files
            If Not dir.Exists OrElse (dir.Attributes And FileAttributes.ReparsePoint) <> 0 Then Return
            Dim cutoff = DateTime.Now.AddHours(-item.MinHours)

            For Each f In dir.GetFiles(item.Pattern)
                Try
                    ' Recent files may belong to a running installer or app
                    If item.MinHours > 0 AndAlso f.LastWriteTime > cutoff Then Continue For
                    Dim size = f.Length
                    If delete Then f.Delete()
                    result.Bytes += size
                    result.Files += 1
                Catch ex As Exception
                    result.Skipped += 1
                End Try
            Next

            If Not item.Recurse Then Return

            For Each child In dir.GetDirectories()
                Dim isOld = child.CreationTime < cutoff
                ProcessFolder(child, item, delete, result)
                Try
                    If delete AndAlso isOld AndAlso Not item.KeepFolders AndAlso (child.Attributes And FileAttributes.ReparsePoint) = 0 Then
                        child.Delete()   ' only succeeds if the folder is empty
                    End If
                Catch ex As Exception
                    ' Not empty or in use: leave it
                End Try
            Next
        Catch ex As Exception
            result.Skipped += 1
        End Try
    End Sub

    ' ----- Advanced tab -----

    ' Puts the three sections of the Advanced tab in group boxes.
    ' Positions are in the designer's units, on its 760 wide page
    Private Sub BuildAdvancedGroups()
        AddSection(pnlAdvanced, "Tools and Browsers", New Rectangle(34, 4, 332, 294), flpTools, btnRun)
        AddSection(pnlAdvanced, "Registry Cleanup", New Rectangle(376, 4, 350, 404),
                   flpRegistry, btnRegScan, btnRegClean, btnRegRestore)
        AddSection(pnlAdvanced, "Activity", New Rectangle(34, 300, 332, 108), txtAdvLog)
        ' The group box titles replace the old headings
        For Each heading In {lblToolsHead, lblRegHead, lblAdvHead}
            heading.Visible = False
        Next
    End Sub

    Private Sub AddSection(page As Panel, title As String, area As Rectangle, ParamArray contents As Control())
        Dim k = page.Width / 760.0F   ' follows the form's DPI scaling
        Dim group As New GroupBox With {
            .Text = title, .Font = grpMemory.Font,
            .Location = New Point(CInt(area.X * k), CInt(area.Y * k)),
            .Size = New Size(CInt(area.Width * k), CInt(area.Height * k))}
        page.Controls.Add(group)
        For Each item In contents
            Dim ownFont = item.Font   ' must not take over the title's font
            item.Location = New Point(item.Left - group.Left, item.Top - group.Top)
            group.Controls.Add(item)
            item.Font = ownFont
        Next
    End Sub

    ' A group box for one category. AddTool fills the last one added
    Private Sub AddHeading(text As String)
        Dim k = flpTools.Width / 320.0F   ' follows the form's DPI scaling
        toolGroup = New GroupBox With {
            .Text = text, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Margin = New Padding(0, 0, 0, CInt(6 * k)),
            .Size = New Size(flpTools.Width - SystemInformation.VerticalScrollBarWidth - 4, CInt(28 * k))}
        flpTools.Controls.Add(toolGroup)
    End Sub

    Private Sub AddTool(name As String, key As String)
        Dim k = flpTools.Width / 320.0F
        Dim rowHeight = CInt(26 * k)
        Dim box As New SquareCheck With {
            .Text = name, .Tag = key, .Font = flpTools.Font,
            .Location = New Point(CInt(8 * k), CInt(20 * k) + toolGroup.Controls.Count * rowHeight),
            .Size = New Size(toolGroup.Width - CInt(16 * k), rowHeight)}
        toolGroup.Controls.Add(box)
        toolGroup.Height = box.Bottom + CInt(8 * k)
    End Sub

    ' Every tick box in all the category boxes, top to bottom
    Private Function ToolBoxes() As IEnumerable(Of SquareCheck)
        Return flpTools.Controls.OfType(Of GroupBox)().SelectMany(Function(g) g.Controls.OfType(Of SquareCheck)())
    End Function

    Private Async Sub btnRun_Click(sender As Object, e As EventArgs) Handles btnRun.Click
        Dim boxes = ToolBoxes().Where(Function(box) box.Checked).ToList()
        Dim keys = boxes.Select(Function(box) DirectCast(box.Tag, String)).ToList()
        If keys.Count = 0 Then
            AdvLog(Tr("Tick a tool first."))
            Return
        End If
        ' Browser data belongs to this user, so only the system tools need admin rights
        If keys.Contains("component") AndAlso Not RequireAdmin() Then Return

        Dim question = Tr("Run the ticked items?")
        Dim gap = Environment.NewLine & Environment.NewLine
        If keys.Contains("component") Then
            question &= gap & Tr("Component cleanup removes old Windows components. It can take several minutes: do not turn off the PC.")
        End If
        If keys.Any(Function(k) k.Contains(":")) Then
            question &= gap & Tr("Browser data is deleted permanently, with no backup.")
        End If
        If keys.Any(Function(k) k.EndsWith(":passwords")) Then
            question &= gap & Tr("SAVED PASSWORDS will be erased. Make sure you know them or have exported them.")
        End If
        If keys.Contains("chrome:autofill") Then
            question &= gap & Tr("Chrome autofill also removes saved cards, addresses and custom search engines.")
        End If
        If Not Confirm(question) Then Return

        SetBusy(True)
        runResults = New List(Of String)
        Try
            For Each key In keys
                If key = "component" Then
                    Await CleanComponents()
                Else
                    Dim current = key
                    AdvLog(Await Task.Run(Function() CleanBrowser(current)))
                End If
            Next
        Finally
            SetBusy(False)
        End Try
        NotifyRunDone()
    End Sub

    ' Shows what happened, once everything ticked has run
    Private Sub NotifyRunDone()
        Dim lines = runResults.Where(Function(x) Not x.StartsWith(Tr("Running: ")) AndAlso Not x.EndsWith("..."))
        Dim summary = String.Join(Environment.NewLine, lines)
        runResults = Nothing

        ShowFromTray()   ' the window may be hidden in the tray
        isBusy = True    ' no auto clean while the message is on screen
        MessageBox.Show(Me, Tr("Finished.") & Environment.NewLine & Environment.NewLine & summary,
                        "Simple PC Cleaner", MessageBoxButtons.OK, MessageBoxIcon.Information)
        isBusy = False
    End Sub

    Private Async Function CleanComponents() As Task
        Try
            AdvLog(Tr("Running: ") & "Dism.exe /Online /Cleanup-Image /StartComponentCleanup")
            Dim code = Await Task.Run(Function() RunInWindow("Dism.exe", "/Online /Cleanup-Image /StartComponentCleanup"))
            If code = 0 Then
                AdvLog(Tr("Component cleanup finished."))
            ElseIf code = 3010 Then
                AdvLog(Tr("Component cleanup finished. Restart the PC to complete it."))
            Else
                AdvLog(String.Format(Tr("Component cleanup failed (code {0})."), code))
            End If
        Catch ex As Exception
            AdvLog(Tr("Component cleanup failed: ") & ex.Message)
        End Try
    End Function

    Private Shared Function WipeEventLogs() As String
        Dim list As String = ""
        If RunTool("wevtutil.exe", "el", list) <> 0 Then Throw New Exception(Tr("could not list the logs"))
        Dim cleared = 0
        Dim skipped = 0
        For Each logName In list.Split({ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)
            Dim ignored As String = ""
            If RunTool("wevtutil.exe", "cl """ & logName & """", ignored) = 0 Then
                cleared += 1
            Else
                skipped += 1
            End If
        Next
        Return String.Format(Tr("{0} cleared, {1} skipped"), cleared, skipped)
    End Function

    ' ----- Browser data -----

    <DllImport("winsqlite3.dll")>
    Private Shared Function sqlite3_open16(<MarshalAs(UnmanagedType.LPWStr)> fileName As String,
                                           ByRef db As IntPtr) As Integer
    End Function

    <DllImport("winsqlite3.dll")>
    Private Shared Function sqlite3_exec(db As IntPtr, <MarshalAs(UnmanagedType.LPStr)> sql As String,
                                         callback As IntPtr, argument As IntPtr, errorText As IntPtr) As Integer
    End Function

    <DllImport("winsqlite3.dll")>
    Private Shared Function sqlite3_close(db As IntPtr) As Integer
    End Function

    ' key is "browser:data", for example "chrome:cookies"
    Private Shared Function CleanBrowser(key As String) As String
        Dim parts = key.Split(":"c)
        Dim browser = parts(0)
        Dim data = parts(1)
        Dim title = String.Format(Tr("{0} {1}"),
            If(browser = "ie", "Internet Explorer", If(browser = "chrome", "Chrome", "Firefox")),
            Tr(If(data = "indexdat", "index.dat files", data)))
        Try
            ' An open browser locks its files or writes them back
            Dim running = Process.GetProcessesByName(If(browser = "ie", "iexplore", browser))
            If running.Length > 0 Then Return title & ": " & Tr("skipped, close the browser first.")

            If browser = "ie" Then Return title & ": " & CleanIE(data)

            Dim deleted = 0
            Dim failed = 0
            For Each profile In BrowserProfiles(browser)
                If browser = "firefox" AndAlso data = "history" Then
                    Dim places = Path.Combine(profile, "places.sqlite")
                    If IO.File.Exists(places) Then
                        If ClearFirefoxHistory(places) Then deleted += 1 Else failed += 1
                    End If
                End If
                For Each fileName In DataFiles(browser, data)
                    For Each suffix In {"", "-journal", "-wal", "-shm"}
                        Dim target = Path.Combine(profile, fileName & suffix)
                        If Not IO.File.Exists(target) Then Continue For
                        Try
                            IO.File.Delete(target)
                            deleted += 1
                        Catch ex As Exception
                            failed += 1
                        End Try
                    Next
                Next
            Next
            If deleted = 0 AndAlso failed = 0 Then Return title & ": " & Tr("nothing found.")
            Return title & ": " & String.Format(Tr("{0} files cleared"), deleted) &
                If(failed > 0, ", " & String.Format(Tr("{0} failed."), failed), ".")
        Catch ex As DllNotFoundException
            Return title & ": " & Tr("needs Windows 10 or later.")
        Catch ex As Exception
            Return title & ": " & ex.Message
        End Try
    End Function

    Private Shared Function BrowserProfiles(browser As String) As List(Of String)
        Dim root = If(browser = "chrome",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                         "Google\Chrome\User Data"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                         "Mozilla\Firefox\Profiles"))
        If Not Directory.Exists(root) Then Return New List(Of String)
        Return Directory.GetDirectories(root).Where(
            Function(d) browser = "firefox" OrElse IO.File.Exists(Path.Combine(d, "Preferences"))).ToList()
    End Function

    ' Files inside a profile. Firefox history is handled separately to keep bookmarks
    Private Shared Function DataFiles(browser As String, data As String) As String()
        Select Case browser & ":" & data
            Case "chrome:history" : Return {"History", "Visited Links", "Top Sites", "Shortcuts", "Favicons"}
            Case "chrome:cookies" : Return {"Cookies", "Network\Cookies"}
            Case "chrome:autofill" : Return {"Web Data"}
            Case "chrome:passwords" : Return {"Login Data", "Login Data For Account"}
            Case "firefox:history" : Return {"favicons.sqlite"}
            Case "firefox:cookies" : Return {"cookies.sqlite"}
            Case "firefox:autofill" : Return {"formhistory.sqlite", "autofill-profiles.json"}
            Case "firefox:passwords" : Return {"logins.json", "logins-backup.json", "signons.sqlite"}
            Case Else : Return New String() {}
        End Select
    End Function

    ' places.sqlite holds bookmarks too, so only the history inside it is removed
    Private Shared Function ClearFirefoxHistory(places As String) As Boolean
        Dim db As IntPtr
        Try
            If sqlite3_open16(places, db) <> 0 Then Return False
            Dim main = "PRAGMA secure_delete = ON; BEGIN;" &
                       "DELETE FROM moz_historyvisits; DELETE FROM moz_inputhistory;" &
                       "DELETE FROM moz_places WHERE foreign_count = 0;" &
                       "UPDATE moz_places SET visit_count = 0, last_visit_date = NULL; COMMIT;"
            If sqlite3_exec(db, main, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero) <> 0 Then Return False
            ' Some of these tables are missing in older versions, which is fine
            For Each statement In {"DELETE FROM moz_annos WHERE place_id NOT IN (SELECT id FROM moz_places)",
                             "DELETE FROM moz_origins WHERE id NOT IN (SELECT origin_id FROM moz_places WHERE origin_id IS NOT NULL)",
                             "DELETE FROM moz_places_metadata", "VACUUM"}
                sqlite3_exec(db, statement, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero)
            Next
            Return True
        Finally
            If db <> IntPtr.Zero Then sqlite3_close(db)
        End Try
    End Function

    Private Shared Function CleanIE(data As String) As String
        If data = "indexdat" Then
            Dim local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                     "Microsoft")
            Dim roaming = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                       "Microsoft\Windows")
            Dim deleted = 0
            Dim locked = 0
            For Each folder In {Path.Combine(local, "Windows\History"), Path.Combine(local, "Windows\INetCache"),
                                Path.Combine(local, "Windows\INetCookies"), Path.Combine(local, "Windows\Temporary Internet Files"),
                                Path.Combine(local, "Feeds Cache"), Path.Combine(roaming, "Cookies"),
                                Path.Combine(roaming, "IEDownloadHistory")}
                DeleteIndexDat(New DirectoryInfo(folder), deleted, locked)
            Next
            If deleted = 0 AndAlso locked = 0 Then Return Tr("none found.")
            Return String.Format(Tr("{0} deleted, {1} in use."), deleted, locked)
        End If

        ' Internet Explorer's own "delete browsing history" command
        Dim flag = If(data = "history", 1, If(data = "cookies", 2, If(data = "autofill", 16, 32)))
        Dim output As String = ""
        Dim code = RunTool("rundll32.exe", "InetCpl.cpl,ClearMyTracksByProcess " & flag, output)
        Return If(code = 0, Tr("clear command sent."), String.Format(Tr("failed (code {0})."), code))
    End Function

    Private Shared Sub DeleteIndexDat(folder As DirectoryInfo, ByRef deleted As Integer, ByRef locked As Integer)
        Try
            If Not folder.Exists OrElse (folder.Attributes And FileAttributes.ReparsePoint) <> 0 Then Return
            For Each f In folder.GetFiles("index.dat")
                Try
                    f.Attributes = FileAttributes.Normal
                    f.Delete()
                    deleted += 1
                Catch ex As Exception
                    locked += 1
                End Try
            Next
            For Each child In folder.GetDirectories()
                DeleteIndexDat(child, deleted, locked)
            Next
        Catch ex As Exception
            ' Protected folder: leave it
        End Try
    End Sub

    ' ----- Registry cleanup -----

    Private Const CurrentVersionKey As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\"
    Private Const MuiCacheKey As String = "Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache"

    ' One leftover entry that points to a file that no longer exists
    Private Class RegEntry
        Public Label As String
        Public Hive As RegistryHive
        Public View As RegistryView
        Public KeyPath As String
        Public ValueName As String   ' Nothing means the whole key
        Public Target As String      ' the missing file

        Public ReadOnly Property FullKey As String
            Get
                Dim path = KeyPath
                If Hive = RegistryHive.LocalMachine AndAlso View = RegistryView.Registry32 AndAlso
                   Environment.Is64BitOperatingSystem Then
                    path = "SOFTWARE\WOW6432Node" & path.Substring("SOFTWARE".Length)
                End If
                Return If(Hive = RegistryHive.LocalMachine, "HKEY_LOCAL_MACHINE\", "HKEY_CURRENT_USER\") & path
            End Get
        End Property
    End Class

    Private Shared ReadOnly Property BackupFolder As String
        Get
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                "PCCleaner\RegistryBackups")
        End Get
    End Property

    Private Async Sub btnRegScan_Click(sender As Object, e As EventArgs) Handles btnRegScan.Click
        Await RefreshRegistry()
    End Sub

    Private Async Function RefreshRegistry() As Task
        SetBusy(True)
        Try
            Await ScanRegistry()
        Catch ex As Exception
            AdvLog(Tr("Registry scan failed: ") & ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Function

    Private Async Function ScanRegistry() As Task
        regListed = True
        ClearRegistryList()
        AdvLog(Tr("Scanning the registry..."))
        Dim found = Await Task.Run(Function() FindLeftovers())

        flpRegistry.SuspendLayout()   ' lay out once, after all rows are added
        For Each entry In found
            ' Uninstall entries start unticked: these need a closer look
            Dim box As New SquareCheck With {
                .Text = RegLabel(entry.Label), .Tag = entry, .Margin = New Padding(0),
                .Checked = Not entry.Label.StartsWith("Uninstall:"),
                .Size = New Size(flpRegistry.Width - SystemInformation.VerticalScrollBarWidth,
                                 flpRegistry.Height \ 10)}
            regTips.SetToolTip(box, Tr("Missing: ") & entry.Target & Environment.NewLine & entry.FullKey)
            flpRegistry.Controls.Add(box)
        Next
        flpRegistry.ResumeLayout()
        AdvLog(If(found.Count = 0, Tr("No leftover entries found."),
                  String.Format(Tr("{0} leftover entries found. Check the ticks, then click Clean."), found.Count)))
    End Function

    Private Sub ClearRegistryList()
        regTips.RemoveAll()
        flpRegistry.SuspendLayout()
        For Each box In flpRegistry.Controls.Cast(Of Control)().ToList()
            box.Dispose()   ' also takes it out of the list
        Next
        flpRegistry.ResumeLayout()
    End Sub

    Private Shared Function FindLeftovers() As List(Of RegEntry)
        Dim found As New List(Of RegEntry)
        Dim main = If(Environment.Is64BitOperatingSystem, RegistryView.Registry64, RegistryView.Registry32)
        Dim views As New List(Of RegistryView) From {main}
        If Environment.Is64BitOperatingSystem Then views.Add(RegistryView.Registry32)

        For Each hive In {RegistryHive.CurrentUser, RegistryHive.LocalMachine}
            ' Only HKEY_LOCAL_MACHINE has separate 32-bit startup and uninstall keys
            For Each view In views
                If hive = RegistryHive.CurrentUser AndAlso view <> main Then Continue For
                FindStartup(found, hive, view)
                FindUninstall(found, hive, view)
            Next
            FindAppPaths(found, hive, main)
        Next
        For Each view In views
            FindSharedDlls(found, view)
        Next
        FindMuiCache(found, main)
        Return found
    End Function

    Private Shared Sub FindStartup(found As List(Of RegEntry), hive As RegistryHive, view As RegistryView)
        Dim keyPath = CurrentVersionKey & "Run"
        Using root = RegistryKey.OpenBaseKey(hive, view), key = root.OpenSubKey(keyPath)
            If key Is Nothing Then Return
            For Each entryName In key.GetValueNames()
                Dim target = MissingFile(ReadText(key, entryName))
                If target Is Nothing Then Continue For
                found.Add(New RegEntry With {.Label = "Startup: " & entryName, .Hive = hive, .View = view,
                                             .KeyPath = keyPath, .ValueName = entryName, .Target = target})
            Next
        End Using
    End Sub

    Private Shared Sub FindUninstall(found As List(Of RegEntry), hive As RegistryHive, view As RegistryView)
        Dim keyPath = CurrentVersionKey & "Uninstall"
        Using root = RegistryKey.OpenBaseKey(hive, view), key = root.OpenSubKey(keyPath)
            If key Is Nothing Then Return
            For Each entryName In key.GetSubKeyNames()
                Try
                    Using app = key.OpenSubKey(entryName)
                        If ReadText(app, "SystemComponent") = "1" Then Continue For
                        Dim target = MissingFile(ReadText(app, "UninstallString"))
                        If target Is Nothing Then Continue For
                        ' Keep it if the program's folder is still there
                        Dim folder = ReadText(app, "InstallLocation").Trim(""""c, " "c)
                        If folder <> "" AndAlso Directory.Exists(folder) Then Continue For
                        Dim title = ReadText(app, "DisplayName")
                        found.Add(New RegEntry With {.Label = "Uninstall: " & If(title = "", entryName, title),
                                                     .Hive = hive, .View = view,
                                                     .KeyPath = keyPath & "\" & entryName, .Target = target})
                    End Using
                Catch ex As Exception
                    ' Protected entry: leave it
                End Try
            Next
        End Using
    End Sub

    Private Shared Sub FindAppPaths(found As List(Of RegEntry), hive As RegistryHive, view As RegistryView)
        Dim keyPath = CurrentVersionKey & "App Paths"
        Using root = RegistryKey.OpenBaseKey(hive, view), key = root.OpenSubKey(keyPath)
            If key Is Nothing Then Return
            For Each entryName In key.GetSubKeyNames()
                Try
                    Using app = key.OpenSubKey(entryName)
                        Dim target = MissingFile(ReadText(app, ""))
                        If target Is Nothing Then Continue For
                        found.Add(New RegEntry With {.Label = "App path: " & entryName, .Hive = hive, .View = view,
                                                     .KeyPath = keyPath & "\" & entryName, .Target = target})
                    End Using
                Catch ex As Exception
                    ' Protected entry: leave it
                End Try
            Next
        End Using
    End Sub

    Private Shared Sub FindSharedDlls(found As List(Of RegEntry), view As RegistryView)
        Dim keyPath = CurrentVersionKey & "SharedDLLs"
        Using root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view), key = root.OpenSubKey(keyPath)
            If key Is Nothing Then Return
            For Each entryName In key.GetValueNames()
                Dim target = MissingFile("""" & entryName & """")
                If target Is Nothing Then Continue For
                found.Add(New RegEntry With {.Label = "Shared DLL: " & Path.GetFileName(target),
                                             .Hive = RegistryHive.LocalMachine, .View = view,
                                             .KeyPath = keyPath, .ValueName = entryName, .Target = target})
            Next
        End Using
    End Sub

    Private Shared Sub FindMuiCache(found As List(Of RegEntry), view As RegistryView)
        Using root = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, view), key = root.OpenSubKey(MuiCacheKey)
            If key Is Nothing Then Return
            For Each entryName In key.GetValueNames()
                Dim cut = entryName.LastIndexOf("."c)
                If cut < 0 Then Continue For
                Dim kind = entryName.Substring(cut)
                If kind <> ".FriendlyAppName" AndAlso kind <> ".ApplicationCompany" Then Continue For
                Dim target = MissingFile("""" & entryName.Substring(0, cut) & """")
                If target Is Nothing Then Continue For
                found.Add(New RegEntry With {.Label = "App name cache: " & Path.GetFileName(target),
                                             .Hive = RegistryHive.CurrentUser, .View = view,
                                             .KeyPath = MuiCacheKey, .ValueName = entryName, .Target = target})
            Next
        End Using
    End Sub

    Private Shared Function ReadText(key As RegistryKey, name As String) As String
        Return Convert.ToString(key.GetValue(name, "", RegistryValueOptions.DoNotExpandEnvironmentNames))
    End Function

    ' Returns the file a command points to only if it is certainly gone, otherwise Nothing
    Private Shared Function MissingFile(command As String) As String
        Try
            ' A 32-bit app would otherwise read %ProgramFiles% as the x86 folder
            Dim text = command.Trim()
            Dim programs = Environment.GetEnvironmentVariable("ProgramW6432")
            If programs IsNot Nothing Then
                text = text.Replace("%ProgramFiles%", programs).
                            Replace("%CommonProgramFiles%", Path.Combine(programs, "Common Files"))
            End If
            text = Environment.ExpandEnvironmentVariables(text)

            Dim file As String = Nothing
            If text.StartsWith("""") Then
                Dim quote = text.IndexOf(""""c, 1)
                If quote > 1 Then file = text.Substring(1, quote - 1)
            Else
                For Each extension In {".exe", ".dll"}
                    Dim at = text.IndexOf(extension, StringComparison.OrdinalIgnoreCase)
                    Dim after = at + extension.Length
                    If at > 0 AndAlso (after = text.Length OrElse " ,".IndexOf(text(after)) >= 0) Then
                        file = text.Substring(0, after)
                        Exit For
                    End If
                Next
            End If

            ' Only full paths on a fixed drive: USB and network drives may just be unplugged
            If file Is Nothing OrElse file.Length < 4 OrElse file.Substring(1, 2) <> ":\" Then Return Nothing
            If New DriveInfo(file.Substring(0, 3)).DriveType <> DriveType.Fixed Then Return Nothing
            ' Leave the Windows folder alone: 32-bit and 64-bit apps see it differently
            Dim win = Environment.GetFolderPath(Environment.SpecialFolder.Windows) & "\"
            If file.StartsWith(win, StringComparison.OrdinalIgnoreCase) Then Return Nothing

            Try
                IO.File.GetAttributes(file)
                Return Nothing
            Catch ex As FileNotFoundException
                Return file
            Catch ex As DirectoryNotFoundException
                Return file
            End Try
        Catch ex As Exception
            Return Nothing   ' cannot tell, so keep the entry
        End Try
    End Function

    Private Async Sub btnRegClean_Click(sender As Object, e As EventArgs) Handles btnRegClean.Click
        Dim selected = flpRegistry.Controls.OfType(Of SquareCheck)().Where(Function(box) box.Checked).
                       Select(Function(box) DirectCast(box.Tag, RegEntry)).ToList()
        If selected.Count = 0 Then
            AdvLog(Tr("Tick an entry first."))
            Return
        End If
        If selected.Any(Function(x) x.Hive = RegistryHive.LocalMachine) AndAlso Not RequireAdmin() Then Return
        If Not Confirm(String.Format(Tr("Remove {0} registry entries? A backup is saved first."), selected.Count)) Then Return

        SetBusy(True)
        Try
            ' If the backup cannot be written, nothing is removed
            Dim backup = SaveBackup(selected)
            AdvLog(Tr("Backup: ") & backup)
            Dim removed = 0
            For Each entry In selected
                Try
                    RemoveEntry(entry)
                    removed += 1
                Catch ex As Exception
                    AdvLog(RegLabel(entry.Label) & ": " & ex.Message)
                End Try
            Next
            AdvLog(String.Format(Tr("{0} of {1} entries removed."), removed, selected.Count))
            Await ScanRegistry()
        Catch ex As Exception
            AdvLog(Tr("Registry cleanup failed: ") & ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Shared Sub RemoveEntry(entry As RegEntry)
        Using root = RegistryKey.OpenBaseKey(entry.Hive, entry.View)
            If entry.ValueName Is Nothing Then
                Dim cut = entry.KeyPath.LastIndexOf("\"c)
                Using parent = root.OpenSubKey(entry.KeyPath.Substring(0, cut), True)
                    parent.DeleteSubKeyTree(entry.KeyPath.Substring(cut + 1), False)
                End Using
            Else
                Using key = root.OpenSubKey(entry.KeyPath, True)
                    key.DeleteValue(entry.ValueName, False)
                End Using
            End If
        End Using
    End Sub

    ' Writes the entries to a .reg file that can put them back
    Private Shared Function SaveBackup(entries As List(Of RegEntry)) As String
        Dim text As New StringBuilder("Windows Registry Editor Version 5.00" & vbCrLf)
        For Each entry In entries
            Using root = RegistryKey.OpenBaseKey(entry.Hive, entry.View), key = root.OpenSubKey(entry.KeyPath)
                If key Is Nothing Then Continue For
                If entry.ValueName Is Nothing Then
                    AppendKey(text, key, entry.FullKey)
                Else
                    text.AppendLine().AppendLine("[" & entry.FullKey & "]")
                    AppendValue(text, key, entry.ValueName)
                End If
            End Using
        Next

        Directory.CreateDirectory(BackupFolder)
        Dim file = Path.Combine(BackupFolder, "registry-" & DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") & ".reg")
        IO.File.WriteAllText(file, text.ToString(), Encoding.Unicode)
        Return file
    End Function

    Private Shared Sub AppendKey(text As StringBuilder, key As RegistryKey, fullName As String)
        text.AppendLine().AppendLine("[" & fullName & "]")
        For Each entryName In key.GetValueNames()
            AppendValue(text, key, entryName)
        Next
        For Each child In key.GetSubKeyNames()
            Using subKey = key.OpenSubKey(child)
                AppendKey(text, subKey, fullName & "\" & child)
            End Using
        Next
    End Sub

    ' Every type is written as hex(n), so the data comes back exactly as it was
    Private Shared Sub AppendValue(text As StringBuilder, key As RegistryKey, name As String)
        Dim kind = key.GetValueKind(name)
        Dim value = key.GetValue(name, Nothing, RegistryValueOptions.DoNotExpandEnvironmentNames)
        Dim data As Byte()
        Select Case kind
            Case RegistryValueKind.String, RegistryValueKind.ExpandString
                data = Encoding.Unicode.GetBytes(CStr(value) & vbNullChar)
            Case RegistryValueKind.MultiString
                Dim lines = DirectCast(value, String())
                data = Encoding.Unicode.GetBytes(String.Concat(lines.Select(Function(x) x & vbNullChar)) & vbNullChar)
            Case RegistryValueKind.DWord
                data = BitConverter.GetBytes(CInt(value))
            Case RegistryValueKind.QWord
                data = BitConverter.GetBytes(CLng(value))
            Case RegistryValueKind.Binary
                data = DirectCast(value, Byte())
            Case Else
                Throw New Exception(Tr("cannot back up the value ") & name)
        End Select

        Dim label = If(name = "", "@", """" & name.Replace("\", "\\").Replace("""", "\""") & """")
        text.AppendLine(label & "=hex(" & CInt(kind).ToString("x") & "):" &
                        String.Join(",", data.Select(Function(b) b.ToString("x2"))))
    End Sub

    Private Async Sub btnRegRestore_Click(sender As Object, e As EventArgs) Handles btnRegRestore.Click
        If Not RequireAdmin() Then Return

        Dim file As String
        Using dialog As New OpenFileDialog With {.Filter = Tr("Registry backup") & " (*.reg)|*.reg",
                                                 .InitialDirectory = BackupFolder}
            isBusy = True    ' no auto clean while the dialog is on screen
            Dim answer = dialog.ShowDialog(Me)
            isBusy = False
            If answer <> DialogResult.OK Then Return
            file = dialog.FileName
        End Using

        SetBusy(True)
        Try
            Dim output As String = ""
            Dim code = Await Task.Run(Function() RunTool("reg.exe", "import """ & file & """", output))
            AdvLog(Tr(If(code = 0, "Backup restored.", "The backup could not be restored.")))
            If regListed Then Await ScanRegistry()
        Catch ex As Exception
            AdvLog(Tr("Restore failed: ") & ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    ' ----- Startup tab -----

    Private Const ApprovedKey As String = "Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\"
    Private ReadOnly startTips As New ToolTip
    Private revertingCheck As Boolean

    Private Class StartupItem
        Public Name As String
        Public Source As String         ' shown beside the name
        Public Hive As RegistryHive
        Public View As RegistryView
        Public Command As String
        Public FilePath As String       ' Nothing means a registry entry
        Public ApprovedName As String   ' Run, Run32 or StartupFolder
        Public Enabled As Boolean

        Public ReadOnly Property ValueName As String
            Get
                Return If(FilePath Is Nothing, Name, System.IO.Path.GetFileName(FilePath))
            End Get
        End Property
    End Class

    ' Windows 7 ignores the StartupApproved keys, so it can only remove
    Private Shared ReadOnly Property CanDisable As Boolean
        Get
            Return Environment.OSVersion.Version >= New Version(6, 2)
        End Get
    End Property

    Private Shared ReadOnly Property MainView As RegistryView
        Get
            Return If(Environment.Is64BitOperatingSystem, RegistryView.Registry64, RegistryView.Registry32)
        End Get
    End Property

    Private Sub btnStartRefresh_Click(sender As Object, e As EventArgs) Handles btnStartRefresh.Click
        LoadStartupList()
    End Sub

    Private Sub btnStartBackups_Click(sender As Object, e As EventArgs) Handles btnStartBackups.Click
        Try
            Dim folder = Path.GetDirectoryName(BackupFolder)
            Directory.CreateDirectory(folder)
            Process.Start("explorer.exe", """" & folder & """")
        Catch ex As Exception
            lblStartStatus.Text = Tr("Could not open the folder: ") & ex.Message
        End Try
    End Sub

    Private Sub LoadStartupList()
        startTips.RemoveAll()
        For Each row In flpStartup.Controls.Cast(Of Control)().ToList()
            row.Dispose()
        Next

        Dim items As New List(Of StartupItem)
        ReadRunKey(items, RegistryHive.CurrentUser, MainView, "Run", "this user")
        ReadRunKey(items, RegistryHive.LocalMachine, MainView, "Run", "all users")
        If Environment.Is64BitOperatingSystem Then
            ReadRunKey(items, RegistryHive.LocalMachine, RegistryView.Registry32, "Run32", "all users, 32-bit")
        End If
        ReadStartupFolder(items, RegistryHive.CurrentUser, Environment.SpecialFolder.Startup, "this user's folder")
        ReadStartupFolder(items, RegistryHive.LocalMachine, Environment.SpecialFolder.CommonStartup, "all users' folder")

        For Each item In items.OrderBy(Function(x) x.Name, StringComparer.CurrentCultureIgnoreCase)
            AddStartupRow(item)
        Next
        lblStartStatus.Text = String.Format(Tr("{0} Startup apps. "), items.Count) &
            Tr(If(CanDisable, "Untick to disable; tick to enable again.", "Disabling needs Windows 8 or later."))
    End Sub

    Private Sub ReadRunKey(items As List(Of StartupItem), hive As RegistryHive, view As RegistryView,
                           approvedName As String, source As String)
        Try
            Using root = RegistryKey.OpenBaseKey(hive, view), key = root.OpenSubKey(CurrentVersionKey & "Run")
                If key Is Nothing Then Return
                For Each entryName In key.GetValueNames()
                    If entryName = "" Then Continue For
                    ' Simple PC Cleaner's own entry is managed on the Settings tab
                    If hive = RegistryHive.CurrentUser AndAlso
                       String.Equals(entryName, RunName, StringComparison.OrdinalIgnoreCase) Then Continue For
                    Dim item As New StartupItem With {
                        .Name = entryName, .Source = source, .Hive = hive, .View = view,
                        .Command = ReadText(key, entryName), .ApprovedName = approvedName}
                    item.Enabled = IsStartupEnabled(item)
                    items.Add(item)
                Next
            End Using
        Catch ex As Exception
            AdvLog(Tr("Startup list") & " (" & Tr(source) & "): " & ex.Message)
        End Try
    End Sub

    Private Sub ReadStartupFolder(items As List(Of StartupItem), hive As RegistryHive,
                                  special As Environment.SpecialFolder, source As String)
        Try
            Dim folder As New DirectoryInfo(Environment.GetFolderPath(special))
            If Not folder.Exists Then Return
            For Each f In folder.GetFiles()
                If (f.Attributes And FileAttributes.Hidden) <> 0 OrElse
                   String.Equals(f.Name, "desktop.ini", StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim item As New StartupItem With {
                    .Name = Path.GetFileNameWithoutExtension(f.Name), .Source = source, .Hive = hive,
                    .View = MainView, .Command = f.FullName, .FilePath = f.FullName,
                    .ApprovedName = "StartupFolder"}
                item.Enabled = IsStartupEnabled(item)
                items.Add(item)
            Next
        Catch ex As Exception
            AdvLog(Tr("Startup list") & " (" & Tr(source) & "): " & ex.Message)
        End Try
    End Sub

    ' An odd first byte means disabled, the same flag Task Manager uses
    Private Shared Function IsStartupEnabled(item As StartupItem) As Boolean
        If Not CanDisable Then Return True
        Using root = RegistryKey.OpenBaseKey(item.Hive, MainView),
              key = root.OpenSubKey(ApprovedKey & item.ApprovedName)
            If key Is Nothing Then Return True
            Dim data = TryCast(key.GetValue(item.ValueName), Byte())
            Return data Is Nothing OrElse data.Length = 0 OrElse (data(0) And 1) = 0
        End Using
    End Function

    Private Shared Sub SetStartupEnabled(item As StartupItem, enabled As Boolean)
        Dim data(11) As Byte
        data(0) = CByte(If(enabled, 2, 3))
        If Not enabled Then BitConverter.GetBytes(DateTime.Now.ToFileTime()).CopyTo(data, 4)
        Using root = RegistryKey.OpenBaseKey(item.Hive, MainView),
              key = root.CreateSubKey(ApprovedKey & item.ApprovedName)
            key.SetValue(item.ValueName, data, RegistryValueKind.Binary)
        End Using
    End Sub

    Private Sub AddStartupRow(item As StartupItem)
        Dim width = flpStartup.Width - SystemInformation.VerticalScrollBarWidth - 4
        Dim row As New Panel With {.Margin = New Padding(0), .Size = New Size(width, 34)}
        Dim box As New SquareCheck With {
            .Text = item.Name & "  (" & Tr(item.Source) & ")", .Checked = item.Enabled,
            .Enabled = CanDisable, .Location = New Point(0, 3), .Size = New Size(width - 100, 28)}
        ' A plain flat button: TileButton clips its text at this height
        Dim remove As New Button With {
            .Text = Tr("Remove"), .FlatStyle = FlatStyle.Flat, .BackColor = Theme.Red, .ForeColor = Color.White,
            .TextAlign = ContentAlignment.MiddleCenter, .UseVisualStyleBackColor = False,
            .Cursor = Cursors.Hand, .Location = New Point(width - 90, 3), .Size = New Size(86, 28)}
        remove.FlatAppearance.BorderSize = 0

        startTips.SetToolTip(box, item.Command)
        AddHandler box.CheckedChanged, Sub() ToggleStartup(box, item)
        AddHandler remove.Click, Sub() RemoveStartup(item)

        row.Controls.Add(box)
        row.Controls.Add(remove)
        flpStartup.Controls.Add(row)
    End Sub

    Private Sub ToggleStartup(box As SquareCheck, item As StartupItem)
        If revertingCheck Then Return
        Dim enable = box.Checked
        Dim allowed = item.Hive <> RegistryHive.LocalMachine OrElse IsAdmin()
        Try
            If allowed Then
                SetStartupEnabled(item, enable)
                item.Enabled = enable
                lblStartStatus.Text = item.Name & Tr(If(enable, " enabled.", " disabled."))
                SaveLog("startup", lblStartStatus.Text)
                Return
            End If
        Catch ex As Exception
            lblStartStatus.Text = item.Name & ": " & ex.Message
            SaveLog("startup", lblStartStatus.Text)
        End Try

        ' Not changed, so put the tick back
        revertingCheck = True
        box.Checked = item.Enabled
        revertingCheck = False
        If Not allowed Then RequireAdmin()
    End Sub

    Private Sub RemoveStartup(item As StartupItem)
        If item.Hive = RegistryHive.LocalMachine AndAlso Not RequireAdmin() Then Return
        If Not Confirm(String.Format(Tr("Remove {0} from startup? The program stays installed, and a backup is saved first."),
                                     item.Name)) Then Return
        Try
            If item.FilePath Is Nothing Then
                Dim entry As New RegEntry With {
                    .Label = item.Name, .Hive = item.Hive, .View = item.View,
                    .KeyPath = CurrentVersionKey & "Run", .ValueName = item.Name}
                SaveBackup(New List(Of RegEntry) From {entry})
                RemoveEntry(entry)
            Else
                ' Moving the file out of the Startup folder is the backup
                Dim folder = Path.Combine(Path.GetDirectoryName(BackupFolder),
                                          "StartupBackups\" & DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"))
                Directory.CreateDirectory(folder)
                IO.File.Move(item.FilePath, Path.Combine(folder, item.ValueName))
            End If
            SaveLog("startup", item.Name & Tr(" removed."))
            ' Reload after this click has finished, because it disposes the button
            BeginInvoke(New MethodInvoker(AddressOf LoadStartupList))
        Catch ex As Exception
            lblStartStatus.Text = item.Name & ": " & ex.Message
            SaveLog("startup", lblStartStatus.Text)
        End Try
    End Sub

    ' ----- Services tab -----

    Private Const ServicesRoot As String = "SYSTEM\CurrentControlSet\Services\"
    Private Const ServiceBackupKey As String = "Software\PCCleaner\Services"   ' original start types

    ' Services many PCs can do without: service name, title, what you lose
    Private Shared ReadOnly OptionalServices As String()() = {
        New String() {"DiagTrack", "Telemetry", "sends diagnostic data to Microsoft"},
        New String() {"dmwappushservice", "WAP push messages", "used by telemetry and device management"},
        New String() {"WerSvc", "Error Reporting", "no crash reports"},
        New String() {"MapsBroker", "Downloaded Maps", "no offline maps"},
        New String() {"lfsvc", "Location", "apps cannot find your location"},
        New String() {"RetailDemo", "Retail Demo", "only used on shop display PCs"},
        New String() {"Fax", "Fax", "no faxing"},
        New String() {"Spooler", "Print Spooler", "no printing, including Print to PDF"},
        New String() {"RemoteRegistry", "Remote Registry", "no registry editing over the network"},
        New String() {"WMPNetworkSvc", "Media Player sharing", "no media streaming to other devices"},
        New String() {"XblAuthManager", "Xbox Live sign-in", "Xbox and Game Pass sign-in fails"},
        New String() {"XblGameSave", "Xbox Live game save", "no Xbox cloud saves"},
        New String() {"XboxNetApiSvc", "Xbox Live networking", "Xbox online play may fail"},
        New String() {"SysMain", "SysMain (Superfetch)", "apps may open more slowly"},
        New String() {"WSearch", "Windows Search", "searching files gets much slower"}}

    Private Sub navServices_Click(sender As Object, e As EventArgs) Handles navServices.Click
        ShowPage(pnlServices, navServices)
        LoadServiceList()
    End Sub

    Private Sub btnServiceRefresh_Click(sender As Object, e As EventArgs) Handles btnServiceRefresh.Click
        LoadServiceList()
    End Sub

    Private Sub btnServiceBackup_Click(sender As Object, e As EventArgs) Handles btnServiceBackup.Click
        BackupServices()
    End Sub

    Private Sub btnServiceRestore_Click(sender As Object, e As EventArgs) Handles btnServiceRestore.Click
        RestoreServices()
    End Sub

    Private Sub LoadServiceList()
        startTips.RemoveAll()
        For Each row In flpServices.Controls.Cast(Of Control)().ToList()
            row.Dispose()
        Next

        For Each service In OptionalServices
            Using key = Registry.LocalMachine.OpenSubKey(ServicesRoot & service(0))
                If key Is Nothing Then Continue For ' not on this version of Windows
                AddServiceRow(service(0), service(1), service(2), CInt(key.GetValue("Start", 3)) <> 4)
            End Using
        Next
        lblServiceStatus.Text = Tr("Choose the services you don't need, then disable them.")
    End Sub

    Private Sub AddServiceRow(name As String, title As String, effect As String, enabled As Boolean)
        Dim width = flpServices.Width - SystemInformation.VerticalScrollBarWidth - 4
        Dim row As New Panel With {.Margin = New Padding(0), .Size = New Size(width, 34)}
        Dim info As New Label With {
            .AutoEllipsis = True, .TextAlign = ContentAlignment.MiddleLeft,
            .Location = New Point(0, 3), .Size = New Size(width - 100, 28)}
        Dim toggle As New Button With {
            .FlatStyle = FlatStyle.Flat, .ForeColor = Color.White, .UseVisualStyleBackColor = False,
            .TextAlign = ContentAlignment.MiddleCenter, .Cursor = Cursors.Hand,
            .Location = New Point(width - 90, 3), .Size = New Size(86, 28)}
        toggle.FlatAppearance.BorderSize = 0

        ' The label shows the state now; the button shows what a click does
        Dim show As Action = Sub()
                                 info.Text = Tr(title) & ": " & Tr(If(enabled, "enabled", "disabled"))
                                 toggle.Text = Tr(If(enabled, "Disable", "Enable"))
                                 toggle.BackColor = If(enabled, Theme.Red, Theme.Blue)
                             End Sub
        show()
        ' What you lose by disabling it shows on hover
        startTips.SetToolTip(info, Tr(effect) & Environment.NewLine & Tr("Service name: ") & name)
        AddHandler toggle.Click, Sub()
                                     If ToggleService(name, title, Not enabled) Then
                                         enabled = Not enabled
                                         show()
                                     End If
                                 End Sub

        row.Controls.Add(info)
        row.Controls.Add(toggle)
        flpServices.Controls.Add(row)
    End Sub

    ' Returns True if the service was changed
    Private Function ToggleService(name As String, title As String, enable As Boolean) As Boolean
        If Not RequireAdmin() Then Return False
        Dim changed = False
        Try
            lblServiceStatus.Text = Tr(title) & If(enable, EnableService(name), DisableService(name))
            changed = True
        Catch ex As Exception
            lblServiceStatus.Text = Tr(title) & ": " & ex.Message
        End Try
        SaveLog("services", lblServiceStatus.Text)
        Return changed
    End Function

    Private ReadOnly Property ServiceBackupFolder As String
        Get
            Return Path.Combine(Path.GetDirectoryName(BackupFolder), "ServiceBackups")
        End Get
    End Property

    ' Saves the start settings of the listed services to a .reg file
    Private Sub BackupServices()
        Try
            Dim text As New StringBuilder("Windows Registry Editor Version 5.00" & vbCrLf)
            For Each service In OptionalServices
                Using key = Registry.LocalMachine.OpenSubKey(ServicesRoot & service(0))
                    If key Is Nothing Then Continue For
                    text.AppendLine()
                    text.AppendLine("[HKEY_LOCAL_MACHINE\" & ServicesRoot & service(0) & "]")
                    text.AppendLine("""Start""=dword:" & CInt(key.GetValue("Start", 3)).ToString("x8"))
                    text.AppendLine("""DelayedAutostart""=dword:" & CInt(key.GetValue("DelayedAutostart", 0)).ToString("x8"))
                End Using
            Next
            Directory.CreateDirectory(ServiceBackupFolder)
            Dim file = Path.Combine(ServiceBackupFolder, "services-" & DateTime.Now.ToString("yyyyMMdd-HHmmss") & ".reg")
            IO.File.WriteAllText(file, text.ToString(), Encoding.Unicode)
            lblServiceStatus.Text = Tr("Backup saved: ") & Path.GetFileName(file)
        Catch ex As Exception
            lblServiceStatus.Text = Tr("Backup failed: ") & ex.Message
        End Try
        SaveLog("services", lblServiceStatus.Text)
    End Sub

    ' Applies a backup with sc.exe, so no restart is needed for the start types.
    ' Only the listed services are touched
    Private Sub RestoreServices()
        If Not RequireAdmin() Then Return
        Dim file As String
        Using dialog As New OpenFileDialog With {
                .Filter = Tr("Service backups") & " (*.reg)|*.reg", .InitialDirectory = ServiceBackupFolder}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            file = dialog.FileName
        End Using
        If Not Confirm(String.Format(Tr("Restore service settings from {0}?"), Path.GetFileName(file))) Then Return

        Try
            Dim starts As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim delayed As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim current = ""
            For Each line In IO.File.ReadAllLines(file)
                Dim section = Regex.Match(line, "^\[.*\\Services\\([^\\\]]+)\]$")
                Dim value = Regex.Match(line, "^""(Start|DelayedAutostart)""=dword:([0-9a-fA-F]{8})$")
                If section.Success Then
                    current = section.Groups(1).Value
                ElseIf value.Success Then
                    Dim number = Convert.ToInt32(value.Groups(2).Value, 16)
                    If value.Groups(1).Value = "Start" Then
                        starts(current) = number
                    ElseIf number = 1 Then
                        delayed.Add(current)
                    End If
                End If
            Next

            Dim restored = 0
            Dim failed = 0
            For Each service In OptionalServices
                Dim name = service(0)
                Dim start As Integer
                If Not starts.TryGetValue(name, start) OrElse start < 2 OrElse start > 4 Then Continue For
                Dim mode = If(start = 4, "disabled",
                              If(start = 3, "demand", If(delayed.Contains(name), "delayed-auto", "auto")))
                Dim output As String = ""
                If RunTool("sc.exe", "config " & name & " start= " & mode, output) = 0 Then
                    restored += 1
                    If start = 2 Then RunTool("sc.exe", "start " & name, output)
                Else
                    failed += 1
                End If
            Next
            LoadServiceList()
            lblServiceStatus.Text = String.Format(Tr("{0} services restored, {1} failed."), restored, failed)
        Catch ex As Exception
            lblServiceStatus.Text = Tr("Restore failed: ") & ex.Message
        End Try
        SaveLog("services", lblServiceStatus.Text)
    End Sub

    ' Saves the start type, then disables and stops the service
    Private Function DisableService(name As String) As String
        Using key = Registry.LocalMachine.OpenSubKey(ServicesRoot & name),
              backup = Registry.CurrentUser.CreateSubKey(ServiceBackupKey)
            Dim start = CInt(key.GetValue("Start", 3))
            Dim mode = If(start <> 2, "demand",
                          If(CInt(key.GetValue("DelayedAutostart", 0)) = 1, "delayed-auto", "auto"))
            backup.SetValue(name, mode)
        End Using

        Dim output As String = ""
        If RunTool("sc.exe", "config " & name & " start= disabled", output) <> 0 Then
            Throw New InvalidOperationException(Tr("could not be disabled."))
        End If
        Dim code = RunTool("sc.exe", "stop " & name, output)
        ' 1062 means it was not running
        Return Tr(If(code = 0 OrElse code = 1062, " disabled.", " disabled. It stops after a restart."))
    End Function

    ' Puts back the saved start type (manual if none was saved)
    Private Function EnableService(name As String) As String
        Dim mode = "demand"
        Using backup = Registry.CurrentUser.OpenSubKey(ServiceBackupKey)
            If backup IsNot Nothing Then mode = CStr(backup.GetValue(name, mode))
        End Using
        If mode <> "auto" AndAlso mode <> "delayed-auto" Then mode = "demand"

        Dim output As String = ""
        If RunTool("sc.exe", "config " & name & " start= " & mode, output) <> 0 Then
            Throw New InvalidOperationException(Tr("could not be enabled."))
        End If
        If mode <> "demand" Then RunTool("sc.exe", "start " & name, output)
        Return Tr(" enabled.")
    End Function

    ' Runs a Windows tool without a window and returns its exit code
    Private Shared Function RunTool(tool As String, arguments As String, ByRef output As String) As Integer
        Dim info As New ProcessStartInfo(ToolPath(tool), arguments) With {
            .UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardOutput = True}
        Using p = Process.Start(info)
            output = p.StandardOutput.ReadToEnd()
            p.WaitForExit()
            Return p.ExitCode
        End Using
    End Function

    ' Runs a Windows tool in its own console window, so you can watch its progress
    Private Shared Function RunInWindow(tool As String, arguments As String) As Integer
        Dim info As New ProcessStartInfo(ToolPath(tool), arguments) With {.UseShellExecute = False}
        Using p = Process.Start(info)
            p.WaitForExit()
            Return p.ExitCode
        End Using
    End Function

    Private Shared Function ToolPath(tool As String) As String
        ' A 32-bit app on 64-bit Windows must ask for "Sysnative" to get the 64-bit tools
        Dim folder = Environment.SystemDirectory
        If Environment.Is64BitOperatingSystem AndAlso Not Environment.Is64BitProcess Then
            folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative")
        End If
        Return Path.Combine(folder, tool)
    End Function

    Private Shared Function IsAdmin() As Boolean
        Return New WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator)
    End Function

    ' Offers to restart the app as administrator when needed
    Private Function RequireAdmin() As Boolean
        If IsAdmin() Then Return True
        If Not Confirm(Tr("This needs administrator rights. Restart Simple PC Cleaner as administrator?")) Then Return False
        Try
            Process.Start(New ProcessStartInfo(Application.ExecutablePath) With {.UseShellExecute = True, .Verb = "runas"})
            exiting = True   ' this copy must close, not hide in the tray
            Close()
        Catch ex As Exception
            AdvLog(Tr("Not restarted: ") & ex.Message)
        End Try
        Return False
    End Function

    Private Function Confirm(question As String) As Boolean
        isBusy = True    ' no auto clean while the question is on screen
        Dim answer = MessageBox.Show(question, Tr("Confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        isBusy = False
        Return answer = DialogResult.Yes
    End Function

    Private Sub AdvLog(text As String)
        If runResults IsNot Nothing Then runResults.Add(text)
        SaveLog("advanced", text)
        If txtAdvLog.TextLength > 20000 Then txtAdvLog.Clear()
        txtAdvLog.AppendText(text & Environment.NewLine)
    End Sub

    Private Async Sub btnRam_Click(sender As Object, e As EventArgs) Handles btnRam.Click
        Await CleanRam("manual")
    End Sub

    Private Async Function CleanRam(reason As String) As Task
        SetBusy(True)
        Try
            Dim before = GetMemory().ullAvailPhys
            Dim count = Await Task.Run(Function() TrimProcesses())
            Await Task.Delay(1000)
            Dim freed = CLng(GetMemory().ullAvailPhys) - CLng(before)
            Log(String.Format(Tr("{0} RAM ({1}): trimmed {2} processes, {3} more available now."),
                              DateTime.Now.ToString("HH:mm"), Tr(reason), count, FormatSize(Math.Max(0L, freed))))
            UpdateRam()
        Catch ex As Exception
            Log(Tr("RAM cleaning failed: ") & ex.Message)
        Finally
            lastClean = DateTime.Now
            nextClean = lastClean.AddMinutes(autoEveryMinutes)   ' restart the countdown
            ShowStatus()
            SetBusy(False)
        End Try
    End Function

    Private Function TrimProcesses() As Integer
        Dim count = 0
        For Each p In Process.GetProcesses()
            Try
                If EmptyWorkingSet(p.Handle) Then count += 1
            Catch ex As Exception
                ' Protected system process
            Finally
                p.Dispose()
            End Try
        Next
        Return count
    End Function

    Private Function GetMemory() As MEMORYSTATUSEX
        Dim m As New MEMORYSTATUSEX
        m.dwLength = CUInt(Marshal.SizeOf(GetType(MEMORYSTATUSEX)))
        GlobalMemoryStatusEx(m)
        Return m
    End Function

    Private Sub UpdateRam()
        Dim m = GetMemory()
        Dim load = CInt(Math.Min(100UI, m.dwMemoryLoad))
        lblRam.Text = String.Format(Tr("RAM in use") & Environment.NewLine & Tr("{0} free of {1}"),
                                    FormatSize(CLng(m.ullAvailPhys)), FormatSize(CLng(m.ullTotalPhys)))

        ' The tile is blue when normal, orange when high, red when very high
        Dim tileColor = If(load >= 90, Theme.Red, If(load >= 75, Theme.Orange, Theme.Blue))
        pnlRamTile.BackColor = tileColor
        barRam.BackColor = Theme.Mix(tileColor, Color.White, 0.35)
        lblPercent.Text = load & "%"
        barRam.Value = CInt(load)
        UpdateTray(load, m, tileColor)
    End Sub

    ' ----- Updates (GitHub releases) -----

    Private Const ReleasesUrl As String = SourceUrl & "/releases"
    Private Const LatestApi As String = "https://api.github.com/repos/onyx2843/Simple-PC-Cleaner/releases/latest"
    Private Const UpdateFile As String = "PCCleaner.exe"   ' attach this file to each release
    Private Const UpdateHours As Integer = 24

    Private nextUpdateCheck As DateTime = DateTime.Now.AddSeconds(5)
    Private updating As Boolean
    Private restartArguments As String   ' not Nothing = start the new version after closing

    Private Class ReleaseInfo
        Public Number As Version
        Public Url As String       ' Nothing means the release has no UpdateFile
        Public Sha256 As String    ' Nothing means GitHub gave no checksum
    End Class

    Private Async Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Await CheckForUpdate(True)
    End Sub

    ' Looks for a newer release, downloads it and installs it.
    ' manual = the tile was clicked, so questions may be asked
    Private Async Function CheckForUpdate(manual As Boolean) As Task
        If updating Then Return
        updating = True
        nextUpdateCheck = DateTime.Now.AddHours(UpdateHours)
        btnUpdate.Enabled = False
        Dim newFile = Application.ExecutablePath & ".new"
        Try
            DeleteQuietly(Application.ExecutablePath & ".old")   ' left by the last update
            ShowUpdate(Tr("Checking for update..."))
            Dim json = Await Task.Run(Function() DownloadText(LatestApi))
            If json Is Nothing Then
                ShowUpdate(Tr("No release has been published yet."))
                Return
            End If
            Dim release = ReadRelease(json)
            Dim current = ParseVersion(Application.ProductVersion)
            If release.Number <= current Then
                ShowUpdate(Tr("You have the latest version."))
                Return
            End If
            If release.Url Is Nothing Then
                Throw New Exception(Tr("the new release has no file named ") & UpdateFile & ".")
            End If

            ShowUpdate(Tr("Downloading the new version..."))
            Await Task.Run(Sub() DownloadFile(release.Url, newFile))
            CheckDownload(newFile, release, current)

            ' Never restart in the middle of a clean or while a question is open
            While isBusy
                ShowUpdate(Tr("Update ready. Waiting for the current task to finish..."))
                Await Task.Delay(2000)
            End While
            ShowUpdate(Tr("Installing the update..."))
            InstallUpdate(newFile)
        Catch ex As WebException
            Dim response = TryCast(ex.Response, HttpWebResponse)
            If response IsNot Nothing AndAlso response.StatusCode = HttpStatusCode.NotFound Then
                ShowUpdate(Tr("No release has been published yet."))
            Else
                ShowUpdate(Tr("Could not check for update: ") & ex.Message)
            End If
        Catch ex As UnauthorizedAccessException
            ' For example, the app is in Program Files
            ShowUpdate(Tr("Administrator rights are needed to update."))
            If manual Then RequireAdmin()
        Catch ex As Exception
            ShowUpdate(Tr("Update failed: ") & ex.Message)
        Finally
            DeleteQuietly(newFile)
            updating = False
            btnUpdate.Enabled = True
        End Try
    End Function

    Private Sub ShowUpdate(text As String)
        lblUpdate.Text = text
        SaveLog("update", text)
    End Sub

    Private Shared Function OpenUrl(url As String) As WebResponse
        ' GitHub needs TLS 1.2 (3072), which older .NET versions leave off
        ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or
                                               CType(3072, SecurityProtocolType)
        Dim request = DirectCast(WebRequest.Create(url), HttpWebRequest)
        request.UserAgent = "SimplePCCleaner"   ' GitHub refuses requests without one
        request.Timeout = 30000
        request.ReadWriteTimeout = 30000
        Return request.GetResponse()
    End Function

    Private Shared Function DownloadText(url As String) As String
        Try
            Using response = OpenUrl(url), reader As New StreamReader(response.GetResponseStream())
                Return reader.ReadToEnd()
            End Using
        Catch ex As WebException
            ' 404 = no release yet. Handled here so the debugger does not stop on it
            Dim reply = TryCast(ex.Response, HttpWebResponse)
            If reply IsNot Nothing AndAlso reply.StatusCode = HttpStatusCode.NotFound Then Return Nothing
            Throw
        End Try
    End Function

    Private Shared Sub DownloadFile(url As String, target As String)
        Using response = OpenUrl(url), source = response.GetResponseStream(), output = IO.File.Create(target)
            source.CopyTo(output)
        End Using
    End Sub

    ' Takes the version and the download address from GitHub's answer
    Private Shared Function ReadRelease(json As String) As ReleaseInfo
        Dim tag = Regex.Match(json, """tag_name""\s*:\s*""([^""]+)""")
        Dim release As New ReleaseInfo With {.Number = ParseVersion(tag.Groups(1).Value)}
        Dim asset = Regex.Match(json, """name""\s*:\s*""" & Regex.Escape(UpdateFile) &
                                """.*?""browser_download_url""\s*:\s*""([^""]+)""",
                                RegexOptions.IgnoreCase Or RegexOptions.Singleline)
        If asset.Success Then
            release.Url = asset.Groups(1).Value
            Dim digest = Regex.Match(asset.Value, """digest""\s*:\s*""sha256:([0-9a-fA-F]{64})""")
            If digest.Success Then release.Sha256 = digest.Groups(1).Value
        End If
        Return release
    End Function

    ' "v1.2", "1.2.0" and "1.2.0.0" all mean the same version
    Private Shared Function ParseVersion(text As String) As Version
        Dim found = Regex.Match(If(text, ""), "\d+(\.\d+){0,3}")
        If Not found.Success Then Throw New Exception(Tr("no version number found."))
        Dim parts = found.Value.Split("."c).Select(Function(x) Integer.Parse(x)).ToList()
        While parts.Count < 4
            parts.Add(0)
        End While
        Return New Version(parts(0), parts(1), parts(2), parts(3))
    End Function

    ' A damaged file, or one that is not newer, must never replace the app
    Private Shared Sub CheckDownload(fileName As String, release As ReleaseInfo, current As Version)
        If release.Sha256 IsNot Nothing Then
            Using stream = IO.File.OpenRead(fileName), sha = SHA256.Create()
                Dim hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "")
                If Not hash.Equals(release.Sha256, StringComparison.OrdinalIgnoreCase) Then
                    Throw New Exception(Tr("the download is damaged."))
                End If
            End Using
        End If
        ' Without this check a wrong version number would update again and again
        If ParseVersion(FileVersionInfo.GetVersionInfo(fileName).ProductVersion) <= current Then
            Throw New Exception(Tr("the downloaded app does not have a higher version number."))
        End If
    End Sub

    ' Windows lets a running program be renamed, so swap the files and start again
    Private Sub InstallUpdate(newFile As String)
        Dim exe = Application.ExecutablePath
        Dim oldFile = exe & ".old"
        IO.File.Delete(oldFile)
        IO.File.Move(exe, oldFile)
        Try
            IO.File.Move(newFile, exe)
        Catch
            IO.File.Move(oldFile, exe)   ' put the working version back
            Throw
        End Try
        Dim onScreen = Visible AndAlso WindowState <> FormWindowState.Minimized
        restartArguments = If(onScreen, "/updated", "/updated /tray")
        exiting = True
        Close()
    End Sub

    Private Shared Sub DeleteQuietly(fileName As String)
        Try
            IO.File.Delete(fileName)
        Catch ex As Exception
            ' Still in use or protected: try again next time
        End Try
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Dim args = Environment.GetCommandLineArgs()
        If args.Contains("/tray") Then
            Hide()
            Opacity = 1
        End If
        If args.Contains("/updated") AndAlso trayIcon IsNot Nothing Then
            trayIcon.ShowBalloonTip(5000, "Simple PC Cleaner",
                                    Tr("Updated to version ") & Application.ProductVersion, ToolTipIcon.Info)
        End If
    End Sub

    ' ----- Tray icon -----

    Private Sub InitTray()
        Dim menu As New ContextMenuStrip
        menu.Items.Add("Show/Hide", Nothing, Sub() ToggleWindow())
        Dim cleanItem = menu.Items.Add("Clean RAM", Nothing, Sub() CleanFromTray())
        menu.Items.Add("Settings", Nothing, Sub()
                                                ShowFromTray()
                                                ShowPage(pnlSettings, navSettings)
                                            End Sub)
        menu.Items.Add("About", Nothing, Sub()
                                             ShowFromTray()
                                             ShowPage(pnlAbout, navAbout)
                                         End Sub)
        menu.Items.Add(New ToolStripSeparator)
        menu.Items.Add("Exit", Nothing, Sub()
                                            exiting = True
                                            Close()
                                        End Sub)
        ' Grey out Clean RAM while something else is running
        AddHandler menu.Opening, Sub() cleanItem.Enabled = Not isBusy

        trayIcon = New NotifyIcon With {.ContextMenuStrip = menu}
        AddHandler trayIcon.MouseClick, Sub(sender As Object, e As MouseEventArgs)
                                            ' Right click is left to the menu
                                            If e.Button = MouseButtons.Left Then DoTrayAction(clickAction)
                                            If e.Button = MouseButtons.Middle Then DoTrayAction(middleAction)
                                        End Sub
    End Sub

    Private Sub DoTrayAction(action As Integer)
        If action = 1 Then ToggleWindow()
        If action = 2 Then CleanFromTray()
    End Sub

    Private Async Sub CleanFromTray()
        If Not isBusy Then Await CleanRam("tray")
    End Sub

    ' A "Mouse control" box that copies the layout of the "memory management" box
    Private Sub InitClickSettings()
        Dim memory = TryCast(chkAbove.Parent, GroupBox)
        Dim page As Control = If(memory Is Nothing, pnlSettings, memory.Parent)
        Dim group As New GroupBox With {.Text = "Tray Icon", .Size = New Size(380, 220)}

        ' Row positions, used as they are if there is no box to copy
        Dim left = 20
        Dim listWidth = 130
        Dim captionTops = {30, 120}
        Dim listTops = {60, 150}

        If memory IsNot Nothing Then
            group.Size = memory.Size
            group.Font = memory.Font
            group.ForeColor = memory.ForeColor
            group.BackColor = memory.BackColor
            group.FlatStyle = memory.FlatStyle
            left = numAbove.Left
            listWidth = numAbove.Width
            listTops = {chkAbove.Top, chkEvery.Top}
            Dim labels = memory.Controls.OfType(Of Label)().OrderBy(Function(x) x.Top).ToList()
            If labels.Count >= 2 Then
                left = labels(0).Left
                captionTops = {labels(0).Top, labels(1).Top}
            Else
                captionTops = {chkAbove.Top - 28, chkEvery.Top - 28}
            End If

            ' Beside the memory box, narrowed if needed. Below it if there is no room
            Dim room = page.ClientSize.Width - memory.Right - 16
            If room >= left + listWidth + 16 Then
                group.Width = Math.Min(memory.Width, room)
                group.Location = New Point(memory.Right + 8, memory.Top)
            Else
                group.Location = New Point(memory.Left, memory.Bottom + 8)
            End If
        Else
            group.Location = New Point(Math.Max(0, pnlSettings.ClientSize.Width - group.Width - 12), 12)
        End If

        Dim captions = {"Single click:", "Middle click:"}
        Dim lists = {cboClick, cboMiddle}
        For i = 0 To 1
            group.Controls.Add(New Label With {
                .Text = captions(i), .AutoSize = True, .Location = New Point(left, captionTops(i))})
            lists(i).DropDownStyle = ComboBoxStyle.DropDownList
            lists(i).Items.AddRange(New Object() {"Nothing", "Show/Hide", "Clean RAM"})
            lists(i).Width = listWidth
            lists(i).Location = New Point(left, listTops(i))
            group.Controls.Add(lists(i))
        Next

        page.Controls.Add(group)
        group.BringToFront()
        If TypeOf page Is ScrollableControl Then DirectCast(page, ScrollableControl).AutoScroll = True
    End Sub

    ' Draws the RAM % on the icon and updates the hover text
    Private Sub UpdateTray(load As Integer, m As MEMORYSTATUSEX, backColor As Color)
        If trayIcon Is Nothing Then Return
        trayIcon.Text = String.Format(Tr("RAM {0}% - {1} free"), load, FormatSize(CLng(m.ullAvailPhys)))
        If load = trayLoad Then Return ' the number has not changed

        Dim size = SystemInformation.SmallIconSize
        Dim newHandle As IntPtr
        Using bmp As New Bitmap(size.Width, size.Height)
            Using g = Graphics.FromImage(bmp),
                  font As New Font("Tahoma", size.Height * If(load >= 100, 0.55F, 0.75F), FontStyle.Bold, GraphicsUnit.Pixel),
                  format As New StringFormat(StringFormat.GenericTypographic)
                format.Alignment = StringAlignment.Center
                format.LineAlignment = StringAlignment.Center
                g.Clear(backColor)
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit
                g.DrawString(load.ToString(), font, Brushes.White,
                             New RectangleF(0, 0, size.Width, size.Height), format)
            End Using
            newHandle = bmp.GetHicon()
        End Using

        trayIcon.Icon = System.Drawing.Icon.FromHandle(newHandle)
        trayIcon.Visible = True
        If trayHandle <> IntPtr.Zero Then DestroyIcon(trayHandle) ' avoids a handle leak
        trayHandle = newHandle
        trayLoad = load
    End Sub

    Private Sub ToggleWindow()
        If Visible AndAlso WindowState <> FormWindowState.Minimized Then
            Hide()
        Else
            ShowFromTray()
        End If
    End Sub

    Private Sub ShowFromTray()
        Show()
        If WindowState = FormWindowState.Minimized Then WindowState = FormWindowState.Normal
        Activate()
    End Sub

    ' The close button only hides the window. Windows shutdown and Task Manager still close the app
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If exiting OrElse trayIcon Is Nothing OrElse e.CloseReason <> CloseReason.UserClosing Then Return
        e.Cancel = True
        Hide()
    End Sub

    ' Without this, a dead icon stays in the tray after the app closes
    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        tmrRam.Stop()
        If trayIcon IsNot Nothing Then
            trayIcon.Visible = False
            trayIcon.Dispose()
            trayIcon = Nothing
        End If
        If trayHandle <> IntPtr.Zero Then DestroyIcon(trayHandle)
        trayHandle = IntPtr.Zero

        ' An update was installed: start the new version
        If restartArguments IsNot Nothing Then
            Try
                Process.Start(Application.ExecutablePath, restartArguments)
            Catch ex As Exception
                MessageBox.Show(Tr("The update is installed. Please start Simple PC Cleaner again.") &
                                Environment.NewLine & ex.Message, "Simple PC Cleaner")
            End Try
        End If
    End Sub

    Private Async Sub tmrRam_Tick(sender As Object, e As EventArgs) Handles tmrRam.Tick
        UpdateRam()
        ' Automatic check: soon after start, then once a day
        If DateTime.Now >= nextUpdateCheck Then
            Dim ignored = CheckForUpdate(False)
        End If
        If isBusy Then Return

        ' Deleted while the app is open: go back to the defaults and create it again
        If iniFile IsNot Nothing AndAlso Not IO.File.Exists(iniFile) Then RestoreDefaults()

        If autoEveryOn AndAlso DateTime.Now >= nextClean Then
            Await CleanRam("timer")
        ElseIf autoAboveOn AndAlso GetMemory().dwMemoryLoad > autoAboveLimit AndAlso
               (DateTime.Now - lastClean).TotalSeconds >= AboveCooldownSeconds Then
            Await CleanRam(Tr("above ") & autoAboveLimit & "%")
        End If
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        ApplySettings()
        Dim saved = SaveSettings()
        lblStatus.Text = Tr(If(saved, "Saved. ", "Settings file not saved. ")) & lblStatus.Text
    End Sub

    ' The values on the Settings tab take effect only here
    Private Sub ApplySettings()
        autoAboveOn = chkAbove.Checked
        autoAboveLimit = CInt(numAbove.Value)
        autoEveryOn = chkEvery.Checked
        autoEveryMinutes = CInt(numEvery.Value)
        clickAction = cboClick.SelectedIndex
        middleAction = cboMiddle.SelectedIndex
        nextClean = DateTime.Now.AddMinutes(autoEveryMinutes)
        ShowStatus()
    End Sub

    Private Sub ShowStatus()
        Dim parts As New List(Of String)
        If autoAboveOn Then parts.Add(Tr("cleans when RAM is above ") & autoAboveLimit & "%")
        If autoEveryOn Then parts.Add(Tr("next timed clean at ") & nextClean.ToString("HH:mm:ss"))
        lblStatus.Text = If(parts.Count = 0, Tr("Auto clean is off."),
                            Tr("Auto clean: ") & String.Join(", ", parts) & ".")
    End Sub

    ' ----- Settings (PCCleaner.ini) -----

    ' The app's folder comes first; the other is used if that one is read-only
    Private Shared ReadOnly Property IniPaths As String()
        Get
            Return {Path.Combine(Application.StartupPath, "PCCleaner.ini"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                 "PCCleaner\PCCleaner.ini")}
        End Get
    End Property

    ' A missing or unreadable file, or a bad value, gives the default.
    ' The file is then written again, so it is always there and complete
    Private Sub LoadSettings()
        Dim values As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Try
            ' The most recently saved file wins
            Dim newest = IniPaths.Where(Function(x) IO.File.Exists(x)).
                         OrderByDescending(Function(x) IO.File.GetLastWriteTime(x)).FirstOrDefault()
            If newest Is Nothing Then
                Log(Tr("Settings file not found. Using the default settings."))
            Else
                For Each line In IO.File.ReadAllLines(newest)
                    Dim parts = line.Split({"="c}, 2)
                    Dim number As Integer
                    If parts.Length = 2 AndAlso Integer.TryParse(parts(1).Trim(), number) Then
                        values(parts(0).Trim()) = number
                    End If
                Next
            End If
        Catch ex As Exception
            values.Clear()
            Log(Tr("Could not read the settings, using the defaults: ") & ex.Message)
        End Try

        UseSettings(values)
    End Sub

    Private Sub RestoreDefaults()
        Log(Tr("Settings file was deleted. Default settings restored."))
        UseSettings(New Dictionary(Of String, Integer))   ' empty = all defaults
        ApplySettings()
    End Sub

    ' Shows the values on the Settings tab, sets the startup entry and saves the file
    Private Sub UseSettings(values As Dictionary(Of String, Integer))
        chkAbove.Checked = ReadSetting(values, "AboveOn", 0) = 1
        chkEvery.Checked = ReadSetting(values, "EveryOn", 0) = 1
        SetNumber(numAbove, ReadSetting(values, "AbovePercent", 80))
        SetNumber(numEvery, ReadSetting(values, "EveryMinutes", 30))
        chkStartup.Checked = ReadSetting(values, "StartWithWindows", 0) = 1
        cboClick.SelectedIndex = Math.Max(0, Math.Min(2, ReadSetting(values, "TrayClick", 1)))
        cboMiddle.SelectedIndex = Math.Max(0, Math.Min(2, ReadSetting(values, "TrayMiddleClick", 2)))
        savedLanguage = If(ReadSetting(values, "Language", 0) = 1, 1, 0)
        ' Nothing at startup: InitLanguage applies it once the window is built
        If languageReady Then SetLanguage(savedLanguage)
        SaveSettings()
    End Sub

    Private Shared Function ReadSetting(values As Dictionary(Of String, Integer), name As String,
                                        fallback As Integer) As Integer
        Dim number As Integer
        Return If(values.TryGetValue(name, number), number, fallback)
    End Function

    ' Returns True if the file was saved
    Private Function WriteIni() As Boolean
        Dim lines = {"[Settings]",
                     "AboveOn=" & If(chkAbove.Checked, 1, 0),
                     "AbovePercent=" & CInt(numAbove.Value),
                     "EveryOn=" & If(chkEvery.Checked, 1, 0),
                     "EveryMinutes=" & CInt(numEvery.Value),
                     "StartWithWindows=" & If(chkStartup.Checked, 1, 0),
                     "TrayClick=" & cboClick.SelectedIndex,
                     "TrayMiddleClick=" & cboMiddle.SelectedIndex,
                     "Language=" & savedLanguage}
        iniFile = Nothing
        For Each target In IniPaths
            Try
                Directory.CreateDirectory(Path.GetDirectoryName(target))
                IO.File.WriteAllLines(target, lines)
                iniFile = target
                If target = IniPaths(0) Then DeleteOldIni()
                Return True
            Catch ex As Exception
                Log(Tr("Could not save ") & target & ": " & ex.Message)
            End Try
        Next
        Return False
    End Function

    ' An old second copy must not bring old settings back after the main file is deleted
    Private Sub DeleteOldIni()
        Try
            If IO.File.Exists(IniPaths(1)) Then IO.File.Delete(IniPaths(1))
        Catch ex As Exception
            Log(Tr("Could not remove the old settings file: ") & ex.Message)
        End Try
    End Sub

    Private Function SaveSettings() As Boolean
        Try
            Using key = Registry.CurrentUser.CreateSubKey(RunKey)
                If chkStartup.Checked Then
                    ' Quotes keep a path with spaces together
                    key.SetValue(RunName, """" & Application.ExecutablePath & """")
                Else
                    key.DeleteValue(RunName, False)
                End If
            End Using
        Catch ex As Exception
            Log(Tr("Could not change the startup entry: ") & ex.Message)
        End Try
        Return WriteIni()
    End Function

    Private Shared Sub SetNumber(box As NumericUpDown, value As Integer)
        box.Value = Math.Max(box.Minimum, Math.Min(box.Maximum, CDec(value)))
    End Sub

    Private Sub SetBusy(busy As Boolean)
        isBusy = busy
        btnScan.Enabled = Not busy
        btnClean.Enabled = Not busy
        btnRam.Enabled = Not busy
        For Each group In cleanGroups
            group.Header.Enabled = Not busy
            For Each item In group.Items
                item.Box.Enabled = Not busy
            Next
        Next
        btnRun.Enabled = Not busy
        ' Lock only the ticks: a disabled list cannot be scrolled
        For Each box In ToolBoxes().Concat(flpRegistry.Controls.OfType(Of SquareCheck)())
            box.Enabled = Not busy
        Next
        btnRegScan.Enabled = Not busy
        btnRegClean.Enabled = Not busy
        btnRegRestore.Enabled = Not busy
        btnEnglish.Enabled = Not busy   ' no language change in the middle of a task
        btnVietnamese.Enabled = Not busy
        UseWaitCursor = busy
    End Sub

    Private Sub Log(text As String)
        SaveLog("cleaner", text)
        If txtLog.TextLength > 20000 Then txtLog.Clear()
        txtLog.AppendText(text & Environment.NewLine)
    End Sub

    ' ----- Language -----

    Private ReadOnly btnEnglish As New Button
    Private ReadOnly btnVietnamese As New Button
    Private ReadOnly fixedTexts As New Dictionary(Of Control, String)        ' English text of each control
    Private ReadOnly menuTexts As New Dictionary(Of ToolStripItem, String)
    Private savedLanguage As Integer     ' 0 = English, 1 = Vietnamese
    Private languageReady As Boolean

    ' Adds the switch to the top banner and remembers every English text
    Private Sub InitLanguage(language As Integer)
        CollectTexts(Me)
        For Each item As ToolStripItem In trayIcon.ContextMenuStrip.Items
            If Not TypeOf item Is ToolStripSeparator Then menuTexts(item) = item.Text
        Next

        Dim s = pnlTop.Width / 920.0F   ' follows the form's DPI scaling
        Dim buttons = {btnEnglish, btnVietnamese}
        Dim captions = {"EN", "VI"}
        For i = 0 To 1
            Dim index = i
            With buttons(i)
                .Text = captions(i)
                .AccessibleName = If(i = 0, "English", "Tiếng Việt")
                .FlatStyle = FlatStyle.Flat
                .FlatAppearance.BorderSize = 0
                .ForeColor = Color.White
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
                .Cursor = Cursors.Hand
                .Size = New Size(CInt(44 * s), CInt(28 * s))
                .Location = New Point(pnlTop.Width - CInt((108 - 46 * i) * s), CInt(18 * s))
            End With
            AddHandler buttons(i).Click, Sub() ChooseLanguage(index)
            pnlTop.Controls.Add(buttons(i))
        Next
        lblVersion.Left = btnEnglish.Left - lblVersion.Width - CInt(12 * s)
        lblVersion.BringToFront()

        languageReady = True
        SetLanguage(language)
    End Sub

    ' Only texts with a translation are kept, so names and numbers are never touched
    Private Sub CollectTexts(parent As Control)
        For Each child As Control In parent.Controls
            If HasTranslation(child.Text) Then fixedTexts(child) = child.Text
            CollectTexts(child)
        Next
    End Sub

    Private Sub ChooseLanguage(language As Integer)
        If isBusy Then Return
        SetLanguage(language)
        SaveLanguage()
    End Sub

    Private Sub SetLanguage(language As Integer)
        savedLanguage = language
        Vietnamese = language = 1
        btnEnglish.BackColor = If(Vietnamese, Theme.TabHover, Theme.Blue)
        btnVietnamese.BackColor = If(Vietnamese, Theme.Blue, Theme.TabHover)

        For Each pair In fixedTexts
            pair.Key.Text = Tr(pair.Value)
        Next
        For Each pair In menuTexts
            pair.Key.Text = Tr(pair.Value)
        Next
        lblVersion.Text = Tr("Version ") & Application.ProductVersion
        lblAuthor.Text = Tr("Developer: ") & "onyx2843"

        For Each list In {cboClick, cboMiddle}
            Dim chosen = list.SelectedIndex
            list.Items.Clear()
            list.Items.AddRange(New Object() {Tr("Nothing"), Tr("Show/Hide"), Tr("Clean RAM")})
            list.SelectedIndex = chosen
        Next

        ' Scan results are in the old language, so the items start again
        For Each item In cleanGroups.SelectMany(Function(g) g.Items)
            item.State.Text = Tr("Need Scan")
        Next
        For Each box In flpRegistry.Controls.OfType(Of SquareCheck)()
            box.Text = RegLabel(DirectCast(box.Tag, RegEntry).Label)
        Next
        If flpStartup.Controls.Count > 0 Then LoadStartupList()
        If flpServices.Controls.Count > 0 Then LoadServiceList()

        lblUpdate.Text = ""
        ShowStatus()
        UpdateRam()
        chkAbove.Invalidate()
        chkEvery.Invalidate()
        chkStartup.Invalidate()
    End Sub

    ' Changes only the language line, so settings not yet applied are not saved
    Private Sub SaveLanguage()
        If iniFile Is Nothing Then Return
        Try
            Dim lines = IO.File.ReadAllLines(iniFile).Where(Function(x) Not x.StartsWith("Language=")).ToList()
            lines.Add("Language=" & savedLanguage)
            IO.File.WriteAllLines(iniFile, lines)
        Catch ex As Exception
            Log(Tr("Could not save ") & iniFile & ": " & ex.Message)
        End Try
    End Sub

    ' "Startup: name" keeps the name and translates the part before it
    Private Shared Function RegLabel(label As String) As String
        Dim cut = label.IndexOf(": ")
        Return Tr(label.Substring(0, cut)) & label.Substring(cut)
    End Function

    ' Adds the line to Logs\yyyy-MM-dd.log in the app's folder
    Private Shared Sub SaveLog(source As String, text As String)
        If text = "" Then Return
        Dim entry = DateTime.Now.ToString("HH:mm:ss") & " [" & source & "] " & text & Environment.NewLine
        ' If the app's folder is read-only (Program Files), use the local app data folder
        For Each root In {Application.StartupPath,
                          Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PCCleaner")}
            Try
                Dim folder = Path.Combine(root, "Logs")
                Directory.CreateDirectory(folder)
                IO.File.AppendAllText(Path.Combine(folder, DateTime.Now.ToString("yyyy-MM-dd") & ".log"), entry)
                Return
            Catch ex As Exception
                ' Try the next place; a failed log must not stop the app
            End Try
        Next
    End Sub

    Private Shared Function FormatSize(bytes As Long) As String
        If bytes >= 1L << 30 Then Return (bytes / (1L << 30)).ToString("0.00") & " GB"
        If bytes >= 1L << 20 Then Return (bytes / (1L << 20)).ToString("0.0") & " MB"
        Return (bytes / 1024).ToString("0") & " KB"
    End Function

End Class
