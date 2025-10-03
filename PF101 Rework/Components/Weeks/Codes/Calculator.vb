Public Class Calculator
    ' Handles calculation and explanation display
    Private Sub EqualButton_Click(sender As Object, e As EventArgs) Handles EqualButton.Click
        Dim op1, op2 As Double
        Dim op1Text = Operand1TextBox.Text.Trim()
        Dim op2Text = Operand2TextBox.Text.Trim()
        Dim opSymbol As String = ""
        Dim resultText As String = ""

        Dim validOp1 = Double.TryParse(op1Text, op1)
        Dim validOp2 = Double.TryParse(op2Text, op2)

        'Check if inputs are actually numbers y'know?
        If Not validOp1 Or Not validOp2 Then
            ExplainationLabel.Text = "Please enter valid numbers."
            Return
        End If

        'The if else machinations of doom
        If RadioAdd.Checked Then
            opSymbol = "+"
            resultText = $"{op1} + {op2} = {op1 + op2}"
        ElseIf RadioSubtract.Checked Then
            opSymbol = "-"
            resultText = $"{op1} - {op2} = {op1 - op2}"
        ElseIf RadioMultiply.Checked Then
            opSymbol = "*"
            resultText = $"{op1} * {op2} = {op1 * op2}"
        ElseIf RadioDivide.Checked Then
            opSymbol = "/"
            If op2 = 0 Then
                resultText = $"Cannot divide by 0."
            Else
                resultText = $"{op1} / {op2} = {op1 / op2}"
            End If
        ElseIf RadioIntDiv.Checked Then
            opSymbol = "//"
            If op2 = 0 Then
                resultText = $"Cannot integer divide by 0."
            Else
                resultText = $"{op1} // {op2} = {Math.Floor(op1 / op2)}"
            End If
        ElseIf RadioPower.Checked Then
            opSymbol = "^"
            resultText = $"{op1} ^ {op2} = {Math.Pow(op1, op2)}"
        ElseIf RadioMod.Checked Then
            opSymbol = "%"
            If op2 = 0 Then
                resultText = $"Cannot modulo by 0."
            Else
                resultText = $"{op1} % {op2} = {op1 Mod op2}"
            End If
        ElseIf RadioSqrt.Checked Then
            opSymbol = "√"
            Dim sqrt1 = If(op1 < 0, "NaN", Math.Sqrt(op1).ToString()) 'Handles negative inputs
            Dim sqrt2 = If(op2 < 0, "NaN", Math.Sqrt(op2).ToString()) 'Does the same
            resultText = $"√{op1} = {sqrt1}, √{op2} = {sqrt2}"
        Else
            ExplainationLabel.Text = "Please select an operator."
            Return
        End If
        ExplainationLabel.Text = resultText
    End Sub
End Class
