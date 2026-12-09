using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Menu;

/// The words and colors that make the win screen and the loss screen look different.
public class EndScreenLook
{
    public static readonly EndScreenLook Victory = new EndScreenLook(
        "VICTORY!", "Link made it to the end of the level.", MenuStyle.Gold, new Color(10, 20, 80), true);

    //won a stage that has another one after it
    public static readonly EndScreenLook StageClear = new EndScreenLook(
        "CLEARED!", "Where does Link go next?", MenuStyle.Gold, new Color(10, 20, 80), true);

    public static readonly EndScreenLook Loss = new EndScreenLook(
        "GAME OVER", "Link has fallen. Try again?", MenuStyle.Crimson, new Color(70, 0, 0), false);

    private EndScreenLook(string title, string subtitle, Color accentColor, Color tintColor, bool showFullHearts)
    {
        Title = title;
        Subtitle = subtitle;
        AccentColor = accentColor;
        TintColor = tintColor;
        ShowFullHearts = showFullHearts;
    }

    public string Title { get; }
    public string Subtitle { get; }

    //used for the title words and the panel border
    public Color AccentColor { get; }

    //laid over the frozen game behind the screen
    public Color TintColor { get; }

    //red hearts on the win screen, gray hearts on the loss screen
    public bool ShowFullHearts { get; }
}
