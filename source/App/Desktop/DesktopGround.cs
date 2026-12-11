using System;
using System.Drawing;

internal static class DesktopGround
{
    internal static bool CanJump(Rectangle from, Rectangle to, Rectangle takeoff, Rectangle landing)
    {
        if (from.Right != to.Left && from.Left != to.Right) return false;
        var sharedTop = Math.Max(from.Top, to.Top);
        var sharedBottom = Math.Min(from.Bottom, to.Bottom);
        var rise = takeoff.Bottom - landing.Bottom;
        var gap = from.Right == to.Left ? landing.Left - takeoff.Right : takeoff.Left - landing.Right;
        return sharedBottom > sharedTop && Math.Min(takeoff.Bottom, landing.Bottom) - sharedTop >= 42 &&
            rise <= 200 && rise >= -320 && gap <= 100;
    }

    internal static Point Place(Rectangle ground, int center, int size)
    {
        return new Point(Math.Max(ground.Left, Math.Min(center - size / 2, ground.Right - size)), ground.Bottom - size);
    }

    internal static Point Edge(Rectangle ground, int size, bool right)
    {
        return Place(ground, right ? ground.Right - size / 2 - 6 : ground.Left + size / 2 + 6, size);
    }

    internal static Point JumpPoint(Point from, Point to, int size, double progress)
    {
        var lift = Math.Sin(Math.PI * progress) * Math.Max(16, size / 4);
        return new Point((int)Math.Round(from.X + (to.X - from.X) * progress),
            (int)Math.Round(from.Y + (to.Y - from.Y) * progress - lift));
    }

    internal static Rectangle WalkableRail(Rectangle current, Rectangle[] workAreas)
    {
        var left = current.Left;
        var right = current.Right;
        bool expanded;
        do
        {
            expanded = false;
            foreach (var area in workAreas)
            {
                if (area.Bottom != current.Bottom || area.Left > right || area.Right < left) continue;
                expanded |= area.Left < left || area.Right > right;
                left = Math.Min(left, area.Left);
                right = Math.Max(right, area.Right);
            }
        } while (expanded);
        return Rectangle.FromLTRB(left, current.Top, right, current.Bottom);
    }

    internal static int SeatDrop(Rectangle bounds, Rectangle workArea, int size)
    {
        return Math.Max(0, Math.Min(size / 4, bounds.Bottom - workArea.Bottom - 4));
    }
}
