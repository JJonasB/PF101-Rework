Imports System.Windows.Forms

Public Class Week1
    Private pdfBrowser As WebBrowser

    Public Sub ShowPdf(pdfPath As String)
        If pdfBrowser Is Nothing Then
            pdfBrowser = New WebBrowser()
            pdfBrowser.Dock = DockStyle.Fill
            PPTPanel.Controls.Add(pdfBrowser)
        End If
        pdfBrowser.Navigate(pdfPath)
    End Sub
End Class
