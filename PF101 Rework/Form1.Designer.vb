<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Public WithEvents MainDisplay As SplitContainer
    Public WithEvents Taskbar1 As Taskbar
    Public WithEvents Dashboard1 As Dashboard
    Public WithEvents WeekTaskbar1 As WeekTaskbar

    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        MainDisplay = New SplitContainer()
        Taskbar1 = New Taskbar()
        Dashboard1 = New Dashboard()
        WeekTaskbar1 = New WeekTaskbar()
        CType(MainDisplay, ComponentModel.ISupportInitialize).BeginInit()
        MainDisplay.Panel1.SuspendLayout()
        MainDisplay.Panel2.SuspendLayout()
        MainDisplay.SuspendLayout()
        SuspendLayout()
        ' 
        ' MainDisplay
        ' 
        MainDisplay.BackColor = Color.FromArgb(CByte(18), CByte(88), CByte(108))
        MainDisplay.Dock = DockStyle.Fill
        MainDisplay.Location = New Point(0, 0)
        MainDisplay.Margin = New Padding(3, 2, 3, 2)
        MainDisplay.Name = "MainDisplay"
        MainDisplay.Orientation = Orientation.Horizontal
        ' 
        ' MainDisplay.Panel1
        ' 
        MainDisplay.Panel1.Controls.Add(Taskbar1)
        ' 
        ' MainDisplay.Panel2
        ' 
        MainDisplay.Panel2.AutoScroll = True
        MainDisplay.Panel2.Controls.Add(Dashboard1)
        MainDisplay.Size = New Size(1104, 505)
        MainDisplay.SplitterDistance = 81
        MainDisplay.SplitterWidth = 1
        MainDisplay.TabIndex = 0
        ' 
        ' Taskbar1
        ' 
        Taskbar1.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Taskbar1.BorderStyle = BorderStyle.FixedSingle
        Taskbar1.Dock = DockStyle.Fill
        Taskbar1.Location = New Point(0, 0)
        Taskbar1.Margin = New Padding(2, 2, 2, 2)
        Taskbar1.Name = "Taskbar1"
        Taskbar1.Size = New Size(1104, 81)
        Taskbar1.TabIndex = 0
        ' 
        ' Dashboard1
        ' 
        Dashboard1.BackgroundImage = CType(resources.GetObject("Dashboard1.BackgroundImage"), Image)
        Dashboard1.BackgroundImageLayout = ImageLayout.Stretch
        Dashboard1.Dock = DockStyle.Fill
        Dashboard1.Location = New Point(0, 0)
        Dashboard1.Margin = New Padding(2, 2, 2, 2)
        Dashboard1.Name = "Dashboard1"
        Dashboard1.Size = New Size(1104, 423)
        Dashboard1.TabIndex = 1
        ' 
        ' WeekTaskbar1
        ' 
        WeekTaskbar1.AutoSize = True
        WeekTaskbar1.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        WeekTaskbar1.Location = New Point(0, 0)
        WeekTaskbar1.Name = "WeekTaskbar1"
        WeekTaskbar1.Size = New Size(1278, 106)
        WeekTaskbar1.TabIndex = 0
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        AutoSize = True
        ClientSize = New Size(1104, 505)
        Controls.Add(MainDisplay)
        Margin = New Padding(3, 2, 3, 2)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        MainDisplay.Panel1.ResumeLayout(False)
        MainDisplay.Panel2.ResumeLayout(False)
        CType(MainDisplay, ComponentModel.ISupportInitialize).EndInit()
        MainDisplay.ResumeLayout(False)
        ResumeLayout(False)

    End Sub



End Class
