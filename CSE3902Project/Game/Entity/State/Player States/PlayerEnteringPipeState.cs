using System;
using CSE3902Project.Game.Entity;
using CSE3902Project.Game.Entity.State;
using CSE3902Project.Game.Tiles;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Player_States;

public sealed class PlayerEnteringPipeState : StateBase
{
    private const float TravelSpeed = Tile.Size * 2f;
    private const float PipeEntryDuration = 1f;
    private const int PlayerSpriteHeight = 32;
    private const int PlayerSpriteWidth = 32;

    private readonly Action _onAnimationComplete;
    private readonly PipeDirection _inputDirection;
    private readonly Player _player;
    private readonly Vector2 _centerPosition;
    private readonly Vector2 _pipeEntryPosition;
    private readonly bool _wasAcceptingStateChanges;
    private readonly bool _wasInvincible;
    private readonly bool _wasManagingPosition;
    private Vector2 _startPosition;
    private float _elapsedSeconds;
    private bool _hasCompleted;
    private bool _isEnteringPipe;

    public PlayerEnteringPipeState(
        Player player,
        Rectangle pipeBounds,
        PipeDirection inputDirection,
        Action onAnimationComplete)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(onAnimationComplete);

        _player = player;
        _inputDirection = inputDirection;
        _onAnimationComplete = onAnimationComplete;
        _wasAcceptingStateChanges = player.AcceptsStateChanges;
        _wasInvincible = player.IsInvincible;
        _wasManagingPosition = player.ShouldManagePosition;

        var pipeCenter = pipeBounds.Center.ToVector2();
        var roundedPlayerPosition = new Vector2(
            (float)Math.Round(player.Position.X),
            (float)Math.Round(player.Position.Y));
        var hitboxCenterOffset = player.StageHitbox.Center.ToVector2() - roundedPlayerPosition;
        _centerPosition = inputDirection is PipeDirection.Left or PipeDirection.Right
            ? new Vector2(player.Position.X, pipeCenter.Y - hitboxCenterOffset.Y)
            : new Vector2(pipeCenter.X - hitboxCenterOffset.X, player.Position.Y);
        _pipeEntryPosition = _centerPosition + GetEntryDirection(inputDirection) * GetEntryDistance(pipeBounds);
    }

    public override string AnimationName => "PlayerWalk";

    public bool IsEnteringPipe => _isEnteringPipe;

    public override void Enter()
    {
        _startPosition = _player.Position;
        _player.AcceptsStateChanges = false;
        _player.IsInvincible = true;
        _player.ShouldManagePosition = false;
        _player.Movement.Velocity = Vector2.Zero;

        if (_inputDirection == PipeDirection.Left) _player.IsFacingLeft = true;
        else if (_inputDirection == PipeDirection.Right) _player.IsFacingLeft = false;
    }

    public override void Update(GameTime gameTime)
    {
        if (_hasCompleted) return;

        _player.Movement.Velocity = Vector2.Zero;

        if (!_isEnteringPipe)
        {
            _elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            var centeringDistance = Vector2.Distance(_startPosition, _centerPosition);
            var progress = centeringDistance == 0f
                ? 1f
                : Math.Min(_elapsedSeconds * TravelSpeed / centeringDistance, 1f);
            var easedProgress = progress * progress * (3f - 2f * progress);
            _player.Position = Vector2.Lerp(_startPosition, _centerPosition, easedProgress);

            if (progress < 1f) return;

            _isEnteringPipe = true;
            _elapsedSeconds = 0f;
            return;
        }

        _elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
        var entryProgress = Math.Min(_elapsedSeconds / PipeEntryDuration, 1f);
        _player.Position = Vector2.Lerp(_centerPosition, _pipeEntryPosition, entryProgress);

        if (entryProgress < 1f) return;

        _hasCompleted = true;
        RestorePlayerControls();
        _onAnimationComplete();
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

    private Vector2 GetEntryDirection(PipeDirection direction)
    {
        return direction switch
        {
            PipeDirection.Left => -Vector2.UnitX,
            PipeDirection.Right => Vector2.UnitX,
            PipeDirection.Up => -Vector2.UnitY,
            PipeDirection.Down => Vector2.UnitY,
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };
    }

    private float GetEntryDistance(Rectangle pipeBounds)
    {
        return _inputDirection is PipeDirection.Left or PipeDirection.Right
            ? pipeBounds.Width / 2f + PlayerSpriteWidth
            : pipeBounds.Height / 2f + PlayerSpriteHeight;
    }
}
