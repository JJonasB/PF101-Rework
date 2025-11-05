<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week14_15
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week14_15))
        Panel1 = New Panel()
        ImgNext = New Button()
        ImgBack = New Button()
        PPTPanel = New Panel()
        WeekPicture = New PictureBox()
        Label1 = New Label()
        Panel1.SuspendLayout()
        PPTPanel.SuspendLayout()
        CType(WeekPicture, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1262, 564)
        Panel1.TabIndex = 0
        ' 
        ' ImgNext
        ' 
        ImgNext.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        ImgNext.FlatAppearance.BorderSize = 0
        ImgNext.FlatStyle = FlatStyle.Flat
        ImgNext.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        ImgNext.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ImgNext.Location = New Point(1180, 20)
        ImgNext.Name = "ImgNext"
        ImgNext.Size = New Size(60, 40)
        ImgNext.TabIndex = 1
        ImgNext.Text = ">"
        ImgNext.UseVisualStyleBackColor = False
        ' 
        ' ImgBack
        ' 
        ImgBack.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        ImgBack.FlatAppearance.BorderSize = 0
        ImgBack.FlatStyle = FlatStyle.Flat
        ImgBack.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        ImgBack.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        ImgBack.Location = New Point(20, 20)
        ImgBack.Name = "ImgBack"
        ImgBack.Size = New Size(60, 40)
        ImgBack.TabIndex = 1
        ImgBack.Text = "<"
        ImgBack.UseVisualStyleBackColor = False
        ' 
        ' PPTPanel
        ' 
        PPTPanel.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        PPTPanel.Controls.Add(WeekPicture)
        PPTPanel.Location = New Point(20, 70)
        PPTPanel.Name = "PPTPanel"
        PPTPanel.Size = New Size(1220, 470)
        PPTPanel.TabIndex = 2
        ' 
        ' WeekPicture
        ' 
        WeekPicture.Dock = DockStyle.Fill
        WeekPicture.Location = New Point(0, 0)
        WeekPicture.Name = "WeekPicture"
        WeekPicture.Size = New Size(1220, 470)
        WeekPicture.SizeMode = PictureBoxSizeMode.Zoom
        WeekPicture.TabIndex = 0
        WeekPicture.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        Label1.Location = New Point(300, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(662, 32)
        Label1.TabIndex = 0
        Label1.Text = "Week 14-15: Developing Data Driven Application"
        ' 
        ' Week14_15
        ' 
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(Panel1)
        Name = "Week14_15"
        Size = New Size(1262, 564)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PPTPanel.ResumeLayout(False)
        CType(WeekPicture, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PPTPanel As Panel
    Friend WithEvents ImgNext As Button
    Friend WithEvents ImgBack As Button
    Friend WithEvents WeekPicture As PictureBox

End Class
