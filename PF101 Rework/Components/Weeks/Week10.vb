Imports System.Windows.Forms

Public Class Week10
    '============================
    ' Variables and Initialization
    '============================
    Private Page As Integer = 1
    Private objectCount As Integer = 0   ' For class/object demo counting

    '============================
    ' Slide Navigation Functions
    '============================

    ' Go to next slide
    Private Sub PageNext()
        If Page < 19 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    ' Go to previous slide
    Private Sub PageBack()
        If Page <= 19 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    ' Draws image based on current Page number
    Private Sub DrawImage()
        Dim myImage As System.Drawing.Image =
            TryCast(My.Resources.ResourceManager.GetObject("Week_10_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found: Week_10_Slide" & Page)
            WeekPicture.Image = Nothing
        End If
    End Sub

    '============================
    ' Navigation Buttons
    '============================

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub

    '============================
    ' Class/Object Demo
    '============================

    Private Sub CreateClassBtn_Click(sender As Object, e As EventArgs)
        objectCount += 1

        OutputTxt.Text =
            $"✅ CLASS/OBJECT CREATED!{vbCrLf}{vbCrLf}" &
            $"Object Instance #{objectCount}{vbCrLf}" &
            $"Total Objects: {objectCount}{vbCrLf}{vbCrLf}" &
            $"🔹 Example:{vbCrLf}" &
            $"Class: Vehicle (Blueprint){vbCrLf}" &
            $"Object: myCar (Instance){vbCrLf}{vbCrLf}" &
            $"Properties: Color, Model, Speed{vbCrLf}" &
            $"Methods: Start(), Stop(), Accelerate()"
    End Sub

    '============================
    ' Error Type Demo
    '============================

    Private Sub ErrorTypeBtn_Click(sender As Object, e As EventArgs) Handles ErrorTypeBtn.Click
        Dim errorType As String =
            If(ErrorCombo.SelectedItem IsNot Nothing, ErrorCombo.SelectedItem.ToString(), "Syntax Error")

        Select Case errorType
            Case "Syntax Error"
                OutputTxt.Text =
                    $"🧩 SYNTAX ERROR:{vbCrLf}{vbCrLf}" &
                    $"• Violates programming rules{vbCrLf}" &
                    $"• Misspelled keywords or properties{vbCrLf}" &
                    $"• Detected BEFORE program runs{vbCrLf}{vbCrLf}" &
                    $"Example:{vbCrLf}" &
                    $"Dim x As Integr  ← ❌ Wrong! (Should be Integer)"

            Case "Runtime Error"
                OutputTxt.Text =
                    $"💥 RUNTIME ERROR:{vbCrLf}{vbCrLf}" &
                    $"• Occurs DURING program execution{vbCrLf}" &
                    $"• Causes program to stop unexpectedly{vbCrLf}" &
                    $"• Examples: Missing files, unavailable drives{vbCrLf}{vbCrLf}" &
                    $"Example:{vbCrLf}" &
                    $"Divide by zero, File not found"

            Case "Logic Error"
                OutputTxt.Text =
                    $"🧠 LOGIC ERROR:{vbCrLf}{vbCrLf}" &
                    $"• Program runs but gives WRONG results{vbCrLf}" &
                    $"• Faulty reasoning/algorithm{vbCrLf}" &
                    $"• Hardest to find!{vbCrLf}{vbCrLf}" &
                    $"Example:{vbCrLf}" &
                    $"Using + instead of * in a calculation"
        End Select
    End Sub

    '============================
    ' Try-Catch Demo
    '============================

    Private Sub TryCatchBtn_Click(sender As Object, e As EventArgs) Handles TryCatchBtn.Click
        OutputTxt.Text =
            $"🛡️ TRY-CATCH-FINALLY Structure:{vbCrLf}{vbCrLf}" &
            $"Try{vbCrLf}" &
            $"{vbTab}' Code that might cause an error{vbCrLf}" &
            $"{vbTab}Dim result = 100 / number{vbCrLf}" &
            $"Catch ex As Exception{vbCrLf}" &
            $"{vbTab}' Handle the error gracefully{vbCrLf}" &
            $"{vbTab}MessageBox.Show(ex.Message){vbCrLf}" &
            $"Finally{vbCrLf}" &
            $"{vbTab}' Always executes (cleanup code){vbCrLf}" &
            $"{vbTab}conn.Close(){vbCrLf}" &
            $"End Try{vbCrLf}{vbCrLf}" &
            $"✔ Prevents program crashes{vbCrLf}" &
            $"✔ Provides user-friendly error messages"
    End Sub

    '============================
    ' Form Load Setup
    '============================

    Private Sub Week10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load the first slide
        DrawImage()

        ' Setup ComboBox
        ErrorCombo.Items.AddRange(New String() {"Syntax Error", "Runtime Error", "Logic Error"})
        ErrorCombo.SelectedIndex = 0

        ' Set code example in RichTextBox
        RichTextBox2.Text =
            "' Class Definition Example" & vbCrLf &
            "Public Class Vehicle" & vbCrLf &
            "    ' Properties" & vbCrLf &
            "    Public Property Color As String" & vbCrLf &
            "    Public Property Speed As Integer" & vbCrLf & vbCrLf &
            "    ' Methods" & vbCrLf &
            "    Public Sub Start()" & vbCrLf &
            "        Console.WriteLine(""Engine started"")" & vbCrLf &
            "    End Sub" & vbCrLf &
            "End Class" & vbCrLf & vbCrLf &
            "' Creating Object" & vbCrLf &
            "Dim myCar As New Vehicle()" & vbCrLf &
            "myCar.Color = ""Red""" & vbCrLf &
            "myCar.Start()"
    End Sub
End Class
