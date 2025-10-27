Public Class FinalsSelect
    Public p10 As New Week10
    Public p11_12 As New Week11_12
    Public p13 As New Week13
    Public p14_15 As New Week14_15
    Public p16 As New Week16

    Private hoverColor As Color = Color.FromArgb(0, 211, 243)
    Private normalColor As Color = Color.FromArgb(18, 88, 108)
    Private hoverLabelColor As Color = Color.White
    Private normalLabelColor As Color = Color.FromArgb(0, 211, 243)

    Private Sub FinalsSelect_Load(sender As Object, e As EventArgs) Handles Me.Load
        SetupButtonHoverEffects()
        EnablePictureBoxClicks()
    End Sub

    Private Sub SetupButtonHoverEffects()
        AddHandler Week10Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox10, Label3, Label4)
        AddHandler Week10Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox10, Label3, Label4)
        AddHandler Week11_12Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox11, Label5, Label7)
        AddHandler Week11_12Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox11, Label5, Label7)
        AddHandler Week13Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox13, Label6, Label8)
        AddHandler Week13Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox13, Label6, Label8)
        AddHandler Week14_15Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox14, Label9, Label13)
        AddHandler Week14_15Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox14, Label9, Label13)
        AddHandler Week16Btn.MouseEnter, Sub(s, e) WeekBtn_MouseEnter(s, e, PictureBox16, Label11, Label15)
        AddHandler Week16Btn.MouseLeave, Sub(s, e) WeekBtn_MouseLeave(s, e, PictureBox16, Label11, Label15)
    End Sub

    Private Sub EnablePictureBoxClicks()
        PictureBox10.Enabled = True
        PictureBox11.Enabled = True
        PictureBox13.Enabled = True
        PictureBox14.Enabled = True
        PictureBox16.Enabled = True

        AddHandler PictureBox10.Click, AddressOf Week10Icon_Click
        AddHandler PictureBox11.Click, AddressOf Week11_12Icon_Click
        AddHandler PictureBox13.Click, AddressOf Week13Icon_Click
        AddHandler PictureBox14.Click, AddressOf Week14_15Icon_Click
        AddHandler PictureBox16.Click, AddressOf Week16Icon_Click

        PictureBox10.Cursor = Cursors.Hand
        PictureBox11.Cursor = Cursors.Hand
        PictureBox13.Cursor = Cursors.Hand
        PictureBox14.Cursor = Cursors.Hand
        PictureBox16.Cursor = Cursors.Hand
    End Sub

    Private Sub WeekBtn_MouseEnter(sender As Object, e As EventArgs, icon As PictureBox, titleLabel As Label, descLabel As Label)
        Dim btn As Button = CType(sender, Button)
        btn.FlatAppearance.BorderColor = hoverColor
        btn.FlatAppearance.BorderSize = 2
        btn.BackColor = Color.FromArgb(30, 40, 55)
        titleLabel.ForeColor = hoverLabelColor
        descLabel.ForeColor = hoverLabelColor
        icon.BackColor = Color.FromArgb(30, 40, 55)
    End Sub

    Private Sub WeekBtn_MouseLeave(sender As Object, e As EventArgs, icon As PictureBox, titleLabel As Label, descLabel As Label)
        Dim btn As Button = CType(sender, Button)
        btn.FlatAppearance.BorderColor = normalColor
        btn.FlatAppearance.BorderSize = 1
        btn.BackColor = Color.FromArgb(26, 35, 50)
        titleLabel.ForeColor = normalLabelColor
        descLabel.ForeColor = normalLabelColor
        icon.BackColor = Color.FromArgb(26, 35, 50)
    End Sub

    Private Sub Week10Btn_Click(sender As Object, e As EventArgs) Handles Week10Btn.Click
        LoadWeek(p10)
    End Sub

    Private Sub Week11_12Btn_Click(sender As Object, e As EventArgs) Handles Week11_12Btn.Click
        LoadWeek(p11_12)
    End Sub

    Private Sub Week13Btn_Click(sender As Object, e As EventArgs) Handles Week13Btn.Click
        LoadWeek(p13)
    End Sub

    Private Sub Week14_15Btn_Click(sender As Object, e As EventArgs) Handles Week14_15Btn.Click
        LoadWeek(p14_15)
    End Sub

    Private Sub Week16Btn_Click(sender As Object, e As EventArgs) Handles Week16Btn.Click
        LoadWeek(p16)
    End Sub

    Private Sub Week10Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p10)
    End Sub

    Private Sub Week11_12Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p11_12)
    End Sub

    Private Sub Week13Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p13)
    End Sub

    Private Sub Week14_15Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p14_15)
    End Sub

    Private Sub Week16Icon_Click(sender As Object, e As EventArgs)
        LoadWeek(p16)
    End Sub
End Class
