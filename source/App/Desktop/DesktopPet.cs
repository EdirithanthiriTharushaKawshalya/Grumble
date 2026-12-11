using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed partial class DesktopPet : Form
{
    private const int SizePx = 158;
    private const string SettingsSignal = @"Local\GrumbleOpenSettings";
    internal const int Idle = 0, Blink = 1, Walk = 2, Trot = 4, Pounce = 5, Sleep = 6,
        Happy = 7, Swat = 8, Loaf = 9, Stretch = 10, Yawn = 11, Grumpy = 12, Stalk = 13, Catch = 14,
        Curious = 15, Begging = 16, SideEye = 17, BellyUp = 18, Wag = 19,
        FlapUp = 20, FlapDown = 21, Glide = 22,
        Wave = 23, Sitting = 24, Sipping = 25, Snacking = 26, Texting = 27, Thinking = 28;
    private Bitmap sheet;
    private readonly Icon appIcon;
    private readonly Timer clock = new Timer { Interval = 40 };
    private readonly NotifyIcon tray;
    private readonly ContextMenuStrip menu = new ContextMenuStrip();
    private readonly Random random = new Random();
    private readonly Dictionary<PetKind, GrumbleMemory> companionMemories = new Dictionary<PetKind, GrumbleMemory>();
    private GrumblePersonality personality;
    private GrumbleMemory memory;
    private GrumbleDialogue dialogue;
    private readonly bool remember;
    private readonly PetSpeechBubble speech = new PetSpeechBubble();
    private readonly ToolStripMenuItem callItem;
    private readonly ToolStripMenuItem petItem;
    private readonly ToolStripMenuItem moodItem;
    private readonly ToolStripMenuItem pauseItem;
    private readonly ToolStripMenuItem flyItem;
    private readonly ToolStripMenuItem napItem;
    private Point target;
    private Point previousCursor;
    private DateTime nextRoam;
    private DateTime reactionEnds;
    private DateTime speechEnds;
    private DateTime welcomeAfter;
    private DateTime idleSince;
    private DateTime nextExpression;
    private DateTime playStarted;
    private DateTime chaseUntil;
    private DateTime nextDisplayJump;
    private DateTime jumpStarted;
    private DateTime nextFlight;
    private DateTime flightStarted;
    private DragonFlight flight;
    private string flightDisplay;
    private bool napAfterFlight;
    private bool announceLanding;
    private Screen jumpDestination;
    private string jumpDeparture;
    private Point jumpOrigin;
    private int reaction;
    private int settleAfterReaction = -1;
    private int lastSavedFamiliarity;
    private bool welcomePending;
    private int frame;
    private int displayedFrame = -1;
    private bool facingLeft;
    private bool displayedDirection;
    private bool paused;
    private bool napping;
    private bool playing;
    private bool disposed;
    private int pounceLift;
    private int displayedLift;
    private Point playOrigin;
    private PetSettings preferences = PetSettings.Load();
    private PetSettingsWindow settings;
    private DateTime nextMiraActivity;
    private DateTime nextMiraCheckIn;
    private int miraActivity;
    private int miraSeatDrop;
    private int displayedSeatDrop;
    private bool IsDog { get { return preferences.Pet == PetKind.Dog; } }
    private bool IsDragon { get { return preferences.Pet == PetKind.Dragon; } }
    private bool IsMira { get { return preferences.Pet == PetKind.Assistant; } }

    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--check")
        {
            using (var cat = PetArtwork.Load(PetKind.Cat))
            using (var dog = PetArtwork.Load(PetKind.Dog))
            using (var dragon = PetArtwork.Load(PetKind.Dragon))
            using (var mira = PetArtwork.Load(PetKind.Assistant))
                Environment.ExitCode = cat.Width == 1254 && cat.Height == 1254 && dog.Width == 1448 &&
                    dog.Height == 1086 && dragon.Width > 0 && dragon.Height > 0 && mira.Width == 724 && mira.Height == 543 ? 0 : 1;
            return;
        }
        var checking = args.Length == 1 && args[0] == "--check-window";
        bool first;
        using (var instance = new System.Threading.Mutex(true, checking ? @"Local\GrumbleDesktopCheck" : @"Local\GrumbleDesktop", out first))
        using (var signal = new System.Threading.EventWaitHandle(false, System.Threading.EventResetMode.AutoReset,
            checking ? SettingsSignal + "Check" : SettingsSignal))
        {
            if (!first) { signal.Set(); return; }
            Native.SetProcessDPIAware();
            Application.EnableVisualStyles();
            using (var pet = new DesktopPet(signal, !checking))
            using (var check = new Timer { Interval = 750 })
            {
                if (checking)
                {
                    check.Tick += (sender, eventArgs) =>
                    {
                        var drawn = pet.displayedFrame >= 0;
                        pet.ApplySettings(new PetSettings { Size = 150, Roam = false });
                        pet.OpenSettings();
                        var settingsWindow = pet.settings;
                        var settingsVisible = settingsWindow.Visible && !settingsWindow.ShowInTaskbar;
                        settingsWindow.Companions.SelectPet(PetKind.Dog);
                        settingsWindow.Companions.ShowBehavior(2);
                        var previewed = settingsWindow.Companions.Previewed == PetKind.Dog &&
                            settingsWindow.Companions.Active == PetKind.Cat;
                        pet.CallGrumble();
                        var answeredCall = pet.displayedFrame == Curious && pet.speech.Visible && !pet.speech.ShowInTaskbar;
                        pet.Pet();
                        var acceptedPet = pet.displayedFrame == Happy && !pet.personality.IsAsking;
                        var useCompanion = (Button)settingsWindow.Controls.Find("useCompanion", true)[0];
                        useCompanion.PerformClick();
                        var activatedDog = settingsWindow.Companions.Active == PetKind.Dog && pet.IsDog;
                        pet.CallGrumble();
                        var dogWagged = pet.reaction == Wag && pet.speech.Visible;
                        pet.Pet();
                        pet.Pet();
                        var dogRolled = pet.IsDog && pet.settleAfterReaction == BellyUp &&
                            pet.petItem.Text == "Pet Pippin";
                        settingsWindow.Companions.SelectPet(PetKind.Cat);
                        useCompanion.PerformClick();
                        var switchedBack = !pet.IsDog && pet.petItem.Text == "Pet Grumble" && pet.memory.Familiarity == 1;
                        settingsWindow.Companions.SelectPet(PetKind.Dragon);
                        settingsWindow.Companions.ShowBehavior(2);
                        useCompanion.PerformClick();
                        var dragonSelected = pet.IsDragon && settingsWindow.Companions.Active == PetKind.Dragon;
                        var floor = pet.Bottom;
                        pet.StartPlay();
                        var flewAndLanded = false;
                        if (pet.flight != null)
                        {
                            var started = pet.flightStarted;
                            var duration = pet.flight.Duration;
                            pet.AdvanceFlight(started.AddMilliseconds(DragonFlight.TakeoffMilliseconds + duration / 2));
                            var airborne = pet.Bottom < floor && pet.frame >= FlapUp && pet.frame <= Glide;
                            pet.AdvanceFlight(started.AddMilliseconds(DragonFlight.TakeoffMilliseconds + duration));
                            flewAndLanded = airborne && pet.flight == null && pet.Bottom == floor && pet.reaction == Catch;
                        }
                        settingsWindow.Companions.SelectPet(PetKind.Assistant);
                        settingsWindow.Companions.ShowBehavior(3);
                        useCompanion.PerformClick();
                        pet.reactionEnds = DateTime.MinValue;
                        pet.nextMiraActivity = DateTime.MinValue;
                        pet.nextMiraCheckIn = DateTime.MinValue;
                        pet.TickMira(DateTime.UtcNow, Point.Empty, false);
                        var sat = pet.IsMira && pet.displayedFrame == Sitting && pet.speech.Visible &&
                            pet.Bottom - pet.miraSeatDrop == pet.CurrentScreen().WorkingArea.Bottom;
                        var windows = Application.OpenForms.Count;
                        pet.Pet();
                        var stayedAutonomous = windows == Application.OpenForms.Count && pet.displayedFrame == Sitting;
                        pet.MiraActivity(Idle, 100, null);
                        settingsWindow.Close();
                        Environment.ExitCode = drawn && settingsVisible && settingsWindow.IsDisposed && pet.Visible &&
                            pet.Width == SizePx * 150 / 100 && pet.Bottom == pet.CurrentScreen().WorkingArea.Bottom &&
                            answeredCall && acceptedPet && previewed && activatedDog && dogWagged && dogRolled &&
                            switchedBack && dragonSelected && flewAndLanded && sat && stayedAutonomous ? 0 : 1;
                        pet.Close();
                    };
                    check.Start();
                }
                pet.Show();
                if (!checking && args.Contains("--settings")) pet.OpenSettings();
                Application.Run(pet);
            }
        }
    }

    private DesktopPet(System.Threading.EventWaitHandle settingsSignal, bool remember)
    {
        this.remember = remember;
        LoadCompanion(preferences.Pet);
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        var size = SizePx * preferences.Size / 100;
        Size = new Size(size, size);
        var area = Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = DesktopGround.Place(area, area.Right - size / 2 - 40, size);
        target = Location;
        previousCursor = Cursor.Position;
        idleSince = DateTime.UtcNow;
        nextRoam = idleSince.AddSeconds(3);
        nextExpression = idleSince.AddSeconds(2);
        nextDisplayJump = idleSince.AddSeconds(10);
        ApplyHoverCursor();

        var settingsItem = new ToolStripMenuItem("Settings", null, (sender, args) => OpenSettings());
        napItem = new ToolStripMenuItem("Nap / wake", null, (sender, args) => ToggleNap());
        var playItem = new ToolStripMenuItem("Play", null, (sender, args) => StartPlay());
        flyItem = new ToolStripMenuItem("Fly", null, (sender, args) => StartPlay());
        callItem = new ToolStripMenuItem("", null, (sender, args) => CallGrumble());
        petItem = new ToolStripMenuItem("", null, (sender, args) => Pet());
        moodItem = new ToolStripMenuItem("", null, (sender, args) => ShareMood());
        pauseItem = new ToolStripMenuItem { CheckOnClick = true };
        pauseItem.CheckedChanged += (sender, args) =>
        {
            paused = pauseItem.Checked;
            clock.Interval = paused ? 250 : 40;
            UpdateTrayLabels();
            if (paused) { CancelMovement(); EndConversation(); Hide(); }
            else { Show(); displayedFrame = -1; RefreshPet(); }
        };
        menu.Items.AddRange(new ToolStripItem[] { settingsItem, callItem, petItem, moodItem, playItem, flyItem, napItem, pauseItem, new ToolStripSeparator(), new ToolStripMenuItem("Quit Sidekick", null, (sender, args) => Close()) });
        playItem.Name = "Play";
        appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        tray = new NotifyIcon { Icon = appIcon, ContextMenuStrip = menu, Visible = true };
        UpdateTrayLabels();
        tray.DoubleClick += (sender, args) => OpenSettings();
        MouseUp += (sender, args) =>
        {
            if (args.Button == MouseButtons.Right) menu.Show(Cursor.Position);
            if (args.Button == MouseButtons.Left) Pet();
        };
        Shown += (sender, args) => RefreshPet();
        clock.Tick += (sender, args) =>
        {
            if (settingsSignal.WaitOne(0)) OpenSettings();
            Tick();
        };
        clock.Start();
    }

    private void LoadCompanion(PetKind pet)
    {
        var now = DateTime.UtcNow;
        if (sheet != null)
        {
            if (remember) memory.Save(now);
            sheet.Dispose();
        }
        sheet = PetArtwork.Load(pet);
        if (!companionMemories.TryGetValue(pet, out memory))
        {
            memory = remember ? GrumbleMemory.Load(pet) : new GrumbleMemory(pet);
            companionMemories.Add(pet, memory);
        }
        personality = new GrumblePersonality(now, memory, pet);
        dialogue = new GrumbleDialogue(random, pet);
        welcomePending = personality.ReturningFriend;
        welcomeAfter = now.AddSeconds(7);
        lastSavedFamiliarity = memory.Familiarity;
        nextFlight = now.AddSeconds(21);
        nextMiraActivity = now.AddSeconds(5);
        nextMiraCheckIn = now.AddSeconds(24);
    }

    private void UpdateTrayLabels()
    {
        var name = PetArtwork.Name(preferences.Pet);
        callItem.Text = "Call " + name;
        petItem.Text = "Pet " + name;
        moodItem.Text = "How's " + name + "?";
        pauseItem.Text = (paused ? "Show " : "Hide ") + name;
        flyItem.Visible = IsDragon;
        menu.Items["Play"].Visible = !IsDragon && !IsMira;
        callItem.Visible = !IsMira;
        petItem.Visible = !IsMira;
        moodItem.Visible = !IsMira;
        napItem.Visible = !IsMira;
        tray.Text = "Sidekick — " + name;
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= 0x80000 | 0x80 | 0x08000000;
            return parameters;
        }
    }

    protected override void WndProc(ref Message message)
    {
        // Let taskbar clicks pass through the small area occupied by dangling shoes.
        if (message.Msg == 0x84 && IsMira && miraSeatDrop > 0)
        {
            var screenY = unchecked((short)(message.LParam.ToInt64() >> 16));
            if (screenY >= Bottom - miraSeatDrop)
            {
                message.Result = new IntPtr(-1);
                return;
            }
        }
        base.WndProc(ref message);
    }

    private void Pet()
    {
        if (paused || IsMira) return;
        if (flight != null) { Speak(DialogueMoment.InFlight, 1650); return; }
        if (napping) { ToggleNap(); return; }
        if (personality.Request == GrumbleRequest.Play) { StartPlay(); return; }
        CancelMovement();
        var now = DateTime.UtcNow;
        var wasAsking = personality.IsAsking;
        switch (personality.Pet(now))
        {
            case Affection.SlowBlink:
                React(Blink, 550, Happy);
                Speak(DialogueMoment.SlowBlink, 2700);
                break;
            case Affection.BellyRub:
                React(Wag, 460, BellyUp);
                Speak(DialogueMoment.SlowBlink, 2700);
                break;
            case Affection.Swat:
                React(Swat, 900);
                Speak(DialogueMoment.Swat, 2300);
                break;
            case Affection.NeedsSpace:
                React(SideEye, 600, Grumpy);
                Speak(DialogueMoment.NeedsSpace, 2300);
                break;
            default:
                if (IsDog) React(Wag, 800, Happy);
                else React(Happy, 1050);
                Speak(wasAsking || personality.Familiar ? DialogueMoment.EnjoyPet : DialogueMoment.AcceptPet, 2300);
                break;
        }
        SaveFamiliarity();
    }

    private void CallGrumble()
    {
        if (paused || IsMira) return;
        if (flight != null) { Speak(DialogueMoment.InFlight, 1650); return; }
        if (napping) { Speak(DialogueMoment.CalledWhileSleeping, 2400); return; }
        AskForAttention(DateTime.UtcNow, true);
    }

    private void AskForAttention(DateTime now, bool called)
    {
        if (!personality.Ask(now, called))
        {
            if (called) Speak(DialogueMoment.NeedsSpace, 2200);
            return;
        }
        CancelMovement();
        var cursor = Cursor.Position;
        if (Screen.FromPoint(cursor).DeviceName == CurrentScreen().DeviceName)
            facingLeft = cursor.X < Left + Width / 2;
        if (called)
        {
            React(IsDog ? Wag : Curious, 7000);
            Speak(DialogueMoment.Called, 7000);
        }
        else if (personality.Request == GrumbleRequest.Play)
        {
            React(Stalk, 7000);
            Speak(DialogueMoment.WantPlay, 7000);
        }
        else if (personality.Request == GrumbleRequest.Company)
        {
            React(Loaf, 10000);
            Speak(DialogueMoment.WantCompany, 10000);
        }
        else
        {
            React(IsDog ? Wag : Begging, 7000);
            Speak(DialogueMoment.WantPets, 7000);
        }
    }

    private void ShareMood()
    {
        if (paused || IsMira) return;
        if (flight != null) { Speak(DialogueMoment.InFlight, 1650); return; }
        if (napping) { Speak(DialogueMoment.MoodSleep, 2700); return; }
        if (personality.WantsSpace(DateTime.UtcNow)) { Speak(DialogueMoment.NeedsSpace, 2400); return; }
        CancelMovement();
        EndConversation();
        React(IsDog ? Wag : personality.Familiar ? Blink : Curious, 650, personality.Trusting || IsDog ? Happy : Loaf);
        Speak(personality.Trusting ? DialogueMoment.MoodTrusted :
            personality.Familiar ? DialogueMoment.MoodFriendly : DialogueMoment.MoodNew, 3200);
    }

    private void Speak(DialogueMoment moment, int duration)
    {
        speechEnds = DateTime.UtcNow.AddMilliseconds(duration);
        speech.Speak(dialogue.Pick(moment), SpeechBounds());
    }

    private void SaveFamiliarity()
    {
        if (!remember || lastSavedFamiliarity == memory.Familiarity) return;
        memory.Save(DateTime.UtcNow);
        lastSavedFamiliarity = memory.Familiarity;
    }

    private void EndConversation()
    {
        if (personality.IsAsking)
        {
            reactionEnds = DateTime.MinValue;
            settleAfterReaction = -1;
        }
        personality.Quiet(DateTime.UtcNow);
        speech.Hide();
    }

    private void React(int pose, int duration, int nextPose = -1)
    {
        reaction = pose;
        reactionEnds = DateTime.UtcNow.AddMilliseconds(duration);
        settleAfterReaction = nextPose;
        RefreshPet();
    }

    private Screen CurrentScreen()
    {
        return Screen.FromPoint(new Point(Left + Width / 2, Bottom - 1));
    }

    private void Tick()
    {
        var now = DateTime.UtcNow;
        if (paused) return;
        var cursor = System.Windows.Forms.Cursor.Position;
        var cursorMoved = previousCursor != cursor;
        previousCursor = cursor;
        if (speech.Visible)
        {
            if (now >= speechEnds) speech.Hide();
            else speech.Follow(SpeechBounds());
        }
        if (IsMira) { TickMira(now, cursor, cursorMoved); return; }
        if (flight != null) { AdvanceFlight(now); return; }
        var expired = personality.ExpireRequest(now);
        if (expired != GrumbleRequest.None)
        {
            React(IsDog ? Loaf : expired == GrumbleRequest.Company ? Yawn : Grumpy, 950, Loaf);
            Speak(expired == GrumbleRequest.Pets ? DialogueMoment.IgnoredPets :
                expired == GrumbleRequest.Play ? DialogueMoment.IgnoredPlay : DialogueMoment.IgnoredCompany, 2500);
        }
        else if (personality.IsAsking && personality.KeepCompany(now, Rectangle.Inflate(Bounds, 18, 12).Contains(cursor), cursorMoved))
        {
            React(IsDog ? Happy : Blink, 530, Loaf);
            Speak(DialogueMoment.Company, 2700);
            SaveFamiliarity();
        }
        if (settleAfterReaction >= 0 && now >= reactionEnds)
        {
            React(settleAfterReaction, 1350);
        }
        if (jumpStarted != DateTime.MinValue) { AdvanceDisplayJump(now); return; }
        var screen = CurrentScreen();
        var ground = screen.WorkingArea;
        var grounded = DesktopGround.Place(ground, Left + Width / 2, Width);
        if (grounded != Location) { Location = grounded; CancelMovement(); }
        if (napping || now < reactionEnds || menu.Visible) { RefreshPet(); return; }
        if (playing) { AdvancePlay(now, ground); return; }

        var cursorScreen = Screen.FromPoint(cursor);
        var cursorArea = cursorScreen.WorkingArea;
        var reachable = cursorArea.Contains(cursor) && Math.Abs(cursorArea.Bottom - cursor.Y) < 250;
        var sameDisplay = cursorScreen.DeviceName == screen.DeviceName;
        var center = Left + Width / 2;
        var nearCursor = Math.Abs(cursor.X - center) < 440;
        var following = cursorMoved && reachable && (preferences.CursorMode == 2 || (preferences.CursorMode == 1 && nearCursor));
        if (jumpDestination != null)
        {
            var landing = Screen.AllScreens.FirstOrDefault(item => item.DeviceName == jumpDestination.DeviceName);
            if (landing == null || !CanJump(screen, landing)) CancelMovement();
            else
            {
                jumpDestination = landing;
                var right = landing.Bounds.Left > screen.Bounds.Left;
                target = DesktopGround.Edge(ground, Width, right);
                if (Location == target)
                {
                    facingLeft = !right;
                    jumpOrigin = Location;
                    jumpStarted = now;
                    frame = Stalk;
                    RefreshPet();
                    return;
                }
            }
        }
        else if (following && !sameDisplay && preferences.CrossDisplays && CanJump(screen, cursorScreen))
        {
            PlanDisplayJump(screen, cursorScreen, now);
        }
        else if (IsDragon && preferences.Roam && now >= nextFlight && !following && !personality.WantsSpace(now))
        {
            if (StartFlight(false)) return;
            nextFlight = now.AddSeconds(35);
        }
        else if (preferences.Roam && preferences.CrossDisplays && now >= nextDisplayJump && !following)
        {
            var candidates = Screen.AllScreens.Where(item => CanJump(screen, item)).ToArray();
            nextDisplayJump = now.AddSeconds(10);
            if (candidates.Length > 0) PlanDisplayJump(screen, candidates[random.Next(candidates.Length)], now);
        }
        else if (following && sameDisplay)
        {
            var offset = Width / 2 + 30;
            var destination = Math.Abs(cursor.X - center) <= offset ? center :
                cursor.X + (cursor.X > center ? -offset : offset);
            target = DesktopGround.Place(ground, destination, Width);
            chaseUntil = now.AddMilliseconds(900);
            nextRoam = now.AddSeconds(3);
        }
        else if (preferences.Roam && now >= nextRoam)
        {
            target = DesktopGround.Place(ground, center + random.Next(-225, 226), Width);
            nextRoam = now.AddSeconds(random.Next(5, 11));
        }

        target = DesktopGround.Place(ground, target.X + Width / 2, Width);
        var dx = target.X - Left;
        if (dx != 0)
        {
            var chase = now < chaseUntil;
            facingLeft = dx < 0;
            Location = new Point(Left + Math.Sign(dx) * Math.Min(Math.Abs(dx), chase ? 8 : 4), Top);
            frame = chase && Math.Abs(dx) > 70 && (now.Millisecond / 95) % 2 == 0 ? Trot : Walk + (now.Millisecond / 130) % 2;
            idleSince = now;
        }
        else
        {
            frame = (now - idleSince).TotalSeconds > 4 ? Loaf : Idle;
            if (preferences.AskForAttention && welcomePending && now >= welcomeAfter && !speech.Visible)
            {
                welcomePending = false;
                React(IsDog ? Wag : Stretch, 720, Happy);
                Speak(DialogueMoment.Return, 3200);
            }
            else if (preferences.AskForAttention && personality.ShouldAsk(now))
            {
                AskForAttention(now, false);
            }
            else if (now >= nextExpression)
            {
                var expressions = IsDog ? new[] { Wag, Wag, Loaf, Stretch, Happy } : new[] { Blink, Blink, Loaf, Stretch, Yawn };
                var expression = expressions[random.Next(expressions.Length)];
                nextExpression = now.AddSeconds(random.Next(4, 10));
                React(expression, expression == Blink ? 160 : 900);
            }
        }
        RefreshPet();
    }

    private void CancelMovement()
    {
        if (jumpStarted != DateTime.MinValue || flight != null)
        {
            var screen = CurrentScreen();
            Location = DesktopGround.Place(screen.WorkingArea, Left + Width / 2, Width);
        }
        jumpDestination = null;
        jumpStarted = DateTime.MinValue;
        flight = null;
        napAfterFlight = false;
        target = Location;
        playing = false;
        pounceLift = 0;
        frame = Idle;
        idleSince = DateTime.UtcNow;
        chaseUntil = DateTime.MinValue;
        nextRoam = idleSince.AddSeconds(3);
    }

    private void ToggleNap()
    {
        if (IsMira) return;
        if (flight != null)
        {
            napAfterFlight = !napAfterFlight;
            Speak(napAfterFlight ? DialogueMoment.Nap : DialogueMoment.InFlight, 1900);
            return;
        }
        EndConversation();
        CancelMovement();
        napping = !napping;
        React(napping ? (IsDog ? Loaf : Yawn) : Stretch, 700);
        Speak(napping ? DialogueMoment.Nap : DialogueMoment.Wake, 2550);
    }

    private void StartPlay()
    {
        if (paused || IsMira) return;
        if (flight != null) { Speak(DialogueMoment.InFlight, 1650); return; }
        if (napping) { Speak(DialogueMoment.CalledWhileSleeping, 2400); return; }
        if (personality.WantsSpace(DateTime.UtcNow)) { Speak(DialogueMoment.NeedsSpace, 2400); return; }
        if (IsDragon)
        {
            StartFlight(true);
            return;
        }
        personality.Play(DateTime.UtcNow);
        SaveFamiliarity();
        EndConversation();
        CancelMovement();
        reactionEnds = DateTime.MinValue;
        settleAfterReaction = -1;
        playOrigin = Location;
        var ground = CurrentScreen().WorkingArea;
        var center = Left + Width / 2;
        var direction = center - ground.Left < ground.Right - center ? 1 : -1;
        target = DesktopGround.Place(ground, center + direction * (Width / 2 + 30), Width);
        facingLeft = direction < 0;
        playStarted = DateTime.UtcNow;
        playing = true;
        frame = Stalk;
        Speak(DialogueMoment.StartPlay, 1500);
        RefreshPet();
    }

    private void AdvancePlay(DateTime now, Rectangle ground)
    {
        var time = (now - playStarted).TotalMilliseconds;
        if (time < 900) { frame = IsDog && time > 620 ? Trot : Stalk; }
        else if (time < 1270)
        {
            var progress = (time - 900) / 370;
            var landing = DesktopGround.Place(ground, target.X + Width / 2, Width);
            Location = new Point(playOrigin.X + (int)((landing.X - playOrigin.X) * progress), ground.Bottom - Height);
            pounceLift = (int)(Math.Sin(Math.PI * progress) * Height * 0.13);
            frame = Pounce;
        }
        else
        {
            Location = DesktopGround.Place(ground, target.X + Width / 2, Width);
            CancelMovement();
            React(Catch, 850, Happy);
            Speak(DialogueMoment.LandPlay, 2650);
        }
        RefreshPet();
    }

    private void ApplyHoverCursor()
    {
        Cursor = new[] { Cursors.Arrow, Cursors.Hand, Cursors.Cross }[preferences.HoverCursor];
    }

    private void ApplySettings(PetSettings updated)
    {
        if (!updated.AskForAttention && preferences.AskForAttention && personality.IsAsking) EndConversation();
        CancelMovement();
        var screen = CurrentScreen();
        var center = Left + Width / 2;
        var changedPet = updated.Pet != preferences.Pet;
        if (changedPet)
        {
            EndConversation();
            LoadCompanion(updated.Pet);
            reactionEnds = DateTime.MinValue;
            settleAfterReaction = -1;
            napping = false;
            miraSeatDrop = 0;
        }
        preferences = updated;
        if (changedPet) UpdateTrayLabels();
        var size = SizePx * preferences.Size / 100;
        Size = new Size(size, size);
        Location = DesktopGround.Place(screen.WorkingArea, center, size);
        CancelMovement();
        ApplyHoverCursor();
        displayedFrame = -1;
        if (!paused)
        {
            if (changedPet && IsMira) MiraActivity(Wave, 1600, null);
            else RefreshPet();
        }
    }

    private void OpenSettings()
    {
        if (settings == null || settings.IsDisposed)
        {
            var screens = Screen.AllScreens;
            settings = new PetSettingsWindow(preferences, ApplySettings, index =>
                {
                    var selected = Screen.AllScreens.FirstOrDefault(display => display.DeviceName == screens[index].DeviceName);
                    if (selected == null) return;
                    CancelMovement();
                    var area = selected.WorkingArea;
                    Location = DesktopGround.Place(area, area.Left + area.Width / 2, Width);
                    target = Location;
                    nextDisplayJump = DateTime.UtcNow.AddSeconds(12);
                }, StartPlay, ToggleNap, CallGrumble, Pet, Close, remember);
            settings.Activated += (sender, args) =>
            {
                screens = Screen.AllScreens;
                var device = CurrentScreen().DeviceName;
                var names = screens.Select((screen, index) =>
                    "Display " + (index + 1) + (screen.Primary ? " (primary)" : "")).ToArray();
                settings.UpdateDisplays(names, Array.FindIndex(screens, screen => screen.DeviceName == device));
            };
            settings.Show();
        }
        settings.Activate();
    }

    private void RefreshPet()
    {
        if (paused) return;
        var next = DateTime.UtcNow < reactionEnds ? reaction : napping ? Sleep : frame;
        if (next == Wag) next = DateTime.UtcNow.Millisecond / 125 % 2;
        if (next == displayedFrame && facingLeft == displayedDirection && pounceLift == displayedLift && miraSeatDrop == displayedSeatDrop) return;
        using (var image = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb))
        {
            using (var graphics = Graphics.FromImage(image))
                PetArtwork.Draw(graphics, sheet, preferences.Pet, next, new Rectangle(Point.Empty, Size), pounceLift, miraSeatDrop);
            if (facingLeft) image.RotateFlip(RotateFlipType.RotateNoneFlipX);
            if (Native.Paint(Handle, Location, image))
            {
                displayedFrame = next;
                displayedDirection = facingLeft;
                displayedLift = pounceLift;
                displayedSeatDrop = miraSeatDrop;
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !disposed)
        {
            disposed = true;
            if (remember) memory.Save(DateTime.UtcNow);
            if (settings != null) settings.Dispose();
            speech.Dispose();
            clock.Dispose();
            if (tray != null) tray.Dispose();
            if (appIcon != null) appIcon.Dispose();
            menu.Dispose();
            if (sheet != null) sheet.Dispose();
        }
        base.Dispose(disposing);
    }

    private static class Native
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct Blend { public byte Operation, Flags, Opacity, Alpha; }
        [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] private static extern bool UpdateLayeredWindow(IntPtr window, IntPtr screen, ref Point destination, ref Size size, IntPtr source, ref Point origin, int key, ref Blend blend, int flags);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr dc);

        internal static bool Paint(IntPtr window, Point destination, Bitmap image)
        {
            var dc = CreateCompatibleDC(IntPtr.Zero);
            var bitmap = image.GetHbitmap(Color.FromArgb(0));
            var previous = SelectObject(dc, bitmap);
            try
            {
                var origin = Point.Empty;
                var size = image.Size;
                var blend = new Blend { Opacity = 255, Alpha = 1 };
                return UpdateLayeredWindow(window, IntPtr.Zero, ref destination, ref size, dc, ref origin, 0, ref blend, 2);
            }
            finally
            {
                SelectObject(dc, previous);
                DeleteObject(bitmap);
                DeleteDC(dc);
            }
        }
    }
}
