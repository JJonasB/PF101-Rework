<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week8fix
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week8fix))
        Me.parentPanel = New System.Windows.Forms.Panel()
        Me.titleweek = New System.Windows.Forms.Label()
        Me.DemonstrationGB = New System.Windows.Forms.GroupBox()
        Me.printlbl = New System.Windows.Forms.Label()
        Me.savefilelbl = New System.Windows.Forms.Label()
        Me.openfilelbl = New System.Windows.Forms.Label()
        Me.fontchangelbl = New System.Windows.Forms.Label()
        Me.colorchangelbl = New System.Windows.Forms.Label()
        Me.printdialogbtn = New System.Windows.Forms.Button()
        Me.savefiledialogbtn = New System.Windows.Forms.Button()
        Me.openfiledialogbtn = New System.Windows.Forms.Button()
        Me.fontdialogbtn = New System.Windows.Forms.Button()
        Me.colordialogbtn = New System.Windows.Forms.Button()
        Me.DialogboxTypesGB1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dialogboxdiagramGB = New System.Windows.Forms.GroupBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.DialogboxGB1 = New System.Windows.Forms.GroupBox()
        Me.rundialogbtn = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dialogboxexplaination1 = New System.Windows.Forms.Label()
        Me.dialogboxExplainationlb1 = New System.Windows.Forms.Label()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.FontDialog1 = New System.Windows.Forms.FontDialog()
        Me.DemoColor1 = New System.Windows.Forms.ColorDialog()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.Example1 = New System.Windows.Forms.ColorDialog()
        Me.Hiddenawayidk = New System.Windows.Forms.Label()
        Me.parentPanel.SuspendLayout()
        Me.DemonstrationGB.SuspendLayout()
        Me.DialogboxTypesGB1.SuspendLayout()
        Me.dialogboxdiagramGB.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DialogboxGB1.SuspendLayout()
        Me.SuspendLayout()
        '
        'parentPanel
        '
        Me.parentPanel.AutoScroll = True
        Me.parentPanel.Controls.Add(Me.Hiddenawayidk)
        Me.parentPanel.Controls.Add(Me.titleweek)
        Me.parentPanel.Controls.Add(Me.DemonstrationGB)
        Me.parentPanel.Controls.Add(Me.DialogboxTypesGB1)
        Me.parentPanel.Controls.Add(Me.dialogboxdiagramGB)
        Me.parentPanel.Controls.Add(Me.DialogboxGB1)
        Me.parentPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.parentPanel.Location = New System.Drawing.Point(0, 0)
        Me.parentPanel.Name = "parentPanel"
        Me.parentPanel.Size = New System.Drawing.Size(769, 10000)
        Me.parentPanel.TabIndex = 0
        '
        'titleweek
        '
        Me.titleweek.AutoSize = True
        Me.titleweek.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.titleweek.ForeColor = System.Drawing.SystemColors.Control
        Me.titleweek.Location = New System.Drawing.Point(277, 29)
        Me.titleweek.Name = "titleweek"
        Me.titleweek.Size = New System.Drawing.Size(229, 24)
        Me.titleweek.TabIndex = 7
        Me.titleweek.Text = "Controls and Properties"
        '
        'DemonstrationGB
        '
        Me.DemonstrationGB.Controls.Add(Me.printlbl)
        Me.DemonstrationGB.Controls.Add(Me.savefilelbl)
        Me.DemonstrationGB.Controls.Add(Me.openfilelbl)
        Me.DemonstrationGB.Controls.Add(Me.fontchangelbl)
        Me.DemonstrationGB.Controls.Add(Me.colorchangelbl)
        Me.DemonstrationGB.Controls.Add(Me.printdialogbtn)
        Me.DemonstrationGB.Controls.Add(Me.savefiledialogbtn)
        Me.DemonstrationGB.Controls.Add(Me.openfiledialogbtn)
        Me.DemonstrationGB.Controls.Add(Me.fontdialogbtn)
        Me.DemonstrationGB.Controls.Add(Me.colordialogbtn)
        Me.DemonstrationGB.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold)
        Me.DemonstrationGB.ForeColor = System.Drawing.SystemColors.Control
        Me.DemonstrationGB.Location = New System.Drawing.Point(40, 1084)
        Me.DemonstrationGB.Name = "DemonstrationGB"
        Me.DemonstrationGB.Size = New System.Drawing.Size(689, 453)
        Me.DemonstrationGB.TabIndex = 4
        Me.DemonstrationGB.TabStop = False
        Me.DemonstrationGB.Text = "Demonstration"
        '
        'printlbl
        '
        Me.printlbl.AutoSize = True
        Me.printlbl.Location = New System.Drawing.Point(356, 373)
        Me.printlbl.MaximumSize = New System.Drawing.Size(300, 0)
        Me.printlbl.Name = "printlbl"
        Me.printlbl.Size = New System.Drawing.Size(216, 48)
        Me.printlbl.TabIndex = 7
        Me.printlbl.Text = "Prints although I think " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "this wont work."
        '
        'savefilelbl
        '
        Me.savefilelbl.AutoSize = True
        Me.savefilelbl.Location = New System.Drawing.Point(356, 299)
        Me.savefilelbl.MaximumSize = New System.Drawing.Size(300, 0)
        Me.savefilelbl.Name = "savefilelbl"
        Me.savefilelbl.Size = New System.Drawing.Size(298, 24)
        Me.savefilelbl.TabIndex = 8
        Me.savefilelbl.Text = "Saves a blank file on a location"
        '
        'openfilelbl
        '
        Me.openfilelbl.AutoSize = True
        Me.openfilelbl.Location = New System.Drawing.Point(356, 223)
        Me.openfilelbl.MaximumSize = New System.Drawing.Size(300, 0)
        Me.openfilelbl.Name = "openfilelbl"
        Me.openfilelbl.Size = New System.Drawing.Size(285, 24)
        Me.openfilelbl.TabIndex = 9
        Me.openfilelbl.Text = "looks at the opened file name"
        '
        'fontchangelbl
        '
        Me.fontchangelbl.AutoSize = True
        Me.fontchangelbl.Location = New System.Drawing.Point(356, 142)
        Me.fontchangelbl.Name = "fontchangelbl"
        Me.fontchangelbl.Size = New System.Drawing.Size(230, 24)
        Me.fontchangelbl.TabIndex = 10
        Me.fontchangelbl.Text = "Changes the font of text"
        '
        'colorchangelbl
        '
        Me.colorchangelbl.AutoSize = True
        Me.colorchangelbl.Location = New System.Drawing.Point(356, 69)
        Me.colorchangelbl.Name = "colorchangelbl"
        Me.colorchangelbl.Size = New System.Drawing.Size(243, 24)
        Me.colorchangelbl.TabIndex = 11
        Me.colorchangelbl.Text = "Changes the color of text"
        '
        'printdialogbtn
        '
        Me.printdialogbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.printdialogbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.printdialogbtn.Location = New System.Drawing.Point(90, 366)
        Me.printdialogbtn.Name = "printdialogbtn"
        Me.printdialogbtn.Size = New System.Drawing.Size(203, 40)
        Me.printdialogbtn.TabIndex = 2
        Me.printdialogbtn.Text = "PrintDialog"
        Me.printdialogbtn.UseVisualStyleBackColor = True
        '
        'savefiledialogbtn
        '
        Me.savefiledialogbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.savefiledialogbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.savefiledialogbtn.Location = New System.Drawing.Point(90, 292)
        Me.savefiledialogbtn.Name = "savefiledialogbtn"
        Me.savefiledialogbtn.Size = New System.Drawing.Size(203, 40)
        Me.savefiledialogbtn.TabIndex = 3
        Me.savefiledialogbtn.Text = "SaveFileDialog"
        Me.savefiledialogbtn.UseVisualStyleBackColor = True
        '
        'openfiledialogbtn
        '
        Me.openfiledialogbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.openfiledialogbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.openfiledialogbtn.Location = New System.Drawing.Point(90, 216)
        Me.openfiledialogbtn.Name = "openfiledialogbtn"
        Me.openfiledialogbtn.Size = New System.Drawing.Size(203, 40)
        Me.openfiledialogbtn.TabIndex = 4
        Me.openfiledialogbtn.Text = "OpenFileDialog"
        Me.openfiledialogbtn.UseVisualStyleBackColor = True
        '
        'fontdialogbtn
        '
        Me.fontdialogbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fontdialogbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.fontdialogbtn.Location = New System.Drawing.Point(90, 135)
        Me.fontdialogbtn.Name = "fontdialogbtn"
        Me.fontdialogbtn.Size = New System.Drawing.Size(203, 40)
        Me.fontdialogbtn.TabIndex = 5
        Me.fontdialogbtn.Text = "FontDialog"
        Me.fontdialogbtn.UseVisualStyleBackColor = True
        '
        'colordialogbtn
        '
        Me.colordialogbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.colordialogbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.colordialogbtn.Location = New System.Drawing.Point(90, 61)
        Me.colordialogbtn.Name = "colordialogbtn"
        Me.colordialogbtn.Size = New System.Drawing.Size(203, 40)
        Me.colordialogbtn.TabIndex = 6
        Me.colordialogbtn.Text = "ColorDialog"
        Me.colordialogbtn.UseVisualStyleBackColor = True
        '
        'DialogboxTypesGB1
        '
        Me.DialogboxTypesGB1.Controls.Add(Me.Label2)
        Me.DialogboxTypesGB1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold)
        Me.DialogboxTypesGB1.ForeColor = System.Drawing.SystemColors.Control
        Me.DialogboxTypesGB1.Location = New System.Drawing.Point(40, 748)
        Me.DialogboxTypesGB1.Name = "DialogboxTypesGB1"
        Me.DialogboxTypesGB1.Size = New System.Drawing.Size(689, 310)
        Me.DialogboxTypesGB1.TabIndex = 4
        Me.DialogboxTypesGB1.TabStop = False
        Me.DialogboxTypesGB1.Text = "Types of dialog box"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(22, 29)
        Me.Label2.MaximumSize = New System.Drawing.Size(650, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(645, 252)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = resources.GetString("Label2.Text")
        '
        'dialogboxdiagramGB
        '
        Me.dialogboxdiagramGB.Controls.Add(Me.PictureBox1)
        Me.dialogboxdiagramGB.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold)
        Me.dialogboxdiagramGB.ForeColor = System.Drawing.SystemColors.Control
        Me.dialogboxdiagramGB.Location = New System.Drawing.Point(40, 410)
        Me.dialogboxdiagramGB.Name = "dialogboxdiagramGB"
        Me.dialogboxdiagramGB.Size = New System.Drawing.Size(689, 310)
        Me.dialogboxdiagramGB.TabIndex = 5
        Me.dialogboxdiagramGB.TabStop = False
        Me.dialogboxdiagramGB.Text = "DialogBox Diagram"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(51, 22)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(616, 282)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'DialogboxGB1
        '
        Me.DialogboxGB1.Controls.Add(Me.rundialogbtn)
        Me.DialogboxGB1.Controls.Add(Me.Label1)
        Me.DialogboxGB1.Controls.Add(Me.dialogboxexplaination1)
        Me.DialogboxGB1.Controls.Add(Me.dialogboxExplainationlb1)
        Me.DialogboxGB1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold)
        Me.DialogboxGB1.ForeColor = System.Drawing.SystemColors.Control
        Me.DialogboxGB1.Location = New System.Drawing.Point(40, 80)
        Me.DialogboxGB1.Name = "DialogboxGB1"
        Me.DialogboxGB1.Size = New System.Drawing.Size(689, 310)
        Me.DialogboxGB1.TabIndex = 6
        Me.DialogboxGB1.TabStop = False
        Me.DialogboxGB1.Text = "DialogBox"
        '
        'rundialogbtn
        '
        Me.rundialogbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rundialogbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.rundialogbtn.Location = New System.Drawing.Point(288, 195)
        Me.rundialogbtn.Name = "rundialogbtn"
        Me.rundialogbtn.Size = New System.Drawing.Size(178, 33)
        Me.rundialogbtn.TabIndex = 3
        Me.rundialogbtn.Text = "Run ColorDialog"
        Me.rundialogbtn.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(222, 203)
        Me.Label1.MaximumSize = New System.Drawing.Size(650, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Example"
        '
        'dialogboxexplaination1
        '
        Me.dialogboxexplaination1.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dialogboxexplaination1.AutoSize = True
        Me.dialogboxexplaination1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.dialogboxexplaination1.Location = New System.Drawing.Point(17, 107)
        Me.dialogboxexplaination1.MaximumSize = New System.Drawing.Size(650, 0)
        Me.dialogboxexplaination1.Name = "dialogboxexplaination1"
        Me.dialogboxexplaination1.Size = New System.Drawing.Size(619, 36)
        Me.dialogboxexplaination1.TabIndex = 1
        Me.dialogboxexplaination1.Text = "All of these dialog box control classes inherit from the CommonDialog class and o" &
    "verride the RunDialog() function of the base class to create the specific dialog" &
    " box."
        '
        'dialogboxExplainationlb1
        '
        Me.dialogboxExplainationlb1.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dialogboxExplainationlb1.AutoSize = True
        Me.dialogboxExplainationlb1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.dialogboxExplainationlb1.Location = New System.Drawing.Point(17, 35)
        Me.dialogboxExplainationlb1.MaximumSize = New System.Drawing.Size(650, 0)
        Me.dialogboxExplainationlb1.Name = "dialogboxExplainationlb1"
        Me.dialogboxExplainationlb1.Size = New System.Drawing.Size(650, 54)
        Me.dialogboxExplainationlb1.TabIndex = 0
        Me.dialogboxExplainationlb1.Text = resources.GetString("dialogboxExplainationlb1.Text")
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'Hiddenawayidk
        '
        Me.Hiddenawayidk.AutoSize = True
        Me.Hiddenawayidk.Location = New System.Drawing.Point(353, 1578)
        Me.Hiddenawayidk.Name = "Hiddenawayidk"
        Me.Hiddenawayidk.Size = New System.Drawing.Size(0, 13)
        Me.Hiddenawayidk.TabIndex = 8
        '
        'Week8fix
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(103, Byte), Integer))
        Me.Controls.Add(Me.parentPanel)
        Me.Name = "Week8fix"
        Me.Size = New System.Drawing.Size(769, 10000)
        Me.parentPanel.ResumeLayout(False)
        Me.parentPanel.PerformLayout()
        Me.DemonstrationGB.ResumeLayout(False)
        Me.DemonstrationGB.PerformLayout()
        Me.DialogboxTypesGB1.ResumeLayout(False)
        Me.DialogboxTypesGB1.PerformLayout()
        Me.dialogboxdiagramGB.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DialogboxGB1.ResumeLayout(False)
        Me.DialogboxGB1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents parentPanel As Panel
    Friend WithEvents DialogboxTypesGB1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents dialogboxdiagramGB As GroupBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents DialogboxGB1 As GroupBox
    Friend WithEvents rundialogbtn As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents dialogboxexplaination1 As Label
    Friend WithEvents dialogboxExplainationlb1 As Label
    Friend WithEvents DemonstrationGB As GroupBox
    Friend WithEvents printlbl As Label
    Friend WithEvents savefilelbl As Label
    Friend WithEvents openfilelbl As Label
    Friend WithEvents fontchangelbl As Label
    Friend WithEvents colorchangelbl As Label
    Friend WithEvents printdialogbtn As Button
    Friend WithEvents savefiledialogbtn As Button
    Friend WithEvents openfiledialogbtn As Button
    Friend WithEvents fontdialogbtn As Button
    Friend WithEvents colordialogbtn As Button
    Friend WithEvents titleweek As Label
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents FontDialog1 As FontDialog
    Friend WithEvents DemoColor1 As ColorDialog
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents Example1 As ColorDialog
    Friend WithEvents Hiddenawayidk As Label
End Class
