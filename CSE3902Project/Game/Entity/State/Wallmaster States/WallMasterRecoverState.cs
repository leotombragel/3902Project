using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wallmaster_States;

public class WallmasterRecoverState : StateBase
{
    private readonly WallmasterEnemy _wallmasterEnemy;
    
    public WallmasterRecoverState(WallmasterEnemy enemy)
    {
        _wallmasterEnemy = enemy;
    }

    public override string AnimationName => "WallmasterRecoverState";

    public override void Update(GameTime gameTime)
    {
        
    }
}