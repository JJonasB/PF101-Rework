<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class WeekRef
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WeekRef))
        Panel1 = New Panel()
        ImgNext = New Button()
        ImgBack = New Button()
        PPTPanel = New Panel()
        WeekPicture = New PictureBox()
        Label1 = New Label()
        Panel2 = New Panel()
        FunctionBtn = New Button()
        WeeksTBL = New TableLayoutPanel()
        mondaylbl = New Label()
        tuesdaylbl = New Label()
        wensdaylbl = New Label()
        thursdaylbl = New Label()
        fridaylbl = New Label()
        saturdaylbl = New Label()
        sundaylbl = New Label()
        ArraysToDaysBtn = New Button()
        FunctionOutput = New RichTextBox()
        ArraysToDaysOutput = New RichTextBox()
        FunctionInput2 = New RichTextBox()
        FunctionInput1 = New RichTextBox()
        ArraysToDaysInput = New RichTextBox()
        Label7 = New Label()
        Label4 = New Label()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Panel3 = New Panel()
        Label5 = New Label()
        RichTextBox2 = New RichTextBox()
        Panel4 = New Panel()
        Label8 = New Label()
        Label6 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label16 = New Label()
        Panel1.SuspendLayout()
        PPTPanel.SuspendLayout()
        CType(WeekPicture, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        WeeksTBL.SuspendLayout()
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
        WeekPicture.Image = My.Resources.Resources.Week_7_Slide1
        WeekPicture.Name = "WeekPicture"
        WeekPicture.TabStop = False
        ' 
        ' Label1
        ' 
        resources.ApplyResources(Label1, "Label1")
        Label1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label1.Name = "Label1"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel2.Controls.Add(FunctionBtn)
        Panel2.Controls.Add(WeeksTBL)
        Panel2.Controls.Add(ArraysToDaysBtn)
        Panel2.Controls.Add(FunctionOutput)
        Panel2.Controls.Add(ArraysToDaysOutput)
        Panel2.Controls.Add(FunctionInput2)
        Panel2.Controls.Add(FunctionInput1)
        Panel2.Controls.Add(ArraysToDaysInput)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(Label13)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label12)
        Panel2.Controls.Add(Label11)
        Panel2.Controls.Add(Label10)
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label2)
        Panel2.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel2, "Panel2")
        Panel2.Name = "Panel2"
        ' 
        ' FunctionBtn
        ' 
        FunctionBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        FunctionBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(FunctionBtn, "FunctionBtn")
        FunctionBtn.ForeColor = Color.White
        FunctionBtn.Name = "FunctionBtn"
        FunctionBtn.UseVisualStyleBackColor = False
        ' 
        ' WeeksTBL
        ' 
        resources.ApplyResources(WeeksTBL, "WeeksTBL")
        WeeksTBL.Controls.Add(mondaylbl, 0, 0)
        WeeksTBL.Controls.Add(tuesdaylbl, 1, 0)
        WeeksTBL.Controls.Add(wensdaylbl, 2, 0)
        WeeksTBL.Controls.Add(thursdaylbl, 3, 0)
        WeeksTBL.Controls.Add(fridaylbl, 4, 0)
        WeeksTBL.Controls.Add(saturdaylbl, 5, 0)
        WeeksTBL.Controls.Add(sundaylbl, 6, 0)
        WeeksTBL.Name = "WeeksTBL"
        ' 
        ' mondaylbl
        ' 
        resources.ApplyResources(mondaylbl, "mondaylbl")
        mondaylbl.ForeColor = Color.White
        mondaylbl.Name = "mondaylbl"
        ' 
        ' tuesdaylbl
        ' 
        resources.ApplyResources(tuesdaylbl, "tuesdaylbl")
        tuesdaylbl.ForeColor = Color.White
        tuesdaylbl.Name = "tuesdaylbl"
        ' 
        ' wensdaylbl
        ' 
        resources.ApplyResources(wensdaylbl, "wensdaylbl")
        wensdaylbl.ForeColor = Color.White
        wensdaylbl.Name = "wensdaylbl"
        ' 
        ' thursdaylbl
        ' 
        resources.ApplyResources(thursdaylbl, "thursdaylbl")
        thursdaylbl.ForeColor = Color.White
        thursdaylbl.Name = "thursdaylbl"
        ' 
        ' fridaylbl
        ' 
        resources.ApplyResources(fridaylbl, "fridaylbl")
        fridaylbl.ForeColor = Color.White
        fridaylbl.Name = "fridaylbl"
        ' 
        ' saturdaylbl
        ' 
        resources.ApplyResources(saturdaylbl, "saturdaylbl")
        saturdaylbl.ForeColor = Color.White
        saturdaylbl.Name = "saturdaylbl"
        ' 
        ' sundaylbl
        ' 
        resources.ApplyResources(sundaylbl, "sundaylbl")
        sundaylbl.ForeColor = Color.White
        sundaylbl.Name = "sundaylbl"
        ' 
        ' ArraysToDaysBtn
        ' 
        ArraysToDaysBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        ArraysToDaysBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(ArraysToDaysBtn, "ArraysToDaysBtn")
        ArraysToDaysBtn.ForeColor = Color.White
        ArraysToDaysBtn.Name = "ArraysToDaysBtn"
        ArraysToDaysBtn.UseVisualStyleBackColor = False
        ' 
        ' FunctionOutput
        ' 
        FunctionOutput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        FunctionOutput.BorderStyle = BorderStyle.None
        FunctionOutput.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(FunctionOutput, "FunctionOutput")
        FunctionOutput.Name = "FunctionOutput"
        FunctionOutput.ReadOnly = True
        ' 
        ' ArraysToDaysOutput
        ' 
        ArraysToDaysOutput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        ArraysToDaysOutput.BorderStyle = BorderStyle.None
        ArraysToDaysOutput.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(ArraysToDaysOutput, "ArraysToDaysOutput")
        ArraysToDaysOutput.Name = "ArraysToDaysOutput"
        ArraysToDaysOutput.ReadOnly = True
        ' 
        ' FunctionInput2
        ' 
        FunctionInput2.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        FunctionInput2.BorderStyle = BorderStyle.None
        FunctionInput2.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(FunctionInput2, "FunctionInput2")
        FunctionInput2.Name = "FunctionInput2"
        ' 
        ' FunctionInput1
        ' 
        FunctionInput1.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        FunctionInput1.BorderStyle = BorderStyle.None
        FunctionInput1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(FunctionInput1, "FunctionInput1")
        FunctionInput1.Name = "FunctionInput1"
        ' 
        ' ArraysToDaysInput
        ' 
        ArraysToDaysInput.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        ArraysToDaysInput.BorderStyle = BorderStyle.None
        ArraysToDaysInput.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(ArraysToDaysInput, "ArraysToDaysInput")
        ArraysToDaysInput.Name = "ArraysToDaysInput"
        ' 
        ' Label7
        ' 
        resources.ApplyResources(Label7, "Label7")
        Label7.ForeColor = Color.White
        Label7.Name = "Label7"
        ' 
        ' Label4
        ' 
        resources.ApplyResources(Label4, "Label4")
        Label4.ForeColor = Color.White
        Label4.Name = "Label4"
        ' 
        ' Label12
        ' 
        resources.ApplyResources(Label12, "Label12")
        Label12.ForeColor = Color.White
        Label12.Name = "Label12"
        ' 
        ' Label11
        ' 
        resources.ApplyResources(Label11, "Label11")
        Label11.ForeColor = Color.White
        Label11.Name = "Label11"
        ' 
        ' Label10
        ' 
        resources.ApplyResources(Label10, "Label10")
        Label10.ForeColor = Color.White
        Label10.Name = "Label10"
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
        Panel4.Controls.Add(Label15)
        Panel4.Controls.Add(Label8)
        Panel4.Controls.Add(Label16)
        Panel4.Controls.Add(Label14)
        Panel4.Controls.Add(Label6)
        Panel4.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel4, "Panel4")
        Panel4.Name = "Panel4"
        ' 
        ' Label8
        ' 
        resources.ApplyResources(Label8, "Label8")
        Label8.ForeColor = Color.Gainsboro
        Label8.Name = "Label8"
        ' 
        ' Label6
        ' 
        resources.ApplyResources(Label6, "Label6")
        Label6.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label6.Name = "Label6"
        ' 
        ' Label13
        ' 
        resources.ApplyResources(Label13, "Label13")
        Label13.ForeColor = Color.White
        Label13.Name = "Label13"
        ' 
        ' Label14
        ' 
        resources.ApplyResources(Label14, "Label14")
        Label14.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label14.Name = "Label14"
        ' 
        ' Label15
        ' 
        resources.ApplyResources(Label15, "Label15")
        Label15.ForeColor = Color.Gainsboro
        Label15.Name = "Label15"
        ' 
        ' Label16
        ' 
        resources.ApplyResources(Label16, "Label16")
        Label16.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label16.Name = "Label16"
        ' 
        ' WeekRef
        ' 
        resources.ApplyResources(Me, "$this")
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(Panel2)
        Controls.Add(Panel3)
        Controls.Add(Panel4)
        Controls.Add(Panel1)
        Name = "WeekRef"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PPTPanel.ResumeLayout(False)
        CType(WeekPicture, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        WeeksTBL.ResumeLayout(False)
        WeeksTBL.PerformLayout()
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
    Friend WithEvents Panel2 As Panel
    Friend WithEvents ArraysToDaysBtn As Button
    Friend WithEvents ArraysToDaysInput As RichTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents WeekPicture As PictureBox
    Friend WithEvents ArraysToDaysOutput As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents WeeksTBL As TableLayoutPanel
    Friend WithEvents mondaylbl As Label
    Friend WithEvents tuesdaylbl As Label
    Friend WithEvents wensdaylbl As Label
    Friend WithEvents thursdaylbl As Label
    Friend WithEvents fridaylbl As Label
    Friend WithEvents saturdaylbl As Label
    Friend WithEvents sundaylbl As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents FunctionInput2 As RichTextBox
    Friend WithEvents FunctionInput1 As RichTextBox
    Friend WithEvents FunctionBtn As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents FunctionOutput As RichTextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label

End Class
