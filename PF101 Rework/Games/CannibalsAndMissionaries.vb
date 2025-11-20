Public Class CannibalsAndMissionaries

    ' === THEME COLORS ===
    Private Shared ReadOnly ThemeSuccess As Color = Color.FromArgb(144, 238, 144)
    Private Shared ReadOnly ThemeError As Color = Color.FromArgb(220, 80, 80)
    Private Shared ReadOnly ThemeGold As Color = Color.FromArgb(255, 215, 0)
    Private Shared ReadOnly ThemeInfo As Color = Color.FromArgb(255, 215, 180)

    ' === GAME STATE ===
    Private LeftMissionaries As Integer
    Private LeftCannibals As Integer
    Private RightMissionaries As Integer
    Private RightCannibals As Integer
    Private MoveCount As Integer
    Private BoatOnLeftSide As Boolean
    Private GameWon As Boolean
    Private GameLost As Boolean
    Private BoatPassenger1Type As String
    Private BoatPassenger2Type As String
    Private CurrentLevel As Integer = 1

    ' === LEVEL 2 TIMER ===
    Private WithEvents GameTimer As Timer
    Private TimeRemaining As Integer
    Private Const Level2TimeLimit As Integer = 180 ' 3 minutes


    ' INITIALIZATION

    Private Sub CannibalsAndMissionaries_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeTimer()
        ResetGame()
    End Sub


    Private Sub InitializeTimer()
        GameTimer = New Timer With {.Interval = 1000}
    End Sub

    ' TIMER (LEVEL 2)

    Private Sub GameTimer_Tick(sender As Object, e As EventArgs) Handles GameTimer.Tick
        TimeRemaining -= 1
        UpdateTimerDisplay()

        If TimeRemaining <= 0 Then
            GameTimer.Stop()
            EndGame("Time's up! You ran out of time.")
        ElseIf TimeRemaining <= 30 Then
            StatusLabel.ForeColor = ThemeError
        End If
    End Sub

    Private Sub UpdateTimerDisplay()
        Dim minutes As Integer = TimeRemaining \ 60
        Dim seconds As Integer = TimeRemaining Mod 60
        Dim levelName As String = If(CurrentLevel = 1, "First Crossing", "Timed Challenge")
        TitleLabel.Text = $"Level {CurrentLevel}: {levelName} - Time: {minutes:D2}:{seconds:D2}"
    End Sub

    ' CLICK HANDLERS

    Private Sub LeftMissionary_Click(sender As Object, e As EventArgs) Handles LeftMissionary3.Click, LeftMissionary2.Click, LeftMissionary1.Click
        If Not CanInteract() OrElse Not BoatOnLeftSide OrElse LeftMissionaries <= 0 Then Return
        BoardCharacter("missionary")
    End Sub

    Private Sub LeftCannibal_Click(sender As Object, e As EventArgs) Handles LeftCannibal3.Click, LeftCannibal2.Click, LeftCannibal1.Click
        If Not CanInteract() OrElse Not BoatOnLeftSide OrElse LeftCannibals <= 0 Then Return
        BoardCharacter("cannibal")
    End Sub

    Private Sub RightMissionary_Click(sender As Object, e As EventArgs) Handles RightMissionary1.Click, RightMissionary2.Click, RightMissionary3.Click
        If Not CanInteract() OrElse BoatOnLeftSide OrElse RightMissionaries <= 0 Then Return
        BoardCharacter("missionary")
    End Sub

    Private Sub RightCannibal_Click(sender As Object, e As EventArgs) Handles RightCannibal3.Click, RightCannibal2.Click, RightCannibal1.Click
        If Not CanInteract() OrElse BoatOnLeftSide OrElse RightCannibals <= 0 Then Return
        BoardCharacter("cannibal")
    End Sub

    Private Sub BoatPassenger_Click(sender As Object, e As EventArgs) Handles BoatMissionary1.Click, BoatCannibal1.Click, BoatMissionary2.Click, BoatCannibal2.Click
        If Not CanInteract() Then Return
        UnboardCharacter(DirectCast(sender, PictureBox))
    End Sub

    Private Function CanInteract() As Boolean
        Return Not GameWon AndAlso Not GameLost
    End Function

    ' BOARDING LOGIC

    Private Sub BoardCharacter(characterType As String)
        If BoatPassenger1Type <> String.Empty AndAlso BoatPassenger2Type <> String.Empty Then
            MessageBox.Show("The boat is full! Maximum 2 passengers.", "Boat Full", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim targetSlot As PictureBox
        Dim characterImage As Image = GetCharacterImage(characterType)

        ' Assign to first available slot
        If BoatPassenger1Type = String.Empty Then
            targetSlot = If(BoatOnLeftSide, BoatMissionary1, BoatMissionary2)
            BoatPassenger1Type = characterType
        Else
            targetSlot = If(BoatOnLeftSide, BoatCannibal1, BoatCannibal2)
            BoatPassenger2Type = characterType
        End If

        UpdateCharacterCount(characterType, -1)
        targetSlot.Image = characterImage
        targetSlot.Visible = True
        UpdateCharacterDisplay()
    End Sub

    Private Function GetCharacterImage(characterType As String) As Image
        If characterType = "missionary" Then
            Return My.Resources.Resources.angel_standing
        Else
            Return If(BoatOnLeftSide, LeftCannibal1.Image, RightCannibal1.Image)
        End If
    End Function

    Private Sub UpdateCharacterCount(characterType As String, delta As Integer)
        If BoatOnLeftSide Then
            If characterType = "missionary" Then
                LeftMissionaries += delta
            Else
                LeftCannibals += delta
            End If
        Else
            If characterType = "missionary" Then
                RightMissionaries += delta
            Else
                RightCannibals += delta
            End If
        End If
    End Sub

    ' UNBOARDING LOGIC

    Private Sub UnboardCharacter(passengerSlot As PictureBox)
        Dim isSlot1 As Boolean = (BoatOnLeftSide AndAlso passengerSlot Is BoatMissionary1) OrElse
                                  (Not BoatOnLeftSide AndAlso passengerSlot Is BoatMissionary2)
        Dim characterType As String = If(isSlot1, BoatPassenger1Type, BoatPassenger2Type)

        If characterType = String.Empty Then Return

        ' Clear passenger slot
        If isSlot1 Then
            BoatPassenger1Type = String.Empty
        Else
            BoatPassenger2Type = String.Empty
        End If

        UpdateCharacterCount(characterType, 1)

        ' Validate state
        If Not IsValidState() Then
            EndGame("The missionaries have been outnumbered by the cannibals.")
            Return
        End If

        passengerSlot.Visible = False
        passengerSlot.Image = Nothing
        UpdateCharacterDisplay()
        CheckWinCondition()

        If Not GameWon AndAlso Not GameLost Then
            StatusLabel.Text = "Status: Playing"
            StatusLabel.ForeColor = ThemeSuccess
        End If
    End Sub

    ' RIVER CROSSING
    Private Sub CrossRiverBtn_Click(sender As Object, e As EventArgs) Handles CrossRiverBtn.Click
        If Not CanInteract() Then Return

        If BoatPassenger1Type = String.Empty AndAlso BoatPassenger2Type = String.Empty Then
            MessageBox.Show("The boat needs at least 1 passenger!", "Empty Boat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValidState() Then
            StatusLabel.Text = "Can't leave! Missionaries would be outnumbered!"
            StatusLabel.ForeColor = ThemeError
            MessageBox.Show("You cannot cross now! It would leave missionaries outnumbered on this shore.", "Invalid Move", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        MoveCount += 1
        MovesLabel.Text = $"Moves: {MoveCount}"
        PerformCrossing()
    End Sub

    Private Sub PerformCrossing()
        Dim passenger1Image As Image = If(BoatOnLeftSide, BoatMissionary1.Image, BoatMissionary2.Image)
        Dim passenger2Image As Image = If(BoatOnLeftSide, BoatCannibal1.Image, BoatCannibal2.Image)

        ' Hide current boat
        HideBoatAtCurrentSide()

        ' Switch sides
        BoatOnLeftSide = Not BoatOnLeftSide

        ' Show boat at new side
        ShowBoatAtNewSide(passenger1Image, passenger2Image)

        UpdateCharacterDisplay()

        If Not GameWon AndAlso Not GameLost Then
            StatusLabel.Text = "Click passengers to disembark"
            StatusLabel.ForeColor = ThemeInfo
        End If
    End Sub

    Private Sub HideBoatAtCurrentSide()
        If BoatOnLeftSide Then
            BoatLeft.Visible = False
            BoatMissionary1.Visible = False
            BoatCannibal1.Visible = False
        Else
            BoatRight.Visible = False
            BoatMissionary2.Visible = False
            BoatCannibal2.Visible = False
        End If
    End Sub

    Private Sub ShowBoatAtNewSide(passenger1Image As Image, passenger2Image As Image)
        If BoatOnLeftSide Then
            BoatLeft.Visible = True
            BoatMissionary1.Image = passenger1Image
            BoatCannibal1.Image = passenger2Image
            BoatMissionary1.Visible = (passenger1Image IsNot Nothing)
            BoatCannibal1.Visible = (passenger2Image IsNot Nothing)
        Else
            BoatRight.Visible = True
            BoatMissionary2.Image = passenger1Image
            BoatCannibal2.Image = passenger2Image
            BoatMissionary2.Visible = (passenger1Image IsNot Nothing)
            BoatCannibal2.Visible = (passenger2Image IsNot Nothing)
        End If
    End Sub

    ' VALIDATION

    Private Function IsValidState() As Boolean
        Dim totalLeftMissionaries As Integer = LeftMissionaries + CountBoatPassengers("missionary", True)
        Dim totalLeftCannibals As Integer = LeftCannibals + CountBoatPassengers("cannibal", True)
        Dim totalRightMissionaries As Integer = RightMissionaries + CountBoatPassengers("missionary", False)
        Dim totalRightCannibals As Integer = RightCannibals + CountBoatPassengers("cannibal", False)

        Dim isLeftSafe As Boolean = (totalLeftMissionaries = 0) OrElse (totalLeftMissionaries >= totalLeftCannibals)
        Dim isRightSafe As Boolean = (totalRightMissionaries = 0) OrElse (totalRightMissionaries >= totalRightCannibals)

        Return isLeftSafe AndAlso isRightSafe
    End Function

    Private Function CountBoatPassengers(passengerType As String, onLeftSide As Boolean) As Integer
        If BoatOnLeftSide <> onLeftSide Then Return 0

        Dim count As Integer = 0
        If BoatPassenger1Type = passengerType Then count += 1
        If BoatPassenger2Type = passengerType Then count += 1
        Return count
    End Function

    ' WIN/LOSE CONDITIONS

    Private Sub CheckWinCondition()
        Dim totalRightMissionaries As Integer = RightMissionaries + CountBoatPassengers("missionary", False)
        Dim totalRightCannibals As Integer = RightCannibals + CountBoatPassengers("cannibal", False)

        If totalRightMissionaries = 3 AndAlso totalRightCannibals = 3 AndAlso Not GameWon Then
            GameWon = True
            If CurrentLevel = 2 Then GameTimer.Stop()

            StatusLabel.Text = $"🎉 YOU WON! ({MoveCount} moves)"
            StatusLabel.ForeColor = ThemeGold

            If CurrentLevel = 1 Then
                ShowLevel1Victory()
            Else
                ShowLevel2Victory()
            End If
        End If
    End Sub

    Private Sub ShowLevel1Victory()
        Dim result As DialogResult = MessageBox.Show(
            $"Congratulations! You solved Level 1 in {MoveCount} moves!{vbCrLf}{vbCrLf}Ready for Level 2 with a time limit?",
            "Victory!",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information)

        If result = DialogResult.Yes Then
            StartLevel2()
        End If
    End Sub

    Private Sub ShowLevel2Victory()
        Dim timeUsed As Integer = Level2TimeLimit - TimeRemaining
        Dim minutes As Integer = timeUsed \ 60
        Dim seconds As Integer = timeUsed Mod 60

        MessageBox.Show(
            $"Congratulations! You completed Level 2 in {MoveCount} moves!{vbCrLf}Time: {minutes}:{seconds:D2}",
            "Level 2 Complete!",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
    End Sub

    Private Sub EndGame(message As String)
        GameLost = True
        If CurrentLevel = 2 Then GameTimer.Stop()

        StatusLabel.Text = "💀 GAME OVER!"
        StatusLabel.ForeColor = ThemeError
        UpdateCharacterDisplay()

        MessageBox.Show(
            $"Game Over! {message}{vbCrLf}{vbCrLf}Click Reset to try again.",
            "You Lost!",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)
    End Sub

    ' LEVEL MANAGEMENT
    Private Sub StartLevel2()
        CurrentLevel = 2
        TimeRemaining = Level2TimeLimit
        ResetGameState()
        GameTimer.Start()
        UpdateTimerDisplay()
        InstructionsLabel.Text = "LEVEL 2: Complete the puzzle before time runs out! Same rules apply."
    End Sub

    ' RESET

    Private Sub ResetBtn_Click(sender As Object, e As EventArgs) Handles ResetBtn.Click
        Dim resetResult As DialogResult = MessageBox.Show(
            "Reset game?",
            "Reset",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If resetResult <> DialogResult.Yes Then Return

        If CurrentLevel = 2 Then
            Dim levelResult As DialogResult = MessageBox.Show(
                "Return to Level 1?",
                "Reset Level",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question)

            If levelResult = DialogResult.Yes Then
                CurrentLevel = 1
                GameTimer.Stop()
            ElseIf levelResult = DialogResult.Cancel Then
                Return
            End If
        End If

        ResetGame()
    End Sub

    Private Sub ResetGame()
        ResetGameState()

        If CurrentLevel = 1 Then
            TitleLabel.Text = "Level 1: First Crossing"
            InstructionsLabel.Text = "Click characters to board the boat (max 2), then click GO. Don't let cannibals outnumber missionaries!"
        Else
            TimeRemaining = Level2TimeLimit
            GameTimer.Start()
            UpdateTimerDisplay()
        End If
    End Sub

    Private Sub ResetGameState()
        ' Reset counters
        LeftMissionaries = 3
        LeftCannibals = 3
        RightMissionaries = 0
        RightCannibals = 0
        MoveCount = 0

        ' Reset flags
        BoatOnLeftSide = True
        GameWon = False
        GameLost = False
        BoatPassenger1Type = String.Empty
        BoatPassenger2Type = String.Empty

        ' Clear boat passengers
        For Each slot In {BoatMissionary1, BoatCannibal1, BoatMissionary2, BoatCannibal2}
            slot.Visible = False
            slot.Image = Nothing
        Next

        ' Position boat on left
        BoatLeft.Visible = True
        BoatRight.Visible = False

        ' Update UI
        UpdateCharacterDisplay()
        MovesLabel.Text = "Moves: 0"
        StatusLabel.Text = "Status: Playing"
        StatusLabel.ForeColor = ThemeSuccess
    End Sub

    ' UI UPDATES

    Private Sub UpdateCharacterDisplay()
        LeftMissionary1.Visible = (LeftMissionaries >= 1)
        LeftMissionary2.Visible = (LeftMissionaries >= 2)
        LeftMissionary3.Visible = (LeftMissionaries >= 3)

        LeftCannibal1.Visible = (LeftCannibals >= 1)
        LeftCannibal2.Visible = (LeftCannibals >= 2)
        LeftCannibal3.Visible = (LeftCannibals >= 3)

        RightMissionary1.Visible = (RightMissionaries >= 1)
        RightMissionary2.Visible = (RightMissionaries >= 2)
        RightMissionary3.Visible = (RightMissionaries >= 3)

        RightCannibal1.Visible = (RightCannibals >= 1)
        RightCannibal2.Visible = (RightCannibals >= 2)
        RightCannibal3.Visible = (RightCannibals >= 3)
    End Sub

End Class