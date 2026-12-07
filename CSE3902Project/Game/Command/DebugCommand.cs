using CSE3902Project.Game.State;

namespace CSE3902Project.Game.Command;

public class DebugCommand : ICommand
{
    private readonly DebugMenuState _debugState;
    private readonly StateManager _stateManager;

    public DebugCommand(DebugMenuState debugState, StateManager stateManager)
    {
        _debugState = debugState;
        _stateManager = stateManager;
    }

    public void Execute()
    {
        _stateManager.Push(_debugState);
    }
}