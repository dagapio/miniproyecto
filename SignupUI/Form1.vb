Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

Public Class Form1
    Private _backgroundBitmap As Bitmap

    Public Sub New()
        InitializeComponent()
        Me.Icon = Nothing
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        ApplyBackground()
        PopulateEmailOptions()
        ApplyCueText()
        ApplyRoundedCorners()
        CenterPanel()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ApplyBackground()
        CenterPanel()
    End Sub

    Private Sub CenterPanel()
        If panelMain Is Nothing Then Return
        panelMain.Left = (Math.Max(0, Me.ClientSize.Width - panelMain.Width)) \ 2
        panelMain.Top = (Math.Max(0, Me.ClientSize.Height - panelMain.Height)) \ 2
    End Sub

    Private Sub PopulateEmailOptions()
        cmbEmail.Items.Clear()
        cmbEmail.Items.Add("Select your preferred email domain")
        cmbEmail.Items.AddRange(New Object() {
            "@gmail.com",
            "@outlook.com",
            "@company.com",
            "Custom domain"
        })
        cmbEmail.SelectedIndex = 0
    End Sub

    Private Sub ApplyRoundedCorners()
        Dim radius As Integer = 20
        If Not panelMain.IsHandleCreated Then panelMain.CreateControl()
        If Not btnSignUp.IsHandleCreated Then btnSignUp.CreateControl()
        panelMain.Region = New Region(CreateRoundedRectangle(panelMain.ClientRectangle, radius))
        btnSignUp.Region = New Region(CreateRoundedRectangle(New Rectangle(Point.Empty, btnSignUp.Size), 12))
    End Sub

    Private Sub ApplyBackground()
        Dim size = Me.ClientSize
        If size.Width <= 0 OrElse size.Height <= 0 Then Return

        Dim generated = CreateBlurredBackdrop(size)
        Dim previous = _backgroundBitmap
        Me.BackgroundImage = generated
        _backgroundBitmap = generated

        If previous IsNot Nothing Then
            previous.Dispose()
        End If
    End Sub

    Private Function CreateBlurredBackdrop(size As Size) As Bitmap
        Dim width = Math.Max(1, size.Width)
        Dim height = Math.Max(1, size.Height)
        Dim bmp As New Bitmap(width, height)

        Using g = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.CompositingQuality = CompositingQuality.HighQuality

            Dim rect = New Rectangle(0, 0, width, height)

            Using baseBrush As New LinearGradientBrush(rect, Color.FromArgb(255, 25, 25, 32), Color.FromArgb(255, 8, 8, 12), LinearGradientMode.ForwardDiagonal)
                g.FillRectangle(baseBrush, rect)
            End Using

            Dim glowRect = New Rectangle(-width \ 4, height \ 6, width + width \ 2, height)
            Using glowPath As New GraphicsPath()
                glowPath.AddEllipse(glowRect)
                Using glowBrush As New PathGradientBrush(glowPath)
                    glowBrush.CenterColor = Color.FromArgb(210, 90, 140, 200)
                    glowBrush.SurroundColors = {Color.FromArgb(10, 10, 25, 45)}
                    g.FillPath(glowBrush, glowPath)
                End Using
            End Using

            Dim accentRect = New Rectangle(width \ 3, -height \ 4, width, height)
            Using accentPath As New GraphicsPath()
                accentPath.AddEllipse(accentRect)
                Using accentBrush As New PathGradientBrush(accentPath)
                    accentBrush.CenterColor = Color.FromArgb(140, 200, 120, 160)
                    accentBrush.SurroundColors = {Color.FromArgb(20, 20, 40, 50)}
                    g.FillPath(accentBrush, accentPath)
                End Using
            End Using

            Using overlayBrush As New SolidBrush(Color.FromArgb(60, Color.Black))
                g.FillRectangle(overlayBrush, rect)
            End Using
        End Using

        Return bmp
    End Function

    Private Function CreateRoundedRectangle(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        If rect.Width <= 0 OrElse rect.Height <= 0 Then
            path.AddRectangle(rect)
            Return path
        End If
        radius = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) \ 2))
        Dim diameter As Integer = Math.Max(1, radius * 2)
        Dim arcRect As New Rectangle(rect.Location, New Size(diameter, diameter))

        ' top-left arc
        path.AddArc(arcRect, 180, 90)
        ' top-right arc
        arcRect.X = rect.Right - diameter
        path.AddArc(arcRect, 270, 90)
        ' bottom-right arc
        arcRect.Y = rect.Bottom - diameter
        path.AddArc(arcRect, 0, 90)
        ' bottom-left arc
        arcRect.X = rect.Left
        path.AddArc(arcRect, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Private Sub ApplyCueText()
        SetCueBanner(txtName, "Name")
        SetCueBanner(txtPassword, "Password")
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        MyBase.OnFormClosed(e)
        If _backgroundBitmap IsNot Nothing Then
            _backgroundBitmap.Dispose()
            _backgroundBitmap = Nothing
        End If
    End Sub

    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
    End Function

    Private Sub SetCueBanner(control As Control, cue As String)
        Const EM_SETCUEBANNER As Integer = &H1501
        If control Is Nothing OrElse String.IsNullOrWhiteSpace(cue) Then Return
        If control.IsHandleCreated Then
            SendMessage(control.Handle, EM_SETCUEBANNER, CType(1, IntPtr), cue)
        Else
            control.CreateControl()
            SendMessage(control.Handle, EM_SETCUEBANNER, CType(1, IntPtr), cue)
        End If
    End Sub
End Class
