<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week6
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week6))
        Panel1 = New Panel()
        ImgNext = New Button()
        ImgBack = New Button()
        PPTPanel = New Panel()
        WeekPicture = New PictureBox()
        Label1 = New Label()
        WeatherColdRB = New Panel()
        ComparingStringsInput2 = New RichTextBox()
        LoopingPatternInput = New RichTextBox()
        LoopingInput = New RichTextBox()
        ComparingStringsInput1 = New RichTextBox()
        LoopingBtn = New Button()
        ComparingStringsBtn = New Button()
        LogicalOperatorsSubmitBtn = New Button()
        TableLayoutPanel1 = New TableLayoutPanel()
        LogicalInputCategory = New ComboBox()
        Label29 = New Label()
        Label28 = New Label()
        LogicalOutput = New Label()
        LogicalInput1 = New ComboBox()
        LogicalInput2 = New ComboBox()
        ColdWeatherRB = New RadioButton()
        WarmWeatherRB = New RadioButton()
        SelectCaseExampleBtn = New Button()
        WeatherBtn = New Button()
        IfThenStatementbtn = New Button()
        RelationalOperatorBtn = New Button()
        ComparingStringsOutput = New RichTextBox()
        SelectCaseExampleOutput = New RichTextBox()
        IfthenStatementOutput = New RichTextBox()
        RelationalOperatorOutput = New RichTextBox()
        RelationalIntegerInput2 = New RichTextBox()
        SelectCaseExampleInput = New RichTextBox()
        IfThenStatementTxt = New RichTextBox()
        RelationalIntegerInput1 = New RichTextBox()
        Label31 = New Label()
        Label24 = New Label()
        Label14 = New Label()
        Label4 = New Label()
        Label8 = New Label()
        RelationshipOperatorRelation = New Label()
        Label16 = New Label()
        Label15 = New Label()
        Label18 = New Label()
        Label23 = New Label()
        Label33 = New Label()
        Label38 = New Label()
        Label39 = New Label()
        Label37 = New Label()
        Label32 = New Label()
        Label36 = New Label()
        Label30 = New Label()
        Label26 = New Label()
        Label22 = New Label()
        Label17 = New Label()
        Label13 = New Label()
        Label9 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Panel3 = New Panel()
        Label5 = New Label()
        RichTextBox2 = New RichTextBox()
        Panel4 = New Panel()
        Label20 = New Label()
        Label35 = New Label()
        Label27 = New Label()
        Label21 = New Label()
        Label12 = New Label()
        Label11 = New Label()
        Label34 = New Label()
        Label7 = New Label()
        Label25 = New Label()
        Label19 = New Label()
        Label10 = New Label()
        Label6 = New Label()
        Panel1.SuspendLayout()
        PPTPanel.SuspendLayout()
        CType(WeekPicture, ComponentModel.ISupportInitialize).BeginInit()
        WeatherColdRB.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel1.Controls.Add(ImgNext)
        Panel1.Controls.Add(ImgBack)
        Panel1.Controls.Add(PPTPanel)
        Panel1.Controls.Add(Label1)
        Panel1.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel1, "Panel1")
        Panel1.Name = "Panel1"
        ' 
        ' ImgNext
        ' 
        ImgNext.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        ImgNext.FlatAppearance.BorderSize = 0
        resources.ApplyResources(ImgNext, "ImgNext")
        ImgNext.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ImgNext.Name = "ImgNext"
        ImgNext.UseVisualStyleBackColor = False
        ' 
        ' ImgBack
        ' 
        ImgBack.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        ImgBack.FlatAppearance.BorderSize = 0
        resources.ApplyResources(ImgBack, "ImgBack")
        ImgBack.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ImgBack.Name = "ImgBack"
        ImgBack.UseVisualStyleBackColor = False
        ' 
        ' PPTPanel
        ' 
        PPTPanel.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        PPTPanel.Controls.Add(WeekPicture)
        resources.ApplyResources(PPTPanel, "PPTPanel")
        PPTPanel.Name = "PPTPanel"
        ' 
        ' WeekPicture
        ' 
        resources.ApplyResources(WeekPicture, "WeekPicture")
        WeekPicture.Image = My.Resources.Resources.Week_6_Slide1
        WeekPicture.Name = "WeekPicture"
        WeekPicture.TabStop = False
        ' 
        ' Label1
        ' 
        resources.ApplyResources(Label1, "Label1")
        Label1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label1.Name = "Label1"
        ' 
        ' WeatherColdRB
        ' 
        WeatherColdRB.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        WeatherColdRB.Controls.Add(ComparingStringsInput2)
        WeatherColdRB.Controls.Add(LoopingPatternInput)
        WeatherColdRB.Controls.Add(LoopingInput)
        WeatherColdRB.Controls.Add(ComparingStringsInput1)
        WeatherColdRB.Controls.Add(LoopingBtn)
        WeatherColdRB.Controls.Add(ComparingStringsBtn)
        WeatherColdRB.Controls.Add(LogicalOperatorsSubmitBtn)
        WeatherColdRB.Controls.Add(TableLayoutPanel1)
        WeatherColdRB.Controls.Add(ColdWeatherRB)
        WeatherColdRB.Controls.Add(WarmWeatherRB)
        WeatherColdRB.Controls.Add(SelectCaseExampleBtn)
        WeatherColdRB.Controls.Add(WeatherBtn)
        WeatherColdRB.Controls.Add(IfThenStatementbtn)
        WeatherColdRB.Controls.Add(RelationalOperatorBtn)
        WeatherColdRB.Controls.Add(ComparingStringsOutput)
        WeatherColdRB.Controls.Add(SelectCaseExampleOutput)
        WeatherColdRB.Controls.Add(IfthenStatementOutput)
        WeatherColdRB.Controls.Add(RelationalOperatorOutput)
        WeatherColdRB.Controls.Add(RelationalIntegerInput2)
        WeatherColdRB.Controls.Add(SelectCaseExampleInput)
        WeatherColdRB.Controls.Add(IfThenStatementTxt)
        WeatherColdRB.Controls.Add(RelationalIntegerInput1)
        WeatherColdRB.Controls.Add(Label31)
        WeatherColdRB.Controls.Add(Label24)
        WeatherColdRB.Controls.Add(Label14)
        WeatherColdRB.Controls.Add(Label4)
        WeatherColdRB.Controls.Add(Label8)
        WeatherColdRB.Controls.Add(RelationshipOperatorRelation)
        WeatherColdRB.Controls.Add(Label16)
        WeatherColdRB.Controls.Add(Label15)
        WeatherColdRB.Controls.Add(Label18)
        WeatherColdRB.Controls.Add(Label23)
        WeatherColdRB.Controls.Add(Label33)
        WeatherColdRB.Controls.Add(Label38)
        WeatherColdRB.Controls.Add(Label39)
        WeatherColdRB.Controls.Add(Label37)
        WeatherColdRB.Controls.Add(Label32)
        WeatherColdRB.Controls.Add(Label36)
        WeatherColdRB.Controls.Add(Label30)
        WeatherColdRB.Controls.Add(Label26)
        WeatherColdRB.Controls.Add(Label22)
        WeatherColdRB.Controls.Add(Label17)
        WeatherColdRB.Controls.Add(Label13)
        WeatherColdRB.Controls.Add(Label9)
        WeatherColdRB.Controls.Add(Label3)
        WeatherColdRB.Controls.Add(Label2)
        WeatherColdRB.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(WeatherColdRB, "WeatherColdRB")
        WeatherColdRB.Name = "WeatherColdRB"
        ' 
        ' ComparingStringsInput2
        ' 
        ComparingStringsInput2.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        ComparingStringsInput2.BorderStyle = BorderStyle.None
        ComparingStringsInput2.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(ComparingStringsInput2, "ComparingStringsInput2")
        ComparingStringsInput2.Name = "ComparingStringsInput2"
        ' 
        ' LoopingPatternInput
        ' 
        LoopingPatternInput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        LoopingPatternInput.BorderStyle = BorderStyle.None
        LoopingPatternInput.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(LoopingPatternInput, "LoopingPatternInput")
        LoopingPatternInput.Name = "LoopingPatternInput"
        ' 
        ' LoopingInput
        ' 
        LoopingInput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        LoopingInput.BorderStyle = BorderStyle.None
        LoopingInput.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(LoopingInput, "LoopingInput")
        LoopingInput.Name = "LoopingInput"
        ' 
        ' ComparingStringsInput1
        ' 
        ComparingStringsInput1.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        ComparingStringsInput1.BorderStyle = BorderStyle.None
        ComparingStringsInput1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(ComparingStringsInput1, "ComparingStringsInput1")
        ComparingStringsInput1.Name = "ComparingStringsInput1"
        ' 
        ' LoopingBtn
        ' 
        LoopingBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        LoopingBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(LoopingBtn, "LoopingBtn")
        LoopingBtn.ForeColor = Color.White
        LoopingBtn.Name = "LoopingBtn"
        LoopingBtn.UseVisualStyleBackColor = False
        ' 
        ' ComparingStringsBtn
        ' 
        ComparingStringsBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        ComparingStringsBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(ComparingStringsBtn, "ComparingStringsBtn")
        ComparingStringsBtn.ForeColor = Color.White
        ComparingStringsBtn.Name = "ComparingStringsBtn"
        ComparingStringsBtn.UseVisualStyleBackColor = False
        ' 
        ' LogicalOperatorsSubmitBtn
        ' 
        LogicalOperatorsSubmitBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        LogicalOperatorsSubmitBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(LogicalOperatorsSubmitBtn, "LogicalOperatorsSubmitBtn")
        LogicalOperatorsSubmitBtn.ForeColor = Color.White
        LogicalOperatorsSubmitBtn.Name = "LogicalOperatorsSubmitBtn"
        LogicalOperatorsSubmitBtn.UseVisualStyleBackColor = False
        ' 
        ' TableLayoutPanel1
        ' 
        resources.ApplyResources(TableLayoutPanel1, "TableLayoutPanel1")
        TableLayoutPanel1.Controls.Add(LogicalInputCategory, 2, 0)
        TableLayoutPanel1.Controls.Add(Label29, 1, 0)
        TableLayoutPanel1.Controls.Add(Label28, 0, 0)
        TableLayoutPanel1.Controls.Add(LogicalOutput, 2, 1)
        TableLayoutPanel1.Controls.Add(LogicalInput1, 0, 1)
        TableLayoutPanel1.Controls.Add(LogicalInput2, 1, 1)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        ' 
        ' LogicalInputCategory
        ' 
        resources.ApplyResources(LogicalInputCategory, "LogicalInputCategory")
        LogicalInputCategory.FormattingEnabled = True
        LogicalInputCategory.Items.AddRange(New Object() {resources.GetString("LogicalInputCategory.Items"), resources.GetString("LogicalInputCategory.Items1"), resources.GetString("LogicalInputCategory.Items2"), resources.GetString("LogicalInputCategory.Items3"), resources.GetString("LogicalInputCategory.Items4"), resources.GetString("LogicalInputCategory.Items5")})
        LogicalInputCategory.Name = "LogicalInputCategory"
        ' 
        ' Label29
        ' 
        resources.ApplyResources(Label29, "Label29")
        Label29.ForeColor = Color.White
        Label29.Name = "Label29"
        ' 
        ' Label28
        ' 
        resources.ApplyResources(Label28, "Label28")
        Label28.ForeColor = Color.White
        Label28.Name = "Label28"
        ' 
        ' LogicalOutput
        ' 
        resources.ApplyResources(LogicalOutput, "LogicalOutput")
        LogicalOutput.ForeColor = Color.White
        LogicalOutput.Name = "LogicalOutput"
        ' 
        ' LogicalInput1
        ' 
        resources.ApplyResources(LogicalInput1, "LogicalInput1")
        LogicalInput1.FormattingEnabled = True
        LogicalInput1.Items.AddRange(New Object() {resources.GetString("LogicalInput1.Items"), resources.GetString("LogicalInput1.Items1")})
        LogicalInput1.Name = "LogicalInput1"
        ' 
        ' LogicalInput2
        ' 
        resources.ApplyResources(LogicalInput2, "LogicalInput2")
        LogicalInput2.FormattingEnabled = True
        LogicalInput2.Items.AddRange(New Object() {resources.GetString("LogicalInput2.Items"), resources.GetString("LogicalInput2.Items1")})
        LogicalInput2.Name = "LogicalInput2"
        ' 
        ' ColdWeatherRB
        ' 
        resources.ApplyResources(ColdWeatherRB, "ColdWeatherRB")
        ColdWeatherRB.ForeColor = Color.White
        ColdWeatherRB.Name = "ColdWeatherRB"
        ColdWeatherRB.TabStop = True
        ColdWeatherRB.UseVisualStyleBackColor = True
        ' 
        ' WarmWeatherRB
        ' 
        resources.ApplyResources(WarmWeatherRB, "WarmWeatherRB")
        WarmWeatherRB.ForeColor = Color.White
        WarmWeatherRB.Name = "WarmWeatherRB"
        WarmWeatherRB.TabStop = True
        WarmWeatherRB.UseVisualStyleBackColor = True
        ' 
        ' SelectCaseExampleBtn
        ' 
        SelectCaseExampleBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        SelectCaseExampleBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(SelectCaseExampleBtn, "SelectCaseExampleBtn")
        SelectCaseExampleBtn.ForeColor = Color.White
        SelectCaseExampleBtn.Name = "SelectCaseExampleBtn"
        SelectCaseExampleBtn.UseVisualStyleBackColor = False
        ' 
        ' WeatherBtn
        ' 
        WeatherBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        WeatherBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(WeatherBtn, "WeatherBtn")
        WeatherBtn.ForeColor = Color.White
        WeatherBtn.Name = "WeatherBtn"
        WeatherBtn.UseVisualStyleBackColor = False
        ' 
        ' IfThenStatementbtn
        ' 
        IfThenStatementbtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        IfThenStatementbtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(IfThenStatementbtn, "IfThenStatementbtn")
        IfThenStatementbtn.ForeColor = Color.White
        IfThenStatementbtn.Name = "IfThenStatementbtn"
        IfThenStatementbtn.UseVisualStyleBackColor = False
        ' 
        ' RelationalOperatorBtn
        ' 
        RelationalOperatorBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        RelationalOperatorBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(RelationalOperatorBtn, "RelationalOperatorBtn")
        RelationalOperatorBtn.ForeColor = Color.White
        RelationalOperatorBtn.Name = "RelationalOperatorBtn"
        RelationalOperatorBtn.UseVisualStyleBackColor = False
        ' 
        ' ComparingStringsOutput
        ' 
        ComparingStringsOutput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        ComparingStringsOutput.BorderStyle = BorderStyle.None
        ComparingStringsOutput.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(ComparingStringsOutput, "ComparingStringsOutput")
        ComparingStringsOutput.Name = "ComparingStringsOutput"
        ComparingStringsOutput.ReadOnly = True
        ' 
        ' SelectCaseExampleOutput
        ' 
        SelectCaseExampleOutput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        SelectCaseExampleOutput.BorderStyle = BorderStyle.None
        SelectCaseExampleOutput.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(SelectCaseExampleOutput, "SelectCaseExampleOutput")
        SelectCaseExampleOutput.Name = "SelectCaseExampleOutput"
        SelectCaseExampleOutput.ReadOnly = True
        ' 
        ' IfthenStatementOutput
        ' 
        IfthenStatementOutput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        IfthenStatementOutput.BorderStyle = BorderStyle.None
        IfthenStatementOutput.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(IfthenStatementOutput, "IfthenStatementOutput")
        IfthenStatementOutput.Name = "IfthenStatementOutput"
        IfthenStatementOutput.ReadOnly = True
        ' 
        ' RelationalOperatorOutput
        ' 
        RelationalOperatorOutput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        RelationalOperatorOutput.BorderStyle = BorderStyle.None
        RelationalOperatorOutput.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(RelationalOperatorOutput, "RelationalOperatorOutput")
        RelationalOperatorOutput.Name = "RelationalOperatorOutput"
        RelationalOperatorOutput.ReadOnly = True
        ' 
        ' RelationalIntegerInput2
        ' 
        RelationalIntegerInput2.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        RelationalIntegerInput2.BorderStyle = BorderStyle.None
        RelationalIntegerInput2.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(RelationalIntegerInput2, "RelationalIntegerInput2")
        RelationalIntegerInput2.Name = "RelationalIntegerInput2"
        ' 
        ' SelectCaseExampleInput
        ' 
        SelectCaseExampleInput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        SelectCaseExampleInput.BorderStyle = BorderStyle.None
        SelectCaseExampleInput.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(SelectCaseExampleInput, "SelectCaseExampleInput")
        SelectCaseExampleInput.Name = "SelectCaseExampleInput"
        ' 
        ' IfThenStatementTxt
        ' 
        IfThenStatementTxt.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        IfThenStatementTxt.BorderStyle = BorderStyle.None
        IfThenStatementTxt.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(IfThenStatementTxt, "IfThenStatementTxt")
        IfThenStatementTxt.Name = "IfThenStatementTxt"
        ' 
        ' RelationalIntegerInput1
        ' 
        RelationalIntegerInput1.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        RelationalIntegerInput1.BorderStyle = BorderStyle.None
        RelationalIntegerInput1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(RelationalIntegerInput1, "RelationalIntegerInput1")
        RelationalIntegerInput1.Name = "RelationalIntegerInput1"
        ' 
        ' Label31
        ' 
        resources.ApplyResources(Label31, "Label31")
        Label31.ForeColor = Color.White
        Label31.Name = "Label31"
        ' 
        ' Label24
        ' 
        resources.ApplyResources(Label24, "Label24")
        Label24.ForeColor = Color.White
        Label24.Name = "Label24"
        ' 
        ' Label14
        ' 
        resources.ApplyResources(Label14, "Label14")
        Label14.ForeColor = Color.White
        Label14.Name = "Label14"
        ' 
        ' Label4
        ' 
        resources.ApplyResources(Label4, "Label4")
        Label4.ForeColor = Color.White
        Label4.Name = "Label4"
        ' 
        ' Label8
        ' 
        resources.ApplyResources(Label8, "Label8")
        Label8.ForeColor = Color.White
        Label8.Name = "Label8"
        ' 
        ' RelationshipOperatorRelation
        ' 
        resources.ApplyResources(RelationshipOperatorRelation, "RelationshipOperatorRelation")
        RelationshipOperatorRelation.ForeColor = Color.White
        RelationshipOperatorRelation.Name = "RelationshipOperatorRelation"
        ' 
        ' Label16
        ' 
        resources.ApplyResources(Label16, "Label16")
        Label16.ForeColor = Color.White
        Label16.Name = "Label16"
        ' 
        ' Label15
        ' 
        resources.ApplyResources(Label15, "Label15")
        Label15.ForeColor = Color.White
        Label15.Name = "Label15"
        ' 
        ' Label18
        ' 
        resources.ApplyResources(Label18, "Label18")
        Label18.ForeColor = Color.White
        Label18.Name = "Label18"
        ' 
        ' Label23
        ' 
        resources.ApplyResources(Label23, "Label23")
        Label23.ForeColor = Color.White
        Label23.Name = "Label23"
        ' 
        ' Label33
        ' 
        resources.ApplyResources(Label33, "Label33")
        Label33.ForeColor = Color.White
        Label33.Name = "Label33"
        ' 
        ' Label38
        ' 
        resources.ApplyResources(Label38, "Label38")
        Label38.ForeColor = Color.White
        Label38.Name = "Label38"
        ' 
        ' Label39
        ' 
        resources.ApplyResources(Label39, "Label39")
        Label39.ForeColor = Color.White
        Label39.Name = "Label39"
        ' 
        ' Label37
        ' 
        resources.ApplyResources(Label37, "Label37")
        Label37.ForeColor = Color.White
        Label37.Name = "Label37"
        ' 
        ' Label32
        ' 
        resources.ApplyResources(Label32, "Label32")
        Label32.ForeColor = Color.White
        Label32.Name = "Label32"
        ' 
        ' Label36
        ' 
        resources.ApplyResources(Label36, "Label36")
        Label36.ForeColor = Color.White
        Label36.Name = "Label36"
        ' 
        ' Label30
        ' 
        resources.ApplyResources(Label30, "Label30")
        Label30.ForeColor = Color.White
        Label30.Name = "Label30"
        ' 
        ' Label26
        ' 
        resources.ApplyResources(Label26, "Label26")
        Label26.ForeColor = Color.White
        Label26.Name = "Label26"
        ' 
        ' Label22
        ' 
        resources.ApplyResources(Label22, "Label22")
        Label22.ForeColor = Color.White
        Label22.Name = "Label22"
        ' 
        ' Label17
        ' 
        resources.ApplyResources(Label17, "Label17")
        Label17.ForeColor = Color.White
        Label17.Name = "Label17"
        ' 
        ' Label13
        ' 
        resources.ApplyResources(Label13, "Label13")
        Label13.ForeColor = Color.White
        Label13.Name = "Label13"
        ' 
        ' Label9
        ' 
        resources.ApplyResources(Label9, "Label9")
        Label9.ForeColor = Color.White
        Label9.Name = "Label9"
        ' 
        ' Label3
        ' 
        resources.ApplyResources(Label3, "Label3")
        Label3.ForeColor = Color.White
        Label3.Name = "Label3"
        ' 
        ' Label2
        ' 
        resources.ApplyResources(Label2, "Label2")
        Label2.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label2.Name = "Label2"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(RichTextBox2)
        Panel3.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel3, "Panel3")
        Panel3.Name = "Panel3"
        ' 
        ' Label5
        ' 
        resources.ApplyResources(Label5, "Label5")
        Label5.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label5.Name = "Label5"
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(RichTextBox2, "RichTextBox2")
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.ReadOnly = True
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel4.Controls.Add(Label20)
        Panel4.Controls.Add(Label35)
        Panel4.Controls.Add(Label27)
        Panel4.Controls.Add(Label21)
        Panel4.Controls.Add(Label12)
        Panel4.Controls.Add(Label11)
        Panel4.Controls.Add(Label34)
        Panel4.Controls.Add(Label7)
        Panel4.Controls.Add(Label25)
        Panel4.Controls.Add(Label19)
        Panel4.Controls.Add(Label10)
        Panel4.Controls.Add(Label6)
        Panel4.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel4, "Panel4")
        Panel4.Name = "Panel4"
        ' 
        ' Label20
        ' 
        resources.ApplyResources(Label20, "Label20")
        Label20.ForeColor = Color.Gainsboro
        Label20.Name = "Label20"
        ' 
        ' Label35
        ' 
        resources.ApplyResources(Label35, "Label35")
        Label35.ForeColor = Color.Gainsboro
        Label35.Name = "Label35"
        ' 
        ' Label27
        ' 
        resources.ApplyResources(Label27, "Label27")
        Label27.ForeColor = Color.Gainsboro
        Label27.Name = "Label27"
        ' 
        ' Label21
        ' 
        resources.ApplyResources(Label21, "Label21")
        Label21.ForeColor = Color.Gainsboro
        Label21.Name = "Label21"
        ' 
        ' Label12
        ' 
        resources.ApplyResources(Label12, "Label12")
        Label12.ForeColor = Color.Gainsboro
        Label12.Name = "Label12"
        ' 
        ' Label11
        ' 
        resources.ApplyResources(Label11, "Label11")
        Label11.ForeColor = Color.Gainsboro
        Label11.Name = "Label11"
        ' 
        ' Label34
        ' 
        resources.ApplyResources(Label34, "Label34")
        Label34.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label34.Name = "Label34"
        ' 
        ' Label7
        ' 
        resources.ApplyResources(Label7, "Label7")
        Label7.ForeColor = Color.Gainsboro
        Label7.Name = "Label7"
        ' 
        ' Label25
        ' 
        resources.ApplyResources(Label25, "Label25")
        Label25.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label25.Name = "Label25"
        ' 
        ' Label19
        ' 
        resources.ApplyResources(Label19, "Label19")
        Label19.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label19.Name = "Label19"
        ' 
        ' Label10
        ' 
        resources.ApplyResources(Label10, "Label10")
        Label10.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label10.Name = "Label10"
        ' 
        ' Label6
        ' 
        resources.ApplyResources(Label6, "Label6")
        Label6.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label6.Name = "Label6"
        ' 
        ' Week6
        ' 
        resources.ApplyResources(Me, "$this")
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(WeatherColdRB)
        Controls.Add(Panel3)
        Controls.Add(Panel4)
        Controls.Add(Panel1)
        Name = "Week6"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PPTPanel.ResumeLayout(False)
        CType(WeekPicture, ComponentModel.ISupportInitialize).EndInit()
        WeatherColdRB.ResumeLayout(False)
        WeatherColdRB.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PPTPanel As Panel
    Friend WithEvents ImgNext As Button
    Friend WithEvents ImgBack As Button
    Friend WithEvents WeatherColdRB As Panel
    Friend WithEvents RelationalOperatorBtn As Button
    Friend WithEvents RelationalIntegerInput1 As RichTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents WeekPicture As PictureBox
    Friend WithEvents RelationalOperatorOutput As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents RelationalIntegerInput2 As RichTextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents RelationshipOperatorRelation As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents IfThenStatementbtn As Button
    Friend WithEvents IfThenStatementTxt As RichTextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents IfthenStatementOutput As RichTextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents WeatherBtn As Button
    Friend WithEvents Label17 As Label
    Friend WithEvents ColdWeatherRB As RadioButton
    Friend WithEvents WarmWeatherBt As RadioButton
    Friend WithEvents Label18 As Label
    Friend WithEvents WarmWeatherRB As RadioButton
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents SelectCaseExampleBtn As Button
    Friend WithEvents SelectCaseExampleOutput As RichTextBox
    Friend WithEvents SelectCaseExampleInput As RichTextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents LogicalInput1 As ComboBox
    Friend WithEvents LogicalInputCategory As ComboBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents LogicalOutput As Label
    Friend WithEvents LogicalInput2 As ComboBox
    Friend WithEvents LogicalOperatorsSubmitBtn As Button
    Friend WithEvents ComparingStringsInput2 As RichTextBox
    Friend WithEvents ComparingStringsInput1 As RichTextBox
    Friend WithEvents Label30 As Label
    Friend WithEvents ComparingStringsOutput As RichTextBox
    Friend WithEvents Label31 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents ComparingStringsBtn As Button
    Friend WithEvents Label35 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents LoopingInput As RichTextBox
    Friend WithEvents Label37 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents LoopingBtn As Button
    Friend WithEvents Label38 As Label
    Friend WithEvents LoopingPatternInput As RichTextBox
    Friend WithEvents Label39 As Label

End Class
