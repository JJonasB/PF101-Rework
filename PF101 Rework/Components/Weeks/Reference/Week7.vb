Public Class Week7
    Public days_in_week As String() = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"}

    'Array example
    Private Sub weeksbtn_Click(sender As Object, e As EventArgs) Handles weeksbtn.Click
        Dim user_input As Integer

        If Not IsNumeric(weekstxt.Text) Then
            MsgBox("Please enter a valid number between 0 and 6.")
            Return
        End If

        user_input = weekstxt.Text
        If user_input >= 0 And user_input <= 6 Then
            answerweekslbl.Text = days_in_week(user_input)
            answerweekslbl.Visible = True
        End If
    End Sub

    'Function example
    Function Fullname(ByVal firstname As String, ByVal lastname As String) As String
        Return firstname & " " & lastname
    End Function


    Private Sub functionbtn_Click(sender As Object, e As EventArgs) Handles functionbtn.Click
        Dim strCustomer = Fullname(functiontxt1.Text, functiontxt2.Text)
        returnslbl.Text = strCustomer
    End Sub


    Function GetIndexName(ByVal index As String()) As String
        If IsNumeric(functionarraystxt.Text) Then
            Dim idx As Integer = Convert.ToInt32(functionarraystxt.Text)
            If idx >= 0 And idx <= 11 Then
                Return index(idx)
            Else
                Return "Index out of range. Please enter a number between 1 and 12."
            End If
        Else
            Return "Invalid input. Please enter a numeric value."
        End If
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles funtionarraysbtn.Click
        Dim months() As String = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}
        functionArraysReturn.Text = GetIndexName(months)
        functionArraysReturn.Visible = True
    End Sub


    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click, Label6.Click

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles daysreturnlbl.Click

    End Sub

    Dim Days As String() = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"}

    Private Sub daysSubmitbtn_Click(sender As Object, e As EventArgs) Handles daysSubmitbtn.Click
        Dim user_input As Integer
        If Not IsNumeric(daystxt.Text) Then
            MsgBox("Please enter a valid number between 1 and 7.")
            Return
        End If
        user_input = daystxt.Text
        daysreturnlbl.Visible = True
        daysreturnlbl.Text = Days(user_input - 1)
    End Sub
End Class
