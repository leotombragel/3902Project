using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Stalfo_States;

public class StalfoLeftState : StateBase
{
    private readonly StalfoEnemy _stalfoEnemy;
    
    public StalfoLeftState(StalfoEnemy enemy)
    {
        _stalfoEnemy = enemy;
    }

    public override string AnimationName => "StalfoLeft";

    public override void Update(GameTime gameTime)
    {
    }
}