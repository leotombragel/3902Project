using CSE3902Project.Game.Command;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Menu;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CSE3902Project.Game.State;

/// Options: turn the music on and off and look at the controls.
public class OptionsState : IGameState
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly MenuList _menu;
    private readonly ICommand _backCommand;

    public OptionsState(GraphicsDevice graphics, StateManager stateManager)
    {
        _graphicsDevice = graphics;
        _backCommand = new CloseScreenCommand(stateManager);

        _menu = new MenuList(graphics.Viewport.Width / 2, 200);
        _menu.Add(new MenuItem(() => "Music: " + (MusicFactory.Instance.IsMuted ? "Off" : "On"),
            new ToggleMusicCommand(MusicFactory.Instance)));
        _menu.Add(new MenuItem("Controls", new OpenScreenCommand(stateManager,
            () => new ControlsState(graphics, stateManager))));
        _menu.Add(new MenuItem("Back", _backCommand));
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
            _backCommand.Execute();
        }
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        Viewport viewport = _graphicsDevice.Viewport;
        int centerX = viewport.Width / 2;

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        MenuArt.DimScreen(spriteBatch, viewport, Color.Black * 0.55f);
        MenuArt.DrawPanel(spriteBatch, new Rectangle(centerX - 210, 95, 420, 290), MenuStyle.Gold);

        TextCreator.DrawCenteredTitleText("OPTIONS", centerX, 112, spriteBatch, MenuStyle.Gold);
        _menu.Draw(spriteBatch);
        spriteBatch.End();
    }
}
