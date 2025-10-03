Public Class BankAccount
    Private balance As Decimal
    Public Sub Deposit(amount As Decimal)
        If amount > 0 Then
            balance += amount
        End If
    End Sub

    Public Function GetBalance() As Decimal
        Return balance
    End Function

    'Custom Sub
    'Functions = returns a value, Sub = returns nothing.
    'Made this for demonstration and interaction for the user.
    Public Sub ResetBalance()
        balance = 0
    End Sub
End Class
'Example is from PT101