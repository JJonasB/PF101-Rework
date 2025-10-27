Imports System.Windows.Forms

Public Class Week16
    Private Page As Integer = 1

  Private Sub PageNext()
    If Page < 40 AndAlso Page > 0 Then
      Page += 1
  DrawImage()
   End If
 End Sub

  Private Sub PageBack()
If Page <= 40 AndAlso Page > 1 Then
 Page -= 1
      DrawImage()
   End If
   End Sub

    Private Sub DrawImage()
  Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_16_Slide" & Page), System.Drawing.Image)

  If myImage IsNot Nothing Then
  WeekPicture.Image = myImage
       Else
          MessageBox.Show("Resource not found. Week_16_Slide" & Page)
            WeekPicture.Image = Nothing
   End If
    End Sub

Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
  PageBack()
    End Sub
End Class
