<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Week1
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week1))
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
        ' Week1
        ' 
        resources.ApplyResources(Me, "$this")
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        Controls.Add(Panel1)
        Name = "Week1"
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
