Imports System.Drawing
Imports System.Windows.Forms

Public Class AnimatedPicturePanel
    Inherits Panel

    Private _image As Image
    Private _imageLayout As ImageLayout = ImageLayout.Stretch
    Private _offsetX As Integer = 0
    Private _offsetY As Integer = 0
    Private _animationTimer As Timer
    Private _darkenAmount As Integer = 128 ' 0-255, higher = darker

    Public Sub New()
        _animationTimer = New Timer()
        Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.DoubleBuffer, True)
        _animationTimer.Interval = 4 ' ~15 FPS
        AddHandler _animationTimer.Tick, AddressOf _animationTimer_Tick
    End Sub

    Public Property Image As Image
        Get
            Return _image
        End Get
        Set(value As Image)
            _image = value
            ' Enable animation for GIFs
            If value IsNot Nothing AndAlso TypeOf value Is Bitmap Then
                ImageAnimator.Animate(value, AddressOf OnFrameChanged)
            End If
            Me.Invalidate()
        End Set
    End Property

    Public Property ImageLayout As ImageLayout
        Get
            Return _imageLayout
        End Get
        Set(value As ImageLayout)
            _imageLayout = value
            Me.Invalidate()
        End Set
    End Property

    ''' <summary>
    ''' Speed of horizontal movement (pixels per frame)
    ''' </summary>
    Public Property ScrollSpeedX As Integer = 0

    ''' <summary>
    ''' Speed of vertical movement (pixels per frame)
    ''' </summary>
    Public Property ScrollSpeedY As Integer = 0

    ''' <summary>
    ''' Amount of darkening overlay (0-255, higher = darker)
    ''' </summary>
    Public Property DarkenAmount As Integer
        Get
            Return _darkenAmount
        End Get
        Set(value As Integer)
            _darkenAmount = Math.Max(0, Math.Min(255, value))
            Me.Invalidate()
        End Set
    End Property

    ''' <summary>
    ''' Start/stop the animation
    ''' </summary>
    Public Property AnimationEnabled As Boolean
        Get
            Return _animationTimer IsNot Nothing AndAlso _animationTimer.Enabled
        End Get
        Set(value As Boolean)
            If _animationTimer IsNot Nothing Then
                _animationTimer.Enabled = value
            End If
        End Set
    End Property

    Private Sub OnFrameChanged(sender As Object, e As EventArgs)
        Me.Invalidate()
    End Sub

    Private Sub _animationTimer_Tick(sender As Object, e As EventArgs)
        _offsetX += ScrollSpeedX
        _offsetY += ScrollSpeedY

        ' Loop the offset for continuous scrolling
        If _image IsNot Nothing Then
            If _offsetX > _image.Width Then _offsetX = 0
            If _offsetX < -_image.Width Then _offsetX = 0
            If _offsetY > _image.Height Then _offsetY = 0
            If _offsetY < -_image.Height Then _offsetY = 0
        End If

        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        If _image IsNot Nothing Then
            ' Update GIF frame
            ImageAnimator.UpdateFrames(_image)

            Select Case _imageLayout
                Case ImageLayout.Tile
                    DrawTiledImage(e.Graphics)
                Case ImageLayout.Stretch
                    e.Graphics.DrawImage(_image, Me.ClientRectangle)
                Case Else
                    DrawScrollingImage(e.Graphics)
            End Select

            ' Apply darkening overlay
            If _darkenAmount > 0 Then
                Using darkBrush As New SolidBrush(Color.FromArgb(_darkenAmount, 0, 0, 0))
                    e.Graphics.FillRectangle(darkBrush, Me.ClientRectangle)
                End Using
            End If
        End If
    End Sub

    Private Sub DrawScrollingImage(g As Graphics)
        If _image Is Nothing Then Return

        Dim x As Integer = _offsetX
        Dim y As Integer = _offsetY

        ' Draw the image with offset
        g.DrawImage(_image, x, y, _image.Width, _image.Height)

        ' Draw additional copies for seamless scrolling
        If ScrollSpeedX <> 0 Then
            If x > 0 Then
                g.DrawImage(_image, x - _image.Width, y, _image.Width, _image.Height)
            Else
                g.DrawImage(_image, x + _image.Width, y, _image.Width, _image.Height)
            End If
        End If

        If ScrollSpeedY <> 0 Then
            If y > 0 Then
                g.DrawImage(_image, x, y - _image.Height, _image.Width, _image.Height)
            Else
                g.DrawImage(_image, x, y + _image.Height, _image.Width, _image.Height)
            End If
        End If
    End Sub

    Private Sub DrawTiledImage(g As Graphics)
        If _image Is Nothing Then Return

        Using tb As New TextureBrush(_image)
            tb.TranslateTransform(_offsetX, _offsetY)
            g.FillRectangle(tb, Me.ClientRectangle)
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            If _animationTimer IsNot Nothing Then
                RemoveHandler _animationTimer.Tick, AddressOf _animationTimer_Tick
                _animationTimer.Dispose()
                _animationTimer = Nothing
            End If
            If _image IsNot Nothing Then
                _image.Dispose()
                _image = Nothing
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class