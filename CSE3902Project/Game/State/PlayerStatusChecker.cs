using System;
using System.Collections.Generic;
using System.Linq;
using CSE3902Project.Game.Command;
using CSE3902Project.Game.Entity;
using CSE3902Project.Game.Menu;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.State;

/// <summary>
///     Updates the active game state based on if the player died or completed the level
/// </summary>
public class PlayerStatusChecker
{
    private readonly Dictionary<Func<bool>, ICommand> _conditions;

    public PlayerStatusChecker(Player player, StateManager stateManager, GameplayState gameplayState,
        GraphicsDevice device, Game1 game)
    {
        //winning a stage with another one after it asks where to go next
        var winLook = gameplayState.SelectedStage.Next == null ? EndScreenLook.Victory : EndScreenLook.StageClear;

        _conditions = new Dictionary<Func<bool>, ICommand>
        {
            {
                () => player.IsDead, new GameOverCommand(
                    new GameOverState(gameplayState, device, stateManager, game, EndScreenLook.Loss, true),
                    stateManager)
            },
            {
                () => player.FinishedLevel,
                new GameOverCommand(new GameOverState(gameplayState, device, stateManager, game, winLook, false),
                    stateManager)
            }
        };
    }

    public void Update()
    {
        foreach (var condition in _conditions.Where(condition => condition.Key()))
        {
            condition.Value.Execute();
            break;
        }
    }
}