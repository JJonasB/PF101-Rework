Imports System.Windows.Forms
Imports System.IO
Imports System.Drawing.Printing

Public Class Week8
    Private Page As Integer = 1
    Private selectedColor As Color = Color.Black
    Private selectedFont As Font = New Font("Segoe UI", 10)
    Private printDocument As New PrintDocument()

    Private Sub Week8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize page display
        UpdatePageLabel()
        DrawImage()

        ' Setup print document handler
        AddHandler printDocument.PrintPage, AddressOf PrintDocument_PrintPage
    End Sub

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
        Label1.Text = $"Week 8: Working with Controls and Properties - Page {Page}/40"
    End Sub

    Private Sub DrawImage()
        ' The ResourceManager.GetObject method does not support sub-folders.
        Dim myImage As System.Drawing.Image = TryCast(My.Resources.ResourceManager.GetObject("Week_8_Slide" & Page), System.Drawing.Image)

        If myImage IsNot Nothing Then
            WeekPicture.Image = myImage
        Else
            MessageBox.Show("Resource not found. Week_8_Slide" & Page)
            WeekPicture.Image = Nothing
        End If
    End Sub

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub

    Private Sub ColorDialogBtn_Click(sender As Object, e As EventArgs) Handles ColorDialogBtn.Click
        'Color Dialog with enhanced functionality
        ColorDialog1.AllowFullOpen = True
        ColorDialog1.AnyColor = True
        ColorDialog1.FullOpen = True
        ColorDialog1.Color = selectedColor

        If ColorDialog1.ShowDialog() = DialogResult.OK Then
            selectedColor = ColorDialog1.Color
            OutputTxt.ForeColor = selectedColor
            OutputTxt.Text = $"Color Selected:{vbCrLf}" &
    $"Name: {selectedColor.Name}{vbCrLf}" &
       $"RGB: ({selectedColor.R}, {selectedColor.G}, {selectedColor.B}){vbCrLf}" &
         $"Hex: #{selectedColor.R:X2}{selectedColor.G:X2}{selectedColor.B:X2}"

            ' Apply color to RichTextBox2 as well
            RichTextBox2.ForeColor = selectedColor
        Else
            OutputTxt.Text = "Color dialog was canceled."
        End If
    End Sub

    Private Sub FontDialogBtn_Click(sender As Object, e As EventArgs) Handles FontDialogBtn.Click
        'Font Dialog with enhanced functionality
        FontDialog1.ShowColor = True
        FontDialog1.ShowEffects = True
        FontDialog1.Font = selectedFont
        FontDialog1.Color = selectedColor

        If FontDialog1.ShowDialog() = DialogResult.OK Then
            selectedFont = FontDialog1.Font
            selectedColor = FontDialog1.Color

            OutputTxt.Font = selectedFont
            OutputTxt.ForeColor = selectedColor
            OutputTxt.Text = $"Font Selected:{vbCrLf}" &
                $"Name: {selectedFont.Name}{vbCrLf}" &
                $"Size: {selectedFont.Size}pt{vbCrLf}" &
       $"Style: {selectedFont.Style}{vbCrLf}" &
      $"Color: {selectedColor.Name}"

            ' Apply to RichTextBox2 as well
            RichTextBox2.Font = selectedFont
            RichTextBox2.ForeColor = selectedColor
        Else
            OutputTxt.Text = "Font dialog was canceled."
        End If
    End Sub

    Private Sub OpenFileDialogBtn_Click(sender As Object, e As EventArgs) Handles OpenFileDialogBtn.Click
        'Open File Dialog with file reading capability
        OpenFileDialog1.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All Files (*.*)|*.*"
        OpenFileDialog1.Title = "Select a file to open"
        OpenFileDialog1.Multiselect = False
        OpenFileDialog1.CheckFileExists = True

        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Try
                Dim fileContent As String = File.ReadAllText(OpenFileDialog1.FileName)
                Dim fileInfo As New FileInfo(OpenFileDialog1.FileName)

                ' Display file information
                OutputTxt.Text = $"File Opened Successfully:{vbCrLf}" &
   $"Name: {fileInfo.Name}{vbCrLf}" &
    $"Path: {fileInfo.DirectoryName}{vbCrLf}" &
   $"Size: {fileInfo.Length} bytes{vbCrLf}" &
         $"Created: {fileInfo.CreationTime}{vbCrLf}" &
                 $"Modified: {fileInfo.LastWriteTime}{vbCrLf}" &
      $"Lines: {fileContent.Split(vbCrLf).Length}"

                ' Load content into RichTextBox2
                RichTextBox2.Text = fileContent
                RichTextBox2.ReadOnly = False

            Catch ex As Exception
                OutputTxt.Text = $"Error reading file:{vbCrLf}{ex.Message}"
                MessageBox.Show($"Error reading file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            OutputTxt.Text = "Open file dialog was canceled."
        End If
    End Sub

    Private Sub SaveFileDialogBtn_Click(sender As Object, e As EventArgs) Handles SaveFileDialogBtn.Click
        'Save File Dialog with content from RichTextBox2
        Dim contentToSave As String = ""

        ' Check if RichTextBox2 has content
        If Not String.IsNullOrWhiteSpace(RichTextBox2.Text) Then
            contentToSave = RichTextBox2.Text
        Else
            ' Prompt user to enter content
            Dim inputForm As New Form()
            inputForm.Text = "Enter Content to Save"
            inputForm.Size = New Size(500, 350)
            inputForm.StartPosition = FormStartPosition.CenterParent
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog
            inputForm.MaximizeBox = False
            inputForm.MinimizeBox = False

            Dim inputTextBox As New TextBox()
            inputTextBox.Multiline = True
            inputTextBox.ScrollBars = ScrollBars.Vertical
            inputTextBox.Dock = DockStyle.Fill
            inputTextBox.Font = New Font("Consolas", 10)
            inputTextBox.Text = "Enter your content here..."

            Dim okButton As New Button()
            okButton.Text = "OK"
            okButton.DialogResult = DialogResult.OK
            okButton.Dock = DockStyle.Bottom
            okButton.Height = 40

            inputForm.Controls.Add(inputTextBox)
            inputForm.Controls.Add(okButton)
            inputForm.AcceptButton = okButton

            If inputForm.ShowDialog() = DialogResult.OK Then
                contentToSave = inputTextBox.Text
            Else
                OutputTxt.Text = "Content input was canceled."
                Return
            End If
        End If

        ' Configure SaveFileDialog
        SaveFileDialog1.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All Files (*.*)|*.*"
        SaveFileDialog1.Title = "Save File As"
        SaveFileDialog1.DefaultExt = "txt"
        SaveFileDialog1.AddExtension = True
        SaveFileDialog1.OverwritePrompt = True

        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
            Try
                File.WriteAllText(SaveFileDialog1.FileName, contentToSave)
                Dim fileInfo As New FileInfo(SaveFileDialog1.FileName)

                OutputTxt.Text = $"File Saved Successfully:{vbCrLf}" &
       $"Name: {fileInfo.Name}{vbCrLf}" &
          $"Location: {fileInfo.DirectoryName}{vbCrLf}" &
    $"Size: {fileInfo.Length} bytes{vbCrLf}" &
            $"Characters: {contentToSave.Length}{vbCrLf}" &
   $"Lines: {contentToSave.Split(vbCrLf).Length}"

                MessageBox.Show($"File saved successfully!{vbCrLf}Location: {SaveFileDialog1.FileName}",
              "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                OutputTxt.Text = $"Error saving file:{vbCrLf}{ex.Message}"
                MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            OutputTxt.Text = "Save file dialog was canceled."
        End If
    End Sub

    Private Sub PrintDialog_Click(sender As Object, e As EventArgs) Handles PrintDialog.Click
        'Print Dialog with actual printing functionality
        PrintDialog1.Document = printDocument
        PrintDialog1.AllowSelection = True
        PrintDialog1.AllowSomePages = True

        If PrintDialog1.ShowDialog() = DialogResult.OK Then
            Try
                printDocument.Print()
                OutputTxt.Text = $"Print Job Sent:{vbCrLf}" &
           $"Printer: {PrintDialog1.Document.PrinterSettings.PrinterName}{vbCrLf}" &
       $"Copies: {PrintDialog1.Document.PrinterSettings.Copies}{vbCrLf}" &
            $"Status: Printing..."
            Catch ex As Exception
                OutputTxt.Text = $"Print Error:{vbCrLf}{ex.Message}"
                MessageBox.Show($"Error printing: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            OutputTxt.Text = "Print dialog was canceled."
        End If
    End Sub

    Private Sub PrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs)
        ' Print the content of RichTextBox2
        Dim textToPrint As String = If(String.IsNullOrWhiteSpace(RichTextBox2.Text),
        "Week 8: Working with Controls and Properties" & vbCrLf & vbCrLf &
       "Sample print document from PF101 Week 8 demonstration.",
  RichTextBox2.Text)

        e.Graphics.DrawString(textToPrint, selectedFont, Brushes.Black, e.MarginBounds, StringFormat.GenericDefault)
        e.HasMorePages = False
    End Sub

    ' Additional helper method to clear/reset the input area
    Public Sub ClearInput()
        RichTextBox2.Clear()
        RichTextBox2.ReadOnly = False
        OutputTxt.Text = "Input cleared. Ready for new content."
    End Sub

    ' Additional helper method to jump to specific page
    Public Sub GoToPage(pageNumber As Integer)
        If pageNumber >= 1 AndAlso pageNumber <= 40 Then
            Page = pageNumber
            DrawImage()
            UpdatePageLabel()
        Else
            MessageBox.Show("Invalid page number. Please enter a value between 1 and 40.",
  "Invalid Page", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
End Class
