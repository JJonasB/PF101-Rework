Public Class Week8fix
    Private Sub rundialogbtn_Click(sender As Object, e As EventArgs) Handles rundialogbtn.Click
        Example1.ShowDialog()
        If Example1.Color <> Nothing Then
            DialogboxGB1.BackColor = Example1.Color
        End If
    End Sub

    Private Sub colordialogbtn_Click(sender As Object, e As EventArgs) Handles colordialogbtn.Click
        DemoColor1.ShowDialog()
        If DemoColor1.Color <> Nothing Then
            colordialogbtn.BackColor = DemoColor1.Color
            colorchangelbl.Text = $"Color changed to: {DemoColor1.Color.Name}"
        End If
    End Sub

    Private Sub fontdialogbtn_Click(sender As Object, e As EventArgs) Handles fontdialogbtn.Click
        If FontDialog1.ShowDialog() = DialogResult.OK Then
            fontdialogbtn.Font = FontDialog1.Font
            fontchangelbl.Font = FontDialog1.Font
            fontchangelbl.Text = $"Font changed to: {FontDialog1.Font.Name}, {FontDialog1.Font.Size}pt"
        End If
    End Sub

    Private Sub openfiledialogbtn_Click(sender As Object, e As EventArgs) Handles openfiledialogbtn.Click
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            openfilelbl.Text = $"Opened file: {OpenFileDialog1.FileName}"
        End If
    End Sub

    Private Sub savefiledialogbtn_Click(sender As Object, e As EventArgs) Handles savefiledialogbtn.Click
        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
            savefilelbl.Text = $"File to save: {SaveFileDialog1.FileName}"
        End If
    End Sub

    Private Sub printdialogbtn_Click(sender As Object, e As EventArgs) Handles printdialogbtn.Click
        If PrintDialog1.ShowDialog() = DialogResult.OK Then
            printlbl.Text = "Print dialog confirmed. (Printing not implemented)"
        End If
    End Sub
End Class
