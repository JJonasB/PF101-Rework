Public Class MainForm
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Cannibals and Missionaries Game"
        Me.Size = New Size(1250, 800)
        Me.StartPosition = FormStartPosition.CenterScreen
        
        Dim gameControl As New CannibalsAndMissionaries()
        gameControl.Dock = DockStyle.Fill
        Me.Controls.Add(gameControl)
    End Sub
End Class
