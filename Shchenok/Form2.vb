Public Class Form2

    Private Attempts As Integer = 0
    Private Const MaxAttempts As Integer = 2

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.UseSystemPasswordChar = True
        Me.AcceptButton = Button1
        Me.KeyPreview = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Attempts += 1
        Label2.Text = $"{Attempts}/{MaxAttempts} attempts"

        If Attempts >= MaxAttempts Then
            Me.Hide()
            Using finale As New Form3()
                finale.ShowDialog(Me)
            End Using
            Me.Close()
        Else
            MessageBox.Show("Incorrect password! Try again.", "Archive Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox1.Clear()
            TextBox1.Focus()
        End If
    End Sub

    Private Sub Form2_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F7 Then
            Application.Exit()
        End If
    End Sub

End Class
