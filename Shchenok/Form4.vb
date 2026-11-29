Imports System.IO
Imports System.Threading

Public Class Form4

    Private StepIndex As Integer = 0
    Private IsRunningCmd As Boolean = False

    ' Edit these messages to whatever text stages you want (changes every 5 seconds)
    Private ReadOnly Messages As String() = {
        "Deleting personal files...",
        "Deleting system files...",
        "Wait, now my job is done...",
        "My programmer never gave me much more to say,",
        "And I have nothing else left to do!",
        "Also, you never even gave me elevation,",
        "So I wasn't even able to do anything!",
        "Well, I will save you some time and close myself, alright?",
        "Alright, let me open up the command line."
    }

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ControlBox = False
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Configure Label1 for clean multi-line wrapping
        Label1.AutoSize = False
        Label1.MaximumSize = New Size(Label1.Width, 0)

        ' Show first message and resize form height to fit
        UpdateMessage(Messages(0))

        Timer1.Interval = 5000 ' 5 seconds per message
        Timer1.Start()
    End Sub

    Private Sub UpdateMessage(msg As String)
        Label1.Text = msg

        ' Measure the exact wrapped height needed for Label1's current width
        Dim measured As Size = TextRenderer.MeasureText(
            msg,
            Label1.Font,
            New Size(Label1.Width, Integer.MaxValue),
            TextFormatFlags.WordBreak
        )

        ' Resize Label1 and Form4's client height (keeping top + bottom padding balanced)
        Dim paddingBottom As Integer = Label1.Top
        Label1.Height = Math.Max(24, measured.Height + 6)
        Me.ClientSize = New Size(Me.ClientSize.Width, Label1.Top + Label1.Height + paddingBottom)

        ' Re-center on screen after height changes
        Me.CenterToScreen()
    End Sub

    Private Async Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()

        If IsRunningCmd Then Return

        StepIndex += 1

        If StepIndex < Messages.Length Then
            UpdateMessage(Messages(StepIndex))
            Timer1.Start()
        Else
            IsRunningCmd = True
            Await RunCmdSelfDestruct()
        End If
    End Sub

    Private Async Function RunCmdSelfDestruct() As Task
        ' Launch Command Prompt starting in C:\Windows\System32
        Dim psi As New ProcessStartInfo("cmd.exe") With {
            .UseShellExecute = True,
            .WorkingDirectory = Environment.SystemDirectory
        }
        Process.Start(psi)

        ' Give cmd.exe a moment to open and grab keyboard focus
        Await Task.Delay(800)

        ' Helper to type one character at a time at a given speed (ms per key)
        Dim typeHuman As Func(Of String, Integer, Task) =
            Async Function(text As String, delayMs As Integer)
                For Each ch As Char In text
                    SendKeys.SendWait(ch.ToString())
                    Await Task.Delay(delayMs)
                Next
            End Function

        ' 1. Type the typo "taskill /f /im shchenok.exe" at normal speed (115ms/char) and press Enter
        Await typeHuman("taskill /f /im shchenok.exe", 115)
        Await Task.Delay(300)
        SendKeys.SendWait("{ENTER}")

        ' 2. Pause 4 seconds as if reading CMD's "'taskill' is not recognized" error
        Await Task.Delay(4000)

        ' 3. Type the corrected command noticeably faster (55ms/char) and press Enter!
        Await typeHuman("taskkill /f /im shchenok.exe", 55)
        Await Task.Delay(300)
        SendKeys.SendWait("{ENTER}")
    End Function

End Class
