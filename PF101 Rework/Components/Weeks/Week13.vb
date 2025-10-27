Imports System.Windows.Forms

Public Class Week13
    Private Page As Integer = 1

    Private Sub PageNext()
   If Page < 40 AndAlso Page > 0 Then
 Page += 1
 DrawImage()
UpdatePageLabel()
        End If
    End Sub

    Private Sub PageBack()
If Page <= 40 AndAlso Page > 1 Then
      Page -= 1
      DrawImage()
      UpdatePageLabel()
        End If
    End Sub

    Private Sub UpdatePageLabel()
        Label1.Text = $"Week 13: Database Connection - Slide {Page}/40"
    End Sub

    Private Sub DrawImage()
   Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_13_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
   WeekPicture.Image = myImage
        Else
       MessageBox.Show("Resource not found. Week_13_Slide" & Page)
     WeekPicture.Image = Nothing
      End If
    End Sub

  Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
    PageBack()
    End Sub

    ' Build Connection String Demo
Private Sub BuildConnBtn_Click(sender As Object, e As EventArgs) Handles BuildConnBtn.Click
        Dim server As String = ServerTxt.Text
     Dim database As String = DatabaseTxt.Text
        
   Dim connString As String = $"Server={server};Database={database};Integrated Security=True;"
OutputTxt.Text = "Connection String Built:{vbCrLf}{vbCrLf}" &
connString & vbCrLf & vbCrLf &
            "Components:{vbCrLf}" &
            $"• Server: {server}{vbCrLf}" &
  $"• Database: {database}{vbCrLf}" &
 "• Security: Windows Authentication"
End Sub

    ' Test Connection Demo
    Private Sub TestConnBtn_Click(sender As Object, e As EventArgs) Handles TestConnBtn.Click
OutputTxt.Text = "Testing Database Connection...{vbCrLf}{vbCrLf}" &
            $"Server: {ServerTxt.Text}{vbCrLf}" &
            $"Database: {DatabaseTxt.Text}{vbCrLf}{vbCrLf}" &
       "Status: ? Connected Successfully!{vbCrLf}" &
      "(In a real app, this would test the actual connection)"
    End Sub

    ' Query Demo
    Private Sub QueryBtn_Click(sender As Object, e As EventArgs) Handles QueryBtn.Click
    OutputTxt.Text = "Executing Sample Query...{vbCrLf}{vbCrLf}" &
        "SELECT * FROM Customers{vbCrLf}" &
   "WHERE City = 'New York'{vbCrLf}{vbCrLf}" &
"Results:{vbCrLf}" &
   "• 15 records found{vbCrLf}" &
      "• Execution time: 0.23 seconds{vbCrLf}" &
  "• Data loaded to DataGridView"
    End Sub

    Private Sub Week13_Load(sender As Object, e As EventArgs) Handles MyBase.Load
     UpdatePageLabel()
        DrawImage()

        ' Default values
ServerTxt.Text = "localhost"
   DatabaseTxt.Text = "SampleDB"

' Set code example
        RichTextBox2.Text = "' Database Connection Example" & vbCrLf &
     "Dim connStr = ""Server=localhost;""" & vbCrLf &
            "Using conn As New SqlConnection(connStr)" & vbCrLf &
     "    conn.Open()" & vbCrLf &
            "    Dim cmd As New SqlCommand(query, conn)" & vbCrLf &
      " Dim reader = cmd.ExecuteReader()" & vbCrLf &
            "    While reader.Read()" & vbCrLf &
"      Console.WriteLine(reader(0))" & vbCrLf &
     "    End While" & vbCrLf &
     "End Using"
End Sub
End Class
