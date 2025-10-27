Public Class MidtermSelect
    Public p1 As New Week1
    Public p2 As New Week2
    Public p3 As New Week3
    Public p4 As New Week4
    Public p5 As New Week5
    Public p6 As New Week6
    Public p7 As New WeekRef
    Public p8 As New Week8

    Private hoverColor As Color = Color.FromArgb(0, 211, 243)
    Private normalColor As Color = Color.FromArgb(18, 88, 108)
    Private hoverLabelColor As Color = Color.White
    Private normalLabelColor As Color = Color.FromArgb(0, 211, 243)

    ' Load event to setup enhancements
    Private Sub MidtermSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupButtonHoverEffects()
        EnablePictureBoxClicks()
    End Sub

    ' Setup dynamic border color changes on hover
    Private Sub SetupButtonHoverEffects()
        ' Week 1
        AddHandler Week1Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, CodeIcon, Label1, Label2)
        AddHandler Week1Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, CodeIcon, Label1, Label2)

        ' Week 2
        AddHandler Week2Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox1, Label3, Label4)
        AddHandler Week2Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox1, Label3, Label4)

        ' Week 3
        AddHandler Week3Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox2, Label5, Label7)
        AddHandler Week3Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox2, Label5, Label7)

        ' Week 4
        AddHandler Week4Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox3, Label6, Label8)
        AddHandler Week4Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox3, Label6, Label8)

        ' Week 5
        AddHandler Week5Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox4, Label9, Label13)
        AddHandler Week5Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox4, Label9, Label13)

        ' Week 6
        AddHandler Week6Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox5, Label11, Label15)
        AddHandler Week6Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox5, Label11, Label15)

        ' Week 7
        AddHandler Week7Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox6, Label10, Label14)
        AddHandler Week7Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox6, Label10, Label14)

        ' Week 8
        AddHandler Week8Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox7, Label12, Label16)
        AddHandler Week8Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox7, Label12, Label16)
    End Sub

    ' Enable clicking on PictureBox icons to navigate to weeks
    Private Sub EnablePictureBoxClicks()
        ' Enable the PictureBoxes
        CodeIcon.Enabled = True
        PictureBox1.Enabled = True
        PictureBox2.Enabled = True
        PictureBox3.Enabled = True
        PictureBox4.Enabled = True
        PictureBox5.Enabled = True
        PictureBox6.Enabled = True
        PictureBox7.Enabled = True

        ' Add click handlers
        AddHandler CodeIcon.Click, AddressOf Week1Icon_Click
        AddHandler PictureBox1.Click, AddressOf Week2Icon_Click
        AddHandler PictureBox2.Click, AddressOf Week3Icon_Click
        AddHandler PictureBox3.Click, AddressOf Week4Icon_Click
        AddHandler PictureBox4.Click, AddressOf Week5Icon_Click
        AddHandler PictureBox5.Click, AddressOf Week6Icon_Click
        AddHandler PictureBox6.Click, AddressOf Week7Icon_Click
        AddHandler PictureBox7.Click, AddressOf Week8Icon_Click

        ' Change cursor to hand pointer
        CodeIcon.Cursor = Cursors.Hand
        PictureBox1.Cursor = Cursors.Hand
        PictureBox2.Cursor = Cursors.Hand
        PictureBox3.Cursor = Cursors.Hand
        PictureBox4.Cursor = Cursors.Hand
        PictureBox5.Cursor = Cursors.Hand
        PictureBox6.Cursor = Cursors.Hand
        PictureBox7.Cursor = Cursors.Hand
    End Sub

    ' Enhanced hover effect handlers with label and icon color changes
    Private Sub WeekBtn_MouseEnter(sender As Object, e As EventArgs, icon As PictureBox, titleLabel As Label, descLabel As Label)
        Dim btn As Button = CType(sender, Button)
        btn.FlatAppearance.BorderColor = hoverColor
        btn.FlatAppearance.BorderSize = 2
        btn.BackColor = Color.FromArgb(30, 40, 55)

        ' Change label colors
        titleLabel.ForeColor = hoverLabelColor
        descLabel.ForeColor = hoverLabelColor

        ' Brighten icon (optional effect)
        icon.BackColor = Color.FromArgb(30, 40, 55)
    End Sub

    Private Sub WeekBtn_MouseLeave(sender As Object, e As EventArgs, icon As PictureBox, titleLabel As Label, descLabel As Label)
        Dim btn As Button = CType(sender, Button)
        btn.FlatAppearance.BorderColor = normalColor
        btn.FlatAppearance.BorderSize = 1
        btn.BackColor = Color.FromArgb(26, 35, 50)

        ' Restore label colors
        titleLabel.ForeColor = normalLabelColor
        descLabel.ForeColor = normalLabelColor

        ' Restore icon background
        icon.BackColor = Color.FromArgb(26, 35, 50)
    End Sub

    ' Button click handlers
    Private Sub Week1Btn_Click(sender As Object, e As EventArgs) Handles Week1Btn.Click
        LoadWeek(p1)
    End Sub

    Private Sub Week2Btn_Click(sender As Object, e As EventArgs) Handles Week2Btn.Click
        LoadWeek(p2)
    End Sub

    Private Sub Week3Btn_Click(sender As Object, e As EventArgs) Handles Week3Btn.Click
        LoadWeek(p3)
    End Sub

    Private Sub Week4Btn_Click(sender As Object, e As EventArgs) Handles Week4Btn.Click
        LoadWeek(p4)
    End Sub

    Private Sub Week5Btn_Click(sender As Object, e As EventArgs) Handles Week5Btn.Click
        LoadWeek(p5)
    End Sub

    Private Sub Week6Btn_Click(sender As Object, e As EventArgs) Handles Week6Btn.Click
        LoadWeek(p6)
    End Sub

    Private Sub Week7Btn_Click(sender As Object, e As EventArgs) Handles Week7Btn.Click
        LoadWeek(p7)
    End Sub

    Private Sub Week8Btn_Click(sender As Object, e As EventArgs) Handles Week8Btn.Click
        LoadWeek(p8)
    End Sub

    ' PictureBox icon click handlers
    Private Sub Week1Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p1)
    End Sub

    Private Sub Week2Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p2)
    End Sub

    Private Sub Week3Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p3)
    End Sub

    Private Sub Week4Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p4)
    End Sub

    Private Sub Week5Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p5)
    End Sub

    Private Sub Week6Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p6)
    End Sub

    Private Sub Week7Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p7)
    End Sub

    Private Sub Week8Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p8)
    End Sub
End Class
