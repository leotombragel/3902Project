using CSE3902Project.Game.Collision;
using CSE3902Project.Game.Graphics;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Tiles;

public class CheckpointTile : Tile
{
    private bool _isActivated;
    
    public CheckpointTile(Vector2 position)
        : base(TileType.Checkpoint, TileSpriteFactory.Instance.CreateCheckpointRedSprite(), position)
    {
        _isActivated = false;
    }
    
    public override void Hit(CollisionSide side)
    {
        if (_isActivated) return;

        IsCollisionEnabled = false;
        
        ChangeSprite(TileSpriteFactory.Instance.CreateCheckpointGreenSprite());
    }
}