using CSE3902Project.Game.State;

namespace CSE3902Project.Game.Command;

/// Closes the screen on top (title screen, options, controls...) and goes back to what is under it.
public class CloseScreenCommand : ICommand
{
    private readonly StateManager _stateManager;

    public CloseScreenCommand(StateManager stateManager)
    {
        _stateManager = stateManager;
    }

    public void Execute()
    {
        _stateManager.Pop();
    }
}
