Imports System.Windows.Forms
Imports Microsoft.VisualBasic

Public Class Week11_12

    Private Page As Integer = 1
    Private mdiParent As Form
    Private childCount As Integer = 0

    ' Go to next slide
    Private Sub PageNext()
        If Page < 17 AndAlso Page > 0 Then
            Page += 1
            DrawImage()
        End If
    End Sub

    ' Go to previous slide
    Private Sub PageBack()
        If Page <= 17 AndAlso Page > 1 Then
            Page -= 1
            DrawImage()
        End If
    End Sub

    Private Sub UpdateSlide()
        DrawImage()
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



    '──────────────────────────────────────────────
    '   MDI MANAGEMENT
    '──────────────────────────────────────────────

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




    '──────────────────────────────────────────────
    '   STRING MANIPULATION
    '──────────────────────────────────────────────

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

    Private Sub ApplyStringEffect(input As String, effect As String)
        Select Case effect
            Case "Upper Case", "UCase"
                DisplayStringResult("UPPER CASE", input, UCase(input), "UCase() / .ToUpper()")

            Case "Lower Case"
                DisplayStringResult("LOWER CASE", input, input.ToLower(), "LCase() / .ToLower()")

            Case "Reverse"
                DisplayStringResult("REVERSE STRING", input, StrReverse(input), "StrReverse()")

            Case "Trim Spaces", "Trim"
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

            Case "RTrim"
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

            Case "Character Count"
                DisplayOutput(
                        "CHARACTER COUNT:",
                    $"Text: {input}",
                    $"Length: {input.Length} characters",
                    $"Words: {input.Split(" "c).Length}",
                         "",
                  "Method: .Length"
                          )

            Case "Replace Text"
                If input.Contains(" ") Then
                    DisplayStringResult("REPLACE TEXT", input, input.Replace(" ", "_"), "Replace()")
                Else
                    OutputTxt.Text = "No spaces found to replace!"
                End If

            Case "Split Words"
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

            Case "Asc / AscW"
                If input.Length > 0 Then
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
                End If

            Case "Chr / ChrW"
                If IsNumeric(input) AndAlso Val(input) >= 0 AndAlso Val(input) <= 127 Then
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
                Else
                    OutputTxt.Text = "⚠ Enter a number (0-127) to see Chr/ChrW result"
                End If

            Case "Filter"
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

            Case "Format"
                If IsNumeric(input) Then
                    Dim num = CDbl(input)
                    DisplayOutput(
                        "FORMAT - Custom Number Formatting:",
                        "",
                        $"Number: {num}",
                        $"#,##0.00: {Format(num, "#,##0.00")}",
                        $"000000: {Format(num, "000000")}",
                        $"0.00%: {Format(num / 100, "0.00%")}",
                        "",
                        "Method: Format(value, formatString)"
                           )
                Else
                    OutputTxt.Text = "⚠ Enter a number to see Format examples"
                End If

            Case "FormatCurrency"
                If IsNumeric(input) Then
                    DisplayStringResult("FORMAT CURRENCY", input, FormatCurrency(CDbl(input)), "FormatCurrency()")
                Else
                    OutputTxt.Text = "⚠ Enter a number to format as currency"
                End If

            Case "FormatNumber"
                If IsNumeric(input) Then
                    DisplayStringResult("FORMAT NUMBER", input, FormatNumber(CDbl(input), 2), "FormatNumber(value, decimals)")
                Else
                    OutputTxt.Text = "⚠ Enter a number to format"
                End If

            Case "FormatPercent"
                If IsNumeric(input) Then
                    DisplayStringResult("FORMAT PERCENT", input, FormatPercent(CDbl(input) / 100, 2), "FormatPercent(value / 100)")
                Else
                    OutputTxt.Text = "⚠ Enter a number to format as percentage"
                End If

            Case "FormatDateTime"
                DisplayOutput(
                    "FORMAT DATETIME:",
                    "",
                    $"Current Time: {Now}",
                    $"Long Date: {FormatDateTime(Now, DateFormat.LongDate)}",
                    $"Short Date: {FormatDateTime(Now, DateFormat.ShortDate)}",
                    $"Long Time: {FormatDateTime(Now, DateFormat.LongTime)}",
                    $"Short Time: {FormatDateTime(Now, DateFormat.ShortTime)}",
                    "",
                    "Method: FormatDateTime(date, format)"
        )

            Case "Right"
                If input.Length > 0 Then
                    Dim count = Math.Min(5, input.Length)
                    DisplayStringResult("RIGHT - Get Rightmost Characters", input, Microsoft.VisualBasic.Right(input, count), $"Right(text, {count})")
                End If

            Case "RSet"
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

            Case "Space"
                Dim spaces = Space(10)
                DisplayOutput(
                "SPACE - Create String of Spaces:",
                "",
                $"Space(10) creates 10 spaces",
                $"Result: '{spaces}' (Length: {spaces.Length})",
                "",
                "Example:",
                $"""Hello"" & Space(5) & ""World""",
                $"Result: '{input & Space(5) & "World"}'",
                "",
                "Method: Space(count)"
             )

            Case "StrComp"
                DisplayOutput(
                "STRCOMP - Compare Strings:",
                "",
                $"Text: '{input}'",
                $"Compare with 'hello':",
                $"Binary: {StrComp(input, "hello", CompareMethod.Binary)}",
                $"Text: {StrComp(input, "hello", CompareMethod.Text)}",
                "",
                "Returns: -1 (less), 0 (equal), 1 (greater)",
                "Method: StrComp(str1, str2, method)"
              )

            Case "StrConv"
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

            Case "StrDup"
                Dim result = StrDup(10, input(0))
                DisplayOutput(
                "STRDUP - Duplicate Character:",
                "",
                $"Character: '{input(0)}'",
                $"Duplicated 10 times: '{result}'",
                $"Length: {result.Length}",
                "",
                "Method: StrDup(count, character)"
               )

        End Select
    End Sub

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

    Private Function GetStringMethodCode(effect As String, input As String) As String
        Dim codeTemplates As New Dictionary(Of String, String) From {
        {"Upper Case", $"Dim text = ""{input}""{vbCrLf}Dim result = UCase(text){vbCrLf}' Or: result = text.ToUpper()"},
        {"UCase", $"Dim text = ""{input}""{vbCrLf}Dim result = UCase(text){vbCrLf}' Converts to UPPERCASE"},
        {"Lower Case", $"Dim text = ""{input}""{vbCrLf}Dim result = LCase(text){vbCrLf}' Or: result = text.ToLower()"},
        {"Reverse", $"Dim text = ""{input}""{vbCrLf}Dim result = StrReverse(text){vbCrLf}' VB.NET specific function"},
        {"Trim Spaces", $"Dim text = ""{input}""{vbCrLf}Dim result = Trim(text){vbCrLf}' Removes leading/trailing spaces"},
        {"Trim", $"Dim text = ""{input}""{vbCrLf}Dim result = Trim(text)"},
        {"RTrim", $"Dim text = ""{input}""{vbCrLf}Dim result = RTrim(text){vbCrLf}' Removes trailing spaces"},
        {"Character Count", $"Dim text = ""{input}""{vbCrLf}Dim count = text.Length{vbCrLf}Dim words = text.Split("" ""c).Length"},
        {"Replace Text", $"Dim text = ""{input}""{vbCrLf}Dim result = text.Replace("" "", ""_""){vbCrLf}' Replaces all occurrences"},
        {"Split Words", $"Dim text = ""{input}""{vbCrLf}Dim words() = text.Split("" ""c){vbCrLf}For Each w In words{vbCrLf}  Console.WriteLine(w){vbCrLf}Next"},
        {"Asc / AscW", $"Dim text = ""{input}""{vbCrLf}dim code = Asc(text(0)){vbCrLf}' Gets ASCII code of first character"},
        {"Chr / ChrW", $"Dim code = 65{vbCrLf}Dim character = Chr(code){vbCrLf}' Returns 'A'"},
        {"Filter", $"Dim words() = ""{input}"".Split("" ""c){vbCrLf}Dim filtered = words.Where(Function(w) w.Length > 3).ToArray()"},
        {"Format", $"Dim num = 1234.56{vbCrLf}Dim result = Format(num, ""#,##0.00""){vbCrLf}' Returns ""1,234.56"""},
        {"FormatCurrency", $"Dim amount = {input}{vbCrLf}Dim result = FormatCurrency(amount){vbCrLf}' Returns currency format"},
        {"FormatNumber", $"Dim num = {input}{vbCrLf}Dim result = FormatNumber(num, 2){vbCrLf}' 2 decimal places"},
        {"FormatPercent", $"Dim value = {input}{vbCrLf}Dim result = FormatPercent(value / 100, 2)"},
        {"FormatDateTime", $"Dim dt = Now{vbCrLf}Dim result = FormatDateTime(dt, DateFormat.LongDate)"},
        {"Right", $"Dim text = ""{input}""{vbCrLf}Dim result = Microsoft.VisualBasic.Right(text, 5){vbCrLf}' Gets last 5 characters"},
        {"RSet", $"Dim text = ""{input}""{vbCrLf}Dim result = text.PadLeft(20){vbCrLf}' Right-aligns to 20 chars"},
        {"Space", $"Dim spaces = Space(10){vbCrLf}Dim result = ""Hello"" & spaces & ""World"""},
        {"StrComp", $"Dim result = StrComp(""{input}"", ""hello"", CompareMethod.Text){vbCrLf}' Returns -1, 0, or 1"},
        {"StrDup", $"Dim result = StrDup(10, ""{input(0)}""c){vbCrLf}' Duplicates character 10 times"}
        }

        Return codeTemplates.GetValueOrDefault(effect, $"' Code example for {effect}{vbCrLf}Dim text = ""{input}""")
    End Function



    Private Sub DisplayOutput(ParamArray lines As String())
        OutputTxt.Text = String.Join(vbCrLf, lines)
    End Sub



    Private Sub Week11_12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeControls()
    End Sub

    Private Sub InitializeControls()
        InputTextBox.Text = "Hello World"
    End Sub

End Class
