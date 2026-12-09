using CSE3902Project.Game.Command;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Menu;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CSE3902Project.Game.State;

/// The pause screen: Resume, Options, Main Menu and Quit. Esc also resumes.
public class PauseState : IGameState
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly MenuList _menu;
    private readonly ICommand _resumeCommand;

    public PauseState(GraphicsDevice graphics, StateManager stateManager, Game1 game, GameplayState gameplayState)
    {
        _graphicsDevice = graphics;
        _resumeCommand = new ResumeCommand(stateManager);

        _menu = new MenuList(graphics.Viewport.Width / 2, 175);
        _menu.Add(new MenuItem("Resume", _resumeCommand));
        _menu.Add(new MenuItem("Options", new OpenScreenCommand(stateManager,
            () => new OptionsState(graphics, stateManager))));
        _menu.Add(new MenuItem("Main Menu", new ReturnToTitleCommand(gameplayState, stateManager)));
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

        if (MenuInput.WasPressed(Keys.Escape))
        {
            _resumeCommand.Execute();
        }
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Viewport viewport = _graphicsDevice.Viewport;
        int centerX = viewport.Width / 2;

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        MenuArt.DimScreen(spriteBatch, viewport, Color.Black * 0.55f);
        MenuArt.DrawPanel(spriteBatch, new Rectangle(centerX - 210, 70, 420, 340), MenuStyle.Gold);

        TextCreator.DrawCenteredTitleText("PAUSED", centerX, 88, spriteBatch, MenuStyle.Gold);
        _menu.Draw(spriteBatch);
        spriteBatch.End();
    }
}
