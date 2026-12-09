using CSE3902Project.Game.Command;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Menu;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.State;

/// The screen shown when the game starts: scenery, the game name and Start / Options / Quit.
public class TitleState : IGameState
{
    private const string GameTitle = "LINK'S QUEST";

    private readonly GraphicsDevice _graphicsDevice;
    private readonly Background _background;
    private readonly MenuList _menu;
    private readonly Sprite _heart;

    public TitleState(GraphicsDevice graphics, StateManager stateManager, Game1 game, GameplayState gameplayState)
    {
        _graphicsDevice = graphics;

        int width = graphics.Viewport.Width;
        _background = new Background(width, graphics.Viewport.Height);
        _heart = HudSpriteFactory.Instance.CreateHeart();

        _menu = new MenuList(width / 2, 222);
        _menu.Add(new MenuItem("Start Game", new OpenScreenCommand(stateManager,
            () => new StageSelectState(graphics, stateManager, gameplayState))));
        _menu.Add(new MenuItem("Options", new OpenScreenCommand(stateManager,
            () => new OptionsState(graphics, stateManager))));
        _menu.Add(new MenuItem("Quit", new ExitCommand(game)));
    }

    public void Enter()
    {
    }

    public void Exit()
    {
    }

    public void Update(GameTime gameTime)
    {
        _menu.Update();
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Viewport viewport = _graphicsDevice.Viewport;
        int centerX = viewport.Width / 2;

        //scenery first, then everything else with sharp pixels
        spriteBatch.Begin();
        _background.Draw(spriteBatch);
        spriteBatch.End();

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        MenuArt.DimScreen(spriteBatch, viewport, Color.Black * 0.35f);

        TextCreator.DrawCenteredTitleText(GameTitle, centerX, 42, spriteBatch, MenuStyle.Gold);
        MenuArt.DrawHeartRow(spriteBatch, _heart, 3, centerX, 145);

        MenuArt.DrawPanel(spriteBatch, new Rectangle(centerX - 160, 195, 320, 185), MenuStyle.Gold);
        _menu.Draw(spriteBatch);

        TextCreator.DrawCenteredSmallText("Up / Down to move, Enter to pick", centerX, 425, spriteBatch,
            MenuStyle.LightText);
        spriteBatch.End();
    }
}
