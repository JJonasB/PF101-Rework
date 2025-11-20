Public Class MidtermSelect
    Public p1 As New Week1
    Public p2 As New Week2
    Public p3 As New Week3
    Public p4 As New Week4
    Public p5 As New Week5
    Public p6 As New Week6
    Public p7 As New WeekRef
    Public p8 As New Week8


    ' Button click handlers
    Private Sub Week1Btn_Click(sender As Object, e As EventArgs) Handles Week1Btn.Click, CodeIcon.Click
        LoadWeek(p1)
    End Sub

    Private Sub Week2Btn_Click(sender As Object, e As EventArgs) Handles Week2Btn.Click, PictureBox1.Click
        LoadWeek(p2)
    End Sub

    Private Sub Week3Btn_Click(sender As Object, e As EventArgs) Handles Week3Btn.Click, PictureBox2.Click
        LoadWeek(p3)
    End Sub

    Private Sub Week4Btn_Click(sender As Object, e As EventArgs) Handles Week4Btn.Click, PictureBox3.Click
        LoadWeek(p4)
    End Sub

    Private Sub Week5Btn_Click(sender As Object, e As EventArgs) Handles Week5Btn.Click, PictureBox4.Click
        LoadWeek(p5)
    End Sub

    Private Sub Week6Btn_Click(sender As Object, e As EventArgs) Handles Week6Btn.Click, PictureBox5.Click
        LoadWeek(p6)
    End Sub

    Private Sub Week7Btn_Click(sender As Object, e As EventArgs) Handles Week7Btn.Click, PictureBox6.Click
        LoadWeek(p7)
    End Sub

    Private Sub Week8Btn_Click(sender As Object, e As EventArgs) Handles Week8Btn.Click, PictureBox7.Click
        LoadWeek(p8)
    End Sub
End Class
