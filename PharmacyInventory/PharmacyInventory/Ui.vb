' How the Sash.UI controls look in this app.

Imports System.Drawing
Imports Sash.UI.Theming

Module Ui

    ' The controls read these as they are created, so this runs before the first
    ' form does (ApplicationEvents.vb). The accent is the blue the menu uses.
    ' SashTheme.Validate lists any pair here that is too faint to read.
    Public Sub UseTheme()
        SashTheme.Current = New SashTheme() With {
            .Surface = Color.White,
            .OnAccent = Color.White,
            .Danger = Color.FromArgb(164, 35, 26),
            .DangerHover = Color.FromArgb(139, 29, 21),
            .DangerPressed = Color.FromArgb(113, 23, 17),
            .Page = Color.FromArgb(244, 245, 250),
            .SurfaceBorder = Color.FromArgb(224, 226, 236),
            .Ink = Color.FromArgb(48, 48, 48),
            .InkMuted = Color.FromArgb(87, 87, 92),
            .Accent = Color.FromArgb(5, 102, 187),
            .AccentHover = Color.FromArgb(4, 84, 155),
            .AccentPressed = Color.FromArgb(3, 66, 122),
            .AccentSubtle = Color.FromArgb(230, 241, 250),
            .Outline = Color.FromArgb(116, 118, 126),
            .OutlineFocus = Color.FromArgb(5, 102, 187),
            .Disabled = Color.FromArgb(232, 233, 238),
            .DisabledInk = Color.FromArgb(90, 92, 98)}
    End Sub

End Module
