using CSE3902Project.Game.State;

namespace CSE3902Project.Game.Command;

/// Closes the pause or win/loss screen, starts the level over and shows the title screen.
public class ReturnToTitleCommand : ICommand
{
    private readonly GameplayState _game;
    private readonly StateManager _stateManager;

    public ReturnToTitleCommand(GameplayState game, StateManager stateManager)
    {
        _game = game;
        _stateManager = stateManager;
    }

    public void Execute()
    {
        _stateManager.Pop();
        _game.ResetGame(false);
        _game.ShowTitleScreen();
    }
}
