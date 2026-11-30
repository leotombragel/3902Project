using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Stalfo_States;

public class StalfoRightState : StateBase
{
    private readonly StalfoEnemy _stalfoEnemy;
    
    public StalfoRightState(StalfoEnemy enemy)
    {
        _stalfoEnemy = enemy;
    }

    public override string AnimationName => "StalfoRight";

    public override void Update(GameTime gameTime)
    {
    }
}