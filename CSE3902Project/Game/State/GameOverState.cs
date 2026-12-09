using CSE3902Project.Game.Command;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Menu;
using CSE3902Project.Game.Tiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.State;

/// The win screen and the loss screen. EndScreenLook decides the words and colors.
public class GameOverState : IGameState
{
    private const int PanelTop = 70;

    private readonly GraphicsDevice _graphicsDevice;
    private readonly EndScreenLook _look;
    private readonly MenuList _menu;
    private readonly Sprite _heart;

    //restoreCheckpoint: Play Again starts from the last checkpoint (after dying) instead of the beginning
    public GameOverState(GameplayState gameplayState, GraphicsDevice graphicsDevice, StateManager stateManager,
        Game1 game, EndScreenLook look, bool restoreCheckpoint)
    {
        _graphicsDevice = graphicsDevice;
        _look = look;

        if (look.ShowFullHearts)
        {
            _heart = HudSpriteFactory.Instance.CreateHeart();
        }
        else
        {
            _heart = HudSpriteFactory.Instance.CreateEmptyHeart();
        }

        _menu = new MenuList(graphicsDevice.Viewport.Width / 2, 262);

        if (look == EndScreenLook.StageClear)
        {
            //the player chooses: keep going or head back to the title screen
            StageInfo nextStage = gameplayState.SelectedStage.Next;
            _menu.Add(new MenuItem("Go to " + nextStage.Name,
                new StartStageCommand(gameplayState, stateManager, nextStage)));
            _menu.Add(new MenuItem("Title Screen", new ReturnToTitleCommand(gameplayState, stateManager)));
        }
        else
        {
            _menu.Add(new MenuItem("Play Again",
                new PlayAgainCommand(gameplayState, stateManager, restoreCheckpoint)));
            _menu.Add(new MenuItem("Main Menu", new ReturnToTitleCommand(gameplayState, stateManager)));
            _menu.Add(new MenuItem("Quit", new ExitCommand(game)));
        }
    }

    public void Enter()
    {
        MusicFactory.StopMusic();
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

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        MenuArt.DimScreen(spriteBatch, viewport, _look.TintColor * 0.7f);
        MenuArt.DrawPanel(spriteBatch, new Rectangle(centerX - 220, PanelTop, 440, 350), _look.AccentColor);

        MenuArt.DrawHeartRow(spriteBatch, _heart, 3, centerX, PanelTop + 22);
        TextCreator.DrawCenteredTitleText(_look.Title, centerX, PanelTop + 62, spriteBatch, _look.AccentColor);
        TextCreator.DrawCenteredSmallText(_look.Subtitle, centerX, PanelTop + 138, spriteBatch,
            MenuStyle.LightText);

        _menu.Draw(spriteBatch);
        spriteBatch.End();
    }
}
