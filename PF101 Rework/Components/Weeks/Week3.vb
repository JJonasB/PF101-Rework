Imports System.Windows.Forms

Public Class Week3
    Private Page As Integer = 1

    ' Call this method at startup, for example in the Form's Load event.
    ' Private Sub Week3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    DrawImage()
    ' End Sub

    Private Sub PageNext()
        If Page < 33 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    Private Sub PageBack()
        If Page <= 33 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    Private Sub DrawImage()
        ' The ResourceManager.GetObject method does not support sub-folders.
        Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_3_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            ' Set the Image property. This will trigger a Paint event once,
            ' which is the correct behavior.
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found. Week_3_Slide" & Page)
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

    Private Sub RichTextBox2_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox2.TextChanged

    End Sub

    Private Sub WeekPicture_Click(sender As Object, e As EventArgs) Handles WeekPicture.Click

    End Sub


    ' REMOVE THE PAINT EVENT HANDLER.
    ' It is not needed and will cause an infinite loop.
    ' Private Sub WeekPicture_Paint(sender As Object, e As PaintEventArgs) Handles WeekPicture.Paint
    '    WeekPicture.Image = My.Resources.ResourceManager.GetObject("Weeks\Week 2\Slide" & Page )
    ' End Sub
End Class
