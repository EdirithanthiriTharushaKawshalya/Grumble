using System;
using System.IO;

internal sealed class PetSettings
{
    internal static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sidekick", "preferences.txt");
    internal int Size = 100;
    internal int CursorMode = 1;
    internal int HoverCursor = 0;
    internal bool CrossDisplays = true;
    internal bool Roam = true;
    internal bool AskForAttention = true;
    internal PetKind Pet = PetKind.Cat;

    internal static PetSettings Load()
    {
        var preferences = new PetSettings();
        try
        {
            var fields = File.ReadAllLines(FilePath);
            int size, mode, cursor;
            bool cross, roam;
            if (fields.Length >= 5 &&
                int.TryParse(fields[0], out size) && int.TryParse(fields[1], out mode) &&
                int.TryParse(fields[2], out cursor) && bool.TryParse(fields[3], out cross) &&
                bool.TryParse(fields[4], out roam))
            {
                preferences.Size = Math.Min(180, Math.Max(50, size));
                preferences.CursorMode = Math.Min(2, Math.Max(0, mode));
                preferences.HoverCursor = Math.Min(2, Math.Max(0, cursor));
                preferences.CrossDisplays = cross;
                preferences.Roam = roam;
                bool attention;
                if (fields.Length >= 6 && bool.TryParse(fields[5], out attention)) preferences.AskForAttention = attention;
                if (fields.Length >= 7 && fields[6] == "Dog") preferences.Pet = PetKind.Dog;
                if (fields.Length >= 7 && fields[6] == "Dragon") preferences.Pet = PetKind.Dragon;
                if (fields.Length >= 7 && fields[6] == "Assistant") preferences.Pet = PetKind.Assistant;
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return preferences;
    }

    internal void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
        var pending = FilePath + ".tmp";
        try
        {
            File.WriteAllLines(pending, new[] { Size.ToString(), CursorMode.ToString(),
                HoverCursor.ToString(), CrossDisplays.ToString(), Roam.ToString(), AskForAttention.ToString(), Pet.ToString() });
            if (File.Exists(FilePath)) File.Replace(pending, FilePath, null);
            else File.Move(pending, FilePath);
        }
        finally { File.Delete(pending); }
    }
}
