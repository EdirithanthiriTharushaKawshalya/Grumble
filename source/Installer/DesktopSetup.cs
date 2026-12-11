using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class DesktopSetup
{
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern void SHChangeNotify(int eventId, uint flags, string path, IntPtr unused);

    private static readonly string AppDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sidekick");
    private static readonly string AppPath = Path.Combine(AppDirectory, "Sidekick.exe");
    private static readonly string ShortcutPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Sidekick.lnk");
    private static readonly string LegacyDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Grumble");
    private static readonly string LegacyShortcut = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Grumble.lnk");
    private static readonly string[] UserFiles = { "preferences.txt", "personality.txt", "pippin-personality.txt",
        "ember-personality.txt", "mira-personality.txt", "mira-notes.txt" };

    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--check")
        {
            using (var payload = OpenPayload())
                Environment.ExitCode = payload != null && payload.ReadByte() == 'M' && payload.ReadByte() == 'Z' ? 0 : 1;
            return;
        }

        try
        {
            Application.EnableVisualStyles();
            var installed = File.Exists(AppPath);
            var legacy = File.Exists(Path.Combine(LegacyDirectory, "Grumble.exe"));
            var choice = ShowSetup(installed, legacy);
            if (choice == DialogResult.No)
            {
                if (installed && MessageBox.Show("Remove Sidekick and its Start menu shortcut?", "Sidekick Setup",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) Uninstall();
                return;
            }
            if (choice != DialogResult.OK) return;
            if (!InstallOrUpdate()) return;
            Process.Start(AppPath, "--settings");
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Sidekick Setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Environment.ExitCode = 1;
        }
    }

    private static DialogResult ShowSetup(bool installed, bool legacy)
    {
        using (var window = new Form())
        using (var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath))
        using (var artwork = icon.ToBitmap())
        {
            window.Text = "Sidekick Setup";
            window.Icon = icon;
            window.StartPosition = FormStartPosition.CenterScreen;
            window.FormBorderStyle = FormBorderStyle.FixedDialog;
            window.MaximizeBox = false;
            window.MinimizeBox = false;
            window.ClientSize = new Size(480, 220);
            window.Font = new Font("Segoe UI", 10);
            window.BackColor = Color.FromArgb(248, 245, 253);
            window.ForeColor = Color.FromArgb(37, 32, 77);
            var mark = new PictureBox { Image = artwork, SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(24, 21, 51, 51) };
            var title = new Label { Text = "Sidekick",
                Font = new Font("Segoe UI", 24, FontStyle.Bold), AutoSize = true, Location = new Point(86, 18) };
            var subtitle = new Label { Text = "Desktop assistant and companions", AutoSize = true, Location = new Point(89, 61) };
            var info = new Label { Text = installed ? "Update Sidekick and keep your settings.\r\nQuit Sidekick from the tray before updating." :
                legacy ? "Upgrade from Grumble to Sidekick. Your active companion\r\nand preferences carry over." :
                "Install Sidekick for your Windows account. Find it in the\r\nStart menu and manage your companions from the tray.",
                AutoSize = true, Location = new Point(25, 91) };
            var accept = new Button { Text = installed ? "Update" : legacy ? "Upgrade" : "Install", Size = new Size(90, 32),
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(65, 49, 126), ForeColor = Color.White,
                Location = new Point(272, 164), DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Close", Size = new Size(82, 32), Location = new Point(372, 164),
                DialogResult = DialogResult.Cancel };
            window.Controls.AddRange(new Control[] { mark, title, subtitle, info, accept, cancel });
            if (installed) window.Controls.Add(new Button { Text = "Uninstall", Size = new Size(90, 32),
                Location = new Point(25, 164), DialogResult = DialogResult.No });
            window.AcceptButton = accept;
            window.CancelButton = cancel;
            return window.ShowDialog();
        }
    }

    private static Stream OpenPayload()
    {
        return typeof(DesktopSetup).Assembly.GetManifestResourceStream("Sidekick.Payload");
    }

    private static bool InstallOrUpdate()
    {
        bool ownsMutex;
        using (var instance = new System.Threading.Mutex(true, @"Local\GrumbleDesktop", out ownsMutex))
        {
            if (!ownsMutex)
            {
                MessageBox.Show("Quit Sidekick or Grumble from the tray, then reopen Setup.", "Sidekick Setup");
                return false;
            }
            ImportLegacyData();
            WriteApplication(File.Exists(AppPath));
            RemoveLegacyApplication();
        }
        return true;
    }

    private static void RemoveLegacyApplication()
    {
        var executable = Path.Combine(LegacyDirectory, "Grumble.exe");
        if (File.Exists(executable)) File.Delete(executable);
        if (File.Exists(LegacyShortcut)) File.Delete(LegacyShortcut);
    }

    private static void ImportLegacyData()
    {
        Directory.CreateDirectory(AppDirectory);
        foreach (var name in UserFiles)
        {
            var source = Path.Combine(LegacyDirectory, name);
            var destination = Path.Combine(AppDirectory, name);
            if (!File.Exists(source) || File.Exists(destination)) continue;
            var staged = Path.Combine(AppDirectory, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.Copy(source, staged);
                File.Move(staged, destination);
            }
            finally { File.Delete(staged); }
        }
    }

    private static void WriteApplication(bool replace)
    {
        Directory.CreateDirectory(AppDirectory);
        var staged = Path.Combine(AppDirectory, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using (var payload = OpenPayload())
            using (var file = File.Create(staged))
                payload.CopyTo(file);
            if (replace)
            {
                File.Replace(staged, AppPath, null);
                CreateShortcut();
            }
            else
            {
                File.Move(staged, AppPath);
                try { CreateShortcut(); }
                catch { File.Delete(AppPath); throw; }
            }
        }
        finally { File.Delete(staged); }
    }

    private static void Uninstall()
    {
        bool ownsMutex;
        using (var instance = new System.Threading.Mutex(true, @"Local\GrumbleDesktop", out ownsMutex))
        {
            if (!ownsMutex)
            {
                MessageBox.Show("Choose Quit Sidekick from the tray menu, then reopen Setup to uninstall.",
                    "Sidekick Setup");
                return;
            }
            File.Delete(AppPath);
            File.Delete(ShortcutPath);
            if (Directory.Exists(AppDirectory) && Directory.GetFileSystemEntries(AppDirectory).Length == 0)
                Directory.Delete(AppDirectory);
        }
        MessageBox.Show("Sidekick was removed. Your saved data is still on this PC.", "Sidekick Setup");
    }

    private static void CreateShortcut()
    {
        var shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
        try
        {
            var shortcut = shell.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null,
                shell, new object[] { ShortcutPath });
            try
            {
                var type = shortcut.GetType();
                type.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { AppPath });
                type.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { AppDirectory });
                type.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { AppPath + ",0" });
                type.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            finally { Marshal.FinalReleaseComObject(shortcut); }
        }
        finally { Marshal.FinalReleaseComObject(shell); }
        const int updateItem = 0x2000;
        const uint pathUnicode = 0x0005;
        SHChangeNotify(updateItem, pathUnicode, AppPath, IntPtr.Zero);
        SHChangeNotify(updateItem, pathUnicode, ShortcutPath, IntPtr.Zero);
    }
}
