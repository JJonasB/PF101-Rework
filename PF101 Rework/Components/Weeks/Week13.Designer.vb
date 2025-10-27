<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week13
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
        Panel1 = New Panel()
        ImgNext = New Button()
        ImgBack = New Button()
        PPTPanel = New Panel()
        WeekPicture = New PictureBox()
        Label1 = New Label()
        Panel2 = New Panel()
        QueryBtn = New Button()
        TestConnBtn = New Button()
        BuildConnBtn = New Button()
        OutputTxt = New RichTextBox()
        DatabaseTxt = New TextBox()
        ServerTxt = New TextBox()
        Label4 = New Label()
        Label11 = New Label()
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
        ImgNext.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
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
        ImgBack.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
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
        Label1.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label1.Location = New Point(160, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(300, 25)
        Label1.TabIndex = 0
        Label1.Text = "Week 13: Database Connection"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel2.Controls.Add(QueryBtn)
        Panel2.Controls.Add(TestConnBtn)
        Panel2.Controls.Add(BuildConnBtn)
        Panel2.Controls.Add(OutputTxt)
        Panel2.Controls.Add(DatabaseTxt)
        Panel2.Controls.Add(ServerTxt)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label11)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(645, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(605, 260)
        Panel2.TabIndex = 1
        ' 
        ' QueryBtn
        ' 
        QueryBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        QueryBtn.FlatStyle = FlatStyle.Flat
        QueryBtn.ForeColor = Color.White
        QueryBtn.Location = New Point(402, 95)
        QueryBtn.Name = "QueryBtn"
        QueryBtn.Size = New Size(180, 30)
        QueryBtn.TabIndex = 2
        QueryBtn.Text = "Execute Query"
        QueryBtn.UseVisualStyleBackColor = False
        ' 
        ' TestConnBtn
        ' 
        TestConnBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        TestConnBtn.FlatStyle = FlatStyle.Flat
        TestConnBtn.ForeColor = Color.White
        TestConnBtn.Location = New Point(210, 95)
        TestConnBtn.Name = "TestConnBtn"
        TestConnBtn.Size = New Size(180, 30)
        TestConnBtn.TabIndex = 2
        TestConnBtn.Text = "Test Connection"
        TestConnBtn.UseVisualStyleBackColor = False
        ' 
        ' BuildConnBtn
        ' 
        BuildConnBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        BuildConnBtn.FlatStyle = FlatStyle.Flat
        BuildConnBtn.ForeColor = Color.White
        BuildConnBtn.Location = New Point(20, 95)
        BuildConnBtn.Name = "BuildConnBtn"
        BuildConnBtn.Size = New Size(180, 30)
        BuildConnBtn.TabIndex = 2
        BuildConnBtn.Text = "Build Connection"
        BuildConnBtn.UseVisualStyleBackColor = False
        ' 
        ' OutputTxt
        ' 
        OutputTxt.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        OutputTxt.BorderStyle = BorderStyle.None
        OutputTxt.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        OutputTxt.Location = New Point(20, 165)
        OutputTxt.Name = "OutputTxt"
        OutputTxt.ReadOnly = True
        OutputTxt.Size = New Size(562, 80)
        OutputTxt.TabIndex = 3
        OutputTxt.Text = "Click buttons to test database operations..."
        ' 
        ' DatabaseTxt
        ' 
        DatabaseTxt.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        DatabaseTxt.BorderStyle = BorderStyle.FixedSingle
        DatabaseTxt.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        DatabaseTxt.Location = New Point(100, 65)
        DatabaseTxt.Name = "DatabaseTxt"
        DatabaseTxt.Size = New Size(482, 27)
        DatabaseTxt.TabIndex = 5
        DatabaseTxt.Text = "SampleDB"
        ' 
        ' ServerTxt
        ' 
        ServerTxt.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        ServerTxt.BorderStyle = BorderStyle.FixedSingle
        ServerTxt.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ServerTxt.Location = New Point(100, 40)
        ServerTxt.Name = "ServerTxt"
        ServerTxt.Size = New Size(482, 27)
        ServerTxt.TabIndex = 5
        ServerTxt.Text = "localhost"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9.0F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(20, 140)
        Label4.Name = "Label4"
        Label4.Size = New Size(56, 20)
        Label4.TabIndex = 4
        Label4.Text = "Output:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 9.0F)
        Label11.ForeColor = Color.White
        Label11.Location = New Point(20, 67)
        Label11.Name = "Label11"
        Label11.Size = New Size(75, 20)
        Label11.TabIndex = 4
        Label11.Text = "Database:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9.0F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(20, 42)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 20)
        Label3.TabIndex = 4
        Label3.Text = "Server:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label2.Location = New Point(15, 10)
        Label2.Name = "Label2"
        Label2.Size = New Size(207, 28)
        Label2.TabIndex = 0
        Label2.Text = "Database Operations"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(RichTextBox2)
        Panel3.Location = New Point(645, 284)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(605, 135)
        Panel3.TabIndex = 2
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        Label5.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label5.Location = New Point(15, 10)
        Label5.Name = "Label5"
        Label5.Size = New Size(137, 28)
        Label5.TabIndex = 0
        Label5.Text = "Code Sample"
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        RichTextBox2.Location = New Point(20, 45)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.ReadOnly = True
        RichTextBox2.Size = New Size(562, 75)
        RichTextBox2.TabIndex = 1
        RichTextBox2.Text = ""
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Panel4.Controls.Add(Label10)
        Panel4.Controls.Add(Label8)
        Panel4.Controls.Add(Label9)
        Panel4.Controls.Add(Label7)
        Panel4.Controls.Add(Label6)
        Panel4.Location = New Point(645, 433)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(605, 119)
        Panel4.TabIndex = 3
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 8.0F)
        Label10.ForeColor = Color.White
        Label10.Location = New Point(20, 90)
        Label10.Name = "Label10"
        Label10.Size = New Size(360, 19)
        Label10.TabIndex = 0
        Label10.Text = "• Use parameterized queries to prevent SQL injection"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 8.0F)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(20, 65)
        Label8.Name = "Label8"
        Label8.Size = New Size(350, 19)
        Label8.TabIndex = 0
        Label8.Text = "• Test connections before executing queries on them"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Label9.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label9.Location = New Point(15, 10)
        Label9.Name = "Label9"
        Label9.Size = New Size(80, 20)
        Label9.TabIndex = 0
        Label9.Text = "Quick Tips"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 8.0F)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(20, 40)
        Label7.Name = "Label7"
        Label7.Size = New Size(380, 19)
        Label7.TabIndex = 0
        Label7.Text = "• Always use Using statements to ensure connections close"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        Label6.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label6.Location = New Point(15, 10)
        Label6.Name = "Label6"
        Label6.Size = New Size(111, 28)
        Label6.TabIndex = 0
        Label6.Text = "Learn More"
        Label6.Visible = False
        ' 
        ' Week13
        ' 
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "Week13"
        Size = New Size(1262, 564)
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
    Friend WithEvents BuildConnBtn As Button
    Friend WithEvents TestConnBtn As Button
    Friend WithEvents QueryBtn As Button
    Friend WithEvents ServerTxt As TextBox
    Friend WithEvents DatabaseTxt As TextBox
    Friend WithEvents OutputTxt As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label

End Class
