using CSE3902Project.Game.Command;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Menu;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CSE3902Project.Game.State;

/// A list of the keys and what they do. Enter or Esc goes back.
public class ControlsState : IGameState
{
    private const int KeyColumnX = 140;
    private const int ActionColumnX = 290;
    private const int FirstRowY = 124;
    private const int RowHeight = 27;

    //each pair is the key and then what it does
    private static readonly string[,] Controls =
    {
        { "A / D", "Move left and right" },
        { "Space", "Jump" },
        { "N or Z", "Sword" },
        { "K", "Use item (hold to draw the bow)" },
        { "W A S D", "Go into a pipe" },
        { "M", "Music on and off" },
        { "Esc", "Pause" },
        { "~", "Debug menu" }
    };

    private readonly GraphicsDevice _graphicsDevice;
    private readonly ICommand _backCommand;

    public ControlsState(GraphicsDevice graphics, StateManager stateManager)
    {
        _graphicsDevice = graphics;
        _backCommand = new CloseScreenCommand(stateManager);
    }

    public void Enter()
    {
    }

    public void Exit()
    {
    }

    public void Update(GameTime gameTime)
    {
        if (MenuInput.WasPressed(Keys.Enter) || MenuInput.WasPressed(Keys.Escape))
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
        MenuArt.DrawPanel(spriteBatch, new Rectangle(centerX - 300, 25, 600, 430), MenuStyle.Gold);

        TextCreator.DrawCenteredTitleText("CONTROLS", centerX, 38, spriteBatch, MenuStyle.Gold);

        for (int i = 0; i < Controls.GetLength(0); i++)
        {
            int y = FirstRowY + i * RowHeight;
            TextCreator.DrawSmallText(Controls[i, 0], new Vector2(KeyColumnX, y), spriteBatch, MenuStyle.Gold);
            TextCreator.DrawSmallText(Controls[i, 1], new Vector2(ActionColumnX, y), spriteBatch,
                MenuStyle.LightText);
        }

        TextCreator.DrawCenteredSmallText("Press Enter to go back", centerX, 415, spriteBatch, MenuStyle.LightText);
        spriteBatch.End();
    }
}
