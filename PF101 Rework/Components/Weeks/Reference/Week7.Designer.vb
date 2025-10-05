<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week7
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week7))
        parentpnl = New Panel()
        daysaweekGB = New GroupBox()
        daysSubmitbtn = New Button()
        daystxt = New TextBox()
        daysreturnlbl = New Label()
        Label10 = New Label()
        dayslbl = New Label()
        FunctionarraysdemoGB = New GroupBox()
        moreInfo2 = New Label()
        functionarrayspb = New PictureBox()
        funtionarraysbtn = New Button()
        functionarraystxt = New TextBox()
        functionArraysReturn = New Label()
        Label7 = New Label()
        Label8 = New Label()
        functionDemonstrationGB = New GroupBox()
        functionbtn = New Button()
        functiontxt2 = New TextBox()
        functiontxt1 = New TextBox()
        returnslbl = New Label()
        functionreturnslbl = New Label()
        demofunction1 = New Label()
        Label6 = New Label()
        functionGB = New GroupBox()
        functionPB = New PictureBox()
        functionExplainationlbl = New Label()
        arrayDemonstrationGB = New GroupBox()
        weeksbtn = New Button()
        weekstxt = New TextBox()
        index7 = New Label()
        index6 = New Label()
        index5 = New Label()
        index4 = New Label()
        index3 = New Label()
        index2 = New Label()
        index1 = New Label()
        indexlbl = New Label()
        answerweekslbl = New Label()
        moreInfolbl = New Label()
        enterAnumlbl = New Label()
        examplearray = New Label()
        WeeksTBL = New TableLayoutPanel()
        mondaylbl = New Label()
        tuesdaylbl = New Label()
        wensdaylbl = New Label()
        thursdaylbl = New Label()
        fridaylbl = New Label()
        saturdaylbl = New Label()
        sundaylbl = New Label()
        visualArrayGB = New GroupBox()
        PictureBox1 = New PictureBox()
        arrayTypesGB = New GroupBox()
        PictureBox2 = New PictureBox()
        array2dPB = New PictureBox()
        Label3 = New Label()
        arrayTypeslbl1 = New Label()
        Label4 = New Label()
        Label1 = New Label()
        Label5 = New Label()
        ArraysCharGB = New GroupBox()
        Label2 = New Label()
        idklbl = New Label()
        ArraysCharlb = New Label()
        ArraysGB = New GroupBox()
        ArraysDesclbl = New Label()
        parentpnl.SuspendLayout()
        daysaweekGB.SuspendLayout()
        FunctionarraysdemoGB.SuspendLayout()
        CType(functionarrayspb, ComponentModel.ISupportInitialize).BeginInit()
        functionDemonstrationGB.SuspendLayout()
        functionGB.SuspendLayout()
        CType(functionPB, ComponentModel.ISupportInitialize).BeginInit()
        arrayDemonstrationGB.SuspendLayout()
        WeeksTBL.SuspendLayout()
        visualArrayGB.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        arrayTypesGB.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(array2dPB, ComponentModel.ISupportInitialize).BeginInit()
        ArraysCharGB.SuspendLayout()
        ArraysGB.SuspendLayout()
        SuspendLayout()
        ' 
        ' parentpnl
        ' 
        parentpnl.AutoScroll = True
        parentpnl.BackgroundImageLayout = ImageLayout.None
        parentpnl.Controls.Add(daysaweekGB)
        parentpnl.Controls.Add(FunctionarraysdemoGB)
        parentpnl.Controls.Add(functionDemonstrationGB)
        parentpnl.Controls.Add(Label6)
        parentpnl.Controls.Add(functionGB)
        parentpnl.Controls.Add(arrayDemonstrationGB)
        parentpnl.Controls.Add(visualArrayGB)
        parentpnl.Controls.Add(arrayTypesGB)
        parentpnl.Controls.Add(ArraysCharGB)
        parentpnl.Controls.Add(ArraysGB)
        parentpnl.Dock = DockStyle.Fill
        parentpnl.Location = New Point(0, 0)
        parentpnl.Margin = New Padding(4, 4, 4, 4)
        parentpnl.Name = "parentpnl"
        parentpnl.Size = New Size(1031, 12500)
        parentpnl.TabIndex = 0
        ' 
        ' daysaweekGB
        ' 
        daysaweekGB.Controls.Add(daysSubmitbtn)
        daysaweekGB.Controls.Add(daystxt)
        daysaweekGB.Controls.Add(daysreturnlbl)
        daysaweekGB.Controls.Add(Label10)
        daysaweekGB.Controls.Add(dayslbl)
        daysaweekGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        daysaweekGB.ForeColor = SystemColors.Control
        daysaweekGB.Location = New Point(200, 2576)
        daysaweekGB.Margin = New Padding(4, 4, 4, 4)
        daysaweekGB.Name = "daysaweekGB"
        daysaweekGB.Padding = New Padding(4, 4, 4, 4)
        daysaweekGB.RightToLeft = RightToLeft.No
        daysaweekGB.Size = New Size(561, 234)
        daysaweekGB.TabIndex = 0
        daysaweekGB.TabStop = False
        daysaweekGB.Text = "7 Days a week"
        ' 
        ' daysSubmitbtn
        ' 
        daysSubmitbtn.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        daysSubmitbtn.ForeColor = SystemColors.ActiveCaptionText
        daysSubmitbtn.Location = New Point(224, 119)
        daysSubmitbtn.Margin = New Padding(4, 4, 4, 4)
        daysSubmitbtn.Name = "daysSubmitbtn"
        daysSubmitbtn.Size = New Size(98, 36)
        daysSubmitbtn.TabIndex = 3
        daysSubmitbtn.Text = "Submit"
        daysSubmitbtn.UseVisualStyleBackColor = True
        ' 
        ' daystxt
        ' 
        daystxt.Location = New Point(209, 75)
        daystxt.Margin = New Padding(4, 4, 4, 4)
        daystxt.Name = "daystxt"
        daystxt.Size = New Size(124, 34)
        daystxt.TabIndex = 2
        ' 
        ' daysreturnlbl
        ' 
        daysreturnlbl.AutoSize = True
        daysreturnlbl.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        daysreturnlbl.Location = New Point(182, 171)
        daysreturnlbl.Margin = New Padding(4, 0, 4, 0)
        daysreturnlbl.Name = "daysreturnlbl"
        daysreturnlbl.Size = New Size(79, 25)
        daysreturnlbl.TabIndex = 1
        daysreturnlbl.Text = "Returns"
        daysreturnlbl.Visible = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(91, 171)
        Label10.Margin = New Padding(4, 0, 4, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(79, 25)
        Label10.TabIndex = 1
        Label10.Text = "Returns"
        Label10.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' dayslbl
        ' 
        dayslbl.AutoSize = True
        dayslbl.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dayslbl.Location = New Point(155, 46)
        dayslbl.Margin = New Padding(4, 0, 4, 0)
        dayslbl.Name = "dayslbl"
        dayslbl.Size = New Size(232, 25)
        dayslbl.TabIndex = 1
        dayslbl.Text = "Enter a number from 1 - 7"
        dayslbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' FunctionarraysdemoGB
        ' 
        FunctionarraysdemoGB.Controls.Add(moreInfo2)
        FunctionarraysdemoGB.Controls.Add(functionarrayspb)
        FunctionarraysdemoGB.Controls.Add(funtionarraysbtn)
        FunctionarraysdemoGB.Controls.Add(functionarraystxt)
        FunctionarraysdemoGB.Controls.Add(functionArraysReturn)
        FunctionarraysdemoGB.Controls.Add(Label7)
        FunctionarraysdemoGB.Controls.Add(Label8)
        FunctionarraysdemoGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        FunctionarraysdemoGB.ForeColor = SystemColors.Control
        FunctionarraysdemoGB.Location = New Point(30, 2306)
        FunctionarraysdemoGB.Margin = New Padding(4, 4, 4, 4)
        FunctionarraysdemoGB.Name = "FunctionarraysdemoGB"
        FunctionarraysdemoGB.Padding = New Padding(4, 4, 4, 4)
        FunctionarraysdemoGB.Size = New Size(892, 234)
        FunctionarraysdemoGB.TabIndex = 0
        FunctionarraysdemoGB.TabStop = False
        FunctionarraysdemoGB.Text = "Function Passing Arrays Demonstration"
        ' 
        ' moreInfo2
        ' 
        moreInfo2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        moreInfo2.AutoSize = True
        moreInfo2.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        moreInfo2.Location = New Point(568, 110)
        moreInfo2.Margin = New Padding(2, 0, 2, 0)
        moreInfo2.Name = "moreInfo2"
        moreInfo2.Size = New Size(147, 20)
        moreInfo2.TabIndex = 6
        moreInfo2.Text = "This is zero based"
        moreInfo2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' functionarrayspb
        ' 
        functionarrayspb.BackgroundImageLayout = ImageLayout.Stretch
        functionarrayspb.Location = New Point(12, 52)
        functionarrayspb.Margin = New Padding(4, 4, 4, 4)
        functionarrayspb.Name = "functionarrayspb"
        functionarrayspb.Size = New Size(878, 24)
        functionarrayspb.TabIndex = 5
        functionarrayspb.TabStop = False
        ' 
        ' funtionarraysbtn
        ' 
        funtionarraysbtn.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        funtionarraysbtn.ForeColor = SystemColors.ActiveCaptionText
        funtionarraysbtn.Location = New Point(456, 102)
        funtionarraysbtn.Margin = New Padding(4, 4, 4, 4)
        funtionarraysbtn.Name = "funtionarraysbtn"
        funtionarraysbtn.Size = New Size(98, 36)
        funtionarraysbtn.TabIndex = 3
        funtionarraysbtn.Text = "Submit"
        funtionarraysbtn.UseVisualStyleBackColor = True
        ' 
        ' functionarraystxt
        ' 
        functionarraystxt.Location = New Point(285, 100)
        functionarraystxt.Margin = New Padding(4, 4, 4, 4)
        functionarraystxt.Name = "functionarraystxt"
        functionarraystxt.Size = New Size(124, 34)
        functionarraystxt.TabIndex = 2
        ' 
        ' functionArraysReturn
        ' 
        functionArraysReturn.AutoSize = True
        functionArraysReturn.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        functionArraysReturn.Location = New Point(141, 140)
        functionArraysReturn.Margin = New Padding(4, 0, 4, 0)
        functionArraysReturn.Name = "functionArraysReturn"
        functionArraysReturn.Size = New Size(79, 25)
        functionArraysReturn.TabIndex = 1
        functionArraysReturn.Text = "Returns"
        functionArraysReturn.Visible = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(50, 140)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(79, 25)
        Label7.TabIndex = 1
        Label7.Text = "Returns"
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(50, 104)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(377, 25)
        Label8.TabIndex = 1
        Label8.Text = "Function GetIndexName(                            )"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' functionDemonstrationGB
        ' 
        functionDemonstrationGB.Controls.Add(functionbtn)
        functionDemonstrationGB.Controls.Add(functiontxt2)
        functionDemonstrationGB.Controls.Add(functiontxt1)
        functionDemonstrationGB.Controls.Add(returnslbl)
        functionDemonstrationGB.Controls.Add(functionreturnslbl)
        functionDemonstrationGB.Controls.Add(demofunction1)
        functionDemonstrationGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        functionDemonstrationGB.ForeColor = SystemColors.Control
        functionDemonstrationGB.Location = New Point(30, 2148)
        functionDemonstrationGB.Margin = New Padding(4, 4, 4, 4)
        functionDemonstrationGB.Name = "functionDemonstrationGB"
        functionDemonstrationGB.Padding = New Padding(4, 4, 4, 4)
        functionDemonstrationGB.Size = New Size(892, 151)
        functionDemonstrationGB.TabIndex = 0
        functionDemonstrationGB.TabStop = False
        functionDemonstrationGB.Text = "Function Demonstration"
        ' 
        ' functionbtn
        ' 
        functionbtn.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        functionbtn.ForeColor = SystemColors.ActiveCaptionText
        functionbtn.Location = New Point(569, 46)
        functionbtn.Margin = New Padding(4, 4, 4, 4)
        functionbtn.Name = "functionbtn"
        functionbtn.Size = New Size(98, 36)
        functionbtn.TabIndex = 3
        functionbtn.Text = "Submit"
        functionbtn.UseVisualStyleBackColor = True
        ' 
        ' functiontxt2
        ' 
        functiontxt2.Location = New Point(418, 44)
        functiontxt2.Margin = New Padding(4, 4, 4, 4)
        functiontxt2.Name = "functiontxt2"
        functiontxt2.Size = New Size(124, 34)
        functiontxt2.TabIndex = 2
        ' 
        ' functiontxt1
        ' 
        functiontxt1.Location = New Point(276, 44)
        functiontxt1.Margin = New Padding(4, 4, 4, 4)
        functiontxt1.Name = "functiontxt1"
        functiontxt1.Size = New Size(124, 34)
        functiontxt1.TabIndex = 2
        ' 
        ' returnslbl
        ' 
        returnslbl.AutoSize = True
        returnslbl.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        returnslbl.Location = New Point(179, 88)
        returnslbl.Margin = New Padding(4, 0, 4, 0)
        returnslbl.Name = "returnslbl"
        returnslbl.Size = New Size(79, 25)
        returnslbl.TabIndex = 1
        returnslbl.Text = "Returns"
        returnslbl.TextAlign = ContentAlignment.MiddleCenter
        returnslbl.Visible = False
        ' 
        ' functionreturnslbl
        ' 
        functionreturnslbl.AutoSize = True
        functionreturnslbl.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        functionreturnslbl.Location = New Point(50, 88)
        functionreturnslbl.Margin = New Padding(4, 0, 4, 0)
        functionreturnslbl.Name = "functionreturnslbl"
        functionreturnslbl.Size = New Size(79, 25)
        functionreturnslbl.TabIndex = 1
        functionreturnslbl.Text = "Returns"
        functionreturnslbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' demofunction1
        ' 
        demofunction1.AutoSize = True
        demofunction1.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        demofunction1.Location = New Point(50, 51)
        demofunction1.Margin = New Padding(4, 0, 4, 0)
        demofunction1.Name = "demofunction1"
        demofunction1.Size = New Size(510, 25)
        demofunction1.TabIndex = 1
        demofunction1.Text = "strCustomer = fullName(                            ,                           )"
        demofunction1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(442, 2929)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 25)
        Label6.TabIndex = 1
        Label6.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' functionGB
        ' 
        functionGB.Controls.Add(functionPB)
        functionGB.Controls.Add(functionExplainationlbl)
        functionGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        functionGB.ForeColor = SystemColors.Control
        functionGB.Location = New Point(30, 1870)
        functionGB.Margin = New Padding(4, 4, 4, 4)
        functionGB.Name = "functionGB"
        functionGB.Padding = New Padding(4, 4, 4, 4)
        functionGB.Size = New Size(892, 258)
        functionGB.TabIndex = 0
        functionGB.TabStop = False
        functionGB.Text = "Function"
        ' 
        ' functionPB
        ' 
        functionPB.BackgroundImageLayout = ImageLayout.None
        functionPB.Location = New Point(12, 69)
        functionPB.Margin = New Padding(4, 4, 4, 4)
        functionPB.Name = "functionPB"
        functionPB.Size = New Size(761, 75)
        functionPB.TabIndex = 5
        functionPB.TabStop = False
        ' 
        ' functionExplainationlbl
        ' 
        functionExplainationlbl.AutoSize = True
        functionExplainationlbl.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        functionExplainationlbl.Location = New Point(13, 31)
        functionExplainationlbl.Margin = New Padding(4, 0, 4, 0)
        functionExplainationlbl.Name = "functionExplainationlbl"
        functionExplainationlbl.Size = New Size(702, 200)
        functionExplainationlbl.TabIndex = 4
        functionExplainationlbl.Text = "Declaring a Function" & vbCrLf & vbCrLf & vbCrLf & vbCrLf & vbCrLf & "New keyword Function" & vbCrLf & "- Also new is As DataType which states the data type of the value to be returned" & vbCrLf & "- Return value is specified in a Return expression"
        functionExplainationlbl.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' arrayDemonstrationGB
        ' 
        arrayDemonstrationGB.Controls.Add(weeksbtn)
        arrayDemonstrationGB.Controls.Add(weekstxt)
        arrayDemonstrationGB.Controls.Add(index7)
        arrayDemonstrationGB.Controls.Add(index6)
        arrayDemonstrationGB.Controls.Add(index5)
        arrayDemonstrationGB.Controls.Add(index4)
        arrayDemonstrationGB.Controls.Add(index3)
        arrayDemonstrationGB.Controls.Add(index2)
        arrayDemonstrationGB.Controls.Add(index1)
        arrayDemonstrationGB.Controls.Add(indexlbl)
        arrayDemonstrationGB.Controls.Add(answerweekslbl)
        arrayDemonstrationGB.Controls.Add(moreInfolbl)
        arrayDemonstrationGB.Controls.Add(enterAnumlbl)
        arrayDemonstrationGB.Controls.Add(examplearray)
        arrayDemonstrationGB.Controls.Add(WeeksTBL)
        arrayDemonstrationGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        arrayDemonstrationGB.ForeColor = SystemColors.Control
        arrayDemonstrationGB.Location = New Point(30, 1490)
        arrayDemonstrationGB.Margin = New Padding(4, 4, 4, 4)
        arrayDemonstrationGB.Name = "arrayDemonstrationGB"
        arrayDemonstrationGB.Padding = New Padding(4, 4, 4, 4)
        arrayDemonstrationGB.Size = New Size(892, 350)
        arrayDemonstrationGB.TabIndex = 0
        arrayDemonstrationGB.TabStop = False
        arrayDemonstrationGB.Text = "Demonstration"
        ' 
        ' weeksbtn
        ' 
        weeksbtn.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        weeksbtn.ForeColor = SystemColors.ActiveCaptionText
        weeksbtn.Location = New Point(418, 194)
        weeksbtn.Margin = New Padding(2)
        weeksbtn.Name = "weeksbtn"
        weeksbtn.Size = New Size(86, 34)
        weeksbtn.TabIndex = 3
        weeksbtn.Text = "Submit"
        weeksbtn.UseVisualStyleBackColor = True
        ' 
        ' weekstxt
        ' 
        weekstxt.Location = New Point(230, 194)
        weekstxt.Margin = New Padding(2)
        weekstxt.Name = "weekstxt"
        weekstxt.Size = New Size(159, 34)
        weekstxt.TabIndex = 2
        ' 
        ' index7
        ' 
        index7.AutoSize = True
        index7.Location = New Point(792, 128)
        index7.Margin = New Padding(2, 0, 2, 0)
        index7.Name = "index7"
        index7.Size = New Size(27, 29)
        index7.TabIndex = 1
        index7.Text = "6"
        ' 
        ' index6
        ' 
        index6.AutoSize = True
        index6.Location = New Point(674, 128)
        index6.Margin = New Padding(2, 0, 2, 0)
        index6.Name = "index6"
        index6.Size = New Size(27, 29)
        index6.TabIndex = 1
        index6.Text = "5"
        ' 
        ' index5
        ' 
        index5.AutoSize = True
        index5.Location = New Point(552, 128)
        index5.Margin = New Padding(2, 0, 2, 0)
        index5.Name = "index5"
        index5.Size = New Size(27, 29)
        index5.TabIndex = 1
        index5.Text = "4"
        ' 
        ' index4
        ' 
        index4.AutoSize = True
        index4.Location = New Point(435, 128)
        index4.Margin = New Padding(2, 0, 2, 0)
        index4.Name = "index4"
        index4.Size = New Size(27, 29)
        index4.TabIndex = 1
        index4.Text = "3"
        ' 
        ' index3
        ' 
        index3.AutoSize = True
        index3.Location = New Point(314, 128)
        index3.Margin = New Padding(2, 0, 2, 0)
        index3.Name = "index3"
        index3.Size = New Size(27, 29)
        index3.TabIndex = 1
        index3.Text = "2"
        ' 
        ' index2
        ' 
        index2.AutoSize = True
        index2.Location = New Point(198, 128)
        index2.Margin = New Padding(2, 0, 2, 0)
        index2.Name = "index2"
        index2.Size = New Size(27, 29)
        index2.TabIndex = 1
        index2.Text = "1"
        ' 
        ' index1
        ' 
        index1.AutoSize = True
        index1.Location = New Point(78, 128)
        index1.Margin = New Padding(2, 0, 2, 0)
        index1.Name = "index1"
        index1.Size = New Size(27, 29)
        index1.TabIndex = 1
        index1.Text = "0"
        ' 
        ' indexlbl
        ' 
        indexlbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        indexlbl.AutoSize = True
        indexlbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        indexlbl.Location = New Point(22, 135)
        indexlbl.Margin = New Padding(2, 0, 2, 0)
        indexlbl.Name = "indexlbl"
        indexlbl.Size = New Size(48, 20)
        indexlbl.TabIndex = 0
        indexlbl.Text = "Index"
        indexlbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' answerweekslbl
        ' 
        answerweekslbl.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        answerweekslbl.AutoSize = True
        answerweekslbl.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        answerweekslbl.Location = New Point(225, 258)
        answerweekslbl.Margin = New Padding(2, 0, 2, 0)
        answerweekslbl.Name = "answerweekslbl"
        answerweekslbl.Size = New Size(83, 29)
        answerweekslbl.TabIndex = 0
        answerweekslbl.Text = "WEEK"
        answerweekslbl.TextAlign = ContentAlignment.MiddleCenter
        answerweekslbl.Visible = False
        ' 
        ' moreInfolbl
        ' 
        moreInfolbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        moreInfolbl.AutoSize = True
        moreInfolbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        moreInfolbl.Location = New Point(589, 258)
        moreInfolbl.Margin = New Padding(2, 0, 2, 0)
        moreInfolbl.Name = "moreInfolbl"
        moreInfolbl.Size = New Size(226, 20)
        moreInfolbl.TabIndex = 0
        moreInfolbl.Text = "Check src code for more info"
        moreInfolbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' enterAnumlbl
        ' 
        enterAnumlbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        enterAnumlbl.AutoSize = True
        enterAnumlbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        enterAnumlbl.Location = New Point(60, 194)
        enterAnumlbl.Margin = New Padding(2, 0, 2, 0)
        enterAnumlbl.Name = "enterAnumlbl"
        enterAnumlbl.Size = New Size(124, 20)
        enterAnumlbl.TabIndex = 0
        enterAnumlbl.Text = "Enter a number"
        enterAnumlbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' examplearray
        ' 
        examplearray.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        examplearray.AutoSize = True
        examplearray.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        examplearray.Location = New Point(22, 46)
        examplearray.Margin = New Padding(2, 0, 2, 0)
        examplearray.Name = "examplearray"
        examplearray.Size = New Size(118, 20)
        examplearray.TabIndex = 0
        examplearray.Text = "Example Array"
        examplearray.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' WeeksTBL
        ' 
        WeeksTBL.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        WeeksTBL.ColumnCount = 7
        WeeksTBL.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28571F))
        WeeksTBL.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28571F))
        WeeksTBL.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28571F))
        WeeksTBL.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28571F))
        WeeksTBL.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28571F))
        WeeksTBL.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28571F))
        WeeksTBL.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28571F))
        WeeksTBL.Controls.Add(mondaylbl, 0, 0)
        WeeksTBL.Controls.Add(tuesdaylbl, 1, 0)
        WeeksTBL.Controls.Add(wensdaylbl, 2, 0)
        WeeksTBL.Controls.Add(thursdaylbl, 3, 0)
        WeeksTBL.Controls.Add(fridaylbl, 4, 0)
        WeeksTBL.Controls.Add(saturdaylbl, 5, 0)
        WeeksTBL.Controls.Add(sundaylbl, 6, 0)
        WeeksTBL.Location = New Point(28, 69)
        WeeksTBL.Margin = New Padding(2)
        WeeksTBL.Name = "WeeksTBL"
        WeeksTBL.RowCount = 1
        WeeksTBL.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        WeeksTBL.Size = New Size(834, 56)
        WeeksTBL.TabIndex = 0
        ' 
        ' mondaylbl
        ' 
        mondaylbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        mondaylbl.AutoSize = True
        mondaylbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        mondaylbl.Location = New Point(26, 1)
        mondaylbl.Margin = New Padding(2, 0, 2, 0)
        mondaylbl.Name = "mondaylbl"
        mondaylbl.Size = New Size(67, 54)
        mondaylbl.TabIndex = 0
        mondaylbl.Text = "Monday"
        mondaylbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' tuesdaylbl
        ' 
        tuesdaylbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        tuesdaylbl.AutoSize = True
        tuesdaylbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tuesdaylbl.Location = New Point(143, 1)
        tuesdaylbl.Margin = New Padding(2, 0, 2, 0)
        tuesdaylbl.Name = "tuesdaylbl"
        tuesdaylbl.Size = New Size(72, 54)
        tuesdaylbl.TabIndex = 0
        tuesdaylbl.Text = "Tuesday"
        tuesdaylbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' wensdaylbl
        ' 
        wensdaylbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        wensdaylbl.AutoSize = True
        wensdaylbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        wensdaylbl.Location = New Point(250, 1)
        wensdaylbl.Margin = New Padding(2, 0, 2, 0)
        wensdaylbl.Name = "wensdaylbl"
        wensdaylbl.Size = New Size(96, 54)
        wensdaylbl.TabIndex = 0
        wensdaylbl.Text = "Wednesday"
        wensdaylbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' thursdaylbl
        ' 
        thursdaylbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        thursdaylbl.AutoSize = True
        thursdaylbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        thursdaylbl.Location = New Point(378, 1)
        thursdaylbl.Margin = New Padding(2, 0, 2, 0)
        thursdaylbl.Name = "thursdaylbl"
        thursdaylbl.Size = New Size(78, 54)
        thursdaylbl.TabIndex = 0
        thursdaylbl.Text = "Thursday"
        thursdaylbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' fridaylbl
        ' 
        fridaylbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        fridaylbl.AutoSize = True
        fridaylbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        fridaylbl.Location = New Point(508, 1)
        fridaylbl.Margin = New Padding(2, 0, 2, 0)
        fridaylbl.Name = "fridaylbl"
        fridaylbl.Size = New Size(55, 54)
        fridaylbl.TabIndex = 0
        fridaylbl.Text = "Friday"
        fridaylbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' saturdaylbl
        ' 
        saturdaylbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        saturdaylbl.AutoSize = True
        saturdaylbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        saturdaylbl.Location = New Point(617, 1)
        saturdaylbl.Margin = New Padding(2, 0, 2, 0)
        saturdaylbl.Name = "saturdaylbl"
        saturdaylbl.Size = New Size(75, 54)
        saturdaylbl.TabIndex = 0
        saturdaylbl.Text = "Saturday"
        saturdaylbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' sundaylbl
        ' 
        sundaylbl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        sundaylbl.AutoSize = True
        sundaylbl.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        sundaylbl.Location = New Point(742, 1)
        sundaylbl.Margin = New Padding(2, 0, 2, 0)
        sundaylbl.Name = "sundaylbl"
        sundaylbl.Size = New Size(64, 54)
        sundaylbl.TabIndex = 0
        sundaylbl.Text = "Sunday"
        sundaylbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' visualArrayGB
        ' 
        visualArrayGB.Controls.Add(PictureBox1)
        visualArrayGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        visualArrayGB.ForeColor = SystemColors.Control
        visualArrayGB.Location = New Point(30, 628)
        visualArrayGB.Margin = New Padding(4, 4, 4, 4)
        visualArrayGB.Name = "visualArrayGB"
        visualArrayGB.Padding = New Padding(4, 4, 4, 4)
        visualArrayGB.Size = New Size(892, 284)
        visualArrayGB.TabIndex = 0
        visualArrayGB.TabStop = False
        visualArrayGB.Text = "All you need to know visual"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.Zoom
        PictureBox1.Location = New Point(44, 26)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(789, 254)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' arrayTypesGB
        ' 
        arrayTypesGB.Controls.Add(PictureBox2)
        arrayTypesGB.Controls.Add(array2dPB)
        arrayTypesGB.Controls.Add(Label3)
        arrayTypesGB.Controls.Add(arrayTypeslbl1)
        arrayTypesGB.Controls.Add(Label4)
        arrayTypesGB.Controls.Add(Label1)
        arrayTypesGB.Controls.Add(Label5)
        arrayTypesGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        arrayTypesGB.ForeColor = SystemColors.Control
        arrayTypesGB.Location = New Point(30, 932)
        arrayTypesGB.Margin = New Padding(4, 4, 4, 4)
        arrayTypesGB.Name = "arrayTypesGB"
        arrayTypesGB.Padding = New Padding(4, 4, 4, 4)
        arrayTypesGB.Size = New Size(892, 550)
        arrayTypesGB.TabIndex = 0
        arrayTypesGB.TabStop = False
        arrayTypesGB.Text = "Array Types"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImageLayout = ImageLayout.Zoom
        PictureBox2.Location = New Point(418, 274)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(402, 179)
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' array2dPB
        ' 
        array2dPB.BackgroundImageLayout = ImageLayout.Zoom
        array2dPB.Location = New Point(418, 121)
        array2dPB.Margin = New Padding(2)
        array2dPB.Name = "array2dPB"
        array2dPB.Size = New Size(402, 140)
        array2dPB.TabIndex = 1
        array2dPB.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(59, 70)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(626, 25)
        Label3.TabIndex = 0
        Label3.Text = "The example above is considered a normal array. More of a 1d of sorts."
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' arrayTypeslbl1
        ' 
        arrayTypeslbl1.AutoSize = True
        arrayTypeslbl1.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        arrayTypeslbl1.Location = New Point(22, 31)
        arrayTypeslbl1.Margin = New Padding(4, 0, 4, 0)
        arrayTypeslbl1.Name = "arrayTypeslbl1"
        arrayTypeslbl1.Size = New Size(308, 25)
        arrayTypeslbl1.TabIndex = 0
        arrayTypeslbl1.Text = "There are multiple types of Arrays."
        arrayTypeslbl1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(59, 470)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(335, 25)
        Label4.TabIndex = 0
        Label4.Text = "Typically all arrays function the same."
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(59, 274)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(282, 25)
        Label1.TabIndex = 0
        Label1.Text = "There are 3 dimentional arrays:"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(59, 121)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(282, 25)
        Label5.TabIndex = 0
        Label5.Text = "There are 2 dimentional arrays:"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ArraysCharGB
        ' 
        ArraysCharGB.Controls.Add(Label2)
        ArraysCharGB.Controls.Add(idklbl)
        ArraysCharGB.Controls.Add(ArraysCharlb)
        ArraysCharGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ArraysCharGB.ForeColor = SystemColors.Control
        ArraysCharGB.Location = New Point(30, 326)
        ArraysCharGB.Margin = New Padding(4, 4, 4, 4)
        ArraysCharGB.Name = "ArraysCharGB"
        ArraysCharGB.Padding = New Padding(4, 4, 4, 4)
        ArraysCharGB.Size = New Size(892, 284)
        ArraysCharGB.TabIndex = 0
        ArraysCharGB.TabStop = False
        ArraysCharGB.Text = "Arrays Characteristics"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(209, 81)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(393, 75)
        Label2.TabIndex = 0
        Label2.Text = "For example, the days of the week might be:" & vbCrLf & "A set of 7 string variables" & vbCrLf & "With a maximum length of 9 characters" & vbCrLf
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' idklbl
        ' 
        idklbl.AutoSize = True
        idklbl.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        idklbl.Location = New Point(22, 31)
        idklbl.Margin = New Padding(4, 0, 4, 0)
        idklbl.Name = "idklbl"
        idklbl.Size = New Size(393, 25)
        idklbl.TabIndex = 0
        idklbl.Text = "An array stores multiple values of same type"
        idklbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ArraysCharlb
        ' 
        ArraysCharlb.AutoSize = True
        ArraysCharlb.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ArraysCharlb.Location = New Point(59, 195)
        ArraysCharlb.Margin = New Padding(4, 0, 4, 0)
        ArraysCharlb.Name = "ArraysCharlb"
        ArraysCharlb.Size = New Size(723, 50)
        ArraysCharlb.TabIndex = 0
        ArraysCharlb.Text = "All variables within an array are called elements and must be of the same data type" & vbCrLf & "You access the elements in an array through a subscript"
        ArraysCharlb.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ArraysGB
        ' 
        ArraysGB.Controls.Add(ArraysDesclbl)
        ArraysGB.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ArraysGB.ForeColor = SystemColors.Control
        ArraysGB.Location = New Point(30, 35)
        ArraysGB.Margin = New Padding(4, 4, 4, 4)
        ArraysGB.Name = "ArraysGB"
        ArraysGB.Padding = New Padding(4, 4, 4, 4)
        ArraysGB.Size = New Size(892, 284)
        ArraysGB.TabIndex = 0
        ArraysGB.TabStop = False
        ArraysGB.Text = "Arrays"
        ' 
        ' ArraysDesclbl
        ' 
        ArraysDesclbl.AutoSize = True
        ArraysDesclbl.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ArraysDesclbl.Location = New Point(42, 31)
        ArraysDesclbl.Margin = New Padding(4, 0, 4, 0)
        ArraysDesclbl.Name = "ArraysDesclbl"
        ArraysDesclbl.Size = New Size(719, 225)
        ArraysDesclbl.TabIndex = 0
        ArraysDesclbl.Text = resources.GetString("ArraysDesclbl.Text")
        ' 
        ' Week7
        ' 
        AutoScaleDimensions = New SizeF(120F, 120F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScroll = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = Color.FromArgb(CByte(25), CByte(24), CByte(103))
        Controls.Add(parentpnl)
        Margin = New Padding(4, 4, 4, 4)
        Name = "Week7"
        Size = New Size(1031, 12500)
        parentpnl.ResumeLayout(False)
        parentpnl.PerformLayout()
        daysaweekGB.ResumeLayout(False)
        daysaweekGB.PerformLayout()
        FunctionarraysdemoGB.ResumeLayout(False)
        FunctionarraysdemoGB.PerformLayout()
        CType(functionarrayspb, ComponentModel.ISupportInitialize).EndInit()
        functionDemonstrationGB.ResumeLayout(False)
        functionDemonstrationGB.PerformLayout()
        functionGB.ResumeLayout(False)
        functionGB.PerformLayout()
        CType(functionPB, ComponentModel.ISupportInitialize).EndInit()
        arrayDemonstrationGB.ResumeLayout(False)
        arrayDemonstrationGB.PerformLayout()
        WeeksTBL.ResumeLayout(False)
        WeeksTBL.PerformLayout()
        visualArrayGB.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        arrayTypesGB.ResumeLayout(False)
        arrayTypesGB.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(array2dPB, ComponentModel.ISupportInitialize).EndInit()
        ArraysCharGB.ResumeLayout(False)
        ArraysCharGB.PerformLayout()
        ArraysGB.ResumeLayout(False)
        ArraysGB.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents parentpnl As Panel
    Friend WithEvents ArraysGB As GroupBox
    Friend WithEvents ArraysDesclbl As Label
    Friend WithEvents ArraysCharGB As GroupBox
    Friend WithEvents ArraysCharlb As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents idklbl As Label
    Friend WithEvents visualArrayGB As GroupBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents arrayTypesGB As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents arrayTypeslbl1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents array2dPB As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents arrayDemonstrationGB As GroupBox
    Friend WithEvents WeeksTBL As TableLayoutPanel
    Friend WithEvents mondaylbl As Label
    Friend WithEvents tuesdaylbl As Label
    Friend WithEvents wensdaylbl As Label
    Friend WithEvents thursdaylbl As Label
    Friend WithEvents fridaylbl As Label
    Friend WithEvents saturdaylbl As Label
    Friend WithEvents sundaylbl As Label
    Friend WithEvents weeksbtn As Button
    Friend WithEvents weekstxt As TextBox
    Friend WithEvents index7 As Label
    Friend WithEvents index6 As Label
    Friend WithEvents index5 As Label
    Friend WithEvents index4 As Label
    Friend WithEvents index3 As Label
    Friend WithEvents index2 As Label
    Friend WithEvents index1 As Label
    Friend WithEvents indexlbl As Label
    Friend WithEvents enterAnumlbl As Label
    Friend WithEvents examplearray As Label
    Friend WithEvents answerweekslbl As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents functionGB As GroupBox
    Friend WithEvents functionExplainationlbl As Label
    Friend WithEvents functionPB As PictureBox
    Friend WithEvents functionDemonstrationGB As GroupBox
    Friend WithEvents demofunction1 As Label
    Friend WithEvents moreInfolbl As Label
    Friend WithEvents functiontxt2 As TextBox
    Friend WithEvents functiontxt1 As TextBox
    Friend WithEvents returnslbl As Label
    Friend WithEvents functionreturnslbl As Label
    Friend WithEvents functionbtn As Button
    Friend WithEvents FunctionarraysdemoGB As GroupBox
    Friend WithEvents funtionarraysbtn As Button
    Friend WithEvents functionarraystxt As TextBox
    Friend WithEvents functionArraysReturn As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents functionarrayspb As PictureBox
    Friend WithEvents moreInfo2 As Label
    Friend WithEvents daysaweekGB As GroupBox
    Friend WithEvents daysSubmitbtn As Button
    Friend WithEvents daystxt As TextBox
    Friend WithEvents daysreturnlbl As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents dayslbl As Label
    Friend WithEvents Label6 As Label
End Class
