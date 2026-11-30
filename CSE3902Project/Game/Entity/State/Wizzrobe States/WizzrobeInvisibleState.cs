using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wizzrobe_States;

public class WizzrobeInvisibleState : StateBase
{
    private readonly WizzrobeEnemy _wizzrobeEnemy;
    
    public WizzrobeInvisibleState(WizzrobeEnemy enemy)
    {
        _wizzrobeEnemy = enemy;
    }

    public override string AnimationName => "WizzrobeInvisible";

    public override void Update(GameTime gameTime)
    {
        
    }
}