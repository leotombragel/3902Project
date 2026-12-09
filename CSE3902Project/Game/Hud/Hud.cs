using System.Collections.Generic;
using CSE3902Project.Game.Entity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.Hud;

/// Everything drawn on top of the screen: hearts (top left), rupees and held item (top right).
public class Hud
{
    private const int Margin = 12;

    private readonly List<IHudElement> _elements = new List<IHudElement>();

    public Hud(Player player, int screenWidth)
    {
        _elements.Add(new HeartsDisplay(player, new Vector2(Margin, Margin)));
        _elements.Add(new RupeeCounter(player, new Vector2(screenWidth - 100, Margin)));
        _elements.Add(new HeldItemDisplay(player, new Vector2(screenWidth - 64, 52)));
    }

    public void Update(GameTime gameTime)
    {
        foreach (IHudElement element in _elements)
        {
            element.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (IHudElement element in _elements)
        {
            element.Draw(spriteBatch);
        }
    }
}
