using System;
using CSE3902Project.Game.Entity;
using CSE3902Project.Game.Entity.State;
using CSE3902Project.Game.Tiles;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Player_States;

public sealed class PlayerExitingPipeState : StateBase
{
    private const float TravelSpeed = Tile.Size * 2f;
    private const float PipeExitDuration = 1f;
    private const int PlayerSpriteHeight = 64;
    private const int PlayerSpriteWidth = 48;

    private readonly PipeDirection _exitDirection;
    private readonly Vector2 _centerPosition;
    private readonly Vector2 _pipeExitPosition;
    private readonly Player _player;
    private readonly bool _wasAcceptingStateChanges;
    private readonly bool _wasInvincible;
    private readonly bool _wasManagingPosition;
    private Vector2 _startPosition;
    private float _elapsedSeconds;
    private bool _hasCompleted;
    private bool _isMovingOut;

    public PlayerExitingPipeState(Player player, Rectangle pipeBounds, PipeDirection exitDirection)
    {
        ArgumentNullException.ThrowIfNull(player);

        _player = player;
        _exitDirection = exitDirection;
        _wasAcceptingStateChanges = player.AcceptsStateChanges;
        _wasInvincible = player.IsInvincible;
        _wasManagingPosition = player.ShouldManagePosition;

        var pipeCenter = pipeBounds.Center.ToVector2();
        var roundedPlayerPosition = new Vector2(
            (float)Math.Round(player.Position.X),
            (float)Math.Round(player.Position.Y));
        var hitboxCenterOffset = player.StageHitbox.Center.ToVector2() - roundedPlayerPosition;
        _centerPosition = exitDirection is PipeDirection.Left or PipeDirection.Right
            ? new Vector2(player.Position.X, pipeCenter.Y - hitboxCenterOffset.Y)
            : new Vector2(pipeCenter.X - hitboxCenterOffset.X, player.Position.Y);
        _pipeExitPosition = exitDirection switch
        {
            PipeDirection.Left => new Vector2(pipeBounds.Left - PlayerSpriteWidth, _centerPosition.Y),
            PipeDirection.Right => new Vector2(pipeBounds.Right, _centerPosition.Y),
            PipeDirection.Up => new Vector2(_centerPosition.X, pipeBounds.Top - PlayerSpriteHeight),
            PipeDirection.Down => new Vector2(_centerPosition.X, pipeBounds.Bottom),
            _ => throw new ArgumentOutOfRangeException(nameof(exitDirection))
        };
    }

    public override string AnimationName => "PlayerWalk";

    public bool IsExitingPipe => !_hasCompleted;

    public override void Enter()
    {
        _startPosition = _player.Position;
        _player.AcceptsStateChanges = false;
        _player.IsInvincible = true;
        _player.ShouldManagePosition = false;
        _player.Movement.Velocity = Vector2.Zero;

        if (_exitDirection == PipeDirection.Left) _player.IsFacingLeft = true;
        else if (_exitDirection == PipeDirection.Right) _player.IsFacingLeft = false;
    }

    public override void Update(GameTime gameTime)
    {
        if (_hasCompleted) return;

        _player.Movement.Velocity = Vector2.Zero;

        if (!_isMovingOut)
        {
            _elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            var centeringDistance = Vector2.Distance(_startPosition, _centerPosition);
            var progress = centeringDistance == 0f
                ? 1f
                : Math.Min(_elapsedSeconds * TravelSpeed / centeringDistance, 1f);
            var easedProgress = progress * progress * (3f - 2f * progress);
            _player.Position = Vector2.Lerp(_startPosition, _centerPosition, easedProgress - 1);

            if (progress < 1f) return;

            _isMovingOut = true;
            _elapsedSeconds = 0f;
            return;
        }

        _elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
        var exitProgress = Math.Min(_elapsedSeconds / PipeExitDuration, 1f);
        _player.Position = Vector2.Lerp(_centerPosition, _pipeExitPosition, exitProgress - 1);

        if (exitProgress < 1f) return;

        _hasCompleted = true;
        RestorePlayerControls();
        _player.SwitchToInactiveState();
    }

    public override void Exit()
    {
        RestorePlayerControls();
    }

    private void RestorePlayerControls()
    {
        _player.AcceptsStateChanges = _wasAcceptingStateChanges;
        _player.IsInvincible = _wasInvincible;
        _player.ShouldManagePosition = _wasManagingPosition;
    }
}
