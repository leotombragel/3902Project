using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Player_States;

public class PlayerJumpingState : StateBase
{
    private readonly Player _player;

    public PlayerJumpingState(Player player)
    {
        _player = player;
    }

    public override string AnimationName => "PlayerJump";

    public override void Update(GameTime gameTime)
    {
        if (_player.Movement.Velocity.Y > 0) _player.ChangeState(new PlayerFallingState(_player));
    }
}