using System;
using System.Collections.Generic;
using CSE3902Project.Game.Entity.State;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CSE3902Project.Game.Graphics;
using System.Runtime.CompilerServices;
using CSE3902Project.Game.Damage;
using Microsoft.Xna.Framework.Audio;
using CSE3902Project.Game.Audio;

namespace CSE3902Project.Game.Entity;

public class BombProjectile : IProjectile
{
    private const float FuseDuration = 2.0f;
    private const int FrameWidth = 21;
    private const int FrameHeight = 21;
    private const int ExplosionFrameStartX = 2;
    private const int ExplosionFrameStartY = 104;
    private const int TickingFrameStartX = 98;
    private const int TickingFrameStartY = 104;

    private const int FrameBufferWidth = 3;
    private const int BombIdleFrame = 4;

    private const int ThrowSpeed = 5;

    private float _fuseTimer;
    
    private readonly HashSet<ICombatActor> _hitTargets = new();

    public Sprite Sprite { get; set; }
    public SpriteAnimation Animation { get; set; }
    public SoundEffectFactory Sound = SoundEffectFactory.Instance;

    public bool IsTickingSlow { get; private set; } //bombs ticks slow, then fast, then explodes 
    public bool IsTickingFast { get; private set; }
    public bool IsExploding { get; private set; }
    public bool HasExploded = false;
    private readonly ICombatActor _owner;

    public ICombatActor Owner { get; set; }
    public DamageInfo Damage { get; }
    public Rectangle Bounds => new(XPosition, YPosition, FrameWidth * 2, FrameHeight * 2);
    public bool touchingTile = false;
    public bool IsCollisionEnabled => true;
    public bool IsFinished { get; private set; }
    public bool HasHit(ICombatActor victim)
    {
        return _hitTargets.Contains(victim);
    }

    public void RecordHit(ICombatActor victim)
    {
        _hitTargets.Add(victim);
    }

    public void OnHit(ICombatActor victim)
    {
        // The explosion can damage each target once while it is active.
    }

//collision for exploding bricks is handled checked in GameplayState
//this is for giving the bomb "gravity"
    public void OnHitTile()
    {
        touchingTile = true;
        Console.WriteLine("hit tile");
    }

    public bool IsFacingLeft { get; private set; }
    public int XPosition { get; private set; }
    public int XDisplacement {get; private set; }
    public int YPosition { get; private set; }
    public Vector2 Velocity { get; private set; }

    public BombProjectile(
        int startingX,
        int startingY,
        bool isFacingLeft,
        ICombatActor owner)
    {
        XPosition = isFacingLeft ? startingX : startingX + 32;
        YPosition = startingY + 11;
        IsFacingLeft = isFacingLeft;
        Velocity = new Vector2(isFacingLeft ? -ThrowSpeed : ThrowSpeed, 0.0f);
        _owner = owner;
        Owner = null; //null until the bomb actually explodes
        Damage = new DamageInfo(this, 1, Vector2.Zero, DamageTeam.Player);


        Sprite = SpriteFactory.Instance.CreateItemsSheet();
        Sprite.SourceRectangle = GetFrameRectangle(BombIdleFrame);
    }

    private Rectangle GetFrameRectangle(int frameIndex)
    {
        var frameStride = FrameWidth + FrameBufferWidth;
        return new Rectangle(
            ExplosionFrameStartX + frameIndex * frameStride,
            ExplosionFrameStartY,
            FrameWidth,
            FrameHeight);
    }

    public void Update(GameTime gameTime)
    {
        if (!touchingTile)
        {
            YPosition += 1; //simulate gravity
        }

        _fuseTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        switch (_fuseTimer)
        {
            case < FuseDuration * 0.75f:
                if (!IsTickingSlow)
                {
                    Animation = new SpriteAnimation(
                    Sprite,
                    FrameWidth,
                    FrameHeight,
                    2,
                    0.12f,
                    TickingFrameStartX,
                    TickingFrameStartY,
                    FrameBufferWidth);
                    
                }
                IsTickingSlow = true;
                break;

            case >= FuseDuration * 0.75f and < FuseDuration:
            if (!IsTickingFast)
                {
                    Animation = new SpriteAnimation(
                    Sprite,
                    FrameWidth,
                    FrameHeight,
                    2,
                    0.05f,
                    TickingFrameStartX,
                    TickingFrameStartY,
                    FrameBufferWidth);
                    
                }
                IsTickingFast = true;
                break;

            case >= FuseDuration:
                if (!IsExploding)
                {
                    Owner = _owner;
                    Animation = new SpriteAnimation(
                    Sprite,
                    FrameWidth,
                    FrameHeight,
                    new[] { 2, 1, 0, 3 },
                    0.12f,
                    ExplosionFrameStartX,
                    ExplosionFrameStartY,
                    FrameBufferWidth);
                    Sound.PlayExplosionSfx();
                }
                IsExploding = true;
                if (Animation?.LoopCount > 0)
                {
                    IsFinished = true;
                }
                break;
        }

        Animation?.Update(gameTime);

    }
    
    public void Draw(SpriteBatch s)
    {
        var position = new Vector2(XPosition, YPosition);
        if (IsExploding)
        {
            Animation?.Draw(s, position, IsFacingLeft);
        }
        else
        {
            Sprite.Draw(s, position, IsFacingLeft);
        }
    }

    
}