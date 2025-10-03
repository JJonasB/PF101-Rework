<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week4))
        Panel1 = New Panel()
        ImgNext = New Button()
        ImgBack = New Button()
        PPTPanel = New Panel()
        WeekPicture = New PictureBox()
        Label1 = New Label()
        Panel2 = New Panel()
        RichTextBox1 = New RichTextBox()
        Label2 = New Label()
        Panel3 = New Panel()
        Label5 = New Label()
        RichTextBox2 = New RichTextBox()
        Panel4 = New Panel()
        SubmitBtn = New Button()
        Label6 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        TextBox1 = New TextBox()
        ListBox1 = New ListBox()
        Label7 = New Label()
        ComboBox1 = New ComboBox()
        Label8 = New Label()
        ComboBox2 = New ComboBox()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        PictureBox1 = New PictureBox()
        DateTimePicker1 = New DateTimePicker()
        Label9 = New Label()
        Label10 = New Label()
        Panel1.SuspendLayout()
        PPTPanel.SuspendLayout()
        CType(WeekPicture, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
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
        WeekPicture.Image = My.Resources.Resources.Week_4_Slide1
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
        Panel2.Controls.Add(RichTextBox1)
        Panel2.Controls.Add(Label2)
        Panel2.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel2, "Panel2")
        Panel2.Name = "Panel2"
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = Color.FromArgb(CByte(10), CByte(14), CByte(26))
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.ForeColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        resources.ApplyResources(RichTextBox1, "RichTextBox1")
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.ReadOnly = True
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
        Panel4.Controls.Add(DateTimePicker1)
        Panel4.Controls.Add(PictureBox1)
        Panel4.Controls.Add(CheckBox3)
        Panel4.Controls.Add(CheckBox2)
        Panel4.Controls.Add(CheckBox1)
        Panel4.Controls.Add(ComboBox2)
        Panel4.Controls.Add(ComboBox1)
        Panel4.Controls.Add(ListBox1)
        Panel4.Controls.Add(Label8)
        Panel4.Controls.Add(SubmitBtn)
        Panel4.Controls.Add(Label10)
        Panel4.Controls.Add(Label9)
        Panel4.Controls.Add(Label7)
        Panel4.Controls.Add(Label6)
        Panel4.Controls.Add(Label4)
        Panel4.Controls.Add(Label3)
        Panel4.Controls.Add(TextBox1)
        Panel4.ForeColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel4, "Panel4")
        Panel4.Name = "Panel4"
        ' 
        ' SubmitBtn
        ' 
        resources.ApplyResources(SubmitBtn, "SubmitBtn")
        SubmitBtn.Name = "SubmitBtn"
        SubmitBtn.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        resources.ApplyResources(Label6, "Label6")
        Label6.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Label6.Name = "Label6"
        ' 
        ' Label4
        ' 
        resources.ApplyResources(Label4, "Label4")
        Label4.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Label4.Name = "Label4"
        ' 
        ' Label3
        ' 
        resources.ApplyResources(Label3, "Label3")
        Label3.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Label3.Name = "Label3"
        ' 
        ' TextBox1
        ' 
        resources.ApplyResources(TextBox1, "TextBox1")
        TextBox1.Name = "TextBox1"
        ' 
        ' ListBox1
        ' 
        ListBox1.FormattingEnabled = True
        resources.ApplyResources(ListBox1, "ListBox1")
        ListBox1.Name = "ListBox1"
        ' 
        ' Label7
        ' 
        resources.ApplyResources(Label7, "Label7")
        Label7.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Label7.Name = "Label7"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.AutoCompleteCustomSource.AddRange(New String() {resources.GetString("ComboBox1.AutoCompleteCustomSource"), resources.GetString("ComboBox1.AutoCompleteCustomSource1"), resources.GetString("ComboBox1.AutoCompleteCustomSource2")})
        ComboBox1.FormattingEnabled = True
        resources.ApplyResources(ComboBox1, "ComboBox1")
        ComboBox1.Name = "ComboBox1"
        ' 
        ' Label8
        ' 
        resources.ApplyResources(Label8, "Label8")
        Label8.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Label8.Name = "Label8"
        ' 
        ' ComboBox2
        ' 
        ComboBox2.AutoCompleteCustomSource.AddRange(New String() {resources.GetString("ComboBox2.AutoCompleteCustomSource"), resources.GetString("ComboBox2.AutoCompleteCustomSource1"), resources.GetString("ComboBox2.AutoCompleteCustomSource2")})
        ComboBox2.FormattingEnabled = True
        resources.ApplyResources(ComboBox2, "ComboBox2")
        ComboBox2.Name = "ComboBox2"
        ' 
        ' CheckBox1
        ' 
        resources.ApplyResources(CheckBox1, "CheckBox1")
        CheckBox1.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        CheckBox1.Name = "CheckBox1"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        resources.ApplyResources(CheckBox2, "CheckBox2")
        CheckBox2.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        CheckBox2.Name = "CheckBox2"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        resources.ApplyResources(CheckBox3, "CheckBox3")
        CheckBox3.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        CheckBox3.Name = "CheckBox3"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Animation
        resources.ApplyResources(PictureBox1, "PictureBox1")
        PictureBox1.Name = "PictureBox1"
        PictureBox1.TabStop = False
        ' 
        ' DateTimePicker1
        ' 
        resources.ApplyResources(DateTimePicker1, "DateTimePicker1")
        DateTimePicker1.Name = "DateTimePicker1"
        ' 
        ' Label9
        ' 
        resources.ApplyResources(Label9, "Label9")
        Label9.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Label9.Name = "Label9"
        ' 
        ' Label10
        ' 
        resources.ApplyResources(Label10, "Label10")
        Label10.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Label10.Name = "Label10"
        ' 
        ' Week4
        ' 
        resources.ApplyResources(Me, "$this")
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(Panel2)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel1)
        Name = "Week4"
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
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PPTPanel As Panel
    Friend WithEvents ImgNext As Button
    Friend WithEvents ImgBack As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents WeekPicture As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents SubmitBtn As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label

End Class
