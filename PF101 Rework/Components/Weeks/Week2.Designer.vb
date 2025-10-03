<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week2))
        Panel1 = New Panel()
        ImgNext = New Button()
        ImgBack = New Button()
        PPTPanel = New Panel()
        WeekPicture = New PictureBox()
        Label1 = New Label()
        Panel2 = New Panel()
        DogRB = New RadioButton()
        CatRB = New RadioButton()
        AnimalRB = New RadioButton()
        RunInheritance = New Button()
        SpeakBtn = New Button()
        OutputTxt = New RichTextBox()
        BankText = New RichTextBox()
        Label4 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Panel3 = New Panel()
        Label5 = New Label()
        RichTextBox2 = New RichTextBox()
        Panel4 = New Panel()
        Label10 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Panel1.SuspendLayout()
        PPTPanel.SuspendLayout()
        CType(WeekPicture, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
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
        WeekPicture.Image = My.Resources.Resources.Week_2_Slide1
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
        Panel2.Controls.Add(DogRB)
        Panel2.Controls.Add(CatRB)
        Panel2.Controls.Add(AnimalRB)
        Panel2.Controls.Add(RunInheritance)
        Panel2.Controls.Add(SpeakBtn)
        Panel2.Controls.Add(OutputTxt)
        Panel2.Controls.Add(BankText)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label11)
        Panel2.Controls.Add(Label12)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label2)
        Panel2.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel2, "Panel2")
        Panel2.Name = "Panel2"
        ' 
        ' DogRB
        ' 
        resources.ApplyResources(DogRB, "DogRB")
        DogRB.ForeColor = Color.White
        DogRB.Name = "DogRB"
        DogRB.TabStop = True
        DogRB.UseVisualStyleBackColor = True
        ' 
        ' CatRB
        ' 
        resources.ApplyResources(CatRB, "CatRB")
        CatRB.ForeColor = Color.White
        CatRB.Name = "CatRB"
        CatRB.TabStop = True
        CatRB.UseVisualStyleBackColor = True
        ' 
        ' AnimalRB
        ' 
        resources.ApplyResources(AnimalRB, "AnimalRB")
        AnimalRB.ForeColor = Color.White
        AnimalRB.Name = "AnimalRB"
        AnimalRB.TabStop = True
        AnimalRB.UseVisualStyleBackColor = True
        ' 
        ' RunInheritance
        ' 
        RunInheritance.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        RunInheritance.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(RunInheritance, "RunInheritance")
        RunInheritance.ForeColor = Color.White
        RunInheritance.Name = "RunInheritance"
        RunInheritance.UseVisualStyleBackColor = False
        ' 
        ' SpeakBtn
        ' 
        SpeakBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        SpeakBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(SpeakBtn, "SpeakBtn")
        SpeakBtn.ForeColor = Color.White
        SpeakBtn.Name = "SpeakBtn"
        SpeakBtn.UseVisualStyleBackColor = False
        ' 
        ' OutputTxt
        ' 
        OutputTxt.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        OutputTxt.BorderStyle = BorderStyle.None
        OutputTxt.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(OutputTxt, "OutputTxt")
        OutputTxt.Name = "OutputTxt"
        OutputTxt.ReadOnly = True
        ' 
        ' BankText
        ' 
        BankText.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        BankText.BorderStyle = BorderStyle.None
        BankText.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        resources.ApplyResources(BankText, "BankText")
        BankText.Name = "BankText"
        ' 
        ' Label4
        ' 
        resources.ApplyResources(Label4, "Label4")
        Label4.ForeColor = Color.White
        Label4.Name = "Label4"
        ' 
        ' Label11
        ' 
        resources.ApplyResources(Label11, "Label11")
        Label11.ForeColor = Color.White
        Label11.Name = "Label11"
        ' 
        ' Label12
        ' 
        resources.ApplyResources(Label12, "Label12")
        Label12.ForeColor = Color.White
        Label12.Name = "Label12"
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
        Panel4.Controls.Add(Label10)
        Panel4.Controls.Add(Label8)
        Panel4.Controls.Add(Label9)
        Panel4.Controls.Add(Label7)
        Panel4.Controls.Add(Label6)
        Panel4.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel4, "Panel4")
        Panel4.Name = "Panel4"
        ' 
        ' Label10
        ' 
        resources.ApplyResources(Label10, "Label10")
        Label10.ForeColor = Color.White
        Label10.Name = "Label10"
        ' 
        ' Label8
        ' 
        resources.ApplyResources(Label8, "Label8")
        Label8.ForeColor = Color.White
        Label8.Name = "Label8"
        ' 
        ' Label9
        ' 
        resources.ApplyResources(Label9, "Label9")
        Label9.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label9.Name = "Label9"
        ' 
        ' Label7
        ' 
        resources.ApplyResources(Label7, "Label7")
        Label7.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label7.Name = "Label7"
        ' 
        ' Label6
        ' 
        resources.ApplyResources(Label6, "Label6")
        Label6.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label6.Name = "Label6"
        ' 
        ' Week2
        ' 
        resources.ApplyResources(Me, "$this")
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(Panel2)
        Controls.Add(Panel3)
        Controls.Add(Panel4)
        Controls.Add(Panel1)
        Name = "Week2"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PPTPanel.ResumeLayout(False)
        CType(WeekPicture, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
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
    Friend WithEvents SpeakBtn As Button
    Friend WithEvents BankText As RichTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents WeekPicture As PictureBox
    Friend WithEvents OutputTxt As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents DogRB As RadioButton
    Friend WithEvents CatRB As RadioButton
    Friend WithEvents AnimalRB As RadioButton
    Friend WithEvents RunInheritance As Button
    Friend WithEvents Label12 As Label

End Class
