Module TestModule
    Private MidtermSelectForm As New MidtermSelect
    Private FinalsSelectForm As New FinalsSelect

    Public Sub LoadForm(PanelLoad As Object) '' takes class(object)
        PanelLoad.Dock = DockStyle.Fill
        Form1.MainDisplay.Panel2.Controls.Clear()
        Form1.MainDisplay.Panel2.Controls.Add(PanelLoad)
    End Sub

    Sub PlaceHolder()
        MsgBox("Functionality not yet implemented", vbInformation, "Placeholder")
    End Sub

    Sub loadMidterms()
        LoadForm(MidtermSelectForm)
    End Sub

    Sub loadFinals()
        LoadForm(FinalsSelectForm)
    End Sub

    Sub LoadWeek(DisplayForms As Object)
        LoadForm(DisplayForms)
    End Sub
End Module