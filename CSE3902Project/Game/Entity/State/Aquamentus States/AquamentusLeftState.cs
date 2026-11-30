using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Aquamentus_States;

public class AquamentusLeftState : StateBase
{
    private readonly AquamentusEnemy _aquamentusEnemy;
    
    public AquamentusLeftState(AquamentusEnemy enemy)
    {
        _aquamentusEnemy = enemy;
    }

    public override string AnimationName => "AquamentusLeft";

    public override void Update(GameTime gameTime)
    {
        
    }
}