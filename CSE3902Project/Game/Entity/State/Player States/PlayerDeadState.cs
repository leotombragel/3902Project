using System;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Player_States;

public class PlayerDeadState : IState
{
    private readonly int _lastTimer = 0;
    private readonly Player _player;
    private int _timer;

    public PlayerDeadState(Player player)
    {
        _player = player;
    }

    public string AnimationName => "PlayerDead";

    public void Enter()
    {
        // Sets player velocity to upwards and to some random horizontal direction.
        // This class's Update method adds extra gravity so he falls off the screen quickly, and we let Player.Decelerate
        // handle the horizontal deceleration.
        _player.Movement.Velocity = _player.Movement.Velocity with
        {
            Y = (float)(Random.Shared.NextDouble() * -5d), X = (float)(Random
                .Shared.NextDouble() * 14d - 7d)
        };

        _player.AcceptsStateChanges = false;
        _player.ShouldManagePosition = false;
        foreach (var hurtbox in _player.Hurtboxes)
        {
            hurtbox.IsEnabled = false;
        }
    }

    public void Update(GameTime gameTime)
    {
        _timer = gameTime.ElapsedGameTime.Milliseconds;

        // This should be changed to delta time later
        if (_timer - _lastTimer <= 12) return;

        _timer = 0;

        var sprite = _player.Animation.Sprite;
        var originX = (sprite.SourceRectangle?.Width ?? 14f) * 0.5f;
        var originY = (sprite.SourceRectangle?.Height ?? 15f) * 0.5f;
        
        sprite.Origin = new Vector2(originX, originY);
        sprite.Rotation += 0.1f;
        
        // Fake gravity
        _player.Movement.Velocity = _player.Movement.Velocity with
        {
            Y = _player.Movement.Velocity.Y + 0.1f
        };

        // Reset player once he falls off the screen.
        const int bottomY = 410;
        if (_player.Position.Y > bottomY)
        {
            _player.Health = 3;
            _player.ShouldManagePosition = true;
            _player.IsDead = false;
            _player.AcceptsStateChanges = true;
            _player.ChangeState(new PlayerIdleState(_player));
        }
    }

    public void Exit()
    {
        _player.IsDead = true; // Flag that causes the GameOverScreen
    }
}