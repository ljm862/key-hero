namespace KeyHero.Game;

public class LobbyStarter
{
    public LevelInfo StartGame(string levelName = "testlevel")
    {
        var levelInfo = GameFileReader.ReadFile(levelName);
        Console.WriteLine($"Loaded {levelName}. Name: {levelInfo.LevelName}. Length: {levelInfo.Length}");
        return levelInfo;
    }
    
}