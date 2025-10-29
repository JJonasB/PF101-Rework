Public Class CannibalsAndMissionaries

    ' === THEME COLORS ===
    Private Shared ReadOnly THEME_SUCCESS As Color = Color.FromArgb(144, 238, 144)
    Private Shared ReadOnly THEME_ERROR As Color = Color.FromArgb(220, 80, 80)
    Private Shared ReadOnly THEME_GOLD As Color = Color.FromArgb(255, 215, 0)
    Private Shared ReadOnly THEME_INFO As Color = Color.FromArgb(255, 215, 180)
    ' === GAME STATE ===
    Private leftMissionaries, leftCannibals, rightMissionaries, rightCannibals, moveCount As Integer
    Private boatOnLeftSide, gameWon, gameLost As Boolean
    Private boatPassenger1Type, boatPassenger2Type As String
    Private currentLevel As Integer = 1
    ' === LEVEL 2 TIMER ===
    Private WithEvents gameTimer As Timer
    Private timeRemaining As Integer
    Private Const LEVEL2_TIME_LIMIT As Integer = 180 ' 3 minutes
    ' === UI SPRITES ===
    Private leftMissionarySprites, leftCannibalSprites As List(Of PictureBox)
    Private rightMissionarySprites, rightCannibalSprites As List(Of PictureBox)
    ' INITIALIZATION
    Private Sub CannibalsAndMissionaries_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeSpriteLists()
        SetupEventHandlers()
        InitializeTimer()
        ResetGame()
    End Sub
    Private Sub InitializeSpriteLists()
        leftMissionarySprites = New List(Of PictureBox) From {LeftMissionary1, LeftMissionary2, LeftMissionary3}
        leftCannibalSprites = New List(Of PictureBox) From {LeftCannibal1, LeftCannibal2, LeftCannibal3}
        rightMissionarySprites = New List(Of PictureBox) From {RightMissionary1, RightMissionary2, RightMissionary3}
        rightCannibalSprites = New List(Of PictureBox) From {RightCannibal1, RightCannibal2, RightCannibal3}

        For Each pb In rightMissionarySprites
            pb.Image = My.Resources.Resources.angel_standing
        Next
        For i = 0 To 2
            rightCannibalSprites(i).Image = leftCannibalSprites(i).Image
        Next
    End Sub

    Private Sub SetupEventHandlers()
        For Each pb In leftMissionarySprites
            AddHandler pb.Click, AddressOf LeftMissionary_Click
        Next
        For Each pb In leftCannibalSprites
            AddHandler pb.Click, AddressOf LeftCannibal_Click
        Next
        For Each pb In rightMissionarySprites
            AddHandler pb.Click, AddressOf RightMissionary_Click
        Next
        For Each pb In rightCannibalSprites
            AddHandler pb.Click, AddressOf RightCannibal_Click
        Next

        AddHandler BoatMissionary1.Click, AddressOf BoatPassenger_Click
        AddHandler BoatCannibal1.Click, AddressOf BoatPassenger_Click
        AddHandler BoatMissionary2.Click, AddressOf BoatPassenger_Click
        AddHandler BoatCannibal2.Click, AddressOf BoatPassenger_Click
    End Sub
    Private Sub InitializeTimer()
        gameTimer = New Timer With {.Interval = 1000}
    End Sub

    ' TIMER (LEVEL 2)
    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        timeRemaining -= 1
        UpdateTimerDisplay()

        If timeRemaining <= 0 Then
            gameTimer.Stop()
            GameOver("Time's up! You ran out of time.")
        ElseIf timeRemaining <= 30 Then
            StatusLabel.ForeColor = THEME_ERROR
        End If
    End Sub

    Private Sub UpdateTimerDisplay()
        Dim minutes As Integer = timeRemaining \ 60
        Dim seconds As Integer = timeRemaining Mod 60
        TitleLabel.Text = $"Level {currentLevel}: {If(currentLevel = 1, "First Crossing", "Timed Challenge")} - Time: {minutes:D2}:{seconds:D2}"
    End Sub

    ' ============================================================
    ' CLICK HANDLERS
    ' ============================================================

    Private Sub LeftMissionary_Click(sender As Object, e As EventArgs)
        If Not CanInteract() OrElse Not boatOnLeftSide OrElse leftMissionaries <= 0 Then Return
        BoardCharacter("missionary")
    End Sub

    Private Sub LeftCannibal_Click(sender As Object, e As EventArgs)
        If Not CanInteract() OrElse Not boatOnLeftSide OrElse leftCannibals <= 0 Then Return
        BoardCharacter("cannibal")
    End Sub

    Private Sub RightMissionary_Click(sender As Object, e As EventArgs)
        If Not CanInteract() OrElse boatOnLeftSide OrElse rightMissionaries <= 0 Then Return
        BoardCharacter("missionary")
    End Sub

    Private Sub RightCannibal_Click(sender As Object, e As EventArgs)
        If Not CanInteract() OrElse boatOnLeftSide OrElse rightCannibals <= 0 Then Return
        BoardCharacter("cannibal")
    End Sub

    Private Sub BoatPassenger_Click(sender As Object, e As EventArgs)
        If Not CanInteract() Then Return
        UnboardCharacter(DirectCast(sender, PictureBox))
    End Sub

    Private Function CanInteract() As Boolean
        Return Not gameWon AndAlso Not gameLost
    End Function

    ' ============================================================
    ' BOARDING LOGIC
    ' ============================================================

    Private Sub BoardCharacter(characterType As String)
        If boatPassenger1Type <> "" AndAlso boatPassenger2Type <> "" Then
            MessageBox.Show("The boat is full! Maximum 2 passengers.", "Boat Full", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim targetSlot As PictureBox
        Dim img As Image = If(characterType = "missionary", My.Resources.Resources.angel_standing,
       If(boatOnLeftSide, LeftCannibal1.Image, RightCannibal1.Image))

        If boatPassenger1Type = "" Then
            targetSlot = If(boatOnLeftSide, BoatMissionary1, BoatMissionary2)
            boatPassenger1Type = characterType
        Else
            targetSlot = If(boatOnLeftSide, BoatCannibal1, BoatCannibal2)
            boatPassenger2Type = characterType
        End If

        UpdateCharacterCount(characterType, -1)
        targetSlot.Image = img
        targetSlot.Visible = True
        UpdateCharacterDisplay()
    End Sub

    Private Sub UpdateCharacterCount(characterType As String, delta As Integer)
        If boatOnLeftSide Then
            If characterType = "missionary" Then leftMissionaries += delta Else leftCannibals += delta
        Else
            If characterType = "missionary" Then rightMissionaries += delta Else rightCannibals += delta
        End If
    End Sub

    ' ============================================================
    ' UNBOARDING LOGIC
    ' ============================================================

    Private Sub UnboardCharacter(passengerSlot As PictureBox)
        Dim isSlot1 As Boolean = (boatOnLeftSide AndAlso passengerSlot Is BoatMissionary1) OrElse
   (Not boatOnLeftSide AndAlso passengerSlot Is BoatMissionary2)
        Dim characterType As String = If(isSlot1, boatPassenger1Type, boatPassenger2Type)

        If characterType = "" Then Return

        If isSlot1 Then boatPassenger1Type = "" Else boatPassenger2Type = ""
        UpdateCharacterCount(characterType, 1)

        If Not IsValid() Then
            GameOver("The missionaries have been outnumbered by the cannibals.")
            Return
        End If

        passengerSlot.Visible = False
        passengerSlot.Image = Nothing
        UpdateCharacterDisplay()
        CheckWinCondition()

        If Not gameWon AndAlso Not gameLost Then
            StatusLabel.Text = "Status: Playing"
            StatusLabel.ForeColor = THEME_SUCCESS
        End If
    End Sub

    ' ============================================================
    ' RIVER CROSSING
    ' ============================================================

    Private Sub CrossRiverBtn_Click(sender As Object, e As EventArgs) Handles CrossRiverBtn.Click
        If Not CanInteract() Then Return

        If boatPassenger1Type = "" AndAlso boatPassenger2Type = "" Then
            MessageBox.Show("The boat needs at least 1 passenger!", "Empty Boat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValid() Then
            StatusLabel.Text = "Can't leave! Missionaries would be outnumbered!"
            StatusLabel.ForeColor = THEME_ERROR
            MessageBox.Show("You cannot cross now! It would leave missionaries outnumbered on this shore.", "Invalid Move", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        moveCount += 1
        MovesLabel.Text = $"Moves: {moveCount}"
        CrossRiver()
    End Sub

    Private Sub CrossRiver()
        Dim p1Img As Image = If(boatOnLeftSide, BoatMissionary1.Image, BoatMissionary2.Image)
        Dim p2Img As Image = If(boatOnLeftSide, BoatCannibal1.Image, BoatCannibal2.Image)

        If boatOnLeftSide Then
            BoatLeft.Visible = False
            BoatMissionary1.Visible = False
            BoatCannibal1.Visible = False
        Else
            BoatRight.Visible = False
            BoatMissionary2.Visible = False
            BoatCannibal2.Visible = False
        End If

        boatOnLeftSide = Not boatOnLeftSide

        If boatOnLeftSide Then
            BoatLeft.Visible = True
            BoatMissionary1.Image = p1Img
            BoatCannibal1.Image = p2Img
            BoatMissionary1.Visible = (p1Img IsNot Nothing)
            BoatCannibal1.Visible = (p2Img IsNot Nothing)
        Else
            BoatRight.Visible = True
            BoatMissionary2.Image = p1Img
            BoatCannibal2.Image = p2Img
            BoatMissionary2.Visible = (p1Img IsNot Nothing)
            BoatCannibal2.Visible = (p2Img IsNot Nothing)
        End If

        UpdateCharacterDisplay()

        If Not gameWon AndAlso Not gameLost Then
            StatusLabel.Text = "Click passengers to disembark"
            StatusLabel.ForeColor = THEME_INFO
        End If
    End Sub

    ' ============================================================
    ' VALIDATION
    ' ============================================================

    Private Function IsValid() As Boolean
        Dim totLM As Integer = leftMissionaries + CountBoatPassengers("missionary", True)
        Dim totLC As Integer = leftCannibals + CountBoatPassengers("cannibal", True)
        Dim totRM As Integer = rightMissionaries + CountBoatPassengers("missionary", False)
        Dim totRC As Integer = rightCannibals + CountBoatPassengers("cannibal", False)

        Dim leftSafe As Boolean = (totLM = 0) OrElse (totLM >= totLC)
        Dim rightSafe As Boolean = (totRM = 0) OrElse (totRM >= totRC)

        Return leftSafe AndAlso rightSafe
    End Function

    Private Function CountBoatPassengers(type As String, onLeftSide As Boolean) As Integer
        If boatOnLeftSide <> onLeftSide Then Return 0

        Dim count As Integer = 0
        If boatPassenger1Type = type Then count += 1
        If boatPassenger2Type = type Then count += 1
        Return count
    End Function

    ' ============================================================
    ' WIN/LOSE CONDITIONS
    ' ============================================================

    Private Sub CheckWinCondition()
        Dim totRM As Integer = rightMissionaries + CountBoatPassengers("missionary", False)
        Dim totRC As Integer = rightCannibals + CountBoatPassengers("cannibal", False)

        If totRM = 3 AndAlso totRC = 3 AndAlso Not gameWon Then
            gameWon = True
            If currentLevel = 2 Then gameTimer.Stop()

            StatusLabel.Text = $"🎉 YOU WON! ({moveCount} moves)"
            StatusLabel.ForeColor = THEME_GOLD

            If currentLevel = 1 Then
                Dim result = MessageBox.Show($"Congratulations! You solved Level 1 in {moveCount} moves!{vbCrLf}{vbCrLf}Ready for Level 2 with a time limit?",
               "Victory!", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                If result = DialogResult.Yes Then StartLevel2()
            Else
                Dim timeUsed As Integer = LEVEL2_TIME_LIMIT - timeRemaining
                Dim mins As Integer = timeUsed \ 60
                Dim secs As Integer = timeUsed Mod 60
                MessageBox.Show($"Congratulations! You completed Level 2 in {moveCount} moves!{vbCrLf}Time: {mins}:{secs:D2}",
                   "Level 2 Complete!", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub GameOver(message As String)
        gameLost = True
        If currentLevel = 2 Then gameTimer.Stop()

        StatusLabel.Text = "💀 GAME OVER!"
        StatusLabel.ForeColor = THEME_ERROR
        UpdateCharacterDisplay()
        MessageBox.Show($"Game Over! {message}{vbCrLf}{vbCrLf}Click Reset to try again.", "You Lost!", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ' ============================================================
    ' LEVEL MANAGEMENT
    ' ============================================================

    Private Sub StartLevel2()
        currentLevel = 2
        timeRemaining = LEVEL2_TIME_LIMIT
        ResetGameState()
        gameTimer.Start()
        UpdateTimerDisplay()
        InstructionsLabel.Text = "LEVEL 2: Complete the puzzle before time runs out! Same rules apply."
    End Sub

    ' ============================================================
    ' RESET
    ' ============================================================

    Private Sub ResetBtn_Click(s As Object, e As EventArgs) Handles ResetBtn.Click
        If MessageBox.Show("Reset game?", "Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            If currentLevel = 2 Then
                Dim result = MessageBox.Show("Return to Level 1?", "Reset Level", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    currentLevel = 1
                    gameTimer.Stop()
                ElseIf result = DialogResult.Cancel Then
                    Return
                End If
            End If
            ResetGame()
        End If
    End Sub

    Private Sub ResetGame()
        ResetGameState()

        If currentLevel = 1 Then
            TitleLabel.Text = "Level 1: First Crossing"
            InstructionsLabel.Text = "Click characters to board the boat (max 2), then click GO. Don't let cannibals outnumber missionaries!"
        Else
            timeRemaining = LEVEL2_TIME_LIMIT
            gameTimer.Start()
            UpdateTimerDisplay()
        End If
    End Sub

    Private Sub ResetGameState()
        leftMissionaries = 3
        leftCannibals = 3
        rightMissionaries = 0
        rightCannibals = 0
        boatOnLeftSide = True
        moveCount = 0
        gameWon = False
        gameLost = False
        boatPassenger1Type = ""
        boatPassenger2Type = ""

        For Each slot In {BoatMissionary1, BoatCannibal1, BoatMissionary2, BoatCannibal2}
            slot.Visible = False
            slot.Image = Nothing
        Next

        BoatLeft.Visible = True
        BoatRight.Visible = False

        UpdateCharacterDisplay()
        MovesLabel.Text = "Moves: 0"
        StatusLabel.Text = "Status: Playing"
        StatusLabel.ForeColor = THEME_SUCCESS
    End Sub

    ' ============================================================
    ' UI UPDATES
    ' ============================================================

    Private Sub UpdateCharacterDisplay()
        For i = 0 To 2
            leftMissionarySprites(i).Visible = (i < leftMissionaries)
            leftCannibalSprites(i).Visible = (i < leftCannibals)
            rightMissionarySprites(i).Visible = (i < rightMissionaries)
            rightCannibalSprites(i).Visible = (i < rightCannibals)
        Next
    End Sub

End Class