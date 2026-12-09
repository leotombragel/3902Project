using CSE3902Project.Game.Command;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Menu;
using CSE3902Project.Game.Tiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CSE3902Project.Game.State;

/// Pick which stage to play. Back or Esc returns to the title screen.
public class StageSelectState : IGameState
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly MenuList _menu;
    private readonly ICommand _backCommand;

    public StageSelectState(GraphicsDevice graphics, StateManager stateManager, GameplayState gameplayState)
    {
        _graphicsDevice = graphics;
        _backCommand = new CloseScreenCommand(stateManager);

        _menu = new MenuList(graphics.Viewport.Width / 2, 200);
        _menu.Add(new MenuItem("Stage " + StageInfo.Stage11.Name,
            new StartStageCommand(gameplayState, stateManager, StageInfo.Stage11)));
        _menu.Add(new MenuItem("Stage " + StageInfo.Stage12.Name,
            new StartStageCommand(gameplayState, stateManager, StageInfo.Stage12)));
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

        TextCreator.DrawCenteredTitleText("STAGES", centerX, 112, spriteBatch, MenuStyle.Gold);
        _menu.Draw(spriteBatch);
        spriteBatch.End();
    }
}
