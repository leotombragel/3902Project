using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wallmaster_States;

public class WallmasterDeadState : StateBase
{
    private readonly WallmasterEnemy _wallmasterEnemy;
    
    public WallmasterDeadState(WallmasterEnemy enemy)
    {
        _wallmasterEnemy = enemy;
    }

    public override string AnimationName => "WallmasterDeadState";

    public override void Update(GameTime gameTime)
    {
        
    }
}