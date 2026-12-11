using System;
using System.Drawing;
using System.Windows.Forms;

internal sealed class CompanionPicker : UserControl
{
    private static readonly Color Ink = SidekickTheme.Ink;
    private static readonly Color Muted = SidekickTheme.Muted;
    private static readonly Color Accent = SidekickTheme.Accent;
    private readonly Button catButton;
    private readonly Button dogButton;
    private readonly Button dragonButton;
    private readonly Button miraButton;
    private readonly Button playPreview;
    private readonly Button firstPreview;
    private readonly Button lastPreview;
    private readonly Button useButton;
    private readonly Label name;
    private readonly Label description;
    private readonly Label behavior;
    private readonly Preview preview;
    private PetKind selected;
    internal PetKind Active { get; private set; }
    internal PetKind Previewed { get { return selected; } }

    internal CompanionPicker(PetKind active, Action<PetKind> choose)
    {
        Active = active;
        Dock = DockStyle.Fill;
        BackColor = SidekickTheme.Surface;
        ForeColor = Ink;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16), AutoScroll = true };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 156));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(layout);
        var list = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        var heading = new Label { Text = "Companions", AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        list.Controls.Add(heading);
        catButton = ButtonFor("Grumble\r\nTabby cat", () => SelectPet(PetKind.Cat));
        dogButton = ButtonFor("Pippin\r\nFloppy-eared dog", () => SelectPet(PetKind.Dog));
        dragonButton = ButtonFor("Ember\r\nPocket dragon", () => SelectPet(PetKind.Dragon));
        miraButton = ButtonFor("Mira\r\nDesktop assistant", () => SelectPet(PetKind.Assistant));
        foreach (var item in new[] { catButton, dogButton, dragonButton, miraButton })
        {
            item.Width = 142;
            item.Height = 64;
            item.TextAlign = ContentAlignment.MiddleLeft;
            item.Padding = new Padding(8, 0, 0, 0);
            list.Controls.Add(item);
        }
        layout.Controls.Add(list, 0, 0);
        var detail = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, BackColor = Color.White, Padding = new Padding(14), AutoScroll = true };
        detail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.Controls.Add(detail, 1, 0);
        name = new Label { Font = new Font("Segoe UI", 22, FontStyle.Bold), AutoSize = true };
        description = new Label { AutoSize = true, ForeColor = Muted, MaximumSize = new Size(410, 0) };
        preview = new Preview { Dock = DockStyle.Fill, Height = 162, Margin = new Padding(3, 10, 3, 6) };
        behavior = new Label { AutoSize = true, ForeColor = Ink, MaximumSize = new Size(410, 0), Margin = new Padding(3, 5, 3, 8) };
        var demos = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        firstPreview = ButtonFor("Preview petting", () => ShowBehavior(1));
        demos.Controls.Add(firstPreview);
        playPreview = ButtonFor("Preview play", () => ShowBehavior(2));
        demos.Controls.Add(playPreview);
        lastPreview = ButtonFor("Preview nap", () => ShowBehavior(3));
        demos.Controls.Add(lastPreview);
        useButton = ButtonFor("Use companion", () =>
        {
            Active = selected;
            RefreshSelection();
            choose(selected);
        });
        useButton.Name = "useCompanion";
        useButton.Width = 146;
        Add(detail, name);
        Add(detail, description);
        Add(detail, preview, new RowStyle(SizeType.Absolute, 175));
        Add(detail, demos);
        Add(detail, behavior);
        Add(detail, useButton);
        SelectPet(active);
    }

    internal void SelectPet(PetKind pet)
    {
        selected = pet;
        name.Text = PetArtwork.Name(pet);
        description.Text = pet == PetKind.Assistant
            ? "A quiet desktop companion who walks the taskbar and makes the occasional remark to herself."
            : pet == PetKind.Dragon
            ? "A tiny dragon with a big opinion of himself. Ember patrols on foot, takes short flights, and warms up to gentle scratches."
            : pet == PetKind.Dog
            ? "An affectionate puppy who greets you with a wag and is always ready to show off a new hop."
            : "An opinionated tabby who asks for chin scratches, sets his own boundaries, and warms up over time.";
        firstPreview.Text = pet == PetKind.Assistant ? "Preview breaks" : "Preview petting";
        playPreview.Text = pet == PetKind.Assistant ? "Preview walk" : pet == PetKind.Dragon ? "Preview flight" : "Preview play";
        lastPreview.Text = pet == PetKind.Assistant ? "Preview sitting" : "Preview nap";
        ShowBehavior(0);
        RefreshSelection();
    }

    private void RefreshSelection()
    {
        SidekickTheme.MarkSelected(catButton, selected == PetKind.Cat);
        SidekickTheme.MarkSelected(dogButton, selected == PetKind.Dog);
        SidekickTheme.MarkSelected(dragonButton, selected == PetKind.Dragon);
        SidekickTheme.MarkSelected(miraButton, selected == PetKind.Assistant);
        useButton.Enabled = Active != selected;
        useButton.BackColor = useButton.Enabled ? Accent : Color.FromArgb(238, 242, 247);
        useButton.ForeColor = useButton.Enabled ? Color.White : Ink;
        useButton.Text = Active == selected ? "Active companion" : "Use " + PetArtwork.Name(selected);
    }

    internal void ShowBehavior(int demo)
    {
        var dog = selected == PetKind.Dog;
        var descriptions = selected == PetKind.Assistant ? new[] {
            "Mira waves, wanders along the taskbar, and sometimes pauses to think aloud.",
            "Mira sips from a mug, takes a snack break, or checks her phone.",
            "Mira walks along the top of the taskbar and across aligned desktop edges.",
            "Mira can sit at the taskbar edge with her feet hanging down.",
        } : selected == PetKind.Dragon ? new[] {
            "Ember walks along the floor and flies if roaming is enabled. Choose Fly from the tray to send him up.",
            "A gentle scratch earns a grin. Too many quick pats draw a tiny warning puff.",
            "Ember crouches, flaps and glides, then folds his wings after landing.",
            "Ember curls up with his wings tucked, then stretches when he wakes.",
        } : dog ? new[] {
            "Pippin starts wagging when you call and likes to keep you company.",
            "A pat gets a tail wag. More attention can earn a belly-up roll.",
            "Pippin bows, takes a running hop, and lands with a grin.",
            "Pippin curls up, then stretches when you wake him.",
        } : new[] {
            "Grumble watches first and asks for attention on his own terms.",
            "Grumble gives a slow blink when he’s comfortable. Too many quick scratches earn a side-eye.",
            "Grumble crouches, pounces, and expects you to have noticed.",
            "Grumble yawns before a nap and stretches when he wakes.",
        };
        behavior.Text = descriptions[demo];
        preview.SetScene(selected, demo);
    }

    private static void Add(TableLayoutPanel grid, Control control, RowStyle style = null)
    {
        var row = grid.RowCount++;
        grid.RowStyles.Add(style ?? new RowStyle(SizeType.AutoSize));
        grid.Controls.Add(control, 0, row);
    }

    private static Button ButtonFor(string text, Action action)
    {
        return SidekickTheme.Button(text, action);
    }

    private sealed class Preview : Control
    {
        private readonly Timer animation = new Timer { Interval = 180 };
        private Bitmap sheet;
        private PetKind pet;
        private int scene;
        private int step;

        internal Preview()
        {
            DoubleBuffered = true;
            AccessibleName = "Animated behavior preview";
            animation.Tick += (sender, args) => { step = (step + 1) % 84; Invalidate(); };
        }

        internal void SetScene(PetKind kind, int demo)
        {
            if (sheet == null || pet != kind)
            {
                if (sheet != null) sheet.Dispose();
                sheet = PetArtwork.Load(kind);
            }
            pet = kind;
            scene = demo;
            step = 0;
            if (Visible) animation.Start();
            Invalidate();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible && sheet != null) animation.Start();
            else animation.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (sheet == null) return;
            var dog = pet == PetKind.Dog;
            var dragon = pet == PetKind.Dragon;
            if (pet == PetKind.Assistant)
            {
                DrawMiraPreview(e.Graphics);
                return;
            }
            e.Graphics.Clear(dragon ? Color.FromArgb(232, 245, 234) : dog ? Color.FromArgb(229, 244, 244) : Color.FromArgb(249, 237, 222));
            var ground = Height - 16;
            var pose = DesktopPet.Idle;
            var phase = step % 14;
            var offset = 0;
            var lift = 0;
            switch (scene)
            {
                case 1:
                    pose = dragon ? (phase < 6 ? DesktopPet.Happy : DesktopPet.Swat) :
                        dog ? (phase < 5 ? step % 2 : DesktopPet.BellyUp) :
                        phase < 4 ? DesktopPet.Begging : phase < 7 ? DesktopPet.Blink : DesktopPet.Happy;
                    break;
                case 2:
                    if (dragon)
                    {
                        var progress = Math.Max(0, Math.Min(1, (phase - 2) / 8.0));
                        pose = phase < 3 ? DesktopPet.Stalk : phase > 9 ? DesktopPet.Catch :
                            phase == 7 ? DesktopPet.Glide : DesktopPet.FlapUp + phase % 2;
                        offset = (int)(progress * 110) - 55;
                        lift = (int)(Math.Sin(Math.PI * progress) * 46);
                    }
                    else
                    {
                        pose = phase < 4 ? DesktopPet.Stalk : phase < 6 && dog ? DesktopPet.Trot :
                            phase < 9 ? DesktopPet.Pounce : DesktopPet.Catch;
                        offset = Math.Min(42, Math.Max(0, phase - 3) * 9) - 21;
                        lift = pose == DesktopPet.Pounce ? 13 : 0;
                    }
                    break;
                case 3:
                    pose = phase < 9 ? DesktopPet.Sleep : DesktopPet.Stretch;
                    break;
                default:
                    pose = dog ? step % 2 : phase == 8 ? DesktopPet.Blink : DesktopPet.Idle;
                    break;
            }
            var previewSize = dragon ? 145 : 166;
            var shadowWidth = 124 - lift;
            using (var shadow = new SolidBrush(dragon ? Color.FromArgb(199, 222, 202) :
                dog ? Color.FromArgb(200, 223, 225) : Color.FromArgb(232, 213, 194)))
                e.Graphics.FillEllipse(shadow, Width / 2 + offset - shadowWidth / 2, ground - 7, shadowWidth, 14);
            PetArtwork.Draw(e.Graphics, sheet, pet, pose,
                new Rectangle((Width - previewSize) / 2 + offset, ground - previewSize, previewSize, previewSize), lift);
        }

        private void DrawMiraPreview(Graphics graphics)
        {
            graphics.Clear(Color.FromArgb(240, 233, 247));
            var rail = Height - 22;
            using (var line = new SolidBrush(Color.FromArgb(204, 191, 221)))
                graphics.FillRectangle(line, 0, rail, Width, Height - rail);
            var phase = step % 14;
            var pose = DesktopPet.Wave;
            var offset = 0;
            var drop = 0;
            if (scene == 1) pose = phase < 5 ? DesktopPet.Sipping : phase < 10 ? DesktopPet.Snacking : DesktopPet.Texting;
            if (scene == 2)
            {
                pose = DesktopPet.Walk + step % 2;
                offset = (int)(Math.Sin(step * Math.PI / 10) * Math.Min(100, Width / 4));
            }
            if (scene == 3)
            {
                pose = DesktopPet.Sitting;
                drop = 19;
            }
            PetArtwork.Draw(graphics, sheet, pet, pose, new Rectangle((Width - 121) / 2 + offset, rail + drop - 121, 121, 121), 0, drop);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animation.Dispose();
                if (sheet != null) { sheet.Dispose(); sheet = null; }
            }
            base.Dispose(disposing);
        }
    }
}
