using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

internal sealed class PetSettingsWindow : Form
{
    private readonly NumericUpDown size = new NumericUpDown { Minimum = 50, Maximum = 180, Increment = 10, Width = 92 };
    private readonly ComboBox mode = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly ComboBox cursor = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly ComboBox displays = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly CheckBox roam = new CheckBox { Text = "Roam independently", AutoSize = true };
    private readonly CheckBox attention = new CheckBox { Text = "Allow requests for attention", AutoSize = true };
    private readonly ComboBox displayScope = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    internal readonly CompanionPicker Companions;
    private readonly bool persist;
    private bool loading;

    internal PetSettingsWindow(PetSettings preferences, Action<PetSettings> apply, Action<int> move,
        Action play, Action nap, Action call, Action pet, Action quit, bool persist)
    {
        this.persist = persist;
        Text = "Sidekick Settings";
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(724, 570);
        MinimumSize = new Size(580, 475);
        Font = new Font("Segoe UI", 10);
        BackColor = SidekickTheme.Surface;
        ForeColor = SidekickTheme.Ink;
        var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0) };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 51));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(shell);
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0) };
        var artwork = Icon.ToBitmap();
        header.Controls.Add(new PictureBox { Image = artwork, SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(20, 15), Size = new Size(38, 38) });
        header.Controls.Add(new Label { Text = "Sidekick", Location = new Point(68, 10), AutoSize = true, Font = new Font("Segoe UI", 17, FontStyle.Bold) });
        header.Controls.Add(new Label { Text = "Desktop settings", Location = new Point(69, 40), AutoSize = true, ForeColor = SidekickTheme.Muted });
        FormClosed += (sender, args) => artwork.Dispose();
        shell.Controls.Add(header, 0, 0);
        var navigation = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(15, 7, 15, 0), WrapContents = false };
        var pages = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var companionPage = new Panel { Dock = DockStyle.Fill, Name = "companion-page" };
        var desktopPage = new Panel { Dock = DockStyle.Fill, Name = "desktop-page", Visible = false, Padding = new Padding(18, 10, 18, 14) };
        shell.Controls.Add(navigation, 0, 1);
        shell.Controls.Add(pages, 0, 2);
        pages.Controls.Add(desktopPage);
        pages.Controls.Add(companionPage);
        Companions = new CompanionPicker(preferences.Pet, chosen => Commit(apply));
        companionPage.Controls.Add(Companions);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(18, 13, 18, 14), AutoScroll = true, BackColor = Color.White };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49));
        desktopPage.Controls.Add(layout);
        AddSection(layout, "Appearance");
        mode.Items.AddRange(new object[] { "Ignore cursor", "Chase nearby", "Chase across the floor" });
        cursor.Items.AddRange(new object[] { "Default arrow", "Hand", "Crosshair" });
        displayScope.Items.AddRange(new object[] { "Current display", "All displays" });
        AddRow(layout, "Size (%)", size);
        AddRow(layout, "Cursor over companion", cursor);
        AddSection(layout, "Movement and attention");
        AddRow(layout, "Cursor behavior", mode);
        AddFull(layout, roam);
        AddFull(layout, attention);
        AddRow(layout, "Roam across", displayScope);
        displays.SelectionChangeCommitted += (sender, args) => move(displays.SelectedIndex);
        AddRow(layout, "Move to display", displays);
        AddFull(layout, new Label { Text = "Use All displays to let companions cross reachable screen edges.", AutoSize = true, ForeColor = SidekickTheme.Muted, Margin = new Padding(3, 5, 3, 8) });
        AddSection(layout, "Companion actions");
        var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Dock = DockStyle.Fill };
        var playButton = MakeButton("Play", play);
        var napButton = MakeButton("Nap / wake", nap);
        var callButton = MakeButton("Call", call);
        var petButton = MakeButton("Pet", pet);
        actions.Controls.Add(playButton);
        actions.Controls.Add(napButton);
        actions.Controls.Add(callButton);
        actions.Controls.Add(petButton);
        actions.Controls.Add(MakeButton("Restore defaults", () => { Read(new PetSettings()); Commit(apply); }));
        actions.Controls.Add(MakeButton("Quit", quit));
        AddFull(layout, actions);
        var companionsNav = SidekickTheme.Button("Companions");
        var desktopNav = SidekickTheme.Button("Desktop preferences");
        navigation.Controls.Add(companionsNav);
        navigation.Controls.Add(desktopNav);
        Action<bool> showDesktop = desktop =>
        {
            companionPage.Visible = !desktop;
            desktopPage.Visible = desktop;
            SidekickTheme.MarkSelected(companionsNav, !desktop);
            SidekickTheme.MarkSelected(desktopNav, desktop);
            if (!desktop) return;
            var mira = Companions.Active == PetKind.Assistant;
            playButton.Visible = !mira;
            playButton.Text = Companions.Active == PetKind.Dragon ? "Fly" : "Play";
            napButton.Visible = !mira;
            callButton.Visible = !mira;
            petButton.Visible = !mira;
            attention.Text = mira ? "Allow occasional remarks" : "Allow requests for attention";
        };
        companionsNav.Click += (sender, args) => showDesktop(false);
        desktopNav.Click += (sender, args) => showDesktop(true);
        showDesktop(false);
        Read(preferences);
        size.ValueChanged += (sender, args) => Commit(apply);
        mode.SelectedIndexChanged += (sender, args) => Commit(apply);
        cursor.SelectedIndexChanged += (sender, args) => Commit(apply);
        roam.CheckedChanged += (sender, args) => Commit(apply);
        attention.CheckedChanged += (sender, args) => Commit(apply);
        displayScope.SelectedIndexChanged += (sender, args) => Commit(apply);
    }

    internal void UpdateDisplays(string[] names, int selected)
    {
        displays.BeginUpdate();
        displays.Items.Clear();
        displays.Items.AddRange(names);
        displays.SelectedIndex = selected;
        displays.EndUpdate();
    }

    private void Read(PetSettings preferences)
    {
        loading = true;
        size.Value = preferences.Size;
        mode.SelectedIndex = preferences.CursorMode;
        cursor.SelectedIndex = preferences.HoverCursor;
        roam.Checked = preferences.Roam;
        attention.Checked = preferences.AskForAttention;
        displayScope.SelectedIndex = preferences.CrossDisplays ? 1 : 0;
        loading = false;
    }

    private void Commit(Action<PetSettings> apply)
    {
        if (loading) return;
        var preferences = new PetSettings { Size = (int)size.Value, CursorMode = mode.SelectedIndex,
            HoverCursor = cursor.SelectedIndex, CrossDisplays = displayScope.SelectedIndex == 1, Roam = roam.Checked,
            AskForAttention = attention.Checked, Pet = Companions.Active };
        try { if (persist) preferences.Save(); }
        catch (IOException error) { MessageBox.Show(this, error.Message, "Could not save Sidekick settings"); }
        catch (UnauthorizedAccessException error) { MessageBox.Show(this, error.Message, "Could not save Sidekick settings"); }
        apply(preferences);
    }

    private static Button MakeButton(string label, Action action)
    {
        return SidekickTheme.Button(label, action);
    }

    private static void AddSection(TableLayoutPanel layout, string label)
    {
        AddFull(layout, new Label { Text = label, AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Margin = new Padding(3, 9, 3, 5) });
    }

    private static void AddRow(TableLayoutPanel layout, string label, Control control)
    {
        var row = layout.RowCount++;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        layout.Controls.Add(control, 1, row);
    }

    private static void AddFull(TableLayoutPanel layout, Control control)
    {
        var row = layout.RowCount++;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(control, 0, row);
        layout.SetColumnSpan(control, 2);
    }
}
