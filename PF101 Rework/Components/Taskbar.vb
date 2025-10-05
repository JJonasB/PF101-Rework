Public Class Taskbar
    Private MidtermSelectForm As New MidtermSelect
    Private Sub MidtermsBtn_Click(sender As Object, e As EventArgs) Handles MidtermsBtn.Click
        loadMidterms()
    End Sub

    Private Sub FinalsBtn_Click(sender As Object, e As EventArgs) Handles FinalsBtn.Click
        PlaceHolder()
    End Sub

    Private Sub ExitBtn_Click(sender As Object, e As EventArgs) Handles ExitBtn.Click
        'Closes the entire application
        Application.Exit()
    End Sub

    Private Sub AboutMeBtn_Click(sender As Object, e As EventArgs) Handles AboutMeBtn.Click
        PlaceHolder()
    End Sub
End Class
