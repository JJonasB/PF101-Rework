Imports System.Windows.Forms

Public Class WeekRef
    Private Page As Integer = 1

    ' Call this method at startup, for example in the Form's Load event.
    ' Private Sub Week7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    DrawImage()
    ' End Sub

    Private Sub PageNext()
        If Page < 28 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    Private Sub PageBack()
        If Page <= 28 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    Private Sub DrawImage()
        Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_7_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found. Week_7_Slide" & Page)
            WeekPicture.Image = Nothing
        End If
    End Sub

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub

    Private Sub WeekPicture_Click(sender As Object, e As EventArgs) Handles WeekPicture.Click

    End Sub

    Private Sub ArraysToIndex() Handles ArraysToDaysBtn.Click
        Dim days() As String = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"}

        If IsNumeric(ArraysToDaysInput.Text) Then
            Dim index As Integer = Convert.ToInt32(ArraysToDaysInput.Text)
            If index >= 0 And index < days.Length Then
                ArraysToDaysOutput.Text = "The index of " & index & " is " & days(index)
            Else
                ArraysToDaysOutput.Text = "Index out of range. Please enter a number between 0 and " & (days.Length - 1).ToString() & "."
            End If
        Else
            ArraysToDaysOutput.Text = "Invalid input. Please enter a valid integer."
        End If
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles FunctionOutput.TextChanged

    End Sub
    'Function example
    Function Fullname(ByVal firstname As String, ByVal lastname As String) As String
        Return firstname & " " & lastname
    End Function
    Private Sub FunctionBtn_Click(sender As Object, e As EventArgs) Handles FunctionBtn.Click
        Dim input1 = FunctionInput1.Text
        Dim input2 = FunctionInput2.Text
        FunctionOutput.Text = Fullname(input1, input2)
    End Sub
End Class
