using System;
using CSE3902Project.Game.State;

namespace CSE3902Project.Game.Command;

/// Opens a new screen on top of the current one. It makes a fresh screen each time it runs.
public class OpenScreenCommand : ICommand
{
    private readonly StateManager _stateManager;
    private readonly Func<IGameState> _createScreen;

    public OpenScreenCommand(StateManager stateManager, Func<IGameState> createScreen)
    {
        _stateManager = stateManager;
        _createScreen = createScreen;
    }

    public void Execute()
    {
        _stateManager.Push(_createScreen());
    }
}
