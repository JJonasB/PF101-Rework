Public Interface IPrintable
	Function Print()
End Interface
Public Class Document
	Implements IPrintable
	Public Function Print() Implements IPrintable.Print
		Return "Printing Document..."
	End Function
End Class
