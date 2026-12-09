using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.Graphics;

public class TextCreator
{
    private static SpriteFont _font;
    private static SpriteFont _hyliaSerif;

    //the Hylia font at three bigger sizes for the menu screens
    private static SpriteFont _titleFont;
    private static SpriteFont _menuFont;
    private static SpriteFont _smallFont;

    public static void Initialize(ContentManager content)
    {
        _font = content.Load<SpriteFont>("fonts/game");
        _hyliaSerif = content.Load<SpriteFont>("fonts/HyliaSerifBeta-Regular");
        _titleFont = content.Load<SpriteFont>("fonts/hylia_title");
        _menuFont = content.Load<SpriteFont>("fonts/hylia_menu");
        _smallFont = content.Load<SpriteFont>("fonts/hylia_small");
    }

    public static Vector2 MeasureMenuText(string text)
    {
        return _menuFont.MeasureString(text);
    }

    public static void DrawCenteredTitleText(string text, int centerX, int top, SpriteBatch spriteBatch, Color color)
    {
        DrawCentered(_titleFont, text, centerX, top, spriteBatch, color);
    }

    public static void DrawCenteredMenuText(string text, int centerX, int top, SpriteBatch spriteBatch, Color color)
    {
        DrawCentered(_menuFont, text, centerX, top, spriteBatch, color);
    }

    public static void DrawCenteredSmallText(string text, int centerX, int top, SpriteBatch spriteBatch, Color color)
    {
        DrawCentered(_smallFont, text, centerX, top, spriteBatch, color);
    }

    //small text that starts at the left (used for lists like the controls)
    public static void DrawSmallText(string text, Vector2 position, SpriteBatch spriteBatch, Color color)
    {
        spriteBatch.DrawString(_smallFont, text, position + new Vector2(2, 2), Color.Black);
        spriteBatch.DrawString(_smallFont, text, position, color);
    }

    //black copy 2 pixels down and right under the colored text so it is easy to read
    private static void DrawCentered(SpriteFont font, string text, int centerX, int top, SpriteBatch spriteBatch,
        Color color)
    {
        Vector2 size = font.MeasureString(text);
        Vector2 position = new Vector2((int)(centerX - size.X / 2f), top);

        spriteBatch.DrawString(font, text, position + new Vector2(2, 2), Color.Black);
        spriteBatch.DrawString(font, text, position, color);
    }
    
    public static void CreateText(string text, Vector2 position, SpriteBatch spriteBatch)
    {
        spriteBatch.DrawString(_font, text, position, Color.Black);
    }

    //same thing but you pick the color
    public static void CreateText(string text, Vector2 position, SpriteBatch spriteBatch, Color color)
    {
        spriteBatch.DrawString(_font, text, position, color);
    }

    public static void CreateHyliaSerifText(string text, Vector2 position, SpriteBatch spriteBatch, Color color)
    {
        spriteBatch.DrawString(_hyliaSerif, text, position, color);
    }

    public static void CreateSprint0Text(GameWindow window, SpriteBatch spriteBatch)
    {
        CreateText(
            """
            Use A/D for walking, space to jump, and click for rocking chair
            Credits
            Program made by: Uthman Wood
            Font is Noto Sans from Google Fonts
            Sprites retrieved from Super Mario Wiki
            Gifs were converted to PNG sprite sheets using ImageMagick
            
            https://www.mariowiki.com/File:Cranky_Kong_DKC_walking.gif
            https://www.mariowiki.com/Gallery:Cranky_Kong#/media/File:CrankyKongCountry.gif
            https://www.mariowiki.com/File:Cranky_Kong_DKC_sprite.png
            """,
            new Vector2(window.ClientBounds.Width * 0.05f,
                window.ClientBounds.Height * 0.4f),
            spriteBatch);
    }
}