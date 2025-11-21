<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CannibalsAndMissionaries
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CannibalsAndMissionaries))
        TitleLabel = New Label()
        BoatPictureBox = New PictureBox()
        GamePanel = New Panel()
        BoatRight = New Panel()
        BoatMissionary2 = New PictureBox()
        BoatCannibal2 = New PictureBox()
        BoatLeft = New Panel()
        BoatMissionary1 = New PictureBox()
        BoatCannibal1 = New PictureBox()
        LeftIslandPanel = New Panel()
        LeftMissionary1 = New PictureBox()
        LeftCannibal3 = New PictureBox()
        LeftMissionary2 = New PictureBox()
        LeftCannibal2 = New PictureBox()
        LeftMissionary3 = New PictureBox()
        LeftCannibal1 = New PictureBox()
        RightIslandPanel = New Panel()
        RightMissionary1 = New PictureBox()
        RightCannibal1 = New PictureBox()
        RightMissionary2 = New PictureBox()
        RightCannibal2 = New PictureBox()
        RightMissionary3 = New PictureBox()
        RightCannibal3 = New PictureBox()
        CrossRiverBtn = New Button()
        StatusPanel = New Panel()
        MovesLabel = New Label()
        StatusLabel = New Label()
        ResetBtn = New Button()
        InstructionsLabel = New Label()
        CType(BoatPictureBox, ComponentModel.ISupportInitialize).BeginInit()
        GamePanel.SuspendLayout()
        BoatRight.SuspendLayout()
        CType(BoatMissionary2, ComponentModel.ISupportInitialize).BeginInit()
        CType(BoatCannibal2, ComponentModel.ISupportInitialize).BeginInit()
        BoatLeft.SuspendLayout()
        CType(BoatMissionary1, ComponentModel.ISupportInitialize).BeginInit()
        CType(BoatCannibal1, ComponentModel.ISupportInitialize).BeginInit()
        LeftIslandPanel.SuspendLayout()
        CType(LeftMissionary1, ComponentModel.ISupportInitialize).BeginInit()
        CType(LeftCannibal3, ComponentModel.ISupportInitialize).BeginInit()
        CType(LeftMissionary2, ComponentModel.ISupportInitialize).BeginInit()
        CType(LeftCannibal2, ComponentModel.ISupportInitialize).BeginInit()
        CType(LeftMissionary3, ComponentModel.ISupportInitialize).BeginInit()
        CType(LeftCannibal1, ComponentModel.ISupportInitialize).BeginInit()
        RightIslandPanel.SuspendLayout()
        CType(RightMissionary1, ComponentModel.ISupportInitialize).BeginInit()
        CType(RightCannibal1, ComponentModel.ISupportInitialize).BeginInit()
        CType(RightMissionary2, ComponentModel.ISupportInitialize).BeginInit()
        CType(RightCannibal2, ComponentModel.ISupportInitialize).BeginInit()
        CType(RightMissionary3, ComponentModel.ISupportInitialize).BeginInit()
        CType(RightCannibal3, ComponentModel.ISupportInitialize).BeginInit()
        StatusPanel.SuspendLayout()
        SuspendLayout()
        ' 
        ' TitleLabel
        ' 
        TitleLabel.BackColor = Color.FromArgb(CByte(60), CByte(46), CByte(33))
        TitleLabel.BorderStyle = BorderStyle.FixedSingle
        TitleLabel.Dock = DockStyle.Top
        TitleLabel.Font = New Font("Segoe UI", 20F, FontStyle.Bold)
        TitleLabel.ForeColor = Color.FromArgb(CByte(255), CByte(215), CByte(0))
        TitleLabel.Location = New Point(0, 0)
        TitleLabel.Name = "TitleLabel"
        TitleLabel.Size = New Size(1200, 55)
        TitleLabel.TabIndex = 0
        TitleLabel.Text = "Level 1: First Crossing"
        TitleLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' BoatPictureBox
        ' 
        BoatPictureBox.Location = New Point(0, 0)
        BoatPictureBox.Name = "BoatPictureBox"
        BoatPictureBox.Size = New Size(100, 50)
        BoatPictureBox.TabIndex = 0
        BoatPictureBox.TabStop = False
        ' 
        ' GamePanel
        ' 
        GamePanel.BackColor = Color.FromArgb(CByte(135), CByte(206), CByte(235))
        GamePanel.BackgroundImage = CType(resources.GetObject("GamePanel.BackgroundImage"), Image)
        GamePanel.BackgroundImageLayout = ImageLayout.Stretch
        GamePanel.BorderStyle = BorderStyle.FixedSingle
        GamePanel.Controls.Add(BoatRight)
        GamePanel.Controls.Add(BoatLeft)
        GamePanel.Controls.Add(LeftIslandPanel)
        GamePanel.Controls.Add(RightIslandPanel)
        GamePanel.Location = New Point(20, 120)
        GamePanel.Name = "GamePanel"
        GamePanel.Size = New Size(1160, 450)
        GamePanel.TabIndex = 1
        ' 
        ' BoatRight
        ' 
        BoatRight.BackColor = Color.Transparent
        BoatRight.BackgroundImage = CType(resources.GetObject("BoatRight.BackgroundImage"), Image)
        BoatRight.BackgroundImageLayout = ImageLayout.None
        BoatRight.Controls.Add(BoatMissionary2)
        BoatRight.Controls.Add(BoatCannibal2)
        BoatRight.Location = New Point(606, 250)
        BoatRight.Name = "BoatRight"
        BoatRight.Size = New Size(214, 91)
        BoatRight.TabIndex = 35
        ' 
        ' BoatMissionary2
        ' 
        BoatMissionary2.BackColor = Color.Transparent
        BoatMissionary2.Cursor = Cursors.Hand
        BoatMissionary2.Location = New Point(46, -15)
        BoatMissionary2.Name = "BoatMissionary2"
        BoatMissionary2.Size = New Size(50, 70)
        BoatMissionary2.SizeMode = PictureBoxSizeMode.Zoom
        BoatMissionary2.TabIndex = 31
        BoatMissionary2.TabStop = False
        BoatMissionary2.Visible = False
        ' 
        ' BoatCannibal2
        ' 
        BoatCannibal2.BackColor = Color.Transparent
        BoatCannibal2.Cursor = Cursors.Hand
        BoatCannibal2.Location = New Point(116, -15)
        BoatCannibal2.Name = "BoatCannibal2"
        BoatCannibal2.Size = New Size(50, 70)
        BoatCannibal2.SizeMode = PictureBoxSizeMode.Zoom
        BoatCannibal2.TabIndex = 33
        BoatCannibal2.TabStop = False
        BoatCannibal2.Visible = False
        ' 
        ' BoatLeft
        ' 
        BoatLeft.BackColor = Color.Transparent
        BoatLeft.BackgroundImage = CType(resources.GetObject("BoatLeft.BackgroundImage"), Image)
        BoatLeft.BackgroundImageLayout = ImageLayout.None
        BoatLeft.Controls.Add(BoatMissionary1)
        BoatLeft.Controls.Add(BoatCannibal1)
        BoatLeft.Location = New Point(339, 250)
        BoatLeft.Name = "BoatLeft"
        BoatLeft.Size = New Size(204, 91)
        BoatLeft.TabIndex = 34
        ' 
        ' BoatMissionary1
        ' 
        BoatMissionary1.BackColor = Color.Transparent
        BoatMissionary1.Cursor = Cursors.Hand
        BoatMissionary1.Location = New Point(34, -15)
        BoatMissionary1.Name = "BoatMissionary1"
        BoatMissionary1.Size = New Size(50, 70)
        BoatMissionary1.SizeMode = PictureBoxSizeMode.Zoom
        BoatMissionary1.TabIndex = 30
        BoatMissionary1.TabStop = False
        BoatMissionary1.Visible = False
        ' 
        ' BoatCannibal1
        ' 
        BoatCannibal1.BackColor = Color.Transparent
        BoatCannibal1.Cursor = Cursors.Hand
        BoatCannibal1.Location = New Point(106, -15)
        BoatCannibal1.Name = "BoatCannibal1"
        BoatCannibal1.Size = New Size(50, 70)
        BoatCannibal1.SizeMode = PictureBoxSizeMode.Zoom
        BoatCannibal1.TabIndex = 32
        BoatCannibal1.TabStop = False
        BoatCannibal1.Visible = False
        ' 
        ' LeftIslandPanel
        ' 
        LeftIslandPanel.BackColor = Color.Transparent
        LeftIslandPanel.BorderStyle = BorderStyle.FixedSingle
        LeftIslandPanel.Controls.Add(LeftMissionary1)
        LeftIslandPanel.Controls.Add(LeftCannibal3)
        LeftIslandPanel.Controls.Add(LeftMissionary2)
        LeftIslandPanel.Controls.Add(LeftCannibal2)
        LeftIslandPanel.Controls.Add(LeftMissionary3)
        LeftIslandPanel.Controls.Add(LeftCannibal1)
        LeftIslandPanel.Location = New Point(20, 50)
        LeftIslandPanel.Name = "LeftIslandPanel"
        LeftIslandPanel.Size = New Size(290, 395)
        LeftIslandPanel.TabIndex = 0
        ' 
        ' LeftMissionary1
        ' 
        LeftMissionary1.BackColor = Color.Transparent
        LeftMissionary1.Cursor = Cursors.Hand
        LeftMissionary1.Image = CType(resources.GetObject("LeftMissionary1.Image"), Image)
        LeftMissionary1.Location = New Point(49, 151)
        LeftMissionary1.Name = "LeftMissionary1"
        LeftMissionary1.Size = New Size(60, 80)
        LeftMissionary1.SizeMode = PictureBoxSizeMode.Zoom
        LeftMissionary1.TabIndex = 10
        LeftMissionary1.TabStop = False
        ' 
        ' LeftCannibal3
        ' 
        LeftCannibal3.BackColor = Color.Transparent
        LeftCannibal3.Cursor = Cursors.Hand
        LeftCannibal3.Image = CType(resources.GetObject("LeftCannibal3.Image"), Image)
        LeftCannibal3.Location = New Point(189, 295)
        LeftCannibal3.Name = "LeftCannibal3"
        LeftCannibal3.Size = New Size(60, 80)
        LeftCannibal3.SizeMode = PictureBoxSizeMode.Zoom
        LeftCannibal3.TabIndex = 15
        LeftCannibal3.TabStop = False
        ' 
        ' LeftMissionary2
        ' 
        LeftMissionary2.BackColor = Color.Transparent
        LeftMissionary2.Cursor = Cursors.Hand
        LeftMissionary2.Image = CType(resources.GetObject("LeftMissionary2.Image"), Image)
        LeftMissionary2.Location = New Point(115, 133)
        LeftMissionary2.Name = "LeftMissionary2"
        LeftMissionary2.Size = New Size(60, 80)
        LeftMissionary2.SizeMode = PictureBoxSizeMode.Zoom
        LeftMissionary2.TabIndex = 11
        LeftMissionary2.TabStop = False
        ' 
        ' LeftCannibal2
        ' 
        LeftCannibal2.BackColor = Color.Transparent
        LeftCannibal2.Cursor = Cursors.Hand
        LeftCannibal2.Image = CType(resources.GetObject("LeftCannibal2.Image"), Image)
        LeftCannibal2.Location = New Point(115, 295)
        LeftCannibal2.Name = "LeftCannibal2"
        LeftCannibal2.Size = New Size(60, 80)
        LeftCannibal2.SizeMode = PictureBoxSizeMode.Zoom
        LeftCannibal2.TabIndex = 14
        LeftCannibal2.TabStop = False
        ' 
        ' LeftMissionary3
        ' 
        LeftMissionary3.BackColor = Color.Transparent
        LeftMissionary3.Cursor = Cursors.Hand
        LeftMissionary3.Image = CType(resources.GetObject("LeftMissionary3.Image"), Image)
        LeftMissionary3.Location = New Point(189, 133)
        LeftMissionary3.Name = "LeftMissionary3"
        LeftMissionary3.Size = New Size(60, 80)
        LeftMissionary3.SizeMode = PictureBoxSizeMode.Zoom
        LeftMissionary3.TabIndex = 12
        LeftMissionary3.TabStop = False
        ' 
        ' LeftCannibal1
        ' 
        LeftCannibal1.BackColor = Color.Transparent
        LeftCannibal1.Cursor = Cursors.Hand
        LeftCannibal1.Image = CType(resources.GetObject("LeftCannibal1.Image"), Image)
        LeftCannibal1.Location = New Point(49, 237)
        LeftCannibal1.Name = "LeftCannibal1"
        LeftCannibal1.Size = New Size(60, 80)
        LeftCannibal1.SizeMode = PictureBoxSizeMode.Zoom
        LeftCannibal1.TabIndex = 13
        LeftCannibal1.TabStop = False
        ' 
        ' RightIslandPanel
        ' 
        RightIslandPanel.BackColor = Color.Transparent
        RightIslandPanel.BorderStyle = BorderStyle.FixedSingle
        RightIslandPanel.Controls.Add(RightMissionary1)
        RightIslandPanel.Controls.Add(RightCannibal1)
        RightIslandPanel.Controls.Add(RightMissionary2)
        RightIslandPanel.Controls.Add(RightCannibal2)
        RightIslandPanel.Controls.Add(RightMissionary3)
        RightIslandPanel.Controls.Add(RightCannibal3)
        RightIslandPanel.Location = New Point(850, 50)
        RightIslandPanel.Name = "RightIslandPanel"
        RightIslandPanel.Size = New Size(290, 395)
        RightIslandPanel.TabIndex = 1
        ' 
        ' RightMissionary1
        ' 
        RightMissionary1.BackColor = Color.Transparent
        RightMissionary1.Cursor = Cursors.Hand
        RightMissionary1.Image = CType(resources.GetObject("RightMissionary1.Image"), Image)
        RightMissionary1.Location = New Point(64, 133)
        RightMissionary1.Name = "RightMissionary1"
        RightMissionary1.Size = New Size(60, 80)
        RightMissionary1.SizeMode = PictureBoxSizeMode.Zoom
        RightMissionary1.TabIndex = 20
        RightMissionary1.TabStop = False
        RightMissionary1.Visible = False
        ' 
        ' RightCannibal1
        ' 
        RightCannibal1.BackColor = Color.Transparent
        RightCannibal1.Cursor = Cursors.Hand
        RightCannibal1.Image = CType(resources.GetObject("RightCannibal1.Image"), Image)
        RightCannibal1.Location = New Point(109, 318)
        RightCannibal1.Name = "RightCannibal1"
        RightCannibal1.Size = New Size(60, 80)
        RightCannibal1.SizeMode = PictureBoxSizeMode.Zoom
        RightCannibal1.TabIndex = 23
        RightCannibal1.TabStop = False
        RightCannibal1.Visible = False
        ' 
        ' RightMissionary2
        ' 
        RightMissionary2.BackColor = Color.Transparent
        RightMissionary2.Cursor = Cursors.Hand
        RightMissionary2.Image = CType(resources.GetObject("RightMissionary2.Image"), Image)
        RightMissionary2.Location = New Point(140, 133)
        RightMissionary2.Name = "RightMissionary2"
        RightMissionary2.Size = New Size(60, 80)
        RightMissionary2.SizeMode = PictureBoxSizeMode.Zoom
        RightMissionary2.TabIndex = 21
        RightMissionary2.TabStop = False
        RightMissionary2.Visible = False
        ' 
        ' RightCannibal2
        ' 
        RightCannibal2.BackColor = Color.Transparent
        RightCannibal2.Cursor = Cursors.Hand
        RightCannibal2.Image = CType(resources.GetObject("RightCannibal2.Image"), Image)
        RightCannibal2.Location = New Point(179, 295)
        RightCannibal2.Name = "RightCannibal2"
        RightCannibal2.Size = New Size(60, 80)
        RightCannibal2.SizeMode = PictureBoxSizeMode.Zoom
        RightCannibal2.TabIndex = 24
        RightCannibal2.TabStop = False
        RightCannibal2.Visible = False
        ' 
        ' RightMissionary3
        ' 
        RightMissionary3.BackColor = Color.Transparent
        RightMissionary3.Cursor = Cursors.Hand
        RightMissionary3.Image = CType(resources.GetObject("RightMissionary3.Image"), Image)
        RightMissionary3.Location = New Point(206, 151)
        RightMissionary3.Name = "RightMissionary3"
        RightMissionary3.Size = New Size(60, 80)
        RightMissionary3.SizeMode = PictureBoxSizeMode.Zoom
        RightMissionary3.TabIndex = 22
        RightMissionary3.TabStop = False
        RightMissionary3.Visible = False
        ' 
        ' RightCannibal3
        ' 
        RightCannibal3.BackColor = Color.Transparent
        RightCannibal3.Cursor = Cursors.Hand
        RightCannibal3.Image = CType(resources.GetObject("RightCannibal3.Image"), Image)
        RightCannibal3.Location = New Point(225, 223)
        RightCannibal3.Name = "RightCannibal3"
        RightCannibal3.Size = New Size(60, 80)
        RightCannibal3.SizeMode = PictureBoxSizeMode.Zoom
        RightCannibal3.TabIndex = 25
        RightCannibal3.TabStop = False
        RightCannibal3.Visible = False
        ' 
        ' CrossRiverBtn
        ' 
        CrossRiverBtn.BackColor = Color.FromArgb(CByte(160), CByte(120), CByte(80))
        CrossRiverBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(112), CByte(86), CByte(60))
        CrossRiverBtn.FlatAppearance.BorderSize = 2
        CrossRiverBtn.FlatStyle = FlatStyle.Flat
        CrossRiverBtn.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        CrossRiverBtn.ForeColor = Color.White
        CrossRiverBtn.Location = New Point(490, 590)
        CrossRiverBtn.Name = "CrossRiverBtn"
        CrossRiverBtn.Size = New Size(220, 55)
        CrossRiverBtn.TabIndex = 2
        CrossRiverBtn.Text = "Go"
        CrossRiverBtn.UseVisualStyleBackColor = False
        ' 
        ' StatusPanel
        ' 
        StatusPanel.BackColor = Color.FromArgb(CByte(60), CByte(46), CByte(33))
        StatusPanel.BorderStyle = BorderStyle.FixedSingle
        StatusPanel.Controls.Add(MovesLabel)
        StatusPanel.Controls.Add(StatusLabel)
        StatusPanel.Controls.Add(ResetBtn)
        StatusPanel.Location = New Point(20, 660)
        StatusPanel.Name = "StatusPanel"
        StatusPanel.Size = New Size(1160, 60)
        StatusPanel.TabIndex = 3
        ' 
        ' MovesLabel
        ' 
        MovesLabel.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        MovesLabel.ForeColor = Color.White
        MovesLabel.Location = New Point(20, 10)
        MovesLabel.Name = "MovesLabel"
        MovesLabel.Size = New Size(200, 40)
        MovesLabel.TabIndex = 0
        MovesLabel.Text = "Moves: 0"
        MovesLabel.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' StatusLabel
        ' 
        StatusLabel.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        StatusLabel.ForeColor = Color.FromArgb(CByte(144), CByte(238), CByte(144))
        StatusLabel.Location = New Point(400, 10)
        StatusLabel.Name = "StatusLabel"
        StatusLabel.Size = New Size(350, 40)
        StatusLabel.TabIndex = 1
        StatusLabel.Text = "Status: Playing"
        StatusLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ResetBtn
        ' 
        ResetBtn.BackColor = Color.FromArgb(CByte(180), CByte(100), CByte(50))
        ResetBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(112), CByte(86), CByte(60))
        ResetBtn.FlatStyle = FlatStyle.Flat
        ResetBtn.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        ResetBtn.ForeColor = Color.White
        ResetBtn.Location = New Point(980, 8)
        ResetBtn.Name = "ResetBtn"
        ResetBtn.Size = New Size(160, 45)
        ResetBtn.TabIndex = 2
        ResetBtn.Text = "RESET GAME"
        ResetBtn.UseVisualStyleBackColor = False
        ' 
        ' InstructionsLabel
        ' 
        InstructionsLabel.BackColor = Color.FromArgb(CByte(60), CByte(46), CByte(33))
        InstructionsLabel.BorderStyle = BorderStyle.FixedSingle
        InstructionsLabel.Font = New Font("Segoe UI", 11F)
        InstructionsLabel.ForeColor = Color.FromArgb(CByte(255), CByte(215), CByte(180))
        InstructionsLabel.Location = New Point(20, 65)
        InstructionsLabel.Name = "InstructionsLabel"
        InstructionsLabel.Size = New Size(1160, 45)
        InstructionsLabel.TabIndex = 4
        InstructionsLabel.Text = "Click characters to board the boat (max 2), then click Go. Don't let devils outnumber angels on either side!"
        InstructionsLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' CannibalsAndMissionaries
        ' 
        AutoScaleDimensions = New SizeF(120F, 120F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(112), CByte(86), CByte(60))
        Controls.Add(InstructionsLabel)
        Controls.Add(StatusPanel)
        Controls.Add(CrossRiverBtn)
        Controls.Add(GamePanel)
        Controls.Add(TitleLabel)
        Name = "CannibalsAndMissionaries"
        Size = New Size(1200, 740)
        CType(BoatPictureBox, ComponentModel.ISupportInitialize).EndInit()
        GamePanel.ResumeLayout(False)
        BoatRight.ResumeLayout(False)
        CType(BoatMissionary2, ComponentModel.ISupportInitialize).EndInit()
        CType(BoatCannibal2, ComponentModel.ISupportInitialize).EndInit()
        BoatLeft.ResumeLayout(False)
        CType(BoatMissionary1, ComponentModel.ISupportInitialize).EndInit()
        CType(BoatCannibal1, ComponentModel.ISupportInitialize).EndInit()
        LeftIslandPanel.ResumeLayout(False)
        CType(LeftMissionary1, ComponentModel.ISupportInitialize).EndInit()
        CType(LeftCannibal3, ComponentModel.ISupportInitialize).EndInit()
        CType(LeftMissionary2, ComponentModel.ISupportInitialize).EndInit()
        CType(LeftCannibal2, ComponentModel.ISupportInitialize).EndInit()
        CType(LeftMissionary3, ComponentModel.ISupportInitialize).EndInit()
        CType(LeftCannibal1, ComponentModel.ISupportInitialize).EndInit()
        RightIslandPanel.ResumeLayout(False)
        CType(RightMissionary1, ComponentModel.ISupportInitialize).EndInit()
        CType(RightCannibal1, ComponentModel.ISupportInitialize).EndInit()
        CType(RightMissionary2, ComponentModel.ISupportInitialize).EndInit()
        CType(RightCannibal2, ComponentModel.ISupportInitialize).EndInit()
        CType(RightMissionary3, ComponentModel.ISupportInitialize).EndInit()
        CType(RightCannibal3, ComponentModel.ISupportInitialize).EndInit()
        StatusPanel.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents TitleLabel As Label
    Friend WithEvents GamePanel As Panel
    Friend WithEvents LeftIslandPanel As Panel
    Friend WithEvents RightIslandPanel As Panel
    Friend WithEvents LeftMissionary2 As PictureBox
    Friend WithEvents LeftMissionary3 As PictureBox
    Friend WithEvents LeftCannibal1 As PictureBox
    Friend WithEvents LeftCannibal2 As PictureBox
    Friend WithEvents LeftCannibal3 As PictureBox
    Friend WithEvents RightMissionary1 As PictureBox
    Friend WithEvents RightMissionary2 As PictureBox
    Friend WithEvents RightMissionary3 As PictureBox
    Friend WithEvents RightCannibal1 As PictureBox
    Friend WithEvents RightCannibal2 As PictureBox
    Friend WithEvents RightCannibal3 As PictureBox
    Friend WithEvents BoatMissionary1 As PictureBox
    Friend WithEvents BoatMissionary2 As PictureBox
    Friend WithEvents BoatCannibal1 As PictureBox
    Friend WithEvents BoatCannibal2 As PictureBox
    Friend WithEvents CrossRiverBtn As Button
    Friend WithEvents StatusPanel As Panel
    Friend WithEvents MovesLabel As Label
    Friend WithEvents StatusLabel As Label
    Friend WithEvents ResetBtn As Button
    Friend WithEvents InstructionsLabel As Label
    Friend WithEvents BoatPictureBox As PictureBox
    Friend WithEvents LeftMissionary1 As PictureBox
    Friend WithEvents BoatLeft As Panel
    Friend WithEvents BoatRight As Panel

End Class
