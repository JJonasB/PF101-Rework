Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddHandler Dashboard1.MidtermBtn.Click, AddressOf MidtermBtn_Click
        AddHandler Dashboard1.FinalsBtn.Click, AddressOf FinalsBtn_Click
        AddHandler Taskbar1.MidtermsBtn.Click, AddressOf MidtermBtn_Click
        AddHandler Taskbar1.FinalsBtn.Click, AddressOf FinalsBtn_Click
        AddHandler Taskbar1.AboutMeBtn.Click, AddressOf AboutMe_Click
        AddHandler Taskbar1.ExitBtn.Click, AddressOf Me.Close
        AddHandler WeekTaskbar1.MidtermBtn.Click, AddressOf MidtermBtn_Click
    End Sub

    Dim DisplayMidterm As New MidtermSelect
    'Dim DisplayFinals As New FinalsSelect

    '' I reused this function from my previous project.
    Public Sub LoadForm(PanelLoad As Object) '' takes class(object)
        PanelLoad.Dock = DockStyle.Fill
        MainDisplay.Panel2.Controls.Clear()
        MainDisplay.Panel2.Controls.Add(PanelLoad) ''Loads it in panel2. 
    End Sub

    Private Sub MidtermBtn_Click(sender As Object, e As EventArgs)
        LoadForm(DisplayMidterm)
    End Sub

    Private Sub FinalsBtn_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Finals Button Clicked")
    End Sub

    Private Sub AboutMe_Click()
        MessageBox.Show("About Me Clicked")
    End Sub

    Public Sub LoadWeek(DisplayForms As Object)
        LoadForm(DisplayForms)

    End Sub
End Class
