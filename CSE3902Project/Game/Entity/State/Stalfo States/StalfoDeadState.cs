using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Stalfo_States;

public class StalfoDeadState : StateBase
{
    private readonly StalfoEnemy _stalfoEnemy;
    
    public StalfoDeadState(StalfoEnemy enemy)
    {
        _stalfoEnemy = enemy;
    }

    public override string AnimationName => "StalfoDead";

    public override void Update(GameTime gameTime)
    {
        
    }
}