using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wizzrobe_States;

public class WizzrobeDeadState : StateBase
{
    private readonly WizzrobeEnemy _wizzrobeEnemy;
    
    public WizzrobeDeadState(WizzrobeEnemy enemy)
    {
        _wizzrobeEnemy = enemy;
    }

    public override string AnimationName => "WizzrobeDead";

    public override void Update(GameTime gameTime)
    {
        
    }
}