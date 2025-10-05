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

    Private Sub WeatherExample() Handles WeatherBtn.Click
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

    'Truth Table Example
    Private Sub TruthTable() Handles LogicalOperatorsSubmitBtn.Click
        Dim input1 = LogicalInput1.Text.ToLower
        Dim input2 = LogicalInput2.Text.ToLower
        Dim category = LogicalInputCategory.Text.ToLower
        If input1 <> "true" AndAlso input1 <> "false" And input2 <> "true" AndAlso input2 <> "false" Then
            MessageBox.Show("Please enter a valid input for Input 1 Or Input 2 (True/False)")
            Return
        End If
        If category <> "and" AndAlso category <> "or" AndAlso category <> "xor" AndAlso category <> "not and" AndAlso category <> "not or" AndAlso category <> "not xor" Then
            MessageBox.Show("Please enter a valid input for Category (And/Or)")
            Return
        End If
        Dim bool1 = Convert.ToBoolean(input1)
        Dim bool2 = Convert.ToBoolean(input2)
        If category = "and" Then
            LogicalOutput.Text = (bool1 And bool2).ToString
        ElseIf category = "or" Then
            LogicalOutput.Text = (bool1 Or bool2).ToString
        ElseIf category = "xor" Then
            LogicalOutput.Text = (bool1 Xor bool2).ToString
        ElseIf category = "not and" Then
            LogicalOutput.Text = (Not (bool1 And bool2)).ToString
        ElseIf category = "not or" Then
            LogicalOutput.Text = (Not (bool1 Or bool2)).ToString
        ElseIf category = "not xor" Then
            LogicalOutput.Text = (Not (bool1 Xor bool2)).ToString
        End If
    End Sub

    'Comparing Strings Example
    Private Sub ComparingStrings() Handles ComparingStringsBtn.Click
        If Len(ComparingStringsInput1.Text) = 0 OrElse Len(ComparingStringsInput2.Text) = 0 Then
            MessageBox.Show("Please fill all the fields")
            Return
        End If
        Dim str1 = ComparingStringsInput1.Text
        Dim str2 = ComparingStringsInput2.Text
        Dim str1Upper = str1.ToUpper
        Dim str2Upper = str2.ToUpper
        Dim str1Lower = str1.ToLower
        Dim str2Lower = str2.ToLower
        Dim str1Length = str1.Length
        Dim str2Length = str2.Length
        Dim str1Trim = str1.Trim
        Dim str2Trim = str2.Trim
        Dim str1TrimStart = str1.TrimStart
        Dim str2TrimStart = str2.TrimStart
        Dim str1TrimEnd = str1.TrimEnd
        Dim str2TrimEnd = str2.TrimEnd

        If String.Equals(str1, str2, StringComparison.OrdinalIgnoreCase) Then
            ComparingStringsOutput.Text = "The strings are equal." &
                vbCrLf & "Uppercase: " & str1Upper & " | " & str2Upper &
                vbCrLf & "Lowercase: " & str1Lower & " | " & str2Lower &
                vbCrLf & "Length: " & str1Length & " | " & str2Length &
                vbCrLf & "Trimmed: '" & str1Trim & "' | '" & str2Trim & "'" &
                vbCrLf & "TrimStart: '" & str1TrimStart & "' | '" & str2TrimStart & "'" &
                vbCrLf & "TrimEnd: '" & str1TrimEnd & "' | '" & str2TrimEnd & "'"
        Else
            ComparingStringsOutput.Text = "The strings are not equal." &
                vbCrLf & "Uppercase: " & str1Upper & " | " & str2Upper &
                vbCrLf & "Lowercase: " & str1Lower & " | " & str2Lower &
                vbCrLf & "Length: " & str1Length & " | " & str2Length &
                vbCrLf & "Trimmed: '" & str1Trim & "' | '" & str2Trim & "'" &
                vbCrLf & "TrimStart: '" & str1TrimStart & "' | '" & str2TrimStart & "'" &
                vbCrLf & "TrimEnd: '" & str1TrimEnd & "' | '" & str2TrimEnd & "'"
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
    'Looping Example
    Private Sub TriangleLoop() Handles LoopingBtn.Click
        ' Prints a triangle pattern of asterisks
        'Dim pattern As String = "*"
        If IsNumeric(LoopingInput.Text) <> True Or Len(LoopingInput.Text) <= 0 Then
            MessageBox.Show("Please enter a valid number greater than 0")
            Return
        End If
        If Len(LoopingPatternInput.Text) <> 1 Then
            MessageBox.Show("Please enter a valid character")
            Return
        End If
        Dim rows As Integer = Convert.ToInt32(LoopingInput.Text)
        Dim pattern As String = LoopingPatternInput.Text

        Dim output As String = ""

        For i As Integer = 1 To rows
            For j As Integer = 1 To i
                output &= " "
            Next
            For k As Integer = i To rows
                output &= pattern
            Next
            output &= vbCrLf
        Next
        MsgBox(output, MsgBoxStyle.OkOnly, "Triangle Pattern")
    End Sub

    Private Sub LoopingBtn_Click(sender As Object, e As EventArgs) Handles LoopingBtn.Click

    End Sub
End Class
