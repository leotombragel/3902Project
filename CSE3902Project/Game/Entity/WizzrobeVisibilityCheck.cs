using System;
using CSE3902Project.Game.Collision;
using CSE3902Project.Game.Entity.State.Wizzrobe_States;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Entity;

public sealed class WizzrobeVisibilityCheck
{
    private readonly WizzrobeEnemy _wizzrobe;
    private int _visibilityBuffer;

    public WizzrobeVisibilityCheck(WizzrobeEnemy wizzrobe)
    {
        ArgumentNullException.ThrowIfNull(wizzrobe);
        _wizzrobe = wizzrobe;
    }

    public bool Update()
    {
        if (_wizzrobe.CurrentState is WizzrobeInvisibleState)
        {
            _wizzrobe._bodyHurtbox = new BodyHurtbox(_wizzrobe, new Point(0, 0), new Point(0, 0));
            _wizzrobe.ResetFireballThrown();
            if (_visibilityBuffer < 60)
            {
                _visibilityBuffer += 1;
            }
            else
            {
                _visibilityBuffer = 0;
                _wizzrobe.ChangeState(new WizzrobeVisibleState(_wizzrobe));
                return true;
            }
        }
        else if (_wizzrobe.CurrentState is WizzrobeVisibleState)
        {
            _wizzrobe._bodyHurtbox = new BodyHurtbox(_wizzrobe, new Point(0, 0), new Point(34, 40));
            if (_visibilityBuffer < 300)
            {
                _visibilityBuffer += 1;
            }
            else
            {
                _visibilityBuffer = 0;
                _wizzrobe.ChangeState(new WizzrobeInvisibleState(_wizzrobe));
                return true;
            }
        }

        return false;
    }
}
