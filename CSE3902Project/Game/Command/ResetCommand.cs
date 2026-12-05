using CSE3902Project.Game.State;

namespace CSE3902Project.Game.Command;

public class ResetCommand : ICommand
{
    private readonly GameplayState _game;
    private readonly bool _restoreCheckpoint;
    public ResetCommand(GameplayState game, bool restoreCheckpoint)
    {
        _game = game;
        _restoreCheckpoint = restoreCheckpoint;

        //private readonly Game1 _game;
    }

    public void Execute()
    {
        _game.ResetGame(_restoreCheckpoint);
    }
}