Imports System.Windows.Forms

Public Class Week4
    Private Page As Integer = 1

    Private Sub PageNext()
        If Page < 30 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    Private Sub PageBack()
        If Page <= 30 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    Private Sub DrawImage()
        ' The ResourceManager.GetObject method does not support sub-folders.
        Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_4_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            ' Set the Image property. This will trigger a Paint event once,
            ' which is the correct behavior.
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found. Week_4_Slide" & Page)
            ' Clear the image if the resource is not found.
            WeekPicture.Image = Nothing
        End If
    End Sub

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub

    Private Sub SubmitBtn_Click(sender As Object, e As EventArgs) Handles SubmitBtn.Click
        MessageBox.Show("Button submitted")
    End Sub
End Class
