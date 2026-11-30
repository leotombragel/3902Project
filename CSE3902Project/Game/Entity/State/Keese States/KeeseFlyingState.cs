using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Keese_States;

public class KeeseFlyingState : StateBase
{
    private readonly KeeseEnemy _keeseEnemy;
    
    public KeeseFlyingState(KeeseEnemy enemy)
    {
        _keeseEnemy = enemy;
    }

    public override string AnimationName => "KeeseFlying";
    
    public override void Update(GameTime gameTime)
    {
    }

}