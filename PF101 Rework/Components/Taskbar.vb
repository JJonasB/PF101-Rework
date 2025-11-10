Public Class Taskbar
    Private MidtermSelectForm As New MidtermSelect
    Private FinalsSelectForm As New FinalsSelect
    Private CannibalsGame As New CannibalsAndMissionaries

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
        Dim FinalProjectWindow As New FinalProject With {
        .Text = "To-do List CRUD Application",
            .ClientSize = New Size(1600, 900),
            .StartPosition = FormStartPosition.CenterScreen,
            .FormBorderStyle = FormBorderStyle.FixedSingle,
            .MaximizeBox = False,
            .MinimizeBox = True,
            .AutoScroll = True
        }

        FinalProjectWindow.Show()
    End Sub

    Private Sub GameBtn_Click(sender As Object, e As EventArgs) Handles GameBtn.Click
        'Opens the Cannibals and Missionaries game in a separate window
        Dim gameWindow As New Form With {
            .Text = "Cannibals and Missionaries - Old School RuneScape Edition",
            .Size = New Size(1220, 760),
            .StartPosition = FormStartPosition.CenterScreen,
            .FormBorderStyle = FormBorderStyle.FixedSingle,
            .MaximizeBox = False,
            .BackColor = Color.FromArgb(112, 86, 60)
      }

        ' Create new game instance
        Dim game As New CannibalsAndMissionaries With {
            .Dock = DockStyle.Fill
     }

        gameWindow.Controls.Add(game)
        gameWindow.Show()
    End Sub
End Class
