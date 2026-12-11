using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

internal sealed partial class DesktopPet
{
    private Rectangle SpeechBounds()
    {
        var bounds = Bounds;
        if (IsMira) bounds.Offset(0, -15);
        return bounds;
    }

    private void MiraActivity(int pose, int duration, string line)
    {
        var screen = CurrentScreen();
        target = DesktopGround.Place(screen.WorkingArea, Left + Width / 2, Width);
        nextRoam = DateTime.UtcNow.AddSeconds(6);
        SetMiraSeat(screen, pose);
        React(pose, duration);
        if (line != null)
        {
            speechEnds = DateTime.UtcNow.AddMilliseconds(3200);
            speech.Speak(line, SpeechBounds());
        }
    }

    private void SetMiraSeat(Screen screen, int pose)
    {
        miraSeatDrop = pose == Sitting || pose == Sleep ?
            DesktopGround.SeatDrop(screen.Bounds, screen.WorkingArea, Height) : 0;
        var y = screen.WorkingArea.Bottom - Height + miraSeatDrop;
        if (Top != y) Top = y;
    }

    private void TickMira(DateTime now, Point cursor, bool cursorMoved)
    {
        var screen = CurrentScreen();
        if (now < reactionEnds || menu.Visible)
        {
            RefreshPet();
            return;
        }
        var rail = preferences.CrossDisplays
            ? DesktopGround.WalkableRail(screen.WorkingArea, Screen.AllScreens.Select(display => display.WorkingArea).ToArray())
            : screen.WorkingArea;
        var center = Left + Width / 2;
        var inReach = cursor.X >= rail.Left && cursor.X < rail.Right && Math.Abs(rail.Bottom - cursor.Y) < 185 &&
            (preferences.CursorMode == 2 || preferences.CursorMode == 1 && Math.Abs(cursor.X - center) < 350);
        if (cursorMoved && inReach)
        {
            var offset = Width / 2 + 28;
            var distance = cursor.X - center;
            var destination = Math.Abs(distance) <= offset ? center : cursor.X - Math.Sign(distance) * offset;
            target = DesktopGround.Place(rail, destination, Width);
            nextRoam = now.AddSeconds(6);
        }
        else if (preferences.Roam && now >= nextRoam)
        {
            target = DesktopGround.Place(rail, center + random.Next(-300, 301), Width);
            nextRoam = now.AddSeconds(random.Next(8, 13));
        }
        var destinationX = DesktopGround.Place(rail, target.X + Width / 2, Width).X;
        var dx = destinationX - Left;
        if (dx != 0)
        {
            facingLeft = dx < 0;
            miraSeatDrop = 0;
            Location = new Point(Left + Math.Sign(dx) * Math.Min(4, Math.Abs(dx)), rail.Bottom - Height);
            frame = Walk + now.Millisecond / 180 % 2;
        }
        else if (now >= nextMiraActivity)
        {
            var poses = new[] { Sitting, Sipping, Texting, Snacking, Thinking };
            var lines = new[] { "This looks like a good spot to sit.", "My tea is finally cool enough.", "One more message, then phone away.",
                "I saved the best bite for last.", "One small step is plenty for now." };
            var activity = miraActivity++ % poses.Length;
            nextMiraActivity = now.AddSeconds(random.Next(10, 16));
            var checkIn = preferences.AskForAttention && now >= nextMiraCheckIn && !speech.Visible;
            if (checkIn) nextMiraCheckIn = now.AddSeconds(random.Next(42, 61));
            MiraActivity(poses[activity], activity == 0 ? 5100 : 2800, checkIn ? lines[activity] : null);
            return;
        }
        else
        {
            frame = Idle;
            SetMiraSeat(screen, frame);
        }
        RefreshPet();
    }

}
