<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Taskbar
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
        MidtermsBtn = New Button()
        FinalsBtn = New Button()
        AboutMeBtn = New Button()
        ExitBtn = New Button()
        GameBtn = New Button()
        SuspendLayout()
        ' 
        ' MidtermsBtn
        ' 
        MidtermsBtn.BackColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        MidtermsBtn.FlatAppearance.BorderSize = 0
        MidtermsBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        MidtermsBtn.FlatStyle = FlatStyle.Flat
        MidtermsBtn.ForeColor = Color.White
        MidtermsBtn.Location = New Point(38, 36)
        MidtermsBtn.Name = "MidtermsBtn"
        MidtermsBtn.Size = New Size(94, 37)
        MidtermsBtn.TabIndex = 0
        MidtermsBtn.Text = "&Midterms"
        MidtermsBtn.UseVisualStyleBackColor = False
        ' 
        ' FinalsBtn
        ' 
        FinalsBtn.BackColor = Color.FromArgb(CByte(23), CByte(48), CByte(65))
        FinalsBtn.FlatAppearance.BorderSize = 0
        FinalsBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        FinalsBtn.FlatStyle = FlatStyle.Flat
        FinalsBtn.ForeColor = Color.White
        FinalsBtn.Location = New Point(160, 36)
        FinalsBtn.Name = "FinalsBtn"
        FinalsBtn.Size = New Size(94, 37)
        FinalsBtn.TabIndex = 1
        FinalsBtn.Text = "&Finals"
        FinalsBtn.UseVisualStyleBackColor = False
        ' 
        ' AboutMeBtn
        ' 
        AboutMeBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        AboutMeBtn.FlatAppearance.BorderSize = 0
        AboutMeBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        AboutMeBtn.FlatStyle = FlatStyle.Flat
        AboutMeBtn.ForeColor = Color.White
        AboutMeBtn.Location = New Point(1024, 36)
        AboutMeBtn.Name = "AboutMeBtn"
        AboutMeBtn.Size = New Size(94, 37)
        AboutMeBtn.TabIndex = 2
        AboutMeBtn.Text = "&About me"
        AboutMeBtn.UseVisualStyleBackColor = False
        ' 
        ' ExitBtn
        ' 
        ExitBtn.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(41))
        ExitBtn.FlatAppearance.BorderSize = 0
        ExitBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        ExitBtn.FlatStyle = FlatStyle.Flat
        ExitBtn.ForeColor = Color.White
        ExitBtn.Location = New Point(1146, 36)
        ExitBtn.Name = "ExitBtn"
        ExitBtn.Size = New Size(94, 37)
        ExitBtn.TabIndex = 3
        ExitBtn.Text = "&Exit"
        ExitBtn.UseVisualStyleBackColor = False
        ' 
        ' GameBtn
        ' 
        GameBtn.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(255))
        GameBtn.FlatAppearance.BorderSize = 0
        GameBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        GameBtn.FlatStyle = FlatStyle.Flat
        GameBtn.ForeColor = Color.White
        GameBtn.Location = New Point(895, 36)
        GameBtn.Name = "GameBtn"
        GameBtn.Size = New Size(94, 37)
        GameBtn.TabIndex = 2
        GameBtn.Text = "Game"
        GameBtn.UseVisualStyleBackColor = False
        ' 
        ' Taskbar
        ' 
        AutoScaleDimensions = New SizeF(120F, 120F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        BorderStyle = BorderStyle.FixedSingle
        Controls.Add(ExitBtn)
        Controls.Add(GameBtn)
        Controls.Add(AboutMeBtn)
        Controls.Add(FinalsBtn)
        Controls.Add(MidtermsBtn)
        Name = "Taskbar"
        Size = New Size(1278, 106)
        ResumeLayout(False)
    End Sub

    Public WithEvents MidtermsBtn As Button
    Public WithEvents FinalsBtn As Button
    Public WithEvents AboutMeBtn As Button
    Public WithEvents ExitBtn As Button
    Public WithEvents GameBtn As Button

End Class
