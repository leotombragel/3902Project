using System;
using System.Collections.Generic;
using CSE3902Project.Game.Audio;
using CSE3902Project.Game.Collision;
using CSE3902Project.Game.Damage;
using CSE3902Project.Game.Entity.State;
using CSE3902Project.Game.Entity.State.Player_States;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.Entity;

public class Player : IStatefulEntity, IAnimatable, ICombatActor, IUsesItems
{
    // Stage collision (walking on tiles)
    // the box is smaller than the 64x64 sprite and moves over when the player turns around
    private const int HitboxWidth = 24;
    private const int HitboxHeight = 30;
    private const int HitboxTop = 32;

    // Sprite adjustment
    private static readonly Vector2 DeadSpriteCenter = new(10.0f, 22.5f);
    private static readonly int StabFrameWidth = 21;

    // Etc
    private readonly AnimationController _animationController;

    // Collision
    public readonly IHurtbox _bodyHurtbox;
    private readonly List<IItem> _items = new();

    public SoundEffectFactory Sound = SoundEffectFactory.Instance;
    private int _iFramesBuffer; //invincibilty frames

    public Player()
    {
        Movement = new PlayerMovement(this);
        _animationController = new AnimationController(this, new PlayerAnimationFactory());
        CurrentState = new PlayerIdleState(this);
        _bodyHurtbox = new BodyHurtbox(this, new Point(8, 31), new Point(32, 32));
    }

    public PlayerMovement Movement { get; }
    public int Health { get; set; } = 3;
    public int Rupees { get; set; }
    public bool FinishedLevel { get; set; }
    public bool IsInvincible { get; set; }

    // Animation data
    public Sprite Sprite { get; set; }

    /// <summary>
    ///     If true, the player will automatically use its velocity to update its position with gravity and horizontal
    ///     deceleration. Make this false to override the player's position and control it externally.
    /// </summary>
    public bool ShouldManagePosition { get; set; } = true;

    public bool AcceptsStateChanges { get; set; } = true;

    /// the box used for walking on tiles (smaller than the whole sprite)
    public Rectangle StageHitbox
    {
        get
        {
            var x = (int)Math.Round(Position.X) + 11;
            var y = (int)Math.Round(Position.Y) + HitboxTop;
            return new Rectangle(x, y, HitboxWidth, HitboxHeight);
        }
    }

    public bool IsUsingBow { get; set; }

    public SpriteAnimation Animation { get; set; }

    public virtual void Update(GameTime gameTime)
    {
        _animationController.Update(gameTime);
        Animation?.Update(gameTime);
        CurrentState.Update(gameTime);

        if (!_bodyHurtbox.IsEnabled) //invincibility frames
        {
            _iFramesBuffer += 1;
            if (_iFramesBuffer > 60)
            {
                _bodyHurtbox.IsEnabled = true;
                _iFramesBuffer = 0;
            }
        }

        Movement.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        var drawPosition = Position;

        if (Animation?.Sprite is not null)
        {
            var sprite = Animation.Sprite;
            var sourceRect = sprite.SourceRectangle;

            switch (CurrentState)
            {
                case PlayerDeadState when sprite.Origin != Vector2.Zero:
                    // Fix player jolting up and to the left when entering the dead state
                    drawPosition += DeadSpriteCenter * sprite.Scale;
                    break;
                case PlayerStabState when IsFacingLeft && sourceRect != null &&
                                          sourceRect.Value.Width > StabFrameWidth:
                    // Fix player sprite offset when stabbing to the left
                    drawPosition.X -= (sourceRect.Value.Width - StabFrameWidth) * sprite.Scale.X;
                    break;
            }
        }

        _animationController.Draw(spriteBatch, drawPosition, IsFacingLeft);
    }

    public bool IsFacingLeft { get; set; }

    public IEnumerable<IHurtbox> Hurtboxes
    {
        get { yield return _bodyHurtbox; }
    }

    public Vector2 Position { get; set; }
    public DamageTeam Team => DamageTeam.Player;

    public bool IsDead { get; set; }

    public void TakeDamage(DamageInfo damageInfo)
    {
        if (IsInvincible) return;

        Sound.PlayPlayerHitSfx();
        Health -= 1;
        if (CurrentItem is not null) CurrentItem = null;

        CancelBow();

        Console.WriteLine($"Player took damage. Source: {damageInfo.Source}");
        Console.WriteLine($"Player health: {Health}");
        _bodyHurtbox.IsEnabled = false;

        if (Health <= 0)
            Die();
    }

    public void FlipDirection()
    {
        Movement.Velocity = new Vector2(-Movement.Velocity.X, Movement.Velocity.Y);
        IsFacingLeft = !IsFacingLeft;
    }

    public IState CurrentState { get; private set; }

    public void ChangeState(IState newState)
    {
        // Ignore state change if re-entering the current state
        if (newState.GetType() == CurrentState.GetType() || !AcceptsStateChanges) return;

        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState?.Enter();
    }

    public IItem CurrentItem { get; private set; }

    public void InteractWithItem(IItem item)
    {
        if (item is not RupeeItem
            && item is not HeartItem
            && item is not KeyItem
            && item is not ArrowItem
            && item is not BowItem)
            CancelBow();

        switch (item)
        {
            //special cases for item interactions
            //need to use bow or arrow item. for now, both give bow item
            case ArrowItem:
                Sound.PlayCollectItemSfx();
                CurrentItem = new BowItem(item.Position);
                return;
            case RupeeItem:
                Sound.PlayCollectRupeeSfx();
                Rupees += 1;
                return;
            case HeartItem:
                Sound.PlayGainHealthSfx();
                Health += 1;
                return;
            case KeyItem:
                return; //we have no use for the key yet
            case TriforceItem:
                Sound.PlayTriforceSfx();
                ChangeState(new PlayerTriforceState(this));
                return;
            default:
                Sound.PlayCollectItemSfx();
                //item is bomb, boomerang or fire
                CurrentItem = item;
                break;
        }
    }

    public void ClearCurrentItem()
    {
        CurrentItem = null;
        CancelBow();
    }

    public void Die()
    {
        if (IsInvincible || IsDead || CurrentState is PlayerDeadState) return;

        Health = 0;
        CurrentItem = null;
        CancelBow();
        Sound.PlayPlayerDeathSfx();
        ChangeState(new PlayerDeadState(this));
    }

    private void CancelBow()
    {
        if (!IsUsingBow) return;
        IsUsingBow = false;
        SwitchToInactiveState();
    }

    public void ReleaseBow()
    {
        Sound.PlayBowShotSfx();
        IsUsingBow = false;
        SwitchToInactiveState();
    }

    /// <summary>
    ///     Changes the player to the appropriate inactive state depending on whether the player is on the ground, jumping, or
    ///     falling.
    /// </summary>
    public void SwitchToInactiveState()
    {
        if (IsUsingBow)
            switch (Movement.Velocity.Y)
            {
                case > 0:
                    ChangeState(new PlayerBowFallState(this));
                    return;
                case < 0:
                    ChangeState(new PlayerBowJumpState(this));
                    return;
                default:
                    ChangeState(new PlayerBowIdleState(this));
                    return;
            }

        switch (Movement.Velocity.Y)
        {
            case > 0:
                ChangeState(new PlayerFallingState(this));
                break;
            case < 0:
                ChangeState(new PlayerJumpingState(this));
                break;
            default:
                ChangeState(new PlayerIdleState(this));
                break;
        }
    }
}