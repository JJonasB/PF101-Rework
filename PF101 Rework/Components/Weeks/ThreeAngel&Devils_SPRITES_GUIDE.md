# Asset Integration Guide for 3 Angels & 3 Devils

## ?? Sprite Assets You Provided

### 1. Tileset (Islands & Environment)
- **Grass Tiles**: Green textured grass (32x32)
- **Water Tiles**: Animated water with waves (32x32)
- **Bridge Tiles**: Brown wooden planks (32x32)
- **Style**: Old School RuneScape pixel art

### 2. Devil Sprites
- **Size**: 32x32 pixels per frame
- **Animations**:
  - Row 1: Idle (4 frames)
  - Row 2: Walk (4+ frames)
  - Row 3: Attack (4+ frames with fire effect)
- **Color**: Dark red/maroon with wings

### 3. Angel Sprites
- **Size**: 32x32 pixels per frame
- **Animations**:
  - Row 1: Idle (4 frames)
  - Row 2: Walk (4+ frames)
  - Row 3: Win/Celebration (glowing)
  - Row 4: Hurt (damage effect)
- **Color**: White robe, gold halo

## ?? Integration Steps

### Step 1: Add Images to Resources

1. **Open Project Properties**
   ```
   Solution Explorer ? Right-click "PF101 Rework" ? Properties
   ```

2. **Navigate to Resources Tab**
   ```
   Resources ? Add Resource ? Add Existing File
   ```

3. **Add Your Sprite Files**
   - Save the devil spritesheet as `devil_spritesheet.png`
   - Save the angel spritesheet as `angel_spritesheet.png`
   - Save the tileset as `tileset_islands.png`

### Step 2: Update Rendering Code

Replace the placeholder rendering in `ThreeAngel&Devils.vb`:

```vb
Private Sub DrawAngel(g As Graphics, angel As PointF, isSelected As Boolean, frameIndex As Integer)
    ' Load sprite from resources
    Dim spriteSheet = My.Resources.angel_spritesheet
  
    ' Calculate source rectangle (sprite position in sheet)
    Dim srcX = frameIndex * 32 ' Each frame is 32px wide
    Dim srcY = 32 ' Row 2 = walk animation (row 1 = idle)
    Dim srcRect = New Rectangle(srcX, srcY, 32, 32)
    
    ' Draw to canvas
    Dim destRect = New Rectangle(CInt(angel.X), CInt(angel.Y), 32, 32)
    g.DrawImage(spriteSheet, destRect, srcRect, GraphicsUnit.Pixel)
    
    ' Selection indicator
    If isSelected Then
      Using pen As New Pen(Color.Yellow, 2)
        g.DrawRectangle(pen, CInt(angel.X - 2), CInt(angel.Y - 2), 36, 36)
        End Using
    End If
End Sub

Private Sub DrawDevil(g As Graphics, devil As PointF, frameIndex As Integer)
    ' Load sprite from resources
    Dim spriteSheet = My.Resources.devil_spritesheet
    
    ' Calculate source rectangle
    Dim srcX = frameIndex * 32
    Dim srcY = 32 ' Row 2 = walk animation
    Dim srcRect = New Rectangle(srcX, srcY, 32, 32)
    
    ' Draw to canvas
    Dim destRect = New Rectangle(CInt(devil.X), CInt(devil.Y), 32, 32)
    g.DrawImage(spriteSheet, destRect, srcRect, GraphicsUnit.Pixel)
End Sub
```

### Step 3: Add Animation Frame Tracking

Add to the class:

```vb
Private animationFrame As Integer = 0
Private animationTimer As Integer = 0

Private Sub GameLoopTimer_Tick(sender As Object, e As EventArgs) Handles GameLoopTimer.Tick
    ' ... existing code ...
    
    ' Update animation frame
    animationTimer += 1
    If animationTimer >= 6 Then ' Change frame every 6 ticks (~100ms)
animationTimer = 0
     animationFrame = (animationFrame + 1) Mod 4 ' 4 frames
    End If
    
    GameCanvas.Invalidate()
End Sub
```

### Step 4: Update GameCanvas_Paint

Modify the paint method:

```vb
Private Sub GameCanvas_Paint(sender As Object, e As PaintEventArgs) Handles GameCanvas.Paint
    Dim g = e.Graphics
    
' Use nearest-neighbor for pixel art
    g.InterpolationMode = Drawing2D.InterpolationMode.NearestNeighbor
    g.PixelOffsetMode = Drawing2D.PixelOffsetMode.Half
    
    ' Draw tiled background
    If My.Resources.tileset_islands IsNot Nothing Then
        DrawTiledBackground(g)
    Else
      ' Fallback to solid colors
        DrawSimpleIslands(g)
    End If
 
    ' Draw entities with sprites
    For Each devil In devils
   DrawDevil(g, devil, animationFrame)
    Next
    
    For i = 0 To angels.Count - 1
        DrawAngel(g, angels(i), i = selectedAngel, animationFrame)
    Next
End Sub

Private Sub DrawTiledBackground(g As Graphics)
    Dim tileset = My.Resources.tileset_islands
    Dim tileSize = 32
    
    ' Draw grass tiles for left island
    For x = 50 To 300 Step tileSize
  For y = 150 To 350 Step tileSize
            Dim srcRect = New Rectangle(0, 0, 32, 32) ' Grass tile
         g.DrawImage(tileset, New Rectangle(x, y, 32, 32), srcRect, GraphicsUnit.Pixel)
  Next
    Next
    
    ' Draw water in middle
    For x = 300 To 500 Step tileSize
For y = 0 To 600 Step tileSize
            Dim srcRect = New Rectangle(32, 0, 32, 32) ' Water tile
  g.DrawImage(tileset, New Rectangle(x, y, 32, 32), srcRect, GraphicsUnit.Pixel)
        Next
    Next
 
    ' Draw bridge
    For x = 300 To 500 Step tileSize
        For y = 230 To 270 Step tileSize
  Dim srcRect = New Rectangle(0, 32, 32, 32) ' Bridge tile
    g.DrawImage(tileset, New Rectangle(x, y, 32, 32), srcRect, GraphicsUnit.Pixel)
        Next
    Next
    
    ' Draw grass tiles for right island
  For x = 500 To 750 Step tileSize
   For y = 150 To 350 Step tileSize
   Dim srcRect = New Rectangle(0, 0, 32, 32) ' Grass tile
            g.DrawImage(tileset, New Rectangle(x, y, 32, 32), srcRect, GraphicsUnit.Pixel)
        Next
    Next
End Sub
```

## ?? Sprite Sheet Layout

### Devil Spritesheet Layout
```
Row 0 (Y=0):   [Idle 0] [Idle 1] [Idle 2] [Idle 3]
Row 1 (Y=32):  [Walk 0] [Walk 1] [Walk 2] [Walk 3] [Walk 4] [Walk 5]
Row 2 (Y=64):  [Attack 0] [Attack 1] [Attack 2] [Attack 3]
```

### Angel Spritesheet Layout
```
Row 0 (Y=0):   [Idle 0] [Idle 1] [Idle 2] [Idle 3]
Row 1 (Y=32):  [Walk 0] [Walk 1] [Walk 2] [Walk 3] [Walk 4] [Walk 5]
Row 2 (Y=64):  [Win 0] [Win 1] [Win 2] [Win 3]
Row 3 (Y=96):  [Hurt 0] [Hurt 1] [Hurt 2]
```

### Tileset Layout
```
[Grass 0,0] [Water 32,0] [Bridge 64,0]
[Grass 0,32] [Water 32,32] [Bridge 64,32]
```

## ?? Animation States

Add animation state management:

```vb
Private Enum AnimState
    Idle = 0
    Walk = 32
Attack = 64 ' For devils
    Win = 64 ' For angels (same Y offset, different sprite)
    Hurt = 96 ' For angels
End Enum

Private angelStates As New Dictionary(Of Integer, AnimState)

Private Sub UpdateAngelState(angelIndex As Integer, state As AnimState)
angelStates(angelIndex) = state
End Sub

Private Sub DrawAngel(g As Graphics, angel As PointF, isSelected As Boolean, frameIndex As Integer)
    Dim spriteSheet = My.Resources.angel_spritesheet
    
    ' Get animation state for this angel
    Dim yOffset = CInt(angelStates.GetValueOrDefault(0, AnimState.Idle))
    
    Dim srcRect = New Rectangle(frameIndex * 32, yOffset, 32, 32)
    Dim destRect = New Rectangle(CInt(angel.X), CInt(angel.Y), 32, 32)
    
    g.DrawImage(spriteSheet, destRect, srcRect, GraphicsUnit.Pixel)
    
    If isSelected Then
      Using pen As New Pen(Color.Yellow, 2)
      g.DrawRectangle(pen, CInt(angel.X - 2), CInt(angel.Y - 2), 36, 36)
        End Using
    End If
End Sub
```

## ?? Quick Test

To test if sprites are loading:

```vb
Private Sub Level1Button_Click(sender As Object, e As EventArgs) Handles Level1Button.Click
    ' Test sprite loading
    If My.Resources.angel_spritesheet Is Nothing Then
        MessageBox.Show("Angel sprite not found! Add to Resources.", "Missing Asset")
        Return
    End If
    
    If My.Resources.devil_spritesheet Is Nothing Then
    MessageBox.Show("Devil sprite not found! Add to Resources.", "Missing Asset")
        Return
 End If
    
    LoadLevel(1)
    StartButton.Enabled = True
End Sub
```

## ?? File Naming Convention

Save your sprites with these exact names in Resources:
- `angel_spritesheet` (no extension in code)
- `devil_spritesheet`
- `tileset_islands`

Visual Studio will handle the PNG extension automatically.

---

**Note**: The current code works perfectly with placeholder graphics. Adding sprites is optional but will make it look much more polished with your OSRS-style pixel art! ??
