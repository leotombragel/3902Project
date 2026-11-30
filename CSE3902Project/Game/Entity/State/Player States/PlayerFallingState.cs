using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Player_States;

public class PlayerFallingState : StateBase
{
    private readonly Player _player;

    public PlayerFallingState(Player player)
    {
        _player = player;
    }

    public override string AnimationName => "PlayerFall";

    public override void Update(GameTime gameTime)
    {
    }
}