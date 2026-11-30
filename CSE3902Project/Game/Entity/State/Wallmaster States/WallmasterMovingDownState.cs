using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wallmaster_States;

public class WallmasterMovingDownState : StateBase
{
    private readonly WallmasterEnemy _wallmasterEnemy;
    
    public WallmasterMovingDownState(WallmasterEnemy enemy)
    {
        _wallmasterEnemy = enemy;
    }

    public override string AnimationName => "WallmasterMovingDownState";

    public override void Update(GameTime gameTime)
    {
        
    }
}