namespace KeyHero.Game;

public class GameFileReader
{
    public static LevelInfo ReadFile(string level)
    {
        // At some point probably need to build a proper parser if the levels get more complex.
        // That way we'd also be able to detect errors in files formating
        var lines = File.ReadAllLines(Path.Combine("Resources", "Levels", $"{level}.lvl"))
            .Select(l => l.Trim())
            .Where(l => l.Length > 0 && !l.StartsWith('#'))
            .ToArray();

        var meta = lines[0].Split('|');
        var notes = lines.Skip(1)
            .Select(l => l.Split(','))
            .Select(p => new Note(int.Parse(p[0].Trim()), int.Parse(p[1].Trim())))
            .ToList();

        return new LevelInfo
        {
            LevelId   = int.Parse(meta[0].Trim()),
            LevelName = meta[1].Trim(),
            Length    = int.Parse(meta[2].Trim()),
            Notes     = notes,
        };
    }
}