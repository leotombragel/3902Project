using System;
using CSE3902Project.Game.Command;

namespace CSE3902Project.Game.Menu;

/// One line in a menu: the words on it and the command that runs when it is picked.
public class MenuItem
{
    private readonly Func<string> _getText;
    private readonly ICommand _command;

    public MenuItem(string text, ICommand command)
    {
        _getText = () => text;
        _command = command;
    }

    //for lines whose words change, like "Music: On" and "Music: Off"
    public MenuItem(Func<string> getText, ICommand command)
    {
        _getText = getText;
        _command = command;
    }

    public string Text => _getText();

    public void Select()
    {
        _command.Execute();
    }
}
