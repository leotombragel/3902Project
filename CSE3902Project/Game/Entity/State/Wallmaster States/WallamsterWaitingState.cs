using System;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wallmaster_States;

public class WallmasterWaitingState : StateBase
{
    private readonly WallmasterEnemy _wallmasterEnemy;
    
    public WallmasterWaitingState(WallmasterEnemy enemy)
    {
        _wallmasterEnemy = enemy;
    }

    public override string AnimationName => "WallmasterWaitingState";

    public override void Update(GameTime gameTime)
    {
        
    }
}