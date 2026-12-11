using System;
using System.Drawing;
using System.Windows.Forms;

internal static class SidekickTheme
{
    internal static readonly Color Surface = Color.FromArgb(248, 246, 252);
    internal static readonly Color Ink = Color.FromArgb(37, 32, 77);
    internal static readonly Color Muted = Color.FromArgb(87, 80, 113);
    internal static readonly Color Line = Color.FromArgb(219, 212, 235);
    internal static readonly Color Tint = Color.FromArgb(235, 229, 251);
    internal static readonly Color Accent = Color.FromArgb(85, 61, 153);

    internal static Button Button(string text, Action action = null)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(0, 34),
            Padding = new Padding(8, 0, 8, 0), FlatStyle = FlatStyle.Flat, BackColor = Color.White,
            ForeColor = Ink, UseVisualStyleBackColor = false };
        button.FlatAppearance.BorderColor = Line;
        button.FlatAppearance.MouseOverBackColor = Tint;
        if (action != null) button.Click += (sender, args) => action();
        return button;
    }

    internal static void MarkSelected(Button button, bool selected)
    {
        button.BackColor = selected ? Tint : Color.White;
        button.FlatAppearance.BorderColor = selected ? Accent : Line;
    }
}
