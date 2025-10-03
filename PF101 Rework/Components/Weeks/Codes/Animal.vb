Public Class Animal
	Public Overridable Function Speak()
		Return "Animal sound"
	End Function
End Class
Public Class Dog
	Inherits Animal
	Public Overrides Function Speak()
		Return "Woof"
	End Function
End Class
Public Class Cat
	Inherits Animal
	Public Overrides Function Speak()
		Return "Meow"
	End Function
End Class
