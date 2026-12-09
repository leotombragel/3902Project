using CSE3902Project.Game.State;

namespace CSE3902Project.Game.Command;

/// Starts again (from the checkpoint after dying) and closes the win or loss screen.
public class PlayAgainCommand : ICommand
{
    private readonly GameplayState _game;
    private readonly StateManager _stateManager;
    private readonly bool _restoreCheckpoint;

    public PlayAgainCommand(GameplayState game, StateManager stateManager, bool restoreCheckpoint)
    {
        _game = game;
        _stateManager = stateManager;
        _restoreCheckpoint = restoreCheckpoint;
    }

    public void Execute()
    {
        _game.ResetGame(_restoreCheckpoint);
        _stateManager.Pop();
    }
}
