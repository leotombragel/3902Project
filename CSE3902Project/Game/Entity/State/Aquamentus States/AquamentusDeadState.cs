using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Aquamentus_States;

public class AquamentusDeadState : StateBase
{
    private readonly AquamentusEnemy _aquamentusEnemy;

    public AquamentusDeadState(AquamentusEnemy enemy)
    {
        _aquamentusEnemy = enemy;
    }

    public override string AnimationName => "AquamentusDead";

    public override void Update(GameTime gameTime)
    {
    }
}