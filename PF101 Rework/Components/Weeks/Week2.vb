Imports System.Windows.Forms

Public Class Week2
    Private Page As Integer = 1
    Dim Bank As New BankAccount

    Private Sub PageNext()
        If Page < 9 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    Private Sub PageBack()
        If Page <= 9 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    Private Sub DrawImage()
        Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_2_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found. Week_2_Slide" & Page)
            WeekPicture.Image = Nothing
        End If
    End Sub

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub


    Private Sub SpeakBtn_Click(sender As Object, e As EventArgs) Handles SpeakBtn.Click
        If IsNumeric(BankText.Text) Then
            Bank.Deposit(Val(BankText.Text))
            OutputTxt.Text = "You deposited: " & BankText.Text & vbCrLf & "Your new balance is: " & Bank.GetBalance()
        ElseIf BankText.Text.Equals("Reset") Then
            Bank.ResetBalance()
            OutputTxt.Text = "Your balance has been reset to: " & Bank.GetBalance()
        Else
            OutputTxt.Text = "Please enter a valid number to deposit or 'Reset' to reset your balance."
        End If
    End Sub

    Private Sub RunInheritance_Click(sender As Object, e As EventArgs) Handles RunInheritance.Click
        Dim myAnimal As New Animal()

        If CatRB.Checked Then
            Dim myCat As New Cat()
            OutputTxt.Text = "Cat speaks: " & myCat.Speak()
        ElseIf DogRB.Checked Then
            Dim myDog As New Dog()
            OutputTxt.Text = "Dog speaks: " & myDog.Speak()
        Else
            OutputTxt.Text = "Animal speaks: " & myAnimal.Speak()
        End If

    End Sub

    Private Sub WeekPicture_Click(sender As Object, e As EventArgs) Handles WeekPicture.Click

    End Sub
End Class
