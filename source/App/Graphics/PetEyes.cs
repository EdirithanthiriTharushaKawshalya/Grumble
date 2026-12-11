using System;
using System.Drawing;

internal enum EyeExpression { Curious, Begging, SideEye }

internal static class PetEyes
{
    private static readonly Point[] LeftLid = {
        new Point(164, 153), new Point(220, 153), new Point(218, 165),
        new Point(209, 178), new Point(190, 180), new Point(176, 174), new Point(164, 161)
    };
    private static readonly Point[] RightLid = {
        new Point(235, 154), new Point(277, 151), new Point(274, 165),
        new Point(268, 175), new Point(257, 179), new Point(243, 175), new Point(235, 167)
    };

    internal static void Draw(Graphics graphics, Rectangle crop, Rectangle destination, EyeExpression expression)
    {
        var state = graphics.Save();
        graphics.TranslateTransform(destination.Left, destination.Top);
        graphics.ScaleTransform((float)destination.Width / crop.Width, (float)destination.Height / crop.Height);
        graphics.TranslateTransform(-crop.Left, -crop.Top);
        using (var fur = new SolidBrush(Color.FromArgb(239, 139, 54)))
        using (var rim = new SolidBrush(Color.FromArgb(70, 39, 23)))
        using (var white = new SolidBrush(Color.FromArgb(255, 227, 186)))
        using (var pupil = new SolidBrush(Color.FromArgb(39, 24, 19)))
        using (var shine = new SolidBrush(Color.FromArgb(255, 244, 218)))
        {
            graphics.FillPolygon(fur, LeftLid);
            graphics.FillPolygon(fur, RightLid);
            DrawEye(graphics, new Rectangle(166, 142, 54, 36), expression, rim, white, pupil, shine);
            DrawEye(graphics, new Rectangle(234, 142, 42, 36), expression, rim, white, pupil, shine);
        }
        graphics.Restore(state);
    }

    private static void DrawEye(Graphics graphics, Rectangle bounds, EyeExpression expression,
        Brush rim, Brush white, Brush pupil, Brush shine)
    {
        var wide = expression == EyeExpression.Begging;
        FillPixelOval(graphics, rim, bounds);
        bounds.Inflate(-3, -3);
        FillPixelOval(graphics, white, bounds);
        var pupilWidth = wide ? Math.Min(33, bounds.Width - 6) : 12;
        var offset = expression == EyeExpression.SideEye ? -7 : 2;
        var dark = new Rectangle(bounds.Left + (bounds.Width - pupilWidth) / 2 + offset,
            bounds.Top + 2, pupilWidth, 26);
        FillPixelOval(graphics, pupil, dark);
        graphics.FillRectangle(shine, dark.Left + 3, dark.Top + 5, wide ? 6 : 3, wide ? 6 : 3);
        if (wide) graphics.FillRectangle(shine, dark.Right - 8, dark.Bottom - 7, 3, 3);
        if (expression == EyeExpression.SideEye)
            graphics.FillRectangle(rim, bounds.Left, bounds.Top + 6, bounds.Width, 3);
    }

    private static void FillPixelOval(Graphics graphics, Brush color, Rectangle bounds)
    {
        const int pixel = 3;
        for (var y = 0; y < bounds.Height; y += pixel)
        {
            var normalized = (y + pixel / 2.0 - bounds.Height / 2.0) / (bounds.Height / 2.0);
            var inset = (int)Math.Round((1 - Math.Sqrt(Math.Max(0, 1 - normalized * normalized))) *
                bounds.Width / 2 / pixel) * pixel;
            graphics.FillRectangle(color, bounds.Left + inset, bounds.Top + y,
                Math.Max(0, bounds.Width - inset * 2), Math.Min(pixel, bounds.Height - y));
        }
    }
}
