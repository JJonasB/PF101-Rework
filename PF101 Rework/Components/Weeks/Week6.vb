Imports System.Windows.Forms

Public Class Week6
    Private Page As Integer = 1
    'Before I start doing week6, I just gotta say this is a pain in the ass

    Private Sub PageNext()
        If Page < 50 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    Private Sub PageBack()
        If Page <= 50 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    Private Sub DrawImage()
        Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_6_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found. Week_6_Slide" & Page)
            WeekPicture.Image = Nothing
        End If
    End Sub

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub

    ' Example: If...Then statement
    Private Sub ExampleIfStatement(input As String)
        Dim decSales As Decimal = Convert.ToDecimal(input)
        If decSales > 50000 Then
            IfthenStatementOutput.Text = "Your sales is " & decSales & " and you get a 10% bonus!"
        Else
            IfthenStatementOutput.Text = "Your sales is " & decSales & " and you do not get a bonus."
        End If
    End Sub

    Private Sub WeatherExample()
        If WarmWeatherRB.Checked Then
            MessageBox.Show("Go golfing, Mow the grass, Sit on the porch")
        ElseIf ColdWeatherRB.Checked Then
            MessageBox.Show("Go skiing, Go to a museum, Watch movies")
        End If
    End Sub

    ' Example: Select Case statement
    Private Sub SelectCaseExample(userInput As String)
        If Not IsNumeric(userInput) Then
            MessageBox.Show("Please enter a valid input")
            Return
        End If
        Dim grade As Integer = Convert.ToInt32(userInput)
        'HAHAH BASED 0 TAYO NGAYON FACK
        Select Case grade
            Case 90 To 100
                SelectCaseExampleOutput.Text = "Grade of " & grade & " is Excellent"
            Case 80 To 89
                SelectCaseExampleOutput.Text = "Grade of " & grade & " is Very Good"
            Case 70 To 79
                SelectCaseExampleOutput.Text = "Grade of " & grade & " is Good"
            Case 60 To 69
                SelectCaseExampleOutput.Text = "Grade of " & grade & " is Passed"
            Case Else
                SelectCaseExampleOutput.Text = "Grade of " & grade & " is Failed"
        End Select
    End Sub

    'Logical Operators Example
    Private Sub TruthTableExample()
        If LogicalInputCategory.Text = String.Empty And LogicalInput1.Text = String.Empty OrElse LogicalInput2.Text = String.Empty Then
            MessageBox.Show("Please fill all the fields")
            Return
        End If
    End Sub


    Private Sub RelationalOperatorBtn_Click(sender As Object, e As EventArgs) Handles RelationalOperatorBtn.Click
        If RelationalIntegerInput1.Text = String.Empty AndAlso RelationalIntegerInput2.Text = String.Empty Then
            MessageBox.Show("Please fill all the fields")
        ElseIf Not Integer.TryParse(RelationalIntegerInput1.Text, Nothing) OrElse Not Integer.TryParse(RelationalIntegerInput2.Text, Nothing) Then
            MessageBox.Show("Please enter valid numbers")
        Else
            Dim num1 = Convert.ToInt32(RelationalIntegerInput1.Text)
            Dim num2 = Convert.ToInt32(RelationalIntegerInput2.Text)
            If num1 > num2 Then
                RelationshipOperatorRelation.Text = ">"
                RelationalOperatorOutput.Text = "The number " & num1 & " is greater than " & num2 & "."
            ElseIf num1 < num2 Then
                RelationshipOperatorRelation.Text = "<"
                RelationalOperatorOutput.Text = "The number " & num1 & " is less than " & num2 & "."
            Else
                RelationshipOperatorRelation.Text = "="
                RelationalOperatorOutput.Text = "The number " & num1 & " is equal to " & num2 & "."
            End If
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles IfThenStatementbtn.Click
        If IsNumeric(IfThenStatementTxt.Text) Then
            ExampleIfStatement(IfThenStatementTxt.Text)
        Else
            IfthenStatementOutput.Text = "Please enter a valid number."
        End If
    End Sub

    Private Sub SelectCaseExampleBtn_click(sender As Object, e As EventArgs) Handles SelectCaseExampleBtn.Click
        SelectCaseExample(SelectCaseExampleInput.Text)
    End Sub

    Private Sub LogicalOperatorsSubmitBtn_Click(sender As Object, e As EventArgs) Handles LogicalOperatorsSubmitBtn.Click

    End Sub
End Class
