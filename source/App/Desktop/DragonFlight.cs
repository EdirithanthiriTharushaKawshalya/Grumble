using System;
using System.Drawing;

internal sealed class DragonFlight
{
    internal const int TakeoffMilliseconds = 420;
    internal readonly Rectangle WorkArea;
    internal readonly Point Origin;
    internal readonly Point Landing;
    internal readonly int Duration;
    private readonly int peak;

    private DragonFlight(Rectangle workArea, Point origin, Point landing, int peak)
    {
        WorkArea = workArea;
        Origin = origin;
        Landing = landing;
        this.peak = peak;
        Duration = 2400 + Math.Abs(landing.X - origin.X) * 2;
    }

    internal static DragonFlight Plan(Rectangle area, int size, Point position, Point? aim)
    {
        if (area.Width - size < 48 || area.Height - size < 48) return null;
        var origin = DesktopGround.Place(area, position.X + size / 2, size);
        var center = origin.X + size / 2;
        var rightSpace = area.Right - size - origin.X;
        var leftSpace = origin.X - area.Left;
        var distance = Math.Min(920, Math.Max(240, area.Width / 2));
        var destination = center + (rightSpace >= leftSpace ? distance : -distance);
        if (aim.HasValue && area.Contains(aim.Value) && Math.Abs(aim.Value.X - center) > size + 100)
        {
            var offset = Math.Sign(aim.Value.X - center);
            destination = center + offset * Math.Min(distance, Math.Abs(aim.Value.X - center) - size / 2 - 28);
        }
        var landing = DesktopGround.Place(area, destination, size);
        var peak = Math.Min(area.Height - size - 16, Math.Min(490, Math.Max(80, (area.Height - size) * 3 / 5)));
        return new DragonFlight(area, origin, landing, peak);
    }

    internal Point Position(double progress)
    {
        var fraction = Math.Max(0, Math.Min(1, progress));
        var ease = fraction * fraction * (3 - 2 * fraction);
        var lift = Math.Pow(Math.Sin(Math.PI * fraction), 1.18) * peak;
        return new Point(Origin.X + (int)Math.Round((Landing.X - Origin.X) * ease),
            Origin.Y - (int)Math.Round(lift));
    }
}
