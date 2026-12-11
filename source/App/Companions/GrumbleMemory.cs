using System;
using System.Globalization;
using System.IO;

internal sealed class GrumbleMemory
{
    private readonly string memoryPath;
    internal int Familiarity;
    internal DateTime LastVisit;

    internal GrumbleMemory(PetKind pet)
    {
        memoryPath = Path.Combine(Path.GetDirectoryName(PetSettings.FilePath),
            pet == PetKind.Assistant ? "mira-personality.txt" :
            pet == PetKind.Dragon ? "ember-personality.txt" : pet == PetKind.Dog ? "pippin-personality.txt" : "personality.txt");
    }

    internal static GrumbleMemory Load(PetKind pet)
    {
        var memory = new GrumbleMemory(pet);
        try
        {
            var fields = File.ReadAllLines(memory.memoryPath);
            int familiarity;
            DateTime visit;
            if (fields.Length > 0 && int.TryParse(fields[0], out familiarity))
                memory.Familiarity = Math.Max(0, Math.Min(12, familiarity));
            if (fields.Length > 1 && DateTime.TryParseExact(fields[1], "O", CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out visit))
                memory.LastVisit = visit.ToUniversalTime();
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return memory;
    }

    internal void Save(DateTime now)
    {
        var pending = memoryPath + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(memoryPath));
            File.WriteAllLines(pending, new[] { Familiarity.ToString(CultureInfo.InvariantCulture),
                now.ToString("O", CultureInfo.InvariantCulture) });
            if (File.Exists(memoryPath)) File.Replace(pending, memoryPath, null);
            else File.Move(pending, memoryPath);
            LastVisit = now;
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
