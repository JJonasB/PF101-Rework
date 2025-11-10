Imports System.Data.Odbc
Module TestModule
    Private MidtermSelectForm As New MidtermSelect
    Private FinalsSelectForm As New FinalsSelect
    Public conn As OdbcConnection
    Public da As OdbcDataAdapter

    ''Database
    Public Sub dbConnect()
        Try
            conn = New OdbcConnection("DSN=JonasDB")
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception
            MsgBox("Database Connection Error: " & ex.Message, vbCritical, "Connection Error")
        Finally
            GC.Collect()
        End Try
    End Sub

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