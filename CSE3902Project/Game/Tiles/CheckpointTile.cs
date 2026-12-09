using CSE3902Project.Game.Audio;
using CSE3902Project.Game.Collision;
using CSE3902Project.Game.Graphics;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Tiles;

public class CheckpointTile : Tile
{
    public bool IsActivated;

    public SoundEffectFactory Sound = SoundEffectFactory.Instance;

    public CheckpointTile(Vector2 position)
        : base(TileType.Checkpoint, TileSpriteFactory.Instance.CreateCheckpointRedSprite(), position)
    {
        IsActivated = false;
    }

    public override void Hit(CollisionSide side)
    {
        if (IsActivated) return;

        IsCollisionEnabled = false;
        IsActivated = true;

        Sound.PlayGetCheckpointSfx();
        ChangeSprite(TileSpriteFactory.Instance.CreateCheckpointGreenSprite());
    }
}