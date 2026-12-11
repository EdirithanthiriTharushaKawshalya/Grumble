using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

internal sealed partial class DesktopPet
{
    private bool StartFlight(bool requested)
    {
        var screen = CurrentScreen();
        var route = DragonFlight.Plan(screen.WorkingArea, Width, Location, requested ? (Point?)Cursor.Position : null);
        if (route == null) return false;
        var now = DateTime.UtcNow;
        if (requested)
        {
            personality.Play(now);
            SaveFamiliarity();
        }
        speech.Hide();
        CancelMovement();
        reactionEnds = DateTime.MinValue;
        settleAfterReaction = -1;
        flight = route;
        flightDisplay = screen.DeviceName;
        flightStarted = now;
        nextFlight = now.AddSeconds(random.Next(28, 43));
        announceLanding = requested || preferences.AskForAttention && random.Next(3) == 0;
        facingLeft = route.Landing.X < route.Origin.X;
        Location = route.Origin;
        frame = Stalk;
        if (announceLanding) Speak(DialogueMoment.StartPlay, 1700);
        RefreshPet();
        return true;
    }

    private void AdvanceFlight(DateTime now)
    {
        var elapsed = (now - flightStarted).TotalMilliseconds - DragonFlight.TakeoffMilliseconds;
        if (elapsed < 0) return;
        var screen = CurrentScreen();
        if (screen.DeviceName != flightDisplay || screen.WorkingArea != flight.WorkArea)
        {
            CancelMovement();
            RefreshPet();
            return;
        }
        var progress = Math.Min(1, elapsed / flight.Duration);
        Location = flight.Position(progress);
        if (progress >= 1)
        {
            var shouldNap = napAfterFlight;
            CancelMovement();
            if (shouldNap) ToggleNap();
            else
            {
                React(Catch, 460, Happy);
                if (announceLanding) Speak(DialogueMoment.LandPlay, 2500);
            }
            return;
        }
        frame = progress > 0.37 && progress < 0.65 && elapsed % 530 < 280
            ? Glide
            : (int)(elapsed / 110) % 2 == 0 ? FlapUp : FlapDown;
        RefreshPet();
    }

    private static bool CanJump(Screen current, Screen destination)
    {
        return DesktopGround.CanJump(current.Bounds, destination.Bounds, current.WorkingArea, destination.WorkingArea);
    }

    private void PlanDisplayJump(Screen departure, Screen destination, DateTime now)
    {
        jumpDeparture = departure.DeviceName;
        jumpDestination = destination;
        target = DesktopGround.Edge(departure.WorkingArea, Width, destination.Bounds.Left > departure.Bounds.Left);
        chaseUntil = DateTime.MinValue;
        nextDisplayJump = now.AddSeconds(12);
    }

    private void AdvanceDisplayJump(DateTime now)
    {
        var screens = Screen.AllScreens;
        var departure = screens.FirstOrDefault(item => item.DeviceName == jumpDeparture);
        var destination = screens.FirstOrDefault(item => item.DeviceName == jumpDestination.DeviceName);
        if (departure == null || destination == null || !CanJump(departure, destination))
        {
            CancelMovement();
            RefreshPet();
            return;
        }
        var time = (now - jumpStarted).TotalMilliseconds;
        if (time < 230) return;
        var right = destination.Bounds.Left > departure.Bounds.Left;
        var landing = DesktopGround.Edge(destination.WorkingArea, Width, !right);
        var progress = Math.Min(1, (time - 230) / 640);
        Location = DesktopGround.JumpPoint(jumpOrigin, landing, Width, progress);
        frame = IsDragon ? (int)(time / 115) % 2 == 0 ? FlapUp : FlapDown : Pounce;
        if (progress >= 1)
        {
            jumpStarted = DateTime.MinValue;
            CancelMovement();
            nextDisplayJump = now.AddSeconds(12);
            React(Catch, 380);
            if (preferences.AskForAttention && !speech.Visible && random.Next(4) == 0)
                Speak(DialogueMoment.Crossing, 2700);
        }
        RefreshPet();
    }

}
