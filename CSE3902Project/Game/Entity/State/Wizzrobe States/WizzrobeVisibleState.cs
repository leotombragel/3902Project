using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wizzrobe_States;

public class WizzrobeVisibleState : StateBase
{
    private readonly WizzrobeEnemy _wizzrobeEnemy;
    
    public WizzrobeVisibleState(WizzrobeEnemy enemy)
    {
        _wizzrobeEnemy = enemy;
    }

    public override string AnimationName => "WizzrobeVisible";

    public override void Update(GameTime gameTime)
    {
        
    }
}