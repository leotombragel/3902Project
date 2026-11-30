using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Keese_States;

public class KeeseStoppedState : StateBase
{
    private readonly KeeseEnemy _keeseEnemy;
    
    public KeeseStoppedState(KeeseEnemy enemy)
    {
        _keeseEnemy = enemy;
    }

    public override string AnimationName => "KeeseStopped";
    public override void Update(GameTime gameTime)
    {
        
    }
}