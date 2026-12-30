Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

' Windows 8 Metro colors and helpers
Public Module Theme
    Public ReadOnly Blue As Color = Color.FromArgb(0, 114, 198)
    Public ReadOnly Orange As Color = Color.FromArgb(202, 80, 16)
    Public ReadOnly Red As Color = Color.FromArgb(185, 29, 71)
    Public ReadOnly Gray As Color = Color.FromArgb(118, 118, 118)
    Public ReadOnly DisabledGray As Color = Color.FromArgb(163, 163, 163)
    Public ReadOnly TabDark As Color = Color.FromArgb(45, 45, 48)
    Public ReadOnly TabHover As Color = Color.FromArgb(63, 63, 70)
    Public ReadOnly TabSelected As Color = Color.FromArgb(24, 24, 24)
    Public ReadOnly TabText As Color = Color.FromArgb(200, 200, 200)

    Public Const Painting As ControlStyles =
        ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
        ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw

    ' Blends color b into color a (0 = all a, 1 = all b)
    Public Function Mix(a As Color, b As Color, amount As Double) As Color
        Return Color.FromArgb(CInt(a.R + (CInt(b.R) - a.R) * amount),
                              CInt(a.G + (CInt(b.G) - a.G) * amount),
                              CInt(a.B + (CInt(b.B) - a.B) * amount))
    End Function
End Module

' Large text tab: dark tile, blue strip when selected
Public Class NavButton
    Inherits Button

    Private hover As Boolean
    Private isSelected As Boolean

    Public Sub New()
        SetStyle(Theme.Painting, True)
        Cursor = Cursors.Hand
    End Sub

    <DefaultValue(False)>
    Public Property Selected As Boolean
        Get
            Return isSelected
        End Get
        Set(value As Boolean)
            isSelected = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        hover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Dim s = g.DpiX / 96.0F
        g.Clear(If(isSelected, Theme.TabSelected, If(hover, Theme.TabHover, Theme.TabDark)))

        ' Blue strip on the left marks the selected tab
        If isSelected Then
            Using brush As New SolidBrush(Theme.Blue)
                g.FillRectangle(brush, 0, 0, 4 * s, Height)
            End Using
        End If

        Dim ink = If(isSelected OrElse hover, Color.White, Theme.TabText)
        Dim area As New Rectangle(CInt(12 * s), 0, Width - CInt(12 * s), Height)
        TextRenderer.DrawText(g, Text, Font, area, ink,
                              TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, ClientRectangle)
    End Sub
End Class

' White icons a tile can show
Public Enum TileIcon
    None
    Search
    Trash
    Memory
    Person
    Code
    Update
End Enum

' Flat colored tile. Text sits bottom-left, or in the middle when Centered is True
Public Class TileButton
    Inherits Button

    <DefaultValue(False)>
    Public Property Centered As Boolean

    Private tileSymbol As TileIcon

    <DefaultValue(TileIcon.None)>
    Public Property Symbol As TileIcon
        Get
            Return tileSymbol
        End Get
        Set(value As TileIcon)
            tileSymbol = value
            Invalidate()
        End Set
    End Property

    Private hover As Boolean
    Private pressed As Boolean

    Public Sub New()
        SetStyle(Theme.Painting, True)
        Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        hover = False
        pressed = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        pressed = True
        Invalidate()
        MyBase.OnMouseDown(e)
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        pressed = False
        Invalidate()
        MyBase.OnMouseUp(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Parent.BackColor)

        ' A pressed tile shrinks a little
        Dim area = ClientRectangle
        Dim shrink = If(pressed, 4, 0)
        area.Inflate(-shrink, -shrink)
        Dim fill = If(Enabled, Theme.Mix(BackColor, Color.White, If(hover, 0.14, 0.0)), Theme.DisabledGray)
        Using brush As New SolidBrush(fill)
            g.FillRectangle(brush, area)
        End Using

        If Focused AndAlso ShowFocusCues Then
            Using pen As New Pen(Theme.Mix(BackColor, Color.White, 0.45), 3)
                g.DrawRectangle(pen, area.X + 1, area.Y + 1, area.Width - 3, area.Height - 3)
            End Using
        End If

        If tileSymbol <> TileIcon.None Then DrawSymbol(g, area)

        Dim flags = If(Centered,
                       TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter,
                       TextFormatFlags.Left Or TextFormatFlags.Bottom)
        Dim pad = CInt(10 * g.DpiX / 96)
        TextRenderer.DrawText(g, Text, Font, Rectangle.Inflate(area, -pad, -pad), Color.White, flags)
    End Sub

    ' Draws the icon on a 48 x 48 grid, a little above the middle of the tile
    Private Sub DrawSymbol(g As Graphics, area As Rectangle)
        Dim s = g.DpiX / 96.0F
        Dim state = g.Save()
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.TranslateTransform(area.X + area.Width / 2.0F - 24 * s, area.Y + area.Height / 2.0F - 34 * s)
        g.ScaleTransform(s, s)

        Using pen As New Pen(Color.White, 3)
            pen.StartCap = Drawing2D.LineCap.Round
            pen.EndCap = Drawing2D.LineCap.Round
            pen.LineJoin = Drawing2D.LineJoin.Round

            Select Case tileSymbol
                Case TileIcon.Search
                    g.DrawEllipse(pen, 7, 7, 25, 25)
                    g.DrawLine(pen, 29, 29, 42, 42)

                Case TileIcon.Trash
                    g.DrawLine(pen, 7, 12, 41, 12)   ' lid
                    g.DrawLines(pen, {New Point(18, 12), New Point(18, 6), New Point(30, 6), New Point(30, 12)})
                    g.DrawLines(pen, {New Point(11, 12), New Point(14, 43), New Point(34, 43), New Point(37, 12)})
                    g.DrawLine(pen, 20, 20, 20, 35)
                    g.DrawLine(pen, 28, 20, 28, 35)

                Case TileIcon.Person
                    g.DrawEllipse(pen, 16, 5, 16, 16)        ' head
                    g.DrawArc(pen, 8, 26, 32, 32, 180, 180)  ' shoulders
                    g.DrawLine(pen, 8, 42, 40, 42)

                Case TileIcon.Code
                    g.DrawLines(pen, {New Point(14, 12), New Point(3, 24), New Point(14, 36)})
                    g.DrawLines(pen, {New Point(34, 12), New Point(45, 24), New Point(34, 36)})
                    g.DrawLine(pen, 28, 8, 20, 40)

                Case TileIcon.Update
                    ' Two arrows going round
                    g.DrawArc(pen, 8, 8, 32, 32, 200, 130)
                    g.DrawLines(pen, {New Point(38, 7), New Point(38, 16), New Point(29, 16)})
                    g.DrawArc(pen, 8, 8, 32, 32, 20, 130)
                    g.DrawLines(pen, {New Point(10, 41), New Point(10, 32), New Point(19, 32)})

                Case TileIcon.Memory
                    ' RAM stick: board with a notch in the bottom edge
                    g.DrawPolygon(pen, {New Point(3, 12), New Point(45, 12), New Point(45, 33),
                                        New Point(27, 33), New Point(27, 29), New Point(22, 29),
                                        New Point(22, 33), New Point(3, 33)})
                    For Each x In {8, 17, 26, 35}   ' memory chips
                        g.FillRectangle(Brushes.White, x, 17, 5, 9)
                    Next
                    For Each x In {7, 12, 17, 32, 37, 42}   ' contacts
                        g.DrawLine(pen, x, 34, x, 39)
                    Next
            End Select
        End Using
        g.Restore(state)
    End Sub
End Class

' Windows 8 toggle with "On" / "Off" text (works like a CheckBox)
Public Class ToggleSwitch
    Inherits CheckBox

    Public Sub New()
        SetStyle(Theme.Painting, True)
        AutoSize = False
        Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnCheckedChanged(e As EventArgs)
        Invalidate()
        MyBase.OnCheckedChanged(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Parent.BackColor)
        Dim s = g.DpiX / 96.0F
        Dim y = (Height - 20 * s) / 2

        Using pen As New Pen(Theme.DisabledGray, 2 * s)
            g.DrawRectangle(pen, s, y + s, 48 * s, 18 * s)
        End Using
        Using brush As New SolidBrush(If(Checked, Theme.Blue, Color.FromArgb(200, 200, 200)))
            g.FillRectangle(brush, 4 * s, y + 4 * s, 42 * s, 12 * s)
        End Using
        g.FillRectangle(Brushes.Black, If(Checked, 38 * s, 0), y, 12 * s, 20 * s)

        Dim area As New Rectangle(CInt(60 * s), 0, Width - CInt(60 * s), Height)
        TextRenderer.DrawText(g, Tr(If(Checked, "On", "Off")), Font, area, ForeColor, TextFormatFlags.VerticalCenter)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, ClientRectangle)
    End Sub
End Class

' Square checkbox
Public Class SquareCheck
    Inherits CheckBox

    Public Sub New()
        SetStyle(Theme.Painting, True)
        AutoSize = False
    End Sub

    Protected Overrides Sub OnCheckedChanged(e As EventArgs)
        Invalidate()
        MyBase.OnCheckedChanged(e)
    End Sub

    ' Ticked to partly ticked does not raise CheckedChanged
    Protected Overrides Sub OnCheckStateChanged(e As EventArgs)
        Invalidate()
        MyBase.OnCheckStateChanged(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Parent.BackColor)
        Dim s = g.DpiX / 96.0F
        Dim x = 2 * s
        Dim y = (Height - 18 * s) / 2
        Dim ink = If(Enabled, Color.Black, Theme.DisabledGray)

        Using pen As New Pen(Theme.DisabledGray, 2 * s)
            g.DrawRectangle(pen, x + s, y + s, 16 * s, 16 * s)
        End Using
        If CheckState = CheckState.Indeterminate Then
            ' Partly ticked group: a filled square
            Using brush As New SolidBrush(ink)
                g.FillRectangle(brush, x + 4 * s, y + 4 * s, 10 * s, 10 * s)
            End Using
        ElseIf Checked Then
            Using pen As New Pen(ink, 2.5F * s)
                g.DrawLines(pen, New PointF() {New PointF(x + 4 * s, y + 9 * s),
                                               New PointF(x + 7.5F * s, y + 12.5F * s),
                                               New PointF(x + 14 * s, y + 5 * s)})
            End Using
        End If

        Dim area As New Rectangle(CInt(28 * s), 0, Width - CInt(28 * s), Height)
        TextRenderer.DrawText(g, Text, Font, area, ink, TextFormatFlags.VerticalCenter)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, area)
    End Sub
End Class

' Flat usage bar
Public Class UsageBar
    Inherits Control

    Private percent As Integer
    Private barFill As Color = Color.White

    Public Sub New()
        SetStyle(Theme.Painting, True)
    End Sub

    <DefaultValue(0)>
    Public Property Value As Integer
        Get
            Return percent
        End Get
        Set(v As Integer)
            percent = Math.Max(0, Math.Min(100, v))
            Invalidate()
        End Set
    End Property

    Public Property BarColor As Color
        Get
            Return barFill
        End Get
        Set(v As Color)
            barFill = v
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(BackColor)
        Using brush As New SolidBrush(barFill)
            e.Graphics.FillRectangle(brush, 0, 0, Width * percent \ 100, Height)
        End Using
    End Sub
End Class

' The app icon (app.ico: 16 to 48 px), stored in code so no resource file is needed
Public Module AppIcon
    Private ReadOnly data As String() = {
        "AAABAAQAEBAAAAAAIAAoBAAARgAAABgYAAAAACAAKAkAAG4EAAAgIAAAAAAgACgQAACWDQAAMDAAAAAAIAAoJAAAvh0AACgAAAAQ",
        "AAAAIAAAAAEAIAAAAAAAAAQAAMQOAADEDgAAAAAAAAAAAADGcgD/xnIA/8ZyAP/GcgD/xnIA/8d0A//DbAD/xnEA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMB/8ZxAP/CaQD/0pE4/8h4Cv/FcQD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMC/8ZyAv/Gcgn/369w///+/v/Wm0r/w2kB/8d0A//GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnMB/8VvAP/EbgD/zYMg////////////79i4/8NrAP/HcwL/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMB/8VwAP/I",
        "dhH/8Nu+/+K2e//VlkH//fn0//78+v/TkTj/xG0B/8dzA//GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZxAv/HdAz/9efR////////////",
        "2aJW/+/Yuf//////4bR3/8BjAP/HdAT/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgH/xnEE/9OTQf/z4sv/////////////////58OT",
        "/+zPqf/juYH/w2oA/8dzA//GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/DagD/xnIH/+S9h//69Or/5LyF/+zRrP//////3Klk/8Rt",
        "Av/HcwL/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QD/8VxAP/DagD/zYMh//Xm0f///////v79/92qZ//CZwD/x3UE/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwH/x3QE/8NrAP/cqWP/0Y04/+7Vsf//////151O/8JoAP/HdQT/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwH/w2sA/8NpAP/IdxD/9unW//37+P/Qii7/w2oA/8d0Av/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8dzA//HdQX/xGwA/82FJf/89/H/+O/h/8t/Hv/FbwH/xnMB/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8d1BP/CaQD/1JVB///////htXj/wmcA/8d0BP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/x3QC/8RsAP/PiSn/ynsQ/8VwAP/GcgH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwL/",
        "xG0A/8VwAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8dzAv/GcwH/xnIA",
        "/8ZyAP/GcgD/KAAAABgAAAAwAAAAAQAgAAAAAAAACQAAxA4AAMQOAAAAAAAAAAAAAMZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8d0A//HcwL/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QD/8RsAP/EbQD/xnMA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdAT/wWUA/9ecTP/Yn1H/w2oA/8d0A//GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMB/8ZzAv/BZwD/2qNd////",
        "///159P/xG4B/8ZzAv/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/H",
        "cwL/xnIA/8VvA//lvYr///////79+/////7/1ZhD/8NqAP/HdAP/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8d0A//EbQD/yHcJ/8RuAf/pyJr///////369///////7ta1/8NqAP/HdAP/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3MB/8NqAP/KfRv/9OTP/+fDk/+/YAD/79i3///////+/fv//v38/9CJ",
        "Kv/EbAD/x3MD/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwL/xW8B/9KPOv/47t7////////////c",
        "qWb/wmgA//Lgxv///v3//v79/+vMpP/DawL/x3QE/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/FcAH/",
        "ynwZ//v16v///////fv3//79/P//////1plM/+rKoP/+/v3///////Dbvf/EbgD/xW8A/8ZzAf/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcwH/xXAC/8+HLP/w2rz////////////+/vz/////////////////6cic/9ifUf/u1bb/y34W/8Vv",
        "AP/GcwH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMA/8RsAP/EbgD/37F1//379/////////79///////h",
        "tnv/2qRa//z58///////58WU/8JpAP/HdAT/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8d0Av/GcwH/",
        "wmgA/8+IL//z4Mf//fv4/9qkW//gs3b////////////t06//yHgT/8ZyA//GcgH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3UE/8NrAP/HdQj/0pA3/+vNpf/////////////+/f/z4sv/yXkT/8VuAP/HdAL/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8d0A//GcQH/xG0B//LexP////7/5L2K//379///",
        "////8+DG/8VxBv/GcQP/xnMB/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwL/",
        "xG4A/8p7Ef/VlkH/v2EA/9+xcf///////////+vNpP/DagD/x3ME/8ZyAf/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMA/8VwAP/DbAD/x3UF/8JoAP/oxZX////////////juX//wmcA/8d0BP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/HcwP/xnMB/8ZyA//EbQH/8Nm5////////",
        "////2qNa/8JnAP/HdAP/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8dzAv/FbwH/yHcQ//bp1////////fr1/9KQOf/EbQD/x3MC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdAP/xGwA/86FJv/79ez///////Pgx//DawD/x3QD/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3UD/8JpAP/UlD7/8t/G/9ypY//D",
        "bAD/x3MC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8d0Av/EbQD/xG4A/8RsAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwL/xnMB/8ZzAv/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/ygAAAAgAAAAQAAAAAEAIAAAAAAAABAAAMQOAADEDgAAAAAAAAAAAADGcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAv/GcgH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdAP/xG0A",
        "/8VwAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3UE/8JnAP/RjjT/7ta1/8h3CP/FcQD/xnIB/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZzAv/CZwD/15tP//z38f//////2aFW/8JpAP/HdAT/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/HcwP/xG0A/9+v",
        "cP////////7+//7+/f/z4cn/xG4A/8ZzAv/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdAL/xnIA/8JpAP/fsXD///////79+////v7///79///////UlT7/",
        "w2sA/8d0A//GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/x3QD/8NrAP/KexH/xnMH/8uAI//37Nv///////7+/f/+/fz//////+3Tr//DagD/x3QD/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8d1BP/CaQD/zYUo//fs3P/q",
        "y6D/vl8A/9CKMP/8+PL///7+///+/f///v7//vz6/8+IJ//EbQH/xnMC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/wWYA/9WXSP/79u3////////////htXb/vl0A/9ifUf///////v79",
        "//79+v//////58KS/8FnAP/HdQT/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIC/8ZyB//erm7//v36///////+/fz//v38///////ZoFP/vFkA/9+vbv///////v37//79+//9+vf/zYQh/8VvAf/G",
        "cwL/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAv/EbgH/zoUn//z48v//////",
        "/vz6/////v///v7////+//359f/UlEb/6syj///////9/Pn///////ju4P/MgR7/w2sA/8d0BP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/FbgD/y34c/+zRrf////////////79/P////7/////////",
        "/////////v37///////w277/ynwW/+rKof/gsnL/wGQA/8d0A//GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/EbgD/w2sA/9unY//79e3///////79/P///v3///79//78+v//////6MWX/8p9F//w2rz/",
        "///////+/f/ZoFT/w2wA/8dzA//GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZzAv/HdAL/wmgA/8yBIv/u1bT//////////////v7//////96vb//OhSb/+O3e///////+/fv///79/9unYv/DbAD/x3MD/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdQT/xG4A/8RsAP/c",
        "qmn//fr1//79+//VmEj/1JVB//369v///////vz6//v17f/SkDj/wmgA/8d0Av/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwL/x3MC/8FmAP/Qiy//05M//92rav////////7+",
        "///////+/fz//fn0/9+vb//DagD/x3QE/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3UF/8NrAP/Idw7//vz4////////////+O/g//////////7//////9qkWv/C",
        "aAD/x3UE/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/x3UF/8NsAP/TkTr//fr2/+XAjf/Idxb/9+3d///////+/Pr//vz5/9KQOf/DagD/x3QD/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMB/8Rt",
        "AP/PiCf/xXAA/8NpAP/PiCv//Pjx//79/P///v7/+vLn/8t/Hf/EbQD/x3QC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMC/8RtAP/GcgH/x3UE/8JoAP/Wmkr/",
        "//////37+f//////9OTN/8ZzCf/FcAL/xnMB/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnMC/8ZyAP/GcgD/x3UE/8FnAP/fr27///////369///////7dKs/8Nr",
        "AP/GcwT/xnIB/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QE/8JoAP/nxJP///////369v//////5b6I/8JnAP/HcwP/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcwH/xnID/8RtAf/v2Lf///////379///////3Khh/8NqAP/HdAP/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwL/xW8B/8h2D//2",
        "6db///////78+v/8+PP/yXoQ/8VwAP/GcwH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdAP/xGwA/82EJf/68+r///////fq2f/HdQv/xnEB",
        "/8ZyAf/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdAL/w2sA/8+HJv/ermz/zYQh/8RuAP/GcwH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/HcwL/xG4A/8JoAP/EbgD/xnMA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwL/x3QE/8Zz",
        "Av/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/KAAAADAAAABgAAAAAQAgAAAAAAAAJAAAxA4AAMQOAAAAAAAA",
        "AAAAAMZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcwH/x3MD/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8dzAf/FcQD/w2wA/8ZzAf/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/x3QD/8RsAP/JeQ3/1phF/8RuAP/GcwH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwH/w2oA/8l6GP/z4cj//fn0/8h2",
        "DP/FcAH/xnIB/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8d0BP/FcAP/0Y03//js3P///////////92rZ//CaAD/x3QE/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwH/xnMC/8RsAP/CaAD/8d3A///////9",
        "+vf///////bo1f/GcQT/xnIB/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZzAf/FcAD/wmgA/+K3ff/SkDr/0Y00///////+/v3//v38///////XnUz/w2oA/8d0A//GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3MD/8ZzBf/IdxL/58OT///////z4cj/",
        "wGQA/+7Usf///////vv4///////w277/xGwA/8dzAv/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/HdAP/xW8A/8BjAP/Yn1H///////369v//////15xL/8yAHv/+/f3///79//7+/f///v7/0o80/8NsAf/H",
        "cwP/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/BZgD/0Y4y/+fDk//CaAD/5sGN",
        "///////+/fz/9+zc/8JoAP/oxpb///////37+P//////68yk/8JpAP/HdAP/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIB/8ZyAf/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgH/x3QF/8ZxBv/YnVL/+vTq///////lvor/wGIA/+/Yt////////////92rZf/HdQ3//fn1///+/f///v3/",
        "/fr2/82DH//EbgH/xnMC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnEA/8VwAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/GcgH/wmkA/8RuAf/159H///////35",
        "9f//////3Kll/8NqAP/26tb///////rz6v/FbwT/4rd8///////9+/j//////+S9h//CaAD/x3QE/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZzAf/FbgD/zYQg/9KPNP/EbQD/xnMC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/x3QC/8VvAP/EbgD/5L2I/9WYSP/CaAD/7NCq///////+/Pr////+/9KRPv/Jehn/+/bs///////iuH7/w2kA",
        "//ry5////v7///7+//rz6v/JeQ//xXAA/8ZzAf/GcgD/xnIA/8ZyAP/GcgD/xnIA/8d0Bf/CaQP/3Klk/+fFlf/CZwP/x3UG/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwH/w2sA/8d1Df/u1LL///////79+//c",
        "qWn/v2EA/+G1fP////////////z37//KfBz/0Y46//79+//79e3/7M+r//369f////7//v37///////erWr/wmgA/8d0BP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZxAP++XwD/6suh//bq2f/BZAD/xW8A/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZzAv/FbgH/0Iow//fr2v///////vz5///+/v//////6MaZ/8FlAP/Vl0v//Pjw///////369n/w2oA/9yq",
        "Zf///////////////////////v37///////47uD/xnIG/8ZzAv/GcgH/xnIA/8ZyAP/GcgD/xnMD/8p9Fv/UlUP/+e/j//79/P/Z",
        "olb/y38c/8d0Bv/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8dzAv/EbgH/0o85//bp2P//////",
        "//7+//79/P/+/fz///////Lfxf/HdBL/yn0g//Xn0v//////8Nq7//Dau////v7//vz6///////+/fz////////+/P/apWD/xGwA",
        "/8VwAP/GcwL/xnIB/8ZxAf/HdQz/37Bz//fs3f///////////////v//////+/Xt/+W/j//Lfhv/xXAB/8ZzAf/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwH/w2sA/8ZyB//kvYr////////////+/fv//v37///////68+f/0Iw4/8NqAP/0",
        "5M7///////////////////////79+///////+/Xr/9GNOf/CaAD/7tW0/9+wcP/BZgD/x3UE/8ZyAP/GcgH/x3QG/8yBHv/XnVH/",
        "+vHm//7+/f/cqmT/zYQm/8h2Cf/GcgH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QC",
        "/8ZxAP/CaAD/05NB//bo1f////////79//78+v////////78/+W/kP/79e3//v79//79/P///////v37///////159L/yXkZ/8l4",
        "GP/15tD///////79/P/Vl0T/wWcA/8d0A//GcgD/xnEA/8VwAP++XgD/68yk//fs3P/BZQD/xG0A/8ZxAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/HdQT/w2oA/8d0DP/mwZD////////////+/Pr/",
        "/////////////////////////v/+/fv//////+7Vsv/DagH/0Yw5//v16v///////vz5//7+/f/89/D/0Y42/8RtAf/GcwL/xnIA",
        "/8d1Bf/CaQP/3apm/+jGmP/CZwP/yHUG/8ZyAf/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/x3QD/8ZxAP/CaAD/1ZZG//fq2f///////v38//78+v////////79///+/f//////5cCO/79iAP/a",
        "o17///77///////+/fz//v78///////+/fv/2J9T/8NrAP/HdAP/xnIA/8ZzAf/EbgD/zYQh/9KQNv/EbAD/x3MC/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/HdAT/w2oA",
        "/8h2D//nxZf////////////+/Pr////////////cqGf/v2EA/+O6hf////////7+///+/f///v7///////ry5v/SkDv/wmkA/8d0",
        "Av/GcgD/xnIA/8ZyAP/GcgD/xnEA/8VwAP/GcwD/xnMD/8d0BP/HdAT/xnMC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QD/8VwAP/CaQD/1ppM//fs3f//////+/bt/9OSQv/CZwD/",
        "7NCq///////+/fz///7+///+/f///v7/8dy//8yAIf/DagD/x3QD/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/HcwH/v2EA",
        "/9ifUf/OhSP/wWUA/8ZzAv/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZzAf/HdAP/wmkA/8l6Ef/lv4v/zYQn/8ZyD//048v///////79+////v7//v38//79+///////6cmc/8JnAP/H",
        "dQb/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZxAf/Idgr/1JVK//bn1P/rzqb/z4k0/8ZyBP/GcgH/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QD/8ZxAP/BZQD/zYQj",
        "//v16v///////v37///+/v/////////////////+/fz//////+S9hv/CZwD/x3QF/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zx",
        "Af/Idgv/1ppR//fr2//t06//0Is5/8ZyBP/GcgH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8dzAv/GcgX/yn0a//Xn0////////vz5///////+/vz/4LN7//rz6P//////",
        "/vz5///////bp1//wmcA/8d1BP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwH/v2AA/9mhVf/OhyX/wWQA/8ZzAv/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/HdAL/w2sA/8t/HP/58OX///////rz6P/VlkX/v2AA/9ecTP///////vz6//79+//+/fv/05M9/8NqAP/HdQP/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/x3MD/8d0BP/HdAT/xnMC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QD/8JpAP/UlD7/8d3C/86FJP/CaAD/yHcH",
        "/8FnAP/fr27///////78+f////7/+vPq/8yCIf/EbQD/x3QC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/FbwD/xXAA/8RuAP/HdAP/xnIA/8d0BP/CaAD/58WU///////++/j///////Xm0f/HdAz/",
        "xXAC/8ZzAf/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwH/xnIA/8Zz",
        "Av/GcgD/xnIA/8ZzAf/GcgP/xG0B/+/YuP///////vv3///////u1bH/w2wA/8ZzBP/GcgH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HcwL/xW8B/8h2D//26db/////",
        "//77+P//////5sCN/8JoAP/HdAT/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QD/8RsAP/NhSX/+/Xu///+/v/+/Pn//////92rZ//CZwD/x3UE/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8d1",
        "BP/CaQD/1ZZD///+/f/+/fv//v37///+/f/Vl0T/wmkA/8d1BP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/HdQT/wmcA/92rZ////////vz5///+/v/79u7/zoUm",
        "/8RsAP/HdAL/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/x3QF/8JoAP/lwIz///////77+P//////9unX/8h3EP/FbwD/xnMB/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIB/8ZzBP/DbAD/7tSw////",
        "///9+/f//////+/YuP/FcAb/xnIC/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZzAf/FcAL/x3QL//Xm0P///////fn0///////Ynk7/wmkA/8d0BP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/H",
        "dAL/xG0A/8yBIP/68uf////////////RjjT/xGwA/8dzA//GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/x3QC/8NsAP/Ohyb/47mA/9aZR//EbQD/xnMB/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8dzAv/EbgD/wmgA/8NrAP/GcwH/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcwL/x3QE/8d0A//G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/G",
        "cgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/",
        "xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA",
        "/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8Zy",
        "AP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/8ZyAP/GcgD/xnIA/w=="}

    Public Function Create() As Icon
        Using stream As New IO.MemoryStream(Convert.FromBase64String(String.Concat(data)))
            Return New Icon(stream, SystemInformation.IconSize)
        End Using
    End Function
End Module
