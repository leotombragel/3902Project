using System.Collections.Generic;
using CSE3902Project.Game.Debug;
using CSE3902Project.Game.Hud;
using CSE3902Project.Game.Items;
using CSE3902Project.Game.Tiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace CSE3902Project.Game.State;

public class DebugActions
{
    private static readonly ItemType[] EquippableItems =
    [
        ItemType.Boomerang, ItemType.Bow, ItemType.Bomb, ItemType.Torch
    ];

    private static readonly StageCellType[] EnemyTypes =
    [
        StageCellType.Aquamentus, StageCellType.Keese, StageCellType.Stalfo, StageCellType.Wizzrobe,
        StageCellType.WallMaster
    ];

    private readonly GameplayState _gameplayState;
    private readonly StateManager _stateManager;
    
    private int _enemyIndex;
    private int _itemIndex;

    public DebugActions(StateManager stateManager, GameplayState gameplayState)
    {
        _stateManager = stateManager;
        _gameplayState = gameplayState;
        Options = BuildOptions();
    }

    public IReadOnlyList<DebugOption> Options { get; }

    private IReadOnlyList<DebugOption> BuildOptions()
    {
        var gs = _gameplayState;

        return
        [
            // Status
            new DebugReadoutOption("Status",
                "Player Position", () => $"( {(int)_gameplayState.CurrentPlayer.Position.X}, {(int)_gameplayState.CurrentPlayer.Position.Y})"),
            new DebugReadoutOption("Status", "Player Health", () => _gameplayState.CurrentPlayer.Health.ToString()),
            new DebugReadoutOption("Status", "Player Rupees", () => _gameplayState.CurrentPlayer.Rupees.ToString()),
            new DebugReadoutOption("Status", "Player State", () => _gameplayState.CurrentPlayer.CurrentState.GetType().Name),
            new DebugReadoutOption("Status", "Enemies in Level", () => gs.EnemyCount.ToString()),

            // Toggles
            new DebugToggleOption("Debug", "Show Hitboxes",
                () => gs.ShowHitboxes,
                val => gs.ShowHitboxes = val),
            new DebugToggleOption("Debug", "God Mode",
                () => _gameplayState.CurrentPlayer.IsInvincible,
                val => _gameplayState.CurrentPlayer.IsInvincible = val),
            new DebugToggleOption("Debug", "Mute Music",
                () => MediaPlayer.Volume == 0.0f,
                _ => MusicFactory.Instance.ToggleMusic()),

            // Player
            new DebugStepperOption("Player", "Health",
                () => _gameplayState.CurrentPlayer.Health.ToString(),
                () => _gameplayState.CurrentPlayer.Health--,
                () => _gameplayState.CurrentPlayer.Health++),
            new DebugStepperOption("Player", "Rupees",
                () => _gameplayState.CurrentPlayer.Rupees.ToString(),
                () => _gameplayState.CurrentPlayer.Rupees--,
                () => _gameplayState.CurrentPlayer.Rupees++),
            new DebugStepperOption("Items", "Selected Item",
                () => EquippableItems[_itemIndex].ToString(),
                () => _itemIndex = WrapIndex(_itemIndex - 1, EquippableItems.Length),
                () => _itemIndex = WrapIndex(_itemIndex + 1, EquippableItems.Length)),
            new DebugActionOption("Items", "Give Selected Item", GiveSelectedItem),
            new DebugActionOption("Items", "Clear Held Item", _gameplayState.CurrentPlayer.ClearCurrentItem),

            // Enemies
            new DebugStepperOption("Enemies", "Enemy Type",
                () => EnemyTypes[_enemyIndex].ToString(),
                () => _enemyIndex = WrapIndex(_enemyIndex - 1, EnemyTypes.Length),
                () => _enemyIndex = WrapIndex(_enemyIndex + 1, EnemyTypes.Length)),
            new DebugActionOption("Enemies", "Spawn Near Player", SpawnSelectedEnemy),
            new DebugActionOption("Enemies", "Clear All Enemies", gs.ClearEnemies),
            
            // Teleport
            new DebugActionOption("Warp", "Teleport to Spawn/Checkpoint", TeleportToSpawn, CloseMenuAfter: true),
            new DebugActionOption("Warp", "Warp Pipe 1 (Underground)", () => WarpToPipe(0), CloseMenuAfter: true),
            new DebugActionOption("Warp", "Warp Pipe 2 (Overworld)", () => WarpToPipe(1), CloseMenuAfter: true),
            
            // Game State
            new DebugActionOption("Game State", "Reset Level", () => gs.ResetGame(false), CloseMenuAfter: true),
            new DebugActionOption("Game State", "Trigger Victory", TriggerVictory, CloseMenuAfter: true),
            new DebugActionOption("Game State", "Trigger Game Over", TriggerGameOver, CloseMenuAfter: true),
        ];
    }

    private static int WrapIndex(int index, int length)
    {
        return (index + length) % length;
    }

    private void GiveSelectedItem()
    {
        _gameplayState.CurrentPlayer.InteractWithItem(
            ItemFactory.Create(EquippableItems[_itemIndex], Vector2.Zero)); }

    private void SpawnSelectedEnemy()
    {
        const int distanceX = 100;
        _gameplayState.SpawnEnemy(EnemyTypes[_enemyIndex], _gameplayState.CurrentPlayer.Position + new Vector2(distanceX, 0));
    }

    private void TeleportToSpawn()
    {
        _gameplayState.CurrentPlayer.Position = _gameplayState.CurrentStage.GetPlayerSpawnPosition();
    }
    
    private void WarpToPipe(int pipeIndex)
    {
        var stage = _gameplayState.CurrentStage;
        if (pipeIndex < 0 || pipeIndex >= stage.PipeEntrances.Count) return;

        var entrance = stage.PipeEntrances[pipeIndex];
        _gameplayState.CurrentPlayer.Movement.TeleportTo(stage.GetPipeExitPosition(entrance));
        _gameplayState.SetBlackBackground(pipeIndex == 0);
    }

    private void TriggerVictory()
    {
        var player = _gameplayState.CurrentPlayer;
        player.IsDead = false;
        player.AcceptsStateChanges = true;
        player.InteractWithItem(new TriforceItem(player.Position));
    }
    
    private void TriggerGameOver()
    {
        var player = _gameplayState.CurrentPlayer;
        player.IsInvincible = false;
        player.AcceptsStateChanges = true;
        player.Die();
    }
}