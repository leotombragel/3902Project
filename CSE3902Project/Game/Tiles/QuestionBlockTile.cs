using CSE3902Project.Game.Audio;
using CSE3902Project.Game.Collision;
using CSE3902Project.Game.Graphics;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Tiles;

public class QuestionBlockTile : Tile
{
    private readonly BlockContents _contents;
    private bool _isUsed;

    //empty one (the tile display uses this)
    public QuestionBlockTile(Vector2 position)
        : this(position, new BlockContents())
    {
    }

    public QuestionBlockTile(Vector2 position, BlockContents contents)
        : base(TileType.QuestionBlock, TileSpriteFactory.Instance.CreateQuestionBlockSprite(), position)
    {
        _contents = contents;
    }

    //pops the item out when hit from below, then becomes a used block
    public override void Hit(CollisionSide side)
    {
        if (side != CollisionSide.Top || _isUsed || !_contents.HasItem)
        {
            return;
        }

        SoundEffectFactory Sound = SoundEffectFactory.Instance;
        Sound.PlayOpenBlockSfx();
        _contents.PopOut(Position);
        _isUsed = true;
        ChangeSprite(TileSpriteFactory.Instance.CreateStepSprite());
    }
}
