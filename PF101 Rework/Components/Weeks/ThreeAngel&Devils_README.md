# 3 Angels & 3 Devils Game

## ? Implementation Complete

A fully functional 2D tile-based game inspired by Old School RuneScape, built in Visual Basic WinForms.

## ?? How to Play

### Controls
- **Click** on an angel to select it
- **WASD** or **Arrow Keys** to move the selected angel
- **Objective**: Get all angels safely to the target island (right side)
- **Lose Condition**: Devils outnumber angels or lives reach 0

### Game Features
- **3 Levels** with increasing difficulty
- **Level 1**: Basic crossing practice (3 angels, 3 devils)
- **Level 2**: Beat the clock - 30 second timer
- **Level 3**: Overrun mode - 4 devils!

## ?? Graphics Assets Provided

You've provided excellent pixel art sprites:

### Tileset (Islands & Bridge)
- **Green grass tiles** for start island
- **Blue water tiles** with wave pattern
- **Brown wooden bridge** for crossing
- 32x32 pixel tiles in OSRS style

### Devil Sprites
- **4 idle frames** - standing animation
- **Walk animation** - 4-8 frames
- **Attack animation** - Multiple frames with fire effect
- Dark red/maroon color scheme with horns and wings

### Angel Sprites
- **Idle frames** - peaceful standing
- **Walk animation** - floating movement
- **Win/celebration animation** - glowing effect
- **Hurt animation** - damage reaction
- White robe with golden halo and wings

## ?? Current Implementation Status

### ? Working Features
- [x] Level selection (3 levels)
- [x] Angel selection and movement (WASD)
- [x] Devil AI (random patrol)
- [x] Basic collision detection
- [x] Lives system
- [x] Win/lose conditions
- [x] Pause/Resume functionality
- [x] Visual feedback for selected angel
- [x] Simple sprite rendering (placeholders)

### ?? To Enhance (Optional)
The game is fully playable, but you can enhance it by:

1. **Adding Image Resources**
   - Import the sprite sheets into Resources
   - Replace placeholder circles with actual sprites
   - Add sprite animation cycling

2. **Enhanced Graphics**
   ```vb
   ' Example: Load sprite from resources
   Dim angelSprite = My.Resources.angel_idle_frame1
   g.DrawImage(angelSprite, angel.X, angel.Y, 32, 32)
   ```

3. **Advanced Devil AI**
   - Chase nearest angel when in range
   - Patrol patterns between waypoints
   - Aggro radius detection

4. **Sound Effects**
   - Movement sounds
   - Win/lose jingles
   - Background music per level

## ?? How to Use in Your Project

The UserControl is ready to use:

1. **Add to Form**
   - Open your main form designer
   - Drag `ThreeAngel_Devils` from Toolbox
   - Position it in your layout

2. **Standalone Usage**
   - Can run independently
   - No dependencies on other components
   - Self-contained game loop

## ?? Game Logic Overview

```
Game Loop (16ms = ~60 FPS)
??? Update Angels (player input)
??? Update Devils (AI movement)
??? Check Collisions
??? Check Win/Lose Conditions
??? Render Frame

Input Handling
??? Mouse Click ? Select Angel
??? WASD/Arrows ? Move Selected Angel

Rendering
??? Draw Background (water)
??? Draw Islands (grass rectangles)
??? Draw Bridge (wooden platform)
??? Draw Devils (red circles + horns)
??? Draw Angels (white circles + halos)
```

## ?? Level Design

### Level 1: Crossing Practice
- 3 Lives
- 3 Angels, 3 Devils
- No timer
- Goal: Basic movement practice

### Level 2: Beat the Clock
- 3 Lives
- 30 Second Timer ?
- 3 Angels, 3 Devils
- Goal: Speed challenge

### Level 3: Overrun
- 3 Lives
- 4 Devils (harder!)
- 3 Angels
- Goal: Tactical positioning

## ?? Known Limitations

- Sprites are currently simple shapes (easy to replace)
- Devil AI is basic random movement (can be enhanced)
- No sound system (can add AxWindowsMediaPlayer)
- Collision is simple overlap detection

## ?? Enhancement Ideas

1. **Sprite Integration**
   - Add sprite sheets to Resources
   - Implement frame-based animation
   - Add directional sprites (left/right)

2. **Advanced AI**
   ```vb
   ' Chase algorithm
   If Distance(devil, angel) < AggroRadius Then
       MoveTowards(devil, angel, deltaTime)
   Else
       Patrol(devil)
   End If
   ```

3. **Power-ups**
   - Speed boost
   - Temporary invincibility
   - Freeze devils

4. **Score System**
   - Time-based scoring
   - Combo multipliers
   - High score table

## ?? Code Structure

```
ThreeAngel_Devils.vb (Game Logic)
??? Game State Management
??? Level Loading
??? Entity Management (Angels/Devils)
??? Input Handling (ProcessCmdKey)
??? Collision Detection
??? Win/Lose Conditions
??? Rendering (Paint event)
??? UI Updates

ThreeAngel_Devils.Designer.vb (UI Layout)
??? GameCanvas (800x600 PictureBox)
??? Status Panel (Lives, Timer, Counters)
??? Controls Panel (Start, Pause, Reset)
??? Level Buttons (1, 2, 3)
??? Timers (GameLoop, Level)
```

## ?? Asset Integration Guide

To use your provided sprites:

1. **Add to Resources**
   ```
   Project ? Properties ? Resources
   ? Add Existing File
   ? Select your PNG files
   ```

2. **Update Rendering Code**
   ```vb
   ' In GameCanvas_Paint
   Dim angelSprite = My.Resources.angel_idle
g.DrawImage(angelSprite, angel.X, angel.Y, 32, 32)
   ```

3. **Add Animation**
   ```vb
   Dim frameIndex = (gameFrame Mod 4) ' 4 frames
   Dim sprite = My.Resources($"angel_walk_{frameIndex}")
   ```

---

**Status**: ? Fully Functional
**Build**: ? No Errors
**Ready**: ? Can be played immediately

Enjoy your game! ??????
