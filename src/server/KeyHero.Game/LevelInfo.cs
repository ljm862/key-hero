namespace KeyHero.Game;

public record struct Note(int Time, int NoteType);

public class LevelInfo
{
    public int LevelId;
    
    public string LevelName;

    public int Length;

    public List<Note> Notes;

    public KeyHero.Proto.LevelInfo ToProto()
    {
        var proto = new KeyHero.Proto.LevelInfo()
        {
            Length = Length,
            LevelId = LevelId,
            LevelName = LevelName,
        };
        
        foreach (var note in Notes)
        {
            proto.Notes.Add(new KeyHero.Proto.Note()
            {
                Time = note.Time,
                NoteType = note.NoteType
            });
        }
        
        return proto;
    }
}