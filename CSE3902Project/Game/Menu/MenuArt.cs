using CSE3902Project.Game.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.Menu;

/// Draws the boxes and shapes the menu screens are made of (all from one stretched white pixel).
public static class MenuArt
{
    private const int HeartGap = 6;

    public static void FillRectangle(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
    {
        spriteBatch.Draw(HudSpriteFactory.Instance.Pixel, rectangle, color);
    }

    //a see through color over the whole screen, so the game behind looks dimmed
    public static void DimScreen(SpriteBatch spriteBatch, Viewport viewport, Color color)
    {
        FillRectangle(spriteBatch, new Rectangle(0, 0, viewport.Width, viewport.Height), color);
    }

    //a dark blue box with a pixel art border and little studs in the corners
    public static void DrawPanel(SpriteBatch spriteBatch, Rectangle panel, Color borderColor)
    {
        Color innerEdge = Color.Lerp(borderColor, Color.Black, 0.5f);

        FillRectangle(spriteBatch, panel, Color.Black);
        FillRectangle(spriteBatch, Shrink(panel, 3), borderColor);
        FillRectangle(spriteBatch, Shrink(panel, 6), innerEdge);
        FillRectangle(spriteBatch, Shrink(panel, 8), MenuStyle.PanelFill);

        int stud = 8;
        FillRectangle(spriteBatch, new Rectangle(panel.Left + 2, panel.Top + 2, stud, stud), borderColor);
        FillRectangle(spriteBatch, new Rectangle(panel.Right - 2 - stud, panel.Top + 2, stud, stud), borderColor);
        FillRectangle(spriteBatch, new Rectangle(panel.Left + 2, panel.Bottom - 2 - stud, stud, stud), borderColor);
        FillRectangle(spriteBatch, new Rectangle(panel.Right - 2 - stud, panel.Bottom - 2 - stud, stud, stud),
            borderColor);
    }

    //a row of the same heart picture, centered on centerX
    public static void DrawHeartRow(SpriteBatch spriteBatch, Sprite heart, int count, int centerX, int top)
    {
        int heartWidth = HudSpriteFactory.Instance.HeartWidth;
        int totalWidth = count * heartWidth + (count - 1) * HeartGap;
        int left = centerX - totalWidth / 2;

        for (int i = 0; i < count; i++)
        {
            heart.Draw(spriteBatch, new Vector2(left + i * (heartWidth + HeartGap), top));
        }
    }

    private static Rectangle Shrink(Rectangle rectangle, int amount)
    {
        return new Rectangle(rectangle.X + amount, rectangle.Y + amount,
            rectangle.Width - 2 * amount, rectangle.Height - 2 * amount);
    }
}
