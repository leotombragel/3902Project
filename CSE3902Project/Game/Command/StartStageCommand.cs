using CSE3902Project.Game.State;
using CSE3902Project.Game.Tiles;

namespace CSE3902Project.Game.Command;

/// Loads a stage and closes every menu so the player can start playing it.
public class StartStageCommand : ICommand
{
    private readonly GameplayState _game;
    private readonly StateManager _stateManager;
    private readonly StageInfo _stage;

    public StartStageCommand(GameplayState game, StateManager stateManager, StageInfo stage)
    {
        _game = game;
        _stateManager = stateManager;
        _stage = stage;
    }

    public void Execute()
    {
        _stateManager.CloseAllScreens();
        _game.LoadStage(_stage);
    }
}
