<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ThreeAngel_Devils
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ThreeAngel_Devils))
        GameCanvas = New PictureBox()
        GameLoopTimer = New Timer(components)
        LevelTimer = New Timer(components)
        TitleLabel = New Label()
        LivesLabel = New Label()
        TimerLabel = New Label()
        MessageLabel = New Label()
        StartButton = New Button()
        PauseButton = New Button()
        ResetButton = New Button()
        Level1Button = New Button()
        Level2Button = New Button()
        Level3Button = New Button()
        InstructionsLabel = New Label()
        AngelCountLabel = New Label()
        DevilCountLabel = New Label()
        StatusPanel = New Panel()
        ControlsPanel = New Panel()
        CloseButton = New Button()
        CType(GameCanvas, ComponentModel.ISupportInitialize).BeginInit()
        StatusPanel.SuspendLayout()
        ControlsPanel.SuspendLayout()
        SuspendLayout()
        ' 
        ' GameCanvas
        ' 
        GameCanvas.BackColor = Color.FromArgb(CByte(20), CByte(30), CByte(48))
        GameCanvas.BorderStyle = BorderStyle.FixedSingle
        GameCanvas.Location = New Point(27, 123)
        GameCanvas.Margin = New Padding(4, 5, 4, 5)
        GameCanvas.Name = "GameCanvas"
        GameCanvas.Size = New Size(1066, 922)
        GameCanvas.TabIndex = 0
        GameCanvas.TabStop = False
        ' 
        ' GameLoopTimer
        ' 
        GameLoopTimer.Interval = 16
        ' 
        ' LevelTimer
        ' 
        LevelTimer.Interval = 1000
        ' 
        ' TitleLabel
        ' 
        TitleLabel.AutoSize = True
        TitleLabel.Font = New Font("Segoe UI", 20F, FontStyle.Bold)
        TitleLabel.ForeColor = Color.FromArgb(CByte(255), CByte(215), CByte(0))
        TitleLabel.Location = New Point(333, 31)
        TitleLabel.Margin = New Padding(4, 0, 4, 0)
        TitleLabel.Name = "TitleLabel"
        TitleLabel.Size = New Size(361, 46)
        TitleLabel.TabIndex = 1
        TitleLabel.Text = "3 Devils and 3 Angels"
        ' 
        ' LivesLabel
        ' 
        LivesLabel.AutoSize = True
        LivesLabel.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        LivesLabel.ForeColor = Color.FromArgb(CByte(255), CByte(99), CByte(71))
        LivesLabel.Location = New Point(13, 15)
        LivesLabel.Margin = New Padding(4, 0, 4, 0)
        LivesLabel.Name = "LivesLabel"
        LivesLabel.Size = New Size(116, 28)
        LivesLabel.TabIndex = 2
        LivesLabel.Text = "❤ Lives: 3"
        ' 
        ' TimerLabel
        ' 
        TimerLabel.AutoSize = True
        TimerLabel.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        TimerLabel.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        TimerLabel.Location = New Point(907, 15)
        TimerLabel.Margin = New Padding(4, 0, 4, 0)
        TimerLabel.Name = "TimerLabel"
        TimerLabel.Size = New Size(103, 28)
        TimerLabel.TabIndex = 3
        TimerLabel.Text = "Time: 30s"
        TimerLabel.Visible = False
        ' 
        ' MessageLabel
        ' 
        MessageLabel.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        MessageLabel.ForeColor = Color.FromArgb(CByte(255), CByte(215), CByte(0))
        MessageLabel.Location = New Point(267, 15)
        MessageLabel.Margin = New Padding(4, 0, 4, 0)
        MessageLabel.Name = "MessageLabel"
        MessageLabel.Size = New Size(533, 46)
        MessageLabel.TabIndex = 4
        MessageLabel.Text = "Select a level to begin"
        MessageLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' StartButton
        ' 
        StartButton.BackColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        StartButton.FlatStyle = FlatStyle.Flat
        StartButton.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        StartButton.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        StartButton.Location = New Point(13, 15)
        StartButton.Margin = New Padding(4, 5, 4, 5)
        StartButton.Name = "StartButton"
        StartButton.Size = New Size(133, 62)
        StartButton.TabIndex = 5
        StartButton.Text = "Start"
        StartButton.UseVisualStyleBackColor = False
        ' 
        ' PauseButton
        ' 
        PauseButton.BackColor = Color.FromArgb(CByte(251), CByte(191), CByte(36))
        PauseButton.Enabled = False
        PauseButton.FlatStyle = FlatStyle.Flat
        PauseButton.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        PauseButton.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        PauseButton.Location = New Point(160, 15)
        PauseButton.Margin = New Padding(4, 5, 4, 5)
        PauseButton.Name = "PauseButton"
        PauseButton.Size = New Size(133, 62)
        PauseButton.TabIndex = 6
        PauseButton.Text = "Pause"
        PauseButton.UseVisualStyleBackColor = False
        ' 
        ' ResetButton
        ' 
        ResetButton.BackColor = Color.FromArgb(CByte(239), CByte(68), CByte(68))
        ResetButton.FlatStyle = FlatStyle.Flat
        ResetButton.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        ResetButton.ForeColor = Color.White
        ResetButton.Location = New Point(307, 15)
        ResetButton.Margin = New Padding(4, 5, 4, 5)
        ResetButton.Name = "ResetButton"
        ResetButton.Size = New Size(133, 62)
        ResetButton.TabIndex = 7
        ResetButton.Text = "Reset"
        ResetButton.UseVisualStyleBackColor = False
        ' 
        ' Level1Button
        ' 
        Level1Button.BackColor = Color.FromArgb(CByte(34), CByte(197), CByte(94))
        Level1Button.FlatStyle = FlatStyle.Flat
        Level1Button.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Level1Button.ForeColor = Color.White
        Level1Button.Location = New Point(480, 15)
        Level1Button.Margin = New Padding(4, 5, 4, 5)
        Level1Button.Name = "Level1Button"
        Level1Button.Size = New Size(160, 62)
        Level1Button.TabIndex = 8
        Level1Button.Text = "Level 1" & vbCrLf & "Crossing Practice"
        Level1Button.UseVisualStyleBackColor = False
        ' 
        ' Level2Button
        ' 
        Level2Button.BackColor = Color.FromArgb(CByte(251), CByte(191), CByte(36))
        Level2Button.FlatStyle = FlatStyle.Flat
        Level2Button.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Level2Button.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        Level2Button.Location = New Point(653, 15)
        Level2Button.Margin = New Padding(4, 5, 4, 5)
        Level2Button.Name = "Level2Button"
        Level2Button.Size = New Size(160, 62)
        Level2Button.TabIndex = 9
        Level2Button.Text = "Level 2" & vbCrLf & "Beat the Clock"
        Level2Button.UseVisualStyleBackColor = False
        ' 
        ' Level3Button
        ' 
        Level3Button.BackColor = Color.FromArgb(CByte(239), CByte(68), CByte(68))
        Level3Button.FlatStyle = FlatStyle.Flat
        Level3Button.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Level3Button.ForeColor = Color.White
        Level3Button.Location = New Point(827, 15)
        Level3Button.Margin = New Padding(4, 5, 4, 5)
        Level3Button.Name = "Level3Button"
        Level3Button.Size = New Size(160, 62)
        Level3Button.TabIndex = 10
        Level3Button.Text = "Level 3" & vbCrLf & "Overrun"
        Level3Button.UseVisualStyleBackColor = False
        ' 
        ' InstructionsLabel
        ' 
        InstructionsLabel.Font = New Font("Segoe UI", 9F)
        InstructionsLabel.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        InstructionsLabel.Location = New Point(1120, 123)
        InstructionsLabel.Margin = New Padding(4, 0, 4, 0)
        InstructionsLabel.Name = "InstructionsLabel"
        InstructionsLabel.Size = New Size(333, 308)
        InstructionsLabel.TabIndex = 11
        InstructionsLabel.Text = resources.GetString("InstructionsLabel.Text")
        ' 
        ' AngelCountLabel
        ' 
        AngelCountLabel.AutoSize = True
        AngelCountLabel.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        AngelCountLabel.ForeColor = Color.FromArgb(CByte(255), CByte(215), CByte(0))
        AngelCountLabel.Location = New Point(13, 62)
        AngelCountLabel.Margin = New Padding(4, 0, 4, 0)
        AngelCountLabel.Name = "AngelCountLabel"
        AngelCountLabel.Size = New Size(131, 23)
        AngelCountLabel.TabIndex = 12
        AngelCountLabel.Text = "👼 Angels: 0/3"
        ' 
        ' DevilCountLabel
        ' 
        DevilCountLabel.AutoSize = True
        DevilCountLabel.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        DevilCountLabel.ForeColor = Color.FromArgb(CByte(239), CByte(68), CByte(68))
        DevilCountLabel.Location = New Point(907, 62)
        DevilCountLabel.Margin = New Padding(4, 0, 4, 0)
        DevilCountLabel.Name = "DevilCountLabel"
        DevilCountLabel.Size = New Size(107, 23)
        DevilCountLabel.TabIndex = 13
        DevilCountLabel.Text = "😈 Devils: 3"
        ' 
        ' StatusPanel
        ' 
        StatusPanel.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        StatusPanel.BorderStyle = BorderStyle.FixedSingle
        StatusPanel.Controls.Add(LivesLabel)
        StatusPanel.Controls.Add(DevilCountLabel)
        StatusPanel.Controls.Add(TimerLabel)
        StatusPanel.Controls.Add(AngelCountLabel)
        StatusPanel.Controls.Add(MessageLabel)
        StatusPanel.Location = New Point(27, 1062)
        StatusPanel.Margin = New Padding(4, 5, 4, 5)
        StatusPanel.Name = "StatusPanel"
        StatusPanel.Size = New Size(1066, 107)
        StatusPanel.TabIndex = 14
        ' 
        ' ControlsPanel
        ' 
        ControlsPanel.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        ControlsPanel.BorderStyle = BorderStyle.FixedSingle
        ControlsPanel.Controls.Add(CloseButton)
        ControlsPanel.Controls.Add(StartButton)
        ControlsPanel.Controls.Add(PauseButton)
        ControlsPanel.Controls.Add(ResetButton)
        ControlsPanel.Controls.Add(Level1Button)
        ControlsPanel.Controls.Add(Level2Button)
        ControlsPanel.Controls.Add(Level3Button)
        ControlsPanel.Location = New Point(27, 1185)
        ControlsPanel.Margin = New Padding(4, 5, 4, 5)
        ControlsPanel.Name = "ControlsPanel"
        ControlsPanel.Size = New Size(1066, 91)
        ControlsPanel.TabIndex = 15
        ' 
        ' CloseButton
        ' 
        CloseButton.BackColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        CloseButton.FlatStyle = FlatStyle.Flat
        CloseButton.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        CloseButton.ForeColor = Color.White
        CloseButton.Location = New Point(1000, 15)
        CloseButton.Margin = New Padding(4, 5, 4, 5)
        CloseButton.Name = "CloseButton"
        CloseButton.Size = New Size(53, 62)
        CloseButton.TabIndex = 11
        CloseButton.Text = "✕"
        CloseButton.UseVisualStyleBackColor = False
        ' 
        ' ThreeAngel_Devils
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        Controls.Add(ControlsPanel)
        Controls.Add(StatusPanel)
        Controls.Add(InstructionsLabel)
        Controls.Add(TitleLabel)
        Controls.Add(GameCanvas)
        Margin = New Padding(4, 5, 4, 5)
        Name = "ThreeAngel_Devils"
        Size = New Size(1467, 1308)
        CType(GameCanvas, ComponentModel.ISupportInitialize).EndInit()
        StatusPanel.ResumeLayout(False)
        StatusPanel.PerformLayout()
        ControlsPanel.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents GameCanvas As PictureBox
    Friend WithEvents GameLoopTimer As Timer
    Friend WithEvents LevelTimer As Timer
    Friend WithEvents TitleLabel As Label
    Friend WithEvents LivesLabel As Label
    Friend WithEvents TimerLabel As Label
    Friend WithEvents MessageLabel As Label
    Friend WithEvents StartButton As Button
    Friend WithEvents PauseButton As Button
    Friend WithEvents ResetButton As Button
    Friend WithEvents Level1Button As Button
    Friend WithEvents Level2Button As Button
    Friend WithEvents Level3Button As Button
    Friend WithEvents InstructionsLabel As Label
    Friend WithEvents AngelCountLabel As Label
    Friend WithEvents DevilCountLabel As Label
    Friend WithEvents StatusPanel As Panel
    Friend WithEvents ControlsPanel As Panel
    Friend WithEvents CloseButton As Button

End Class
