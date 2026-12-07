using System;
using CSE3902Project.Game.Collision;
using CSE3902Project.Game.Entity.State.Player_States;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity;

public class PlayerMovement
{
    // Motion
    private const float MaxSpeed = 3.0f;
    private const float MoveSpeed = 0.15f; // This should be greater than deceleration.
    private const float Deceleration = 0.1f;

    // Vertical motion
    private const float VerticalMoveSpeed = 5.25f;
    private const float Gravity = 0.1f;
    private const float MaxFallSpeed = 8.0f;
    
    public bool IsWalking { get; set; }
    public bool IsJumping { get; set; }
    public bool IsOnGround { get; set; }
    public Vector2 Velocity { get; set; }
    private float _previousSpeed;
    private bool _previouslyFacingRight = true;

    private Player _player;
    private PlayerStageCollision _stageCollision;
    
    public PlayerMovement(Player player)
    {
        _player = player;
        Velocity = Vector2.Zero;
    }
    
    public void MoveHorizontal(bool isToTheRight)
    {
        var directionChanged = isToTheRight != _previouslyFacingRight;

        // Update speed
        if (Math.Abs(Velocity.X) < MaxSpeed)
        {
            if (isToTheRight != _previouslyFacingRight) Velocity = Velocity with { X = 0.0f };

            if (isToTheRight)
                Velocity = Velocity with { X = Velocity.X + MoveSpeed };
            else
                Velocity = Velocity with { X = Velocity.X - MoveSpeed };
        }

        if (IsOnGround && directionChanged) _player.IsFacingLeft = !isToTheRight;

        _previouslyFacingRight = isToTheRight;
        _previousSpeed = Velocity.X;
    }
    
    private void Decelerate()
    {
        if (Velocity.X > 0.0f)
        {
            var newSpeed = (float)Math.Max(0.0, Velocity.X - Deceleration);
            Velocity = Velocity with { X = newSpeed };
        }
        else if (Velocity.X < 0.0f)
        {
            var newSpeed = (float)Math.Min(1.0, Velocity.X + Deceleration);
            Velocity = Velocity with { X = newSpeed };
        }
    }
    
    public void MoveVertical()
    {
        //can only jump when standing on something
        if (!IsOnGround) return;

        _player.Sound.PlayJumpSfx();
        IsOnGround = false;
        IsJumping = true;
        if (!_player.IsUsingBow)
            _player.ChangeState(new PlayerJumpingState(_player));
        else
            _player.ChangeState(new PlayerBowJumpState(_player));

        // _verticalSpeed = -VerticalMoveSpeed; // Negative makes the player move up (towards the top of the screen where y = 0)
        Velocity = Velocity with { Y = -VerticalMoveSpeed };
    }

    public void TeleportTo(Vector2 position)
    {
        _player.Position = position;
        Velocity = Vector2.Zero;
        IsOnGround = false;
        IsJumping = false;
       _player.SwitchToInactiveState();
    }

    private void ApplyGravity()
    {
        //no gravity while standing on something
        if (IsOnGround)
        {
            if (_player.CurrentState is PlayerFallingState or PlayerBowFallState) _player.SwitchToInactiveState();
            return;
        }

        //the dead state does its own gravity
        if (_player.CurrentState is PlayerDeadState) return;

        var newSpeed = Velocity.Y + Gravity;
        if (newSpeed > MaxFallSpeed) newSpeed = MaxFallSpeed;

        Velocity = Velocity with { Y = newSpeed };
    }
    
    /// <summary>
    ///     Uses the velocity to update the player's position.
    /// </summary>
    private void UpdatePosition()
    {
        //dead players fall through the stage, so skip the collision
        if (_stageCollision == null || !_player.ShouldManagePosition || _player.CurrentState is PlayerDeadState)
        {
            IsOnGround = false;
            _player.Position += Velocity;
            return;
        }

        _stageCollision.MovePlayer(_player);
    }
    
    public void SetStageCollision(PlayerStageCollision stageCollision)
    {
        _stageCollision = stageCollision;
    }

    public void Update(GameTime gameTime)
    {
        var wasOnGround = IsOnGround;
        
        if (_player.ShouldManagePosition)
        {
            // Decelerate the player when not walking
            Decelerate();
            ApplyGravity();
        }
        
        UpdatePosition();
        
        if (!wasOnGround && IsOnGround) _player.IsFacingLeft = !_previouslyFacingRight;
    }
}