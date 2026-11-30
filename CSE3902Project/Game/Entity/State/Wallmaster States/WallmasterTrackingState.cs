using System;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity.State.Wallmaster_States;

public class WallmasterTrackingState : StateBase
{
    private readonly WallmasterEnemy _wallmasterEnemy;
    
    public WallmasterTrackingState(WallmasterEnemy enemy)
    {
        _wallmasterEnemy = enemy;
    }

    public override string AnimationName => "WallmasterTrackingState";

    public override void Update(GameTime gameTime)
    {
        
    }
}