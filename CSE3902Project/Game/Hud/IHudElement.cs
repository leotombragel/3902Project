using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.Hud;

/// One piece of the hud, so the Hud class can treat them all the same way.
public interface IHudElement
{
    void Update(GameTime gameTime);

    void Draw(SpriteBatch spriteBatch);
}
