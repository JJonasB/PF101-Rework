Public Class FinalsSelect
    Public p10 As New Week10
    Public p11_12 As New Week11_12
    'Public p13 As New Week13
    'Public p14_15 As New Week14_15
    'Public p16 As New Week16

    Private Sub Week10Btn_Click(sender As Object, e As EventArgs) Handles Week10Btn.Click, PictureBox10.Click
        LoadWeek(p10)
    End Sub

    Private Sub Week11_12Btn_Click(sender As Object, e As EventArgs) Handles Week11_12Btn.Click, PictureBox11.Click
        LoadWeek(p11_12)
    End Sub

    Private Sub Week14_15Btn_Click(sender As Object, e As EventArgs) Handles Week14_15Btn.Click, PictureBox14.Click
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
End Class
