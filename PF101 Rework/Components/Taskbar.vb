Public Class Taskbar
    Private MidtermSelectForm As New MidtermSelect

    Private Sub MidtermsBtn_Click(sender As Object, e As EventArgs) Handles MidtermsBtn.Click
        loadMidterms()
    End Sub

    Private Sub FinalsBtn_Click(sender As Object, e As EventArgs) Handles FinalsBtn.Click
        loadFinals()
    End Sub

    Private Sub ExitBtn_Click(sender As Object, e As EventArgs) Handles ExitBtn.Click
        'Closes the entire application
        Application.Exit()
    End Sub

    Private Sub AboutMeBtn_Click(sender As Object, e As EventArgs) Handles AboutMeBtn.Click
        PlaceHolder()
    End Sub

    Private Sub GameBtn_Click(sender As Object, e As EventArgs) Handles GameBtn.Click
        'Opens the 3 Angels & 3 Devils game in a separate window
        Dim gameWindow As New Form With {
       .Text = "3 Angels & 3 Devils - Game",
   .Size = New Size(1467, 1308),
          .StartPosition = FormStartPosition.CenterScreen,
  .FormBorderStyle = FormBorderStyle.FixedSingle,
       .BackColor = Color.FromArgb(26, 35, 50)
        }

        ' Create new game instance
        Dim game As New ThreeAngel_Devils With {
          .Dock = DockStyle.Fill
     }

        gameWindow.Controls.Add(game)
        gameWindow.Show()
    End Sub
End Class
