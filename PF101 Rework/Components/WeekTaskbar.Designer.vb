<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WeekTaskbar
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
        MidtermBtn = New Button()
        WeekTitleLb = New Label()
        SuspendLayout()
        ' 
        ' MidtermBtn
        ' 
        MidtermBtn.BackColor = Color.FromArgb(CByte(0), CByte(146), CByte(184))
        MidtermBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        MidtermBtn.FlatStyle = FlatStyle.Flat
        MidtermBtn.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        MidtermBtn.ForeColor = SystemColors.Control
        MidtermBtn.Location = New Point(89, 27)
        MidtermBtn.Name = "MidtermBtn"
        MidtermBtn.Size = New Size(165, 42)
        MidtermBtn.TabIndex = 0
        MidtermBtn.Text = "Back to Overview"
        MidtermBtn.UseVisualStyleBackColor = False
        ' 
        ' WeekTitleLb
        ' 
        WeekTitleLb.AutoSize = True
        WeekTitleLb.Font = New Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        WeekTitleLb.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        WeekTitleLb.Location = New Point(279, 29)
        WeekTitleLb.Name = "WeekTitleLb"
        WeekTitleLb.Size = New Size(227, 38)
        WeekTitleLb.TabIndex = 1
        WeekTitleLb.Text = "Week # : Explain"
        ' 
        ' WeekTaskbar
        ' 
        AutoScaleMode = AutoScaleMode.Inherit
        AutoSize = True
        BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Controls.Add(WeekTitleLb)
        Controls.Add(MidtermBtn)
        Name = "WeekTaskbar"
        Size = New Size(1278, 106)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents WeekTitleLb As Label
    Public WithEvents MidtermBtn As Button

End Class
