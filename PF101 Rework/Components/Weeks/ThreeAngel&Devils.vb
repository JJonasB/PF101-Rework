Imports System.Drawing
Imports System.Windows.Forms

Public Class ThreeAngel_Devils

    ' Entity class for angels and devils
    Private Class Entity
        Public Type As String ' "Angel" or "Devil"
        Public Location As String ' "Left", "Boat", "Right"
        Public Position As PointF
        Public Size As Integer = 40

        Public Function GetBounds() As RectangleF
        Return New RectangleF(Position.X, Position.Y, Size, Size)
  End Function
    End Class

    ' Game state variables
    Private entities As New List(Of Entity)
    Private boatSlots As Entity() = {Nothing, Nothing}
    Private boatPosition As Single = 100
    Private boatAtLeft As Boolean = True
    Private boatMoving As Boolean = False
    Private currentLevel As Integer = 0
    Private gameStarted As Boolean = False
    Private levelTime As Integer = 0

    ' Constants
 Private Const LeftIslandX As Integer = 80
    Private Const RightIslandX As Integer = 660
    Private Const BoatY As Integer = 350
    Private Const WaterY As Integer = 280

    Private Sub ThreeAngel_Devils_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GameCanvas.GetType().GetProperty("DoubleBuffered", 
            Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic).SetValue(GameCanvas, True, Nothing)
    End Sub

    ' LOAD LEVEL
    Private Sub LoadLevel(levelNum As Integer)
        currentLevel = levelNum
        levelTime = 0
   entities.Clear()
 Array.Clear(boatSlots, 0, boatSlots.Length)
        boatPosition = 100
        boatAtLeft = True
    gameStarted = False

    Select Case levelNum
     Case 1
      CreateLevel(3, 3, False)
         MessageLabel.Text = "Level 1: Transport all across safely"
        Case 2
        CreateLevel(3, 3, True)
                levelTime = 30
            MessageLabel.Text = "Level 2: Beat the clock!"
  TimerLabel.Text = $"Time: {levelTime}s"
         Case 3
     CreateLevel(3, 4, False)
          MessageLabel.Text = "Level 3: 4 Devils - Hard mode!"
        End Select

        GameCanvas.Invalidate()
    End Sub

    Private Sub CreateLevel(angels As Integer, devils As Integer, useTimer As Boolean)
        TimerLabel.Visible = useTimer

        ' Place angels
        For i = 0 To angels - 1
            entities.Add(New Entity With {
    .Type = "Angel",
    .Location = "Left",
     .Position = New PointF(LeftIslandX + (i Mod 2) * 60, 150 + (i \ 2) * 50)
            })
        Next

   ' Place devils
        For i = 0 To devils - 1
            entities.Add(New Entity With {
    .Type = "Devil",
       .Location = "Left",
              .Position = New PointF(LeftIslandX + (i Mod 2) * 60, 300 + (i \ 2) * 50)
            })
        Next
 End Sub

    ' RENDERING
    Private Sub GameCanvas_Paint(sender As Object, e As PaintEventArgs) Handles GameCanvas.Paint
      Dim g = e.Graphics

        ' Background
   g.FillRectangle(New SolidBrush(Color.SkyBlue), 0, 0, 800, WaterY)
        g.FillRectangle(New SolidBrush(Color.DodgerBlue), 0, WaterY, 800, 600)

      ' Islands
        g.FillRectangle(Brushes.Green, 20, 100, 180, 450)
     g.FillRectangle(Brushes.LimeGreen, 600, 100, 180, 450)

  ' Boat
        g.FillRectangle(Brushes.SaddleBrown, boatPosition, BoatY, 160, 70)
        g.DrawRectangle(Pens.White, boatPosition + 20, BoatY, 50, 50)
        g.DrawRectangle(Pens.White, boatPosition + 90, BoatY, 50, 50)

        ' Entities
        For Each entity In entities
   If entity.Location <> "Boat" Then
  DrawEntity(g, entity)
     End If
        Next

        ' Boat passengers
        For i = 0 To 1
    If boatSlots(i) IsNot Nothing Then
    Dim passengerEnt As New Entity With {
          .Type = boatSlots(i).Type,
 .Position = New PointF(boatPosition + 25 + (i * 70), BoatY + 5)
        }
       DrawEntity(g, passengerEnt)
        End If
        Next
    End Sub

    Private Sub DrawEntity(g As Graphics, ent As Entity)
        If ent.Type = "Angel" Then
            g.FillEllipse(Brushes.White, ent.Position.X, ent.Position.Y, 40, 40)
          g.DrawEllipse(New Pen(Color.Gold, 3), ent.Position.X + 10, ent.Position.Y - 8, 20, 12)
        Else
   g.FillEllipse(Brushes.DarkRed, ent.Position.X, ent.Position.Y, 40, 40)
        End If
        g.DrawEllipse(Pens.Black, ent.Position.X, ent.Position.Y, 40, 40)
    End Sub

    ' CLICK HANDLING
Private Sub GameCanvas_MouseClick(sender As Object, e As MouseEventArgs) Handles GameCanvas.MouseClick
   If Not gameStarted Or boatMoving Then Return

   For Each entity In entities
     If entity.GetBounds().Contains(e.Location) Then
     HandleClick(entity)
          GameCanvas.Invalidate()
   Return
     End If
        Next
    End Sub

    Private Sub HandleClick(entity As Entity)
        Dim side = If(boatAtLeft, "Left", "Right")

        If entity.Location = side Then
            If boatSlots(0) Is Nothing Then
    boatSlots(0) = entity
       entity.Location = "Boat"
           MessageLabel.Text = $"{entity.Type} boarded (Slot 1)"
       ElseIf boatSlots(1) Is Nothing Then
     boatSlots(1) = entity
      entity.Location = "Boat"
                MessageLabel.Text = $"{entity.Type} boarded (Slot 2)"
    End If
        ElseIf entity.Location = "Boat" Then
       Dim idx = Array.IndexOf(boatSlots, entity)
            If idx >= 0 Then
 boatSlots(idx) = Nothing
          entity.Location = side
Rearrange(side)
 End If
        End If

    CheckWinLose()
    End Sub

    Private Sub Rearrange(side As String)
        Dim x = If(side = "Left", LeftIslandX, RightIslandX)
        Dim a = entities.Where(Function(ent) ent.Location = side And ent.Type = "Angel").ToList()
        Dim d = entities.Where(Function(ent) ent.Location = side And ent.Type = "Devil").ToList()

        For i = 0 To a.Count - 1
    a(i).Position = New PointF(x + (i Mod 2) * 60, 150 + (i \ 2) * 50)
        Next
        For i = 0 To d.Count - 1
 d(i).Position = New PointF(x + (i Mod 2) * 60, 300 + (i \ 2) * 50)
   Next
    End Sub

    ' BOAT MOVEMENT
    Private Sub StartButton_Click(sender As Object, e As EventArgs) Handles StartButton.Click
        If Not gameStarted Then
     gameStarted = True
 If currentLevel = 2 Then LevelTimer.Start()
     MessageLabel.Text = "Click entities to board the boat!"
      Return
   End If

        If boatSlots(0) Is Nothing And boatSlots(1) Is Nothing Then
   MessageLabel.Text = "Boat is empty!"
     Return
        End If

 boatMoving = True
  GameLoopTimer.Start()
        StartButton.Enabled = False
    End Sub

    Private Sub GameLoopTimer_Tick(sender As Object, e As EventArgs) Handles GameLoopTimer.Tick
        If boatAtLeft Then
       boatPosition += 2
        If boatPosition >= 440 Then
          boatPosition = 440
      boatAtLeft = False
    Unload()
      End If
        Else
   boatPosition -= 2
    If boatPosition <= 100 Then
  boatPosition = 100
     boatAtLeft = True
          Unload()
        End If
     End If
        GameCanvas.Invalidate()
  End Sub

    Private Sub Unload()
        boatMoving = False
        GameLoopTimer.Stop()
        StartButton.Enabled = True

        Dim side = If(boatAtLeft, "Left", "Right")
  For i = 0 To 1
            If boatSlots(i) IsNot Nothing Then
          boatSlots(i).Location = side
       boatSlots(i) = Nothing
   End If
        Next

        Rearrange(side)
 CheckWinLose()
    End Sub

    ' WIN/LOSE
    Private Sub CheckWinLose()
   Dim la = entities.Where(Function(ent) ent.Location = "Left" And ent.Type = "Angel").Count()
        Dim ld = entities.Where(Function(ent) ent.Location = "Left" And ent.Type = "Devil").Count()
  Dim ra = entities.Where(Function(ent) ent.Location = "Right" And ent.Type = "Angel").Count()
  Dim rd = entities.Where(Function(ent) ent.Location = "Right" And ent.Type = "Devil").Count()

      If (la > 0 And ld > la) Or (ra > 0 And rd > ra) Then
   EndGame(False, "Devils outnumbered angels!")
            Return
 End If

        If ra + rd = entities.Count Then
EndGame(True, "All crossed safely!")
      End If
    End Sub

    Private Sub EndGame(won As Boolean, msg As String)
 gameStarted = False
        GameLoopTimer.Stop()
        LevelTimer.Stop()
     MessageBox.Show(msg, If(won, "Victory!", "Game Over"))
        StartButton.Enabled = True
    End Sub

    ' BUTTONS
    Private Sub Level1Button_Click(sender As Object, e As EventArgs) Handles Level1Button.Click
    LoadLevel(1)
  StartButton.Enabled = True
    End Sub

    Private Sub Level2Button_Click(sender As Object, e As EventArgs) Handles Level2Button.Click
        LoadLevel(2)
        StartButton.Enabled = True
    End Sub

    Private Sub Level3Button_Click(sender As Object, e As EventArgs) Handles Level3Button.Click
        LoadLevel(3)
        StartButton.Enabled = True
    End Sub

    Private Sub ResetButton_Click(sender As Object, e As EventArgs) Handles ResetButton.Click
  If currentLevel > 0 Then LoadLevel(currentLevel)
    End Sub

    Private Sub PauseButton_Click(sender As Object, e As EventArgs) Handles PauseButton.Click
        If gameStarted Then
        GameLoopTimer.Stop()
       LevelTimer.Stop()
       gameStarted = False
      PauseButton.Text = "Resume"
        Else
       If currentLevel = 2 Then LevelTimer.Start()
        gameStarted = True
            PauseButton.Text = "Pause"
        End If
    End Sub

    Private Sub LevelTimer_Tick(sender As Object, e As EventArgs) Handles LevelTimer.Tick
   levelTime -= 1
 TimerLabel.Text = $"Time: {levelTime}s"
        If levelTime <= 0 Then EndGame(False, "Time's up!")
    End Sub

    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Me.FindForm()?.Close()
    End Sub

End Class
