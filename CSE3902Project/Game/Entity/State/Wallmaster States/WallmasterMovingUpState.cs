using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wallmaster_States;

public class WallmasterMovingUpState : StateBase
{
    private readonly WallmasterEnemy _wallmasterEnemy;

    public WallmasterMovingUpState(WallmasterEnemy enemy)
    {
        _wallmasterEnemy = enemy;
    }

    public override string AnimationName => "WallmasterMovingUpState";

    public override void Update(GameTime gameTime)
    {
    }
}