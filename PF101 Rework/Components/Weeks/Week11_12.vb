Imports System.Windows.Forms
Imports Microsoft.VisualBasic

Public Class Week11_12

    Private Page As Integer = 1
    Private mdiParent As Form
    Private childCount As Integer = 0

    ' ============================================================
    ' SLIDE NAVIGATION
    ' ============================================================

    Private Sub PageNext()
        If Page < 17 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    Private Sub PageBack()
        If Page <= 17 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    Private Sub DrawImage()
        Dim slideName = $"Week_11_Slide{Page}"
        Dim myImage = TryCast(My.Resources.ResourceManager.GetObject(slideName), Image)

        If myImage IsNot Nothing Then
            WeekPicture.Image = myImage
        Else
            MessageBox.Show($"Resource not found: {slideName}")
            WeekPicture.Image = Nothing
        End If
    End Sub

    Private Sub ImgNext_Click(sender As Object, e As EventArgs) Handles ImgNext.Click
        PageNext()
    End Sub

    Private Sub ImgBack_Click(sender As Object, e As EventArgs) Handles ImgBack.Click
        PageBack()
    End Sub

    ' ============================================================
    ' MDI MANAGEMENT
    ' ============================================================

    Private Sub FrameworkBtn_Click(sender As Object, e As EventArgs) Handles FrameworkBtn.Click
        If mdiParent Is Nothing OrElse mdiParent.IsDisposed Then
            CreateMDIParent()
        Else
            ShowExistingMDIParent()
        End If
    End Sub

    Private Sub CreateMDIParent()
        mdiParent = New Form With {
               .Text = "MDI Parent Window - .NET Framework Demo",
               .IsMdiContainer = True,
           .Size = New Size(800, 600),
          .StartPosition = FormStartPosition.CenterScreen
           }

        AddMDIMenuStrip()
        childCount = 0
        mdiParent.Show()

        DisplayOutput(
            "✓ MDI Parent Window Created!",
            ".NET Framework MDI Application:",
            "• IsMdiContainer = True",
            "• MenuStrip added for window management",
            "• Ready to add child windows",
            "",
            "Use 'Add MDI Child' button to populate!"
            )
    End Sub

    Private Sub AddMDIMenuStrip()
        Dim menuStrip As New MenuStrip()
        Dim windowMenu As New ToolStripMenuItem("Window")

        windowMenu.DropDownItems.AddRange({
            CreateMenuItem("Cascade", Sub() mdiParent.LayoutMdi(MdiLayout.Cascade)),
            CreateMenuItem("Tile Horizontal", Sub() mdiParent.LayoutMdi(MdiLayout.TileHorizontal)),
            CreateMenuItem("Tile Vertical", Sub() mdiParent.LayoutMdi(MdiLayout.TileVertical))
      })

        menuStrip.Items.Add(windowMenu)
        mdiParent.MainMenuStrip = menuStrip
        mdiParent.Controls.Add(menuStrip)
    End Sub

    Private Function CreateMenuItem(text As String, action As Action) As ToolStripMenuItem
        Dim item As New ToolStripMenuItem(text)
        AddHandler item.Click, Sub() action()
        Return item
    End Function

    Private Sub ShowExistingMDIParent()
        mdiParent.BringToFront()
        DisplayOutput(
            "MDI Parent already exists!",
            $"Current child windows: {childCount}",
            "",
            "Use 'Add MDI Child' to add more windows."
        )
    End Sub

    Private Sub MDIBtn_Click(sender As Object, e As EventArgs) Handles MDIBtn.Click
        If Not ValidateMDIParent() Then Exit Sub
        CreateAndShowChildForm()
    End Sub

    Private Function ValidateMDIParent() As Boolean
        If mdiParent Is Nothing OrElse mdiParent.IsDisposed Then
            DisplayOutput("⚠ Please create MDI Parent first!", "Click 'Create MDI Parent' to continue.")
            Return False
        End If
        Return True
    End Function

    Private Sub CreateAndShowChildForm()
        childCount += 1

        Dim childForm As New Form With {
            .Text = $"Child Window #{childCount}",
            .MdiParent = mdiParent,
            .Size = New Size(300, 200),
            .BackColor = Color.FromArgb(26, 35, 50)
        }

        childForm.Controls.Add(CreateChildLabel())
        childForm.Show()

        DisplayOutput(
            $"✓ Child Window #{childCount} Added!",
            "",
            $"Total MDI Children: {childCount}",
            "",
            "Child Form Properties:",
            "• MdiParent = parent form",
            "• Arranged via Window menu",
            "• Independent of other children"
             )
    End Sub

    Private Function CreateChildLabel() As Label
        Return New Label With {
                   .Text = $"MDI Child #{childCount}{vbCrLf}{DateTime.Now:HH:mm:ss}",
          .Font = New Font("Segoe UI", 12, FontStyle.Bold),
                   .ForeColor = Color.FromArgb(34, 211, 238),
                .AutoSize = True,
                   .Location = New Point(20, 20)
           }
    End Function

    ' ============================================================
    ' STRING MANIPULATION - MAIN ENTRY POINT
    ' ============================================================

    Private Sub StringMethodsBtn_Click(sender As Object, e As EventArgs) Handles StringMethodsBtn.Click
        If Not ValidateInput() Then Exit Sub

        Dim inputText = InputTextBox.Text
        Dim effect = If(MembersCombo.SelectedItem?.ToString(), "Upper Case")

        If effect = "--- Advanced ---" Then
            OutputTxt.Text = "⚠ Please select a specific string method"
            Return
        End If

        ApplyStringEffect(inputText, effect)
        RichTextBox2.Text = GetStringMethodCode(effect, inputText)
    End Sub

    Private Function ValidateInput() As Boolean
        If String.IsNullOrWhiteSpace(InputTextBox.Text) Then
            OutputTxt.Text = "⚠ Please enter text in the input box!"
            Return False
        End If
        Return True
    End Function

    ' ============================================================
    ' STRING EFFECT ROUTER - Organized by Category
    ' ============================================================

    Private Sub ApplyStringEffect(input As String, effect As String)
        Select Case effect
      ' === CASE CONVERSION ===
            Case "Upper Case", "UCase" : HandleUpperCase(input)
            Case "Lower Case" : HandleLowerCase(input)
            Case "StrConv" : HandleStrConv(input)

   ' === TEXT MANIPULATION ===
            Case "Reverse" : HandleReverse(input)
            Case "Trim Spaces", "Trim" : HandleTrim(input)
            Case "RTrim" : HandleRTrim(input)
            Case "Replace Text" : HandleReplace(input)

            ' === TEXT ANALYSIS ===
            Case "Character Count" : HandleCharacterCount(input)
            Case "Split Words" : HandleSplitWords(input)
            Case "Filter" : HandleFilter(input)

            ' === CHARACTER/ASCII ===
            Case "Asc / AscW" : HandleAsc(input)
            Case "Chr / ChrW" : HandleChr(input)

      ' === FORMATTING ===
            Case "Format" : HandleFormat(input)
            Case "FormatCurrency" : HandleFormatCurrency(input)
            Case "FormatNumber" : HandleFormatNumber(input)
            Case "FormatPercent" : HandleFormatPercent(input)
            Case "FormatDateTime" : HandleFormatDateTime()

            ' === STRING GENERATION ===
            Case "Right" : HandleRight(input)
            Case "RSet" : HandleRSet(input)
            Case "Space" : HandleSpace(input)
            Case "StrDup" : HandleStrDup(input)

          ' === COMPARISON ===
            Case "StrComp" : HandleStrComp(input)
        End Select
    End Sub

    ' ============================================================
    ' CASE CONVERSION HANDLERS
    ' ============================================================

    Private Sub HandleUpperCase(input As String)
        DisplayStringResult("UPPER CASE", input, UCase(input), "UCase() / .ToUpper()")
    End Sub

    Private Sub HandleLowerCase(input As String)
        DisplayStringResult("LOWER CASE", input, input.ToLower(), "LCase() / .ToLower()")
    End Sub

    Private Sub HandleStrConv(input As String)
        DisplayOutput(
            "STRCONV - Convert String Case:",
            "",
            $"Original: {input}",
            $"ProperCase: {StrConv(input, VbStrConv.ProperCase)}",
            $"UpperCase: {StrConv(input, VbStrConv.Uppercase)}",
            $"LowerCase: {StrConv(input, VbStrConv.Lowercase)}",
            "",
            "Method: StrConv(text, conversion)"
          )
    End Sub

    ' ============================================================
    ' TEXT MANIPULATION HANDLERS
    ' ============================================================

    Private Sub HandleReverse(input As String)
        DisplayStringResult("REVERSE STRING", input, StrReverse(input), "StrReverse()")
    End Sub

    Private Sub HandleTrim(input As String)
        Dim trimmed = input.Trim()
        DisplayOutput(
            "TRIM - Remove Leading/Trailing Spaces:",
            "",
            $"Original: '{input}'",
            $"Result: '{trimmed}'",
            $"Removed: {input.Length - trimmed.Length} characters",
            "",
            "Method: Trim() - Removes spaces from both ends"
          )
    End Sub

    Private Sub HandleRTrim(input As String)
        Dim trimmed = input.TrimEnd()
        DisplayOutput(
         "RTRIM - Remove Trailing Spaces:",
         "",
         $"Original: '{input}'",
         $"Result: '{trimmed}'",
         $"Removed from end: {input.Length - trimmed.Length} characters",
         "",
         "Method: RTrim() / .TrimEnd()"
        )
    End Sub

    Private Sub HandleReplace(input As String)
        If input.Contains(" ") Then
            DisplayStringResult("REPLACE TEXT", input, input.Replace(" ", "_"), "Replace()")
        Else
            OutputTxt.Text = "No spaces found to replace!"
        End If
    End Sub

    ' ============================================================
    ' TEXT ANALYSIS HANDLERS
    ' ============================================================

    Private Sub HandleCharacterCount(input As String)
        DisplayOutput(
            "CHARACTER COUNT:",
            $"Text: {input}",
            $"Length: {input.Length} characters",
            $"Words: {input.Split(" "c).Length}",
            "",
            "Method: .Length"
        )
    End Sub

    Private Sub HandleSplitWords(input As String)
        Dim words = input.Split(" "c)
        DisplayOutput(
            "SPLIT INTO WORDS:",
            $"Original: {input}",
            "",
            $"Words ({words.Length}):",
            "  • " & String.Join(vbCrLf & "  • ", words),
            "",
            "Method: Split()"
            )
    End Sub

    Private Sub HandleFilter(input As String)
        Dim words = input.Split(" "c)
        Dim filtered = words.Where(Function(w) w.Length > 3).ToArray()
        DisplayOutput(
            "FILTER - Filter Array Elements:",
            "",
            $"Original words: {words.Length}",
            $"Filtered (length > 3): {filtered.Length}",
            "",
            "Filtered words:",
            "  • " & String.Join(vbCrLf & "  • ", filtered),
            "",
            "Method: Filter() or LINQ .Where()"
)
    End Sub

    ' ============================================================
    ' CHARACTER/ASCII HANDLERS
    ' ============================================================

    Private Sub HandleAsc(input As String)
        If input.Length = 0 Then Return

        Dim firstChar = input(0)
        DisplayOutput(
            "ASC / ASCW - Get Character Code:",
            "",
            $"Text: {input}",
            $"First Character: '{firstChar}'",
            $"Asc Code: {Asc(firstChar)}",
            $"AscW Code (Unicode): {AscW(firstChar)}",
            "",
            "Asc = ASCII, AscW = Unicode"
    )
    End Sub

    Private Sub HandleChr(input As String)
        If Not (IsNumeric(input) AndAlso Val(input) >= 0 AndAlso Val(input) <= 127) Then
            OutputTxt.Text = "⚠ Enter a number (0-127) to see Chr/ChrW result"
            Return
        End If

        Dim code = CInt(Val(input))
        DisplayOutput(
            "CHR / CHRW - Get Character from Code:",
            "",
            $"Code: {code}",
            $"Chr Result: '{Chr(code)}'",
            $"ChrW Result: '{ChrW(code)}'",
            "",
            "Example: Chr(65) = 'A'"
       )
    End Sub

    ' ============================================================
    ' FORMATTING HANDLERS
    ' ============================================================

    Private Sub HandleFormat(input As String)
        If Not IsNumeric(input) Then
            OutputTxt.Text = "⚠ Enter a number to see Format examples"
            Return
        End If

        Dim num = CDbl(input)
        Dim format1 = Format(num, "#,##0.00")
        Dim format2 = Format(num, "000000")
        Dim format3 = Format(num / 100, "0.00%")

        DisplayOutput(
            "FORMAT - Custom Number Formatting:",
            "",
            $"Number: {num}",
            $"#,##0.00: {format1}",
            $"000000: {format2}",
            $"0.00%: {format3}",
            "",
            "Method: Format(value, formatString)"
        )
    End Sub

    Private Sub HandleFormatCurrency(input As String)
        If IsNumeric(input) Then
            DisplayStringResult("FORMAT CURRENCY", input, FormatCurrency(CDbl(input)), "FormatCurrency()")
        Else
            OutputTxt.Text = "⚠ Enter a number to format as currency"
        End If
    End Sub

    Private Sub HandleFormatNumber(input As String)
        If IsNumeric(input) Then
            DisplayStringResult("FORMAT NUMBER", input, FormatNumber(CDbl(input), 2), "FormatNumber(value, decimals)")
        Else
            OutputTxt.Text = "⚠ Enter a number to format"
        End If
    End Sub

    Private Sub HandleFormatPercent(input As String)
        If IsNumeric(input) Then
            DisplayStringResult("FORMAT PERCENT", input, FormatPercent(CDbl(input) / 100, 2), "FormatPercent(value / 100)")
        Else
            OutputTxt.Text = "⚠ Enter a number to format as percentage"
        End If
    End Sub

    Private Sub HandleFormatDateTime()
        Dim longDate = FormatDateTime(Now, DateFormat.LongDate)
        Dim shortDate = FormatDateTime(Now, DateFormat.ShortDate)
        Dim longTime = FormatDateTime(Now, DateFormat.LongTime)
        Dim shortTime = FormatDateTime(Now, DateFormat.ShortTime)

        DisplayOutput(
            "FORMAT DATETIME:",
         "",
         $"Current Time: {Now}",
         $"Long Date: {longDate}",
         $"Short Date: {shortDate}",
         $"Long Time: {longTime}",
        $"Short Time: {shortTime}",
       "",
     "Method: FormatDateTime(date, format)"
        )
    End Sub

    ' ============================================================
    ' STRING GENERATION HANDLERS
    ' ============================================================

    Private Sub HandleRight(input As String)
        If input.Length = 0 Then Return

        Dim count = Math.Min(5, input.Length)
        DisplayStringResult("RIGHT - Get Rightmost Characters", input, Microsoft.VisualBasic.Right(input, count), $"Right(text, {count})")
    End Sub

    Private Sub HandleRSet(input As String)
        Dim result = input.PadLeft(20)
        DisplayOutput(
            "RSET - Right-Align String:",
            "",
            $"Original: '{input}' (Length: {input.Length})",
            $"RSet to 20: '{result}'",
            $"Result Length: {result.Length}",
            "",
            "Method: RSet() or .PadLeft()"
        )
    End Sub

    Private Sub HandleSpace(input As String)
        Dim spaces = Space(10)
        Dim example = "Hello" & Space(5) & "World"
        Dim resultExample = input & Space(5) & "World"

        DisplayOutput(
            "SPACE - Create String of Spaces:",
            "",
            $"Space(10) creates 10 spaces",
            $"Result: '{spaces}' (Length: {spaces.Length})",
            "",
            "Example:",
            $"{example}",
            $"Result: '{resultExample}'",
            "",
            "Method: Space(count)"
        )
    End Sub

    Private Sub HandleStrDup(input As String)
        If input.Length = 0 Then Return

        Dim result = StrDup(10, input(0))
        DisplayOutput(
            "STRDUP - Duplicate Character:",
            "",
            "Character: '{input(0)}'",
            $"Duplicated 10 times: '{result}'",
            $"Length: {result.Length}",
            "",
            "Method: StrDup(count, character)"
            )
    End Sub

    ' ============================================================
    ' COMPARISON HANDLER
    ' ============================================================

    Private Sub HandleStrComp(input As String)
        Dim binaryComp = StrComp(input, "hello", CompareMethod.Binary)
        Dim textComp = StrComp(input, "hello", CompareMethod.Text)

        DisplayOutput(
            "STRCOMP - Compare Strings:",
            "",
            $"Text: '{input}'",
            $"Compare with 'hello':",
            $"Binary: {binaryComp}",
            $"Text: {textComp}",
            "",
            "Returns: -1 (less), 0 (equal), 1 (greater)",
            "Method: StrComp(str1, str2, method)"
        )
    End Sub

    ' ============================================================
    ' HELPER METHODS
    ' ============================================================

    Private Sub DisplayStringResult(title As String, original As String, result As String, method As String)
        DisplayOutput(
            $"{title}:",
            "",
            $"Original: {original}",
            $"Result: {result}",
            "",
            $"Method: {method}"
  )
    End Sub

    Private Sub DisplayOutput(ParamArray lines As String())
        OutputTxt.Text = String.Join(vbCrLf, lines)
    End Sub

    ' ============================================================
    ' CODE TEMPLATE GENERATOR
    ' ============================================================

    Private Function GetStringMethodCode(effect As String, input As String) As String
        Dim codeTemplates As New Dictionary(Of String, String) From {
            {"Upper Case", CreateCodeTemplate(input, "Dim result = UCase(text)", "Or: result = text.ToUpper()")},
            {"UCase", CreateCodeTemplate(input, "Dim result = UCase(text)", "Converts to UPPERCASE")},
            {"Lower Case", CreateCodeTemplate(input, "Dim result = LCase(text)", "Or: result = text.ToLower()")},
            {"Reverse", CreateCodeTemplate(input, "Dim result = StrReverse(text)", "VB.NET specific function")},
            {"Trim Spaces", CreateCodeTemplate(input, "Dim result = Trim(text)", "Removes leading/trailing spaces")},
            {"Trim", CreateCodeTemplate(input, "Dim result = Trim(text)", "")},
            {"RTrim", CreateCodeTemplate(input, "Dim result = RTrim(text)", "Removes trailing spaces")},
            {"Character Count", CreateCodeTemplate(input, "Dim count = text.Length" & vbCrLf & "Dim words = text.Split("" ""c).Length", "")},
            {"Replace Text", CreateCodeTemplate(input, "Dim result = text.Replace("" "", ""_"")", "Replaces all occurrences")},
            {"Split Words", CreateSplitWordsTemplate(input)},
            {"Asc / AscW", CreateCodeTemplate(input, "Dim code = Asc(text(0))", "Gets ASCII code of first character")},
            {"Chr / ChrW", "Dim code = 65" & vbCrLf & "Dim character = Chr(code)" & vbCrLf & "' Returns 'A'"},
            {"Filter", CreateFilterTemplate(input)},
            {"Format", "Dim num = 1234.56" & vbCrLf & "Dim result = Format(num, ""#,##0.00"")" & vbCrLf & "' Returns ""1,234.56"""},
            {"FormatCurrency", CreateFormatCurrencyTemplate(input)},
            {"FormatNumber", CreateFormatNumberTemplate(input)},
            {"FormatPercent", CreateFormatPercentTemplate(input)},
            {"FormatDateTime", "Dim dt = Now" & vbCrLf & "Dim result = FormatDateTime(dt, DateFormat.LongDate)"},
            {"Right", CreateCodeTemplate(input, "Dim result = Microsoft.VisualBasic.Right(text, 5)", "Gets last 5 characters")},
            {"RSet", CreateCodeTemplate(input, "Dim result = text.PadLeft(20)", "Right-aligns to 20 chars")},
            {"Space", "Dim spaces = Space(10)" & vbCrLf & "Dim result = ""Hello"" & spaces & ""World"""},
            {"StrComp", CreateStrCompTemplate(input)},
            {"StrConv", CreateCodeTemplate(input, "Dim result = StrConv(text, VbStrConv.ProperCase)", "")},
            {"StrDup", CreateStrDupTemplate(input)}
        }

        Return codeTemplates.GetValueOrDefault(effect, "' Code example for " & effect & vbCrLf & "Dim text = """ & input & """")
    End Function

    Private Function CreateCodeTemplate(input As String, code As String, comment As String) As String
        Dim template = "Dim text = """ & input & """" & vbCrLf & code
        If Not String.IsNullOrEmpty(comment) Then
            template &= vbCrLf & "' " & comment
        End If
        Return template
    End Function

    Private Function CreateSplitWordsTemplate(input As String) As String
        Return "Dim text = """ & input & """" & vbCrLf &
            "Dim words() = text.Split("" ""c)" & vbCrLf &
            "For Each w In words" & vbCrLf &
            "  Console.WriteLine(w)" & vbCrLf &
            "Next"
    End Function

    Private Function CreateFilterTemplate(input As String) As String
        Return "Dim words() = """ & input & """.Split("" ""c)" & vbCrLf &
       "Dim filtered = words.Where(Function(w) w.Length > 3).ToArray()"
    End Function

    Private Function CreateFormatCurrencyTemplate(input As String) As String
        Return "Dim amount = " & input & vbCrLf &
            "Dim result = FormatCurrency(amount)" & vbCrLf &
            "' Returns currency format"
    End Function

    Private Function CreateFormatNumberTemplate(input As String) As String
        Return "Dim num = " & input & vbCrLf &
        "Dim result = FormatNumber(num, 2)" & vbCrLf &
            "' 2 decimal places"
    End Function

    Private Function CreateFormatPercentTemplate(input As String) As String
        Return "Dim value = " & input & vbCrLf &
   "Dim result = FormatPercent(value / 100, 2)"
    End Function

    Private Function CreateStrCompTemplate(input As String) As String
        Return "Dim result = StrComp(""" & input & """, ""hello"", CompareMethod.Text)" & vbCrLf &
    "' Returns -1, 0, or 1"
    End Function

    Private Function CreateStrDupTemplate(input As String) As String
        Dim charValue = If(input.Length > 0, input(0).ToString(), "x")
        Return "Dim result = StrDup(10, """ & charValue & """c)" & vbCrLf &
  "' Duplicates character 10 times"
    End Function

    ' ============================================================
    ' INITIALIZATION
    ' ============================================================

    Private Sub Week11_12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeControls()
    End Sub

    Private Sub InitializeControls()
        InputTextBox.Text = "Hello World"
    End Sub

End Class
