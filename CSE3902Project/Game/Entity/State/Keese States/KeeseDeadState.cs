using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Keese_States;

public class KeeseDeadState : StateBase
{
    private readonly KeeseEnemy _keeseEnemy;
    
    public KeeseDeadState(KeeseEnemy enemy)
    {
        _keeseEnemy = enemy;
    }

    public override string AnimationName => "KeeseDead";

    public override void Update(GameTime gameTime)
    {
        
    }
}