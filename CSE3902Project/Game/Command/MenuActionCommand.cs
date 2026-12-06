using System;

namespace CSE3902Project.Game.Command;

public class MenuActionCommand : ICommand
{
    private readonly Action _execute;

    public MenuActionCommand(Action execute)
    {
        _execute = execute;
    }

    public void Execute()
    {
        _execute();
    }
}