using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Aquamentus_States;

public class AquamentusRightState : StateBase
{
    private readonly AquamentusEnemy _aquamentusEnemy;

    public AquamentusRightState(AquamentusEnemy enemy)
    {
        _aquamentusEnemy = enemy;
    }

    public override string AnimationName => "AquamentusRight";

    public override void Update(GameTime gameTime)
    {
    }
}