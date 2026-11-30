using CSE3902Project.Game.Entity.State.Player_States;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State;

public class PlayerIdleState : StateBase
{
    private readonly Player _player;

    public PlayerIdleState(Player player)
    {
        _player = player;
    }

    public override string AnimationName => "PlayerIdle";

    public override void Enter()
    {
        if (_player.Movement.Velocity.Y > 0) _player.ChangeState(new PlayerFallingState(_player));
    }

    public override void Update(GameTime gameTime)
    {
        if (_player.Movement.Velocity.Y > 0) _player.ChangeState(new PlayerFallingState(_player));

        if (_player.Movement.Velocity.X != 0) _player.ChangeState(new PlayerWalkingState(_player));
    }
}