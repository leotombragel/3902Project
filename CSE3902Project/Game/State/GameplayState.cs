using System;
using System.Collections.Generic;
using System.Linq;
using CSE3902Project.Game.Audio;
using CSE3902Project.Game.Cameras;
using CSE3902Project.Game.Collision;
using CSE3902Project.Game.Command;
using CSE3902Project.Game.Damage;
using CSE3902Project.Game.Entity;
using CSE3902Project.Game.Entity.State.Player_States;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Input;
using CSE3902Project.Game.Items;
using CSE3902Project.Game.Tiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CSE3902Project.Game.State;

public class GameplayState : IGameState
{
    // Stage element collections
    private readonly List<ICombatActor> _actors = new();
    private readonly List<IAttack> _attacks = new();
    private readonly MusicFactory _backgroundMusic = MusicFactory.Instance;
    private readonly CollisionSystem _collisionSystem;
    private readonly List<IDamageSource> _damageSources = new();
    private readonly DebugMenuState _debugMenuState;
    private readonly List<IEnemy> _enemies = new();
    private readonly Game1 _game;
    private readonly GraphicsDevice _graphicsDevice;

    // Other
    private readonly PauseState _pauseState;
    private readonly List<IProjectile> _projectiles = new();
    private readonly StateManager _stateManager;
    private Background _background;

    // Other systems in the stage
    private Camera _camera;
    private CameraFollowPlayer _cameraFollowPlayer;

    private List<IController> _controllers;
    private Hud.Hud _hud;
    private bool _isInBlackBackground;
    private List<IItem> _items = new();

    // Standalone stage elements
    private PlayerStatusChecker _playerStatusChecker;

    public GameplayState(GraphicsDevice graphics, StateManager stateManager, Game1 game, StageInfo stage)
    {
        _stateManager = stateManager;
        _graphicsDevice = graphics;
        _game = game;
        SelectedStage = stage;

        _collisionSystem = new CollisionSystem(graphics);
        _pauseState = new PauseState(graphics, stateManager, game, this);
        _debugMenuState = new DebugMenuState(new DebugActions(stateManager, this), stateManager, this, graphics);
        ResetGame(false);
    }

    //puts the title screen on top (Game1 does this at the start, and Main Menu does it later)
    public void ShowTitleScreen()
    {
        _stateManager.Push(new TitleState(_graphicsDevice, _stateManager, _game, this));
    }

    //which stage is being played
    public StageInfo SelectedStage { get; private set; }

    //switch to a stage and start it from the beginning
    public void LoadStage(StageInfo stage)
    {
        SelectedStage = stage;
        ResetGame(false);
    }

    // Debug methods/properties
    internal Player CurrentPlayer { get; private set; }

    internal bool ShowHitboxes { get; set; }

    internal int EnemyCount => _enemies.Count;

    internal Stage CurrentStage { get; private set; }

    public void Enter()
    {
    }

    public void Exit()
    {
    }

    public void Update(GameTime gameTime)
    {
        foreach (var controller in _controllers) controller.Update();
        CurrentPlayer.Update(gameTime);
        foreach (var attack in _attacks) attack.Update(gameTime);

        _cameraFollowPlayer.Update();
        _hud.Update(gameTime);
        CurrentStage.Update(gameTime);
        CheckDeathZoneCollision();

        _playerStatusChecker.Update();

        //turn the items that popped out into real items
        foreach (var spawn in CurrentStage.PoppedItems)
        {
            var poppedItem = CreateItem(spawn);
            _items.Add(poppedItem);
            _actors.Add(poppedItem);
        }

        CurrentStage.PoppedItems.Clear();

        foreach (var item in _items) item.Update(gameTime);
        foreach (var projectile in _projectiles) projectile.Update(gameTime);
        foreach (var enemy in _enemies) enemy.Update(gameTime);

        _damageSources.Clear();
        _damageSources.AddRange(_projectiles);
        _damageSources.AddRange(_attacks);

        CollisionSystem.Update(_actors, _damageSources, CurrentStage.SolidRectangles);
        _collisionSystem.Update(CurrentPlayer, _enemies, CurrentStage.SolidRectangles);


        //special case for bombs breaking blocks
        foreach (var projectile in _projectiles.OfType<BombProjectile>())
        {
            if (projectile.IsExploding) CurrentStage.ExplodeBlocks(projectile.Bounds);
        }

        _projectiles.RemoveAll(projectile => projectile.IsFinished);
        _attacks.RemoveAll(attack => attack.IsFinished);
        _enemies.RemoveAll(enemy => enemy.IsDead);
        _items.RemoveAll(item => item.IsDead);
        _damageSources.RemoveAll(damageSource => damageSource.IsFinished);
    }


    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        //background stays still on the screen
        if (_isInBlackBackground) _graphicsDevice.Clear(Color.Black);
        spriteBatch.Begin();
        if (!_isInBlackBackground) _background.Draw(spriteBatch);
        spriteBatch.End();

        //everything in the stage gets moved by the camera
        spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camera.GetTransform());
        CurrentStage.Draw(spriteBatch);
        CurrentPlayer.Draw(spriteBatch);
        if (CurrentPlayer.CurrentState is PlayerEnteringPipeState { IsEnteringPipe: true } or
            PlayerExitingPipeState { IsExitingPipe: true })
            CurrentStage.DrawPipeTilesInForeground(spriteBatch);
        foreach (var item in _items) item.Draw(spriteBatch);
        foreach (var projectile in _projectiles) projectile.Draw(spriteBatch);
        foreach (var enemy in _enemies) enemy.Draw(spriteBatch);

        if (ShowHitboxes)
        {
            _collisionSystem.Draw(spriteBatch, _actors, _damageSources);
            _collisionSystem.DrawStageHitboxes(
                spriteBatch,
                CurrentStage.SolidTiles,
                CurrentPlayer.StageHitbox,
                CurrentStage.PipeEntranceBounds,
                CurrentStage.PipeExitBounds);
        }

        spriteBatch.End();


        //hud stays still on the screen (point sampling keeps the pixel art sharp)
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _hud.Draw(spriteBatch);
        spriteBatch.End();
    }

    private void CheckDeathZoneCollision()
    {
        if (CurrentStage.DeathZoneBounds.Any(bounds => bounds.Intersects(CurrentPlayer.StageHitbox)))
            CurrentPlayer.Die();
    }

    public void ResetGame(bool restoreCheckpoint)
    {
        _backgroundMusic.PlayOverworldMusic();

        var playerSpawnPosition = CurrentStage?.GetPlayerSpawnPosition();
       
        _isInBlackBackground = false;
        var keyboardController = new KeyboardController();
        var mouseController = new MouseController();

        var viewport = _graphicsDevice.Viewport;
        _background = new Background(viewport.Width, viewport.Height);
        CurrentStage = new Stage(viewport.Height, SelectedStage.FileName);
        _items = new List<IItem>();

        CurrentPlayer = new Player();
        CurrentPlayer.Position = restoreCheckpoint && playerSpawnPosition.HasValue
            ? playerSpawnPosition.Value
            : CurrentStage.GetPlayerSpawnPosition();
        CurrentPlayer.Movement.SetStageCollision(new PlayerStageCollision(CurrentStage.SolidTiles,
            CurrentStage.Bounds));

        _camera = new Camera(viewport.Width, viewport.Height);
        _hud = new Hud.Hud(CurrentPlayer, viewport.Width);
        _cameraFollowPlayer =
            new CameraFollowPlayer(_camera, CurrentPlayer, CurrentStage.Bounds, CurrentStage.CameraBounds.ToArray());

        _enemies.Clear();
        _projectiles.Clear();
        _actors.Clear();
        _damageSources.Clear();

        _actors.Add(CurrentPlayer);
        foreach (var spawn in CurrentStage.EnemySpawns)
        {
            var enemy = CreateEnemy(spawn);
            _enemies.Add(enemy);
            _actors.Add(enemy);
        }

        foreach (var item in CurrentStage.ItemSpawns) _items.Add(CreateItem(item));

        _actors.AddRange(_items);

        // Bind commands to button presses
        keyboardController.RegisterCommand(Keys.D, new PlayerMoveRightCommand(CurrentPlayer));
        keyboardController.RegisterCommand(Keys.A, new PlayerMoveLeftCommand(CurrentPlayer));
        keyboardController.RegisterPressCommand(Keys.Space, new PlayerJumpCommand(CurrentPlayer));
        keyboardController.RegisterPressCommand(Keys.N,
            new PlayerAttackCommand(CurrentPlayer, attack => _attacks.Add(attack)));
        keyboardController.RegisterPressCommand(Keys.Z,
            new PlayerAttackCommand(CurrentPlayer, attack => _attacks.Add(attack)));
        keyboardController.RegisterPressCommand(Keys.M, new ToggleMusicCommand(_backgroundMusic));
        keyboardController.RegisterCommand(Keys.S,
            new EnterPipeCommand(CurrentPlayer, CurrentStage, PipeDirection.Down,
                isBlack => _isInBlackBackground = isBlack));
        keyboardController.RegisterCommand(Keys.A,
            new EnterPipeCommand(CurrentPlayer, CurrentStage, PipeDirection.Left,
                isBlack => _isInBlackBackground = isBlack));
        keyboardController.RegisterCommand(Keys.D,
            new EnterPipeCommand(CurrentPlayer, CurrentStage, PipeDirection.Right,
                isBlack => _isInBlackBackground = isBlack));
        keyboardController.RegisterCommand(Keys.W,
            new EnterPipeCommand(CurrentPlayer, CurrentStage, PipeDirection.Up,
                isBlack => _isInBlackBackground = isBlack));

        var boomerangCommand =
            new PlayerThrowBoomerangCommand(CurrentPlayer, projectile => _projectiles.Add(projectile));
        var bombCommand = new PlayerThrowBombCommand(CurrentPlayer, projectile => _projectiles.Add(projectile));
        var fireCommand = new PlayerShootFireCommand(CurrentPlayer, projectile => _projectiles.Add(projectile));
        var bowDrawCommand = new PlayerBowDrawCommand(CurrentPlayer);
        //var bowDrawCommandNumber = new PlayerBowDrawCommand(_player, false);
        var bowReleaseCommand = new PlayerBowReleaseCommand(CurrentPlayer, projectile => _projectiles.Add(projectile));
        //var bowReleaseCommandNumber =
        //new PlayerBowReleaseCommand(_player, projectile => _projectiles.Add(projectile), false);
        var currentItemCommand =
            new PlayerUseCurrentItemCommand(CurrentPlayer,
                [boomerangCommand, bombCommand, fireCommand, bowDrawCommand]);

        keyboardController.RegisterPressCommand(Keys.K, currentItemCommand);
        keyboardController.RegisterReleaseCommand(Keys.K, bowReleaseCommand);
        //keyboardController.RegisterPressCommand(Keys.K, bowDrawCommand);

        //keyboardController.RegisterPressCommand(Keys.D1, boomerangCommand);
        //keyboardController.RegisterPressCommand(Keys.D2, bombCommand);
        //keyboardController.RegisterPressCommand(Keys.D3, fireCommand);
        //keyboardController.RegisterPressCommand(Keys.D4, bowDrawCommandNumber);
        //keyboardController.RegisterReleaseCommand(Keys.D4, bowReleaseCommandNumber);

        keyboardController.RegisterPressCommand(Keys.Escape, new PauseCommand(_pauseState, _stateManager));
        keyboardController.RegisterPressCommand(Keys.OemTilde, new DebugCommand(_debugMenuState, _stateManager));

        _controllers = [keyboardController, mouseController];

        _playerStatusChecker = new PlayerStatusChecker(CurrentPlayer, _stateManager, this, _graphicsDevice, _game);
    }

    private IEnemy CreateEnemy(EnemySpawn spawn)
    {
        return spawn.Type switch
        {
            StageCellType.Aquamentus => new AquamentusEnemy(CurrentPlayer, _projectiles, spawn.Position),
            StageCellType.Keese => new KeeseEnemy(CurrentPlayer, CurrentStage.GroundY, spawn.Position),
            StageCellType.Stalfo => CreateStalfoEnemy(spawn.Position),
            StageCellType.Wizzrobe => CreateWizzrobeEnemy(CurrentPlayer, _projectiles, spawn.Position),
            StageCellType.WallMaster => CreateWallmasterEnemy(CurrentPlayer, spawn.Position),
            _ => throw new ArgumentOutOfRangeException(nameof(spawn), spawn.Type, "Unsupported enemy spawn type.")
        };
    }

    private StalfoEnemy CreateStalfoEnemy(Vector2 spawnPosition)
    {
        var stalfo = new StalfoEnemy(spawnPosition);
        stalfo.SetStageCollision(new StalfoStageCollision(CurrentStage.SolidTiles));
        return stalfo;
    }

    private WizzrobeEnemy CreateWizzrobeEnemy(Player player, List<IProjectile> projectiles, Vector2 spawnPosition)
    {
        var wizzrobe = new WizzrobeEnemy(player, projectiles, spawnPosition);
        wizzrobe.SetCollision(new WizzrobeCollision(CurrentStage.SolidTiles));
        return wizzrobe;
    }

    private WallmasterEnemy CreateWallmasterEnemy(Player player, Vector2 spawnPosition)
    {
        var wallmaster = new WallmasterEnemy(player, spawnPosition);
        wallmaster.SetStageCollision(new WallmasterStageCollision(CurrentStage.SolidTiles));
        return wallmaster;
    }

    private static IItem CreateItem(ItemSpawn spawn)
    {
        var center = spawn.Position + new Vector2(Tile.Size / 2f);
        return spawn.Type switch
        {
            StageCellType.BoomerangItem => new BoomerangItem(center),
            StageCellType.BowItem => new BowItem(center),
            StageCellType.ArrowItem => new ArrowItem(center),
            StageCellType.BombItem => new BombItem(center),
            StageCellType.RupeeItem => new RupeeItem(center),
            StageCellType.TriforceItem => new TriforceItem(center),
            StageCellType.KeyItem => new KeyItem(center),
            StageCellType.HeartItem => new HeartItem(center),
            StageCellType.TorchItem => new TorchItem(center),
            _ => throw new ArgumentOutOfRangeException(nameof(spawn), spawn.Type, "Unsupported item spawn type.")
        };
    }

    internal void SetBlackBackground(bool isBlack)
    {
        _isInBlackBackground = isBlack;
    }

    internal void ClearEnemies()
    {
        _enemies.Clear();
        _actors.RemoveAll(actor => actor is IEnemy);
    }

    internal void ClearItems()
    {
        _items.Clear();
        _actors.RemoveAll(actor => actor is IItem);
    }

    internal void ClearProjectiles()
    {
        _projectiles.Clear();
    }

    internal void SpawnEnemy(StageCellType type, Vector2 position)
    {
        var spawn = new EnemySpawn(type, position);
        var enemy = CreateEnemy(spawn);
        _enemies.Add(enemy);
        _actors.Add(enemy);
    }

    internal void SpawnItem(StageCellType type, Vector2 position)
    {
        var spawn = new ItemSpawn(type, position);
        var item = CreateItem(spawn);
        _items.Add(item);
        _actors.Add(item);
    }

    internal void SyncControllers()
    {
        foreach (var controller in _controllers.OfType<KeyboardController>())
            controller.SyncState();
    }
}