Public Class Form3

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function RegisterHotKey(hWnd As IntPtr, id As Integer, fsModifiers As Integer, vk As Integer) As Boolean
    End Function

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function UnregisterHotKey(hWnd As IntPtr, id As Integer) As Boolean
    End Function

    Private Const HOTKEY_ID As Integer = 9000
    Private Const VK_F7 As Integer = &H76
    Private AllowClose As Boolean = False

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.Bounds = Screen.PrimaryScreen.Bounds
        Me.WindowState = FormWindowState.Maximized
        Me.BackColor = Color.Black
        Me.TopMost = False

        ' Registers F7 globally so it ALWAYS exits cleanly
        RegisterHotKey(Me.Handle, HOTKEY_ID, 0, VK_F7)

        ' Open Form4 after 10 seconds
        Timer1.Interval = 10000
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
        Using f4 As New Form4()
            f4.ShowDialog(Me)
        End Using
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = &H312 AndAlso m.WParam.ToInt32() = HOTKEY_ID Then
            AllowClose = True
            Application.Exit()
        End If
        MyBase.WndProc(m)
    End Sub

    Private Sub Form3_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Block Alt + F4 unless F7 (or taskkill) triggered the close
        If Not AllowClose AndAlso e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            Return
        End If

        UnregisterHotKey(Me.Handle, HOTKEY_ID)
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

End Class
