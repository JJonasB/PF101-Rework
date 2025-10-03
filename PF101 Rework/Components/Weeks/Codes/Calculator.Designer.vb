<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Calculator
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        GroupBox1 = New GroupBox()
        ExplainationLabel = New Label()
        Operand1TextBox = New TextBox()
        Operand2TextBox = New TextBox()
        OperatorGroupBox = New GroupBox()
        RadioAdd = New RadioButton()
        RadioSubtract = New RadioButton()
        RadioMultiply = New RadioButton()
        RadioDivide = New RadioButton()
        RadioPower = New RadioButton()
        RadioMod = New RadioButton()
        RadioIntDiv = New RadioButton()
        RadioSqrt = New RadioButton()
        EqualButton = New Button()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        OperatorGroupBox.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(Operand1TextBox)
        Panel1.Controls.Add(Operand2TextBox)
        Panel1.Controls.Add(OperatorGroupBox)
        Panel1.Controls.Add(EqualButton)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(504, 342)
        Panel1.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        GroupBox1.Controls.Add(ExplainationLabel)
        GroupBox1.ForeColor = SystemColors.Control
        GroupBox1.Location = New Point(36, 226)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(444, 100)
        GroupBox1.TabIndex = 5
        GroupBox1.TabStop = False
        GroupBox1.Text = "Results"
        ' 
        ' ExplainationLabel
        ' 
        ExplainationLabel.AutoEllipsis = True
        ExplainationLabel.AutoSize = True
        ExplainationLabel.Dock = DockStyle.Fill
        ExplainationLabel.Font = New Font("Segoe UI", 14.0F, FontStyle.Italic)
        ExplainationLabel.Location = New Point(3, 23)
        ExplainationLabel.MaximumSize = New Size(438, 79)
        ExplainationLabel.Name = "ExplainationLabel"
        ExplainationLabel.Size = New Size(0, 32)
        ExplainationLabel.TabIndex = 4
        ExplainationLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Operand1TextBox
        ' 
        Operand1TextBox.Font = New Font("Segoe UI", 18.0F)
        Operand1TextBox.Location = New Point(36, 37)
        Operand1TextBox.Name = "Operand1TextBox"
        Operand1TextBox.Size = New Size(150, 47)
        Operand1TextBox.TabIndex = 0
        ' 
        ' Operand2TextBox
        ' 
        Operand2TextBox.Font = New Font("Segoe UI", 18.0F)
        Operand2TextBox.Location = New Point(306, 37)
        Operand2TextBox.Name = "Operand2TextBox"
        Operand2TextBox.Size = New Size(171, 47)
        Operand2TextBox.TabIndex = 1
        ' 
        ' OperatorGroupBox
        ' 
        OperatorGroupBox.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        OperatorGroupBox.AutoSize = True
        OperatorGroupBox.AutoSizeMode = AutoSizeMode.GrowAndShrink
        OperatorGroupBox.Controls.Add(RadioAdd)
        OperatorGroupBox.Controls.Add(RadioSubtract)
        OperatorGroupBox.Controls.Add(RadioMultiply)
        OperatorGroupBox.Controls.Add(RadioDivide)
        OperatorGroupBox.Controls.Add(RadioPower)
        OperatorGroupBox.Controls.Add(RadioMod)
        OperatorGroupBox.Controls.Add(RadioIntDiv)
        OperatorGroupBox.Controls.Add(RadioSqrt)
        OperatorGroupBox.ForeColor = SystemColors.Control
        OperatorGroupBox.Location = New Point(30, 90)
        OperatorGroupBox.Margin = New Padding(0)
        OperatorGroupBox.Name = "OperatorGroupBox"
        OperatorGroupBox.Padding = New Padding(3, 0, 0, 0)
        OperatorGroupBox.Size = New Size(437, 74)
        OperatorGroupBox.TabIndex = 2
        OperatorGroupBox.TabStop = False
        OperatorGroupBox.Text = "Operator"
        ' 
        ' RadioAdd
        ' 
        RadioAdd.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioAdd.AutoSize = True
        RadioAdd.Font = New Font("Segoe UI", 14.0F)
        RadioAdd.ForeColor = SystemColors.Control
        RadioAdd.Location = New Point(386, 16)
        RadioAdd.Margin = New Padding(0)
        RadioAdd.Name = "RadioAdd"
        RadioAdd.Size = New Size(51, 36)
        RadioAdd.TabIndex = 0
        RadioAdd.TabStop = True
        RadioAdd.Text = "+"
        RadioAdd.UseVisualStyleBackColor = True
        ' 
        ' RadioSubtract
        ' 
        RadioSubtract.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioSubtract.AutoSize = True
        RadioSubtract.Font = New Font("Segoe UI", 14.0F)
        RadioSubtract.ForeColor = SystemColors.Control
        RadioSubtract.Location = New Point(337, 16)
        RadioSubtract.Margin = New Padding(0)
        RadioSubtract.Name = "RadioSubtract"
        RadioSubtract.Size = New Size(45, 36)
        RadioSubtract.TabIndex = 1
        RadioSubtract.TabStop = True
        RadioSubtract.Text = "-"
        RadioSubtract.UseVisualStyleBackColor = True
        ' 
        ' RadioMultiply
        ' 
        RadioMultiply.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioMultiply.AutoSize = True
        RadioMultiply.Font = New Font("Segoe UI", 14.0F)
        RadioMultiply.ForeColor = SystemColors.Control
        RadioMultiply.Location = New Point(297, 16)
        RadioMultiply.Margin = New Padding(0)
        RadioMultiply.Name = "RadioMultiply"
        RadioMultiply.Size = New Size(45, 36)
        RadioMultiply.TabIndex = 2
        RadioMultiply.TabStop = True
        RadioMultiply.Text = "*"
        RadioMultiply.UseVisualStyleBackColor = True
        ' 
        ' RadioDivide
        ' 
        RadioDivide.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioDivide.AutoSize = True
        RadioDivide.Font = New Font("Segoe UI", 14.0F)
        RadioDivide.ForeColor = SystemColors.Control
        RadioDivide.Location = New Point(257, 16)
        RadioDivide.Margin = New Padding(0)
        RadioDivide.Name = "RadioDivide"
        RadioDivide.Size = New Size(44, 36)
        RadioDivide.TabIndex = 3
        RadioDivide.TabStop = True
        RadioDivide.Text = "/"
        RadioDivide.UseVisualStyleBackColor = True
        ' 
        ' RadioPower
        ' 
        RadioPower.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioPower.AutoSize = True
        RadioPower.Font = New Font("Segoe UI", 14.0F)
        RadioPower.ForeColor = SystemColors.Control
        RadioPower.Location = New Point(198, 16)
        RadioPower.Margin = New Padding(0)
        RadioPower.Name = "RadioPower"
        RadioPower.Size = New Size(51, 36)
        RadioPower.TabIndex = 4
        RadioPower.TabStop = True
        RadioPower.Text = "^"
        RadioPower.UseVisualStyleBackColor = True
        ' 
        ' RadioMod
        ' 
        RadioMod.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioMod.AutoSize = True
        RadioMod.Font = New Font("Segoe UI", 14.0F)
        RadioMod.ForeColor = SystemColors.Control
        RadioMod.Location = New Point(139, 16)
        RadioMod.Margin = New Padding(0)
        RadioMod.Name = "RadioMod"
        RadioMod.Size = New Size(55, 36)
        RadioMod.TabIndex = 5
        RadioMod.TabStop = True
        RadioMod.Text = "%"
        RadioMod.UseVisualStyleBackColor = True
        ' 
        ' RadioIntDiv
        ' 
        RadioIntDiv.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioIntDiv.AutoSize = True
        RadioIntDiv.Font = New Font("Segoe UI", 14.0F)
        RadioIntDiv.ForeColor = SystemColors.Control
        RadioIntDiv.Location = New Point(86, 16)
        RadioIntDiv.Margin = New Padding(0)
        RadioIntDiv.Name = "RadioIntDiv"
        RadioIntDiv.Size = New Size(53, 36)
        RadioIntDiv.TabIndex = 6
        RadioIntDiv.TabStop = True
        RadioIntDiv.Text = "//"
        RadioIntDiv.UseVisualStyleBackColor = True
        ' 
        ' RadioSqrt
        ' 
        RadioSqrt.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        RadioSqrt.AutoSize = True
        RadioSqrt.Font = New Font("Segoe UI", 14.0F)
        RadioSqrt.ForeColor = SystemColors.Control
        RadioSqrt.Location = New Point(28, 16)
        RadioSqrt.Margin = New Padding(0)
        RadioSqrt.Name = "RadioSqrt"
        RadioSqrt.Size = New Size(51, 36)
        RadioSqrt.TabIndex = 7
        RadioSqrt.TabStop = True
        RadioSqrt.Text = "√"
        RadioSqrt.UseVisualStyleBackColor = True
        ' 
        ' EqualButton
        ' 
        EqualButton.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        EqualButton.Location = New Point(30, 170)
        EqualButton.Name = "EqualButton"
        EqualButton.Size = New Size(447, 50)
        EqualButton.TabIndex = 3
        EqualButton.Text = "="
        EqualButton.UseVisualStyleBackColor = True
        ' 
        ' Calculator
        ' 
        BackColor = Color.Transparent
        Controls.Add(Panel1)
        Name = "Calculator"
        Size = New Size(504, 342)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        OperatorGroupBox.ResumeLayout(False)
        OperatorGroupBox.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Operand1TextBox As TextBox
    Friend WithEvents Operand2TextBox As TextBox
    Friend WithEvents OperatorGroupBox As GroupBox
    Friend WithEvents RadioAdd As RadioButton
    Friend WithEvents RadioSubtract As RadioButton
    Friend WithEvents RadioMultiply As RadioButton
    Friend WithEvents RadioDivide As RadioButton
    Friend WithEvents RadioPower As RadioButton
    Friend WithEvents RadioMod As RadioButton
    Friend WithEvents RadioIntDiv As RadioButton
    Friend WithEvents RadioSqrt As RadioButton
    Friend WithEvents EqualButton As Button
    Friend WithEvents ExplainationLabel As Label
    Friend WithEvents GroupBox1 As GroupBox
End Class
