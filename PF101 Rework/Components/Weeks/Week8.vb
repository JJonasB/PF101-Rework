Imports System.Windows.Forms

Public Class Week8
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
        ' The ResourceManager.GetObject method does not support sub-folders.
        Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_8_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found. Week_8_Slide" & Page)
            WeekPicture.Image = Nothing
        End If
    End Sub

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub

    Private Sub ColorDialogBtn_Click(sender As Object, e As EventArgs) Handles ColorDialogBtn.Click
        'Color Dialog
        If ColorDialog1.ShowDialog() = DialogResult.OK Then
            OutputTxt.ForeColor = ColorDialog1.Color
            OutputTxt.Text = "You selected the color: " & ColorDialog1.Color.ToString()
        Else
            OutputTxt.Text = "Color dialog was canceled."
        End If
    End Sub

    Private Sub FontDialogBtn_Click(sender As Object, e As EventArgs) Handles FontDialogBtn.Click
        'Font Dialog
        If FontDialog1.ShowDialog() = DialogResult.OK Then
            OutputTxt.Font = FontDialog1.Font
            OutputTxt.Text = "You selected the font: " & FontDialog1.Font.ToString()
        Else
            OutputTxt.Text = "Font dialog was canceled."
        End If
    End Sub

    Private Sub OpenFileDialogBtn_Click(sender As Object, e As EventArgs) Handles OpenFileDialogBtn.Click
        'Open File Dialog
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            OutputTxt.Text = "You selected the file: " & OpenFileDialog1.FileName
        Else
            OutputTxt.Text = "Open file dialog was canceled."
        End If
    End Sub

    Private Sub SaveFileDialogBtn_Click(sender As Object, e As EventArgs) Handles SaveFileDialogBtn.Click
        'Save File Dialog
        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
            OutputTxt.Text = "You selected to save the file: " & SaveFileDialog1.FileName
            'creates a file at the selected location
            System.IO.File.WriteAllText(SaveFileDialog1.FileName, "This is a test file created by SaveFileDialog.")
        Else
            OutputTxt.Text = "Save file dialog was canceled."
        End If
    End Sub

    Private Sub PrintDialog_Click(sender As Object, e As EventArgs) Handles PrintDialog.Click
        'Print Dialog
        If PrintDialog1.ShowDialog() = DialogResult.OK Then
            OutputTxt.Text = "Print dialog confirmed. (PANO MAG PRINT THO)"
        Else
            OutputTxt.Text = "Print dialog was canceled."
        End If
    End Sub
End Class
