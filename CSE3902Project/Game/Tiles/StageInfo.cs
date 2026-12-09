namespace CSE3902Project.Game.Tiles;

/// One stage the player can pick: its name, its level file and which stage comes after it.
public class StageInfo
{
    //1-2 has to be made first because 1-1 points to it
    public static readonly StageInfo Stage12 = new StageInfo("1-2", "1-2LevelExcel.csv", null);
    public static readonly StageInfo Stage11 = new StageInfo("1-1", "1-1LevelExcel.csv", Stage12);

    private StageInfo(string name, string fileName, StageInfo next)
    {
        Name = name;
        FileName = fileName;
        Next = next;
    }

    public string Name { get; }
    public string FileName { get; }

    //null when this is the last stage
    public StageInfo Next { get; }
}
