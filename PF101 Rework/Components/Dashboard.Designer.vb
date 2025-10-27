<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        Panel1 = New AnimatedPicturePanel()
        FinalsBtn = New Button()
        MidtermBtn = New Button()
        Label1 = New Label()
        WelcomeText = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.AnimationEnabled = True
        Panel1.BackColor = Color.FromArgb(CByte(200), CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(Panel1, "Panel1")
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(FinalsBtn)
        Panel1.Controls.Add(MidtermBtn)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(WelcomeText)
        Panel1.DarkenAmount = 128
        Panel1.Image = My.Resources.Resources.Animation
        Panel1.ImageLayout = ImageLayout.Stretch
        Panel1.Name = "Panel1"
        Panel1.ScrollSpeedX = 0
        Panel1.ScrollSpeedY = 0
        ' 
        ' FinalsBtn
        ' 
        FinalsBtn.BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(50))
        resources.ApplyResources(FinalsBtn, "FinalsBtn")
        FinalsBtn.ForeColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        FinalsBtn.Name = "FinalsBtn"
        FinalsBtn.Tag = "FinalsBtn"
        FinalsBtn.UseVisualStyleBackColor = False
        ' 
        ' MidtermBtn
        ' 
        MidtermBtn.BackColor = Color.FromArgb(CByte(34), CByte(211), CByte(238))
        MidtermBtn.CausesValidation = False
        MidtermBtn.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(211), CByte(242))
        resources.ApplyResources(MidtermBtn, "MidtermBtn")
        MidtermBtn.ForeColor = Color.White
        MidtermBtn.Name = "MidtermBtn"
        MidtermBtn.Tag = "MidtermBtn"
        MidtermBtn.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        resources.ApplyResources(Label1, "Label1")
        Label1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(211), CByte(243))
        Label1.Name = "Label1"
        ' 
        ' WelcomeText
        ' 
        resources.ApplyResources(WelcomeText, "WelcomeText")
        WelcomeText.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        WelcomeText.ForeColor = Color.FromArgb(CByte(0), CByte(211), CByte(243))
        WelcomeText.Name = "WelcomeText"
        ' 
        ' Dashboard
        ' 
        resources.ApplyResources(Me, "$this")
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(Panel1)
        DoubleBuffered = True
        Name = "Dashboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As AnimatedPicturePanel
    Friend WithEvents WelcomeText As Label
    Friend WithEvents Label1 As Label
    Public WithEvents FinalsBtn As Button
    Public WithEvents MidtermBtn As Button

End Class
