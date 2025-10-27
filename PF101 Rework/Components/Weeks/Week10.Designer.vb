<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week10
    Inherits System.Windows.Forms.UserControl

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week10))
        Panel1 = New Panel()
        ImgNext = New Button()
        ImgBack = New Button()
        PPTPanel = New Panel()
        WeekPicture = New PictureBox()
        Label1 = New Label()
        Panel2 = New Panel()
        ErrorCombo = New ComboBox()
        TryCatchBtn = New Button()
        ErrorTypeBtn = New Button()
        OutputTxt = New RichTextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Panel3 = New Panel()
        Label5 = New Label()
        RichTextBox2 = New RichTextBox()
        Panel4 = New Panel()
        Label8 = New Label()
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
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(621, 540)
        Panel1.TabIndex = 0
        ' 
        ' ImgNext
        ' 
        ImgNext.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        ImgNext.FlatAppearance.BorderSize = 0
        ImgNext.FlatStyle = FlatStyle.Flat
        ImgNext.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        ImgNext.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ImgNext.Location = New Point(550, 10)
        ImgNext.Name = "ImgNext"
        ImgNext.Size = New Size(60, 30)
        ImgNext.TabIndex = 1
        ImgNext.Text = ">"
        ImgNext.UseVisualStyleBackColor = False
        ' 
        ' ImgBack
        ' 
        ImgBack.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        ImgBack.FlatAppearance.BorderSize = 0
        ImgBack.FlatStyle = FlatStyle.Flat
        ImgBack.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        ImgBack.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ImgBack.Location = New Point(10, 10)
        ImgBack.Name = "ImgBack"
        ImgBack.Size = New Size(60, 30)
        ImgBack.TabIndex = 1
        ImgBack.Text = "<"
        ImgBack.UseVisualStyleBackColor = False
        ' 
        ' PPTPanel
        ' 
        PPTPanel.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        PPTPanel.Controls.Add(WeekPicture)
        PPTPanel.Location = New Point(10, 50)
        PPTPanel.Name = "PPTPanel"
        PPTPanel.Size = New Size(600, 480)
        PPTPanel.TabIndex = 2
        ' 
        ' WeekPicture
        ' 
        WeekPicture.Dock = DockStyle.Fill
        WeekPicture.Image = My.Resources.Resources.Week_10_Slide1
        WeekPicture.Location = New Point(0, 0)
        WeekPicture.Name = "WeekPicture"
        WeekPicture.Size = New Size(600, 480)
        WeekPicture.SizeMode = PictureBoxSizeMode.Zoom
        WeekPicture.TabIndex = 0
        WeekPicture.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label1.Location = New Point(140, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(309, 25)
        Label1.TabIndex = 0
        Label1.Text = "Week 10: Debugging and Tracing"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel2.Controls.Add(ErrorCombo)
        Panel2.Controls.Add(TryCatchBtn)
        Panel2.Controls.Add(ErrorTypeBtn)
        Panel2.Controls.Add(OutputTxt)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(645, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(605, 427)
        Panel2.TabIndex = 1
        ' 
        ' ErrorCombo
        ' 
        ErrorCombo.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        ErrorCombo.DropDownStyle = ComboBoxStyle.DropDownList
        ErrorCombo.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ErrorCombo.FormattingEnabled = True
        ErrorCombo.Location = New Point(223, 50)
        ErrorCombo.Name = "ErrorCombo"
        ErrorCombo.Size = New Size(200, 28)
        ErrorCombo.TabIndex = 5
        ' 
        ' TryCatchBtn
        ' 
        TryCatchBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        TryCatchBtn.FlatStyle = FlatStyle.Flat
        TryCatchBtn.ForeColor = Color.White
        TryCatchBtn.Location = New Point(340, 90)
        TryCatchBtn.Name = "TryCatchBtn"
        TryCatchBtn.Size = New Size(180, 35)
        TryCatchBtn.TabIndex = 2
        TryCatchBtn.Text = "Try-Catch Demo"
        TryCatchBtn.UseVisualStyleBackColor = False
        ' 
        ' ErrorTypeBtn
        ' 
        ErrorTypeBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        ErrorTypeBtn.FlatStyle = FlatStyle.Flat
        ErrorTypeBtn.ForeColor = Color.White
        ErrorTypeBtn.Location = New Point(120, 90)
        ErrorTypeBtn.Name = "ErrorTypeBtn"
        ErrorTypeBtn.Size = New Size(180, 35)
        ErrorTypeBtn.TabIndex = 2
        ErrorTypeBtn.Text = "Show Error Type"
        ErrorTypeBtn.UseVisualStyleBackColor = False
        ' 
        ' OutputTxt
        ' 
        OutputTxt.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        OutputTxt.BorderStyle = BorderStyle.None
        OutputTxt.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        OutputTxt.Location = New Point(20, 170)
        OutputTxt.Name = "OutputTxt"
        OutputTxt.ReadOnly = True
        OutputTxt.Size = New Size(562, 241)
        OutputTxt.TabIndex = 3
        OutputTxt.Text = "Click buttons to explore Classes, Objects, and Error Handling..."
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(20, 145)
        Label4.Name = "Label4"
        Label4.Size = New Size(58, 20)
        Label4.TabIndex = 4
        Label4.Text = "Output:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(123, 53)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 20)
        Label3.TabIndex = 4
        Label3.Text = "Error Type:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label2.Location = New Point(15, 10)
        Label2.Name = "Label2"
        Label2.Size = New Size(151, 28)
        Label2.TabIndex = 0
        Label2.Text = "Error Handling"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(RichTextBox2)
        Panel3.Location = New Point(645, 456)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(605, 352)
        Panel3.TabIndex = 2
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label5.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label5.Location = New Point(15, 10)
        Label5.Name = "Label5"
        Label5.Size = New Size(320, 28)
        Label5.TabIndex = 0
        Label5.Text = "Code Sample for creating a class"
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        RichTextBox2.Location = New Point(20, 45)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.ReadOnly = True
        RichTextBox2.Size = New Size(562, 288)
        RichTextBox2.TabIndex = 1
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel4.Controls.Add(Label8)
        Panel4.Controls.Add(Label7)
        Panel4.Controls.Add(Label6)
        Panel4.Location = New Point(12, 570)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(621, 116)
        Panel4.TabIndex = 3
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 8F)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(20, 65)
        Label8.Name = "Label8"
        Label8.Size = New Size(416, 19)
        Label8.TabIndex = 0
        Label8.Text = "• Always use Try-Catch for operations that might throw exceptions"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 8F)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(20, 40)
        Label7.Name = "Label7"
        Label7.Size = New Size(414, 19)
        Label7.TabIndex = 0
        Label7.Text = "• Classes are blueprints, Objects are instances created from classes"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label6.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label6.Location = New Point(15, 10)
        Label6.Name = "Label6"
        Label6.Size = New Size(120, 28)
        Label6.TabIndex = 0
        Label6.Text = "Learn More"
        Label6.Visible = False
        ' 
        ' Week10
        ' 
        AutoScaleDimensions = New SizeF(120F, 120F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScroll = True
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "Week10"
        Size = New Size(1262, 873)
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
    Friend WithEvents WeekPicture As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents ErrorTypeBtn As Button
    Friend WithEvents TryCatchBtn As Button
    Friend WithEvents ErrorCombo As ComboBox
    Friend WithEvents OutputTxt As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label

End Class
