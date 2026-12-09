using CSE3902Project.Game.Graphics;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSE3902Project.Game.Audio;

public class SoundEffectFactory
{
    public static SoundEffectFactory Instance { get; } = new SoundEffectFactory();
    private SoundEffect _blockBreaking;
    private SoundEffect _bowShot;
    private SoundEffect _collectRupee;
    private SoundEffect _enemyDeath;
    private SoundEffect _explosion;
    private SoundEffect _fireball;
    private SoundEffect _jump;
    private SoundEffect _openBlock;
    private SoundEffect _pipeTravel;
    private SoundEffect _playerDeath;
    private SoundEffect _playerHit;
    private SoundEffect _bowHit;

    private SoundEffect _swordAttack;
    private SoundEffect _triforce;

    private SoundEffect _gainHealth;
    private SoundEffect _collectItem;
    private SoundEffect _throwItem;
    private SoundEffect _getCheckpoint;
    private SoundEffect _useTorch;

    private SoundEffect _wizzrobeTeleport;


    public void LoadAllContent(ContentManager content)
    {
        _explosion = content.Load<SoundEffect>("sound effects/explosion");
        _blockBreaking = content.Load<SoundEffect>("sound effects/blockBreaking");
        _bowShot = content.Load<SoundEffect>("sound effects/bowShot");
        _collectRupee = content.Load<SoundEffect>("sound effects/collectRupee");
        _enemyDeath = content.Load<SoundEffect>("sound effects/enemyDeath");
        _fireball = content.Load<SoundEffect>("sound effects/fireball");
        _jump = content.Load<SoundEffect>("sound effects/jump");
        _openBlock = content.Load<SoundEffect>("sound effects/openBlock");
        _pipeTravel = content.Load<SoundEffect>("sound effects/pipeTravel");
        _playerDeath = content.Load<SoundEffect>("sound effects/playerDeath");
        _playerHit = content.Load<SoundEffect>("sound effects/playerHit");
        _swordAttack = content.Load<SoundEffect>("sound effects/swordAttack");
        _triforce = content.Load<SoundEffect>("sound effects/triforce");
        _bowHit = content.Load<SoundEffect>("sound effects/bowHit");
        _gainHealth = content.Load<SoundEffect>("sound effects/gainHealth");
        _collectItem = content.Load<SoundEffect>("sound effects/collectItem");
        _throwItem = content.Load<SoundEffect>("sound effects/throwItem");
        _getCheckpoint = content.Load<SoundEffect>("sound effects/getCheckpoint");
        _useTorch = content.Load<SoundEffect>("sound effects/useTorch");
        _wizzrobeTeleport = content.Load<SoundEffect>("sound effects/wizzrobeTeleport");
    }


    public void PlayBlockBreakingSfx()
    {
        _blockBreaking.Play(1.0f, 0.0f, 0.0f);
    }

    public void PlayBowShotSfx()
    {
        _bowShot.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayCollectRupeeSfx()
    {
        _collectRupee.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayEnemyDeathSfx()
    {
        _enemyDeath.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayExplosionSfx()
    {
        _explosion.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayFireballSfx()
    {
        _fireball.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayJumpSfx()
    {
        _jump.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayOpenBlockSfx()
    {
        _openBlock.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayPipeTravelSfx()
    {
        _pipeTravel.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayPlayerDeathSfx()
    {
        _playerDeath.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayPlayerHitSfx()
    {
        _playerHit.Play(0.3f, 0.0f, 0.0f);
    }

    public void PlaySwordAttackSfx()
    {
        _swordAttack.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayTriforceSfx()
    {
        _triforce.Play(0.1f, 0.0f, 0.0f);
    }

    public void PlayBowHitSfx()
    {
        _bowHit.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayGainHealthSfx()
    {
        _gainHealth.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayCollectItemSfx()
    {
        _collectItem.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayThrowItemSfx()
    {
        _throwItem.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayGetCheckpointSfx()
    {
        _getCheckpoint.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayUseTorchSfx()
    {
        _useTorch.Play(0.5f, 0.0f, 0.0f);
    }

    public void PlayWizzrobeTeleportSfx()
    {
        _wizzrobeTeleport.Play(0.5f, 0.0f, 0.0f);
    }
}
