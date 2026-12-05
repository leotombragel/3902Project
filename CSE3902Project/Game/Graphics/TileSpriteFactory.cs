using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.Graphics;

/// Creates the sprites for tiles from the tile sheet (16x16 cells: ground, brick, step, pipe on row 0,
/// question block animation on row 1, pipe body on row 2). Each cell has a 1px border around it.
public class TileSpriteFactory
{
    private const int CellSize = 16;
    private const int Border = 1; // extra pixels around each cell in the sheet
    private const int CellStride = CellSize + 2 * Border;
    private const float DrawScale = 2.0f;
    private const int QuestionFrames = 4;
    private const float QuestionFrameDuration = 0.2f;

    public static TileSpriteFactory Instance { get; } = new TileSpriteFactory();

    private Texture2D _tileSheet;
    private Texture2D _marioTileSheet;
    private Texture2D _oldManSheet;

    public void LoadAllAssets(ContentManager content)
    {
        _tileSheet = content.Load<Texture2D>("images/tiles");
        _marioTileSheet = content.Load<Texture2D>("images/MarioTiles");
        _oldManSheet = content.Load<Texture2D>("images/old_man");
    }

    public ISprite CreateGroundSprite() => CreateStaticSprite(0, 0);

    public ISprite CreateAirBlockSprite()
    {
        var sprite = CreateStaticSprite(0, 0);
        sprite.Color = new Color(0, 0, 0, 0);
        return sprite;
    }

    public ISprite CreateUnderGroundSprite() => CreateMarioTileSprite(1, 1);

    public ISprite CreateBrickSprite() => CreateBrickSprite(Color.White);

    public ISprite CreateBrickSprite(Color tint)
    {
        var sprite = CreateStaticSprite(1, 0);
        sprite.Color = tint;
        return sprite;
    }

    public ISprite CreateStepSprite() => CreateStaticSprite(2, 0);

    public ISprite CreatePipeSprite() => CreateStaticSprite(3, 0);

    public ISprite CreatePipeBodySprite() => CreateStaticSprite(0, 2);

    public ISprite CreatePipeLeftUpperBodySprite() => CreateMarioTileSprite(120, 86);

    public ISprite CreatePipeRightUpperBodySprite() => CreateMarioTileSprite(137, 86);

    public ISprite CreatePipeLeftUpperOpeningSprite() => CreateMarioTileSprite(120, 69);

    public ISprite CreatePipeRightUpperOpeningSprite() => CreateMarioTileSprite(137, 69);

    public ISprite CreatePipeLeftUpperConnectingBodySprite() => CreateMarioTileSprite(120, 103);

    public ISprite CreatePipeLeftLowerConnectingBodySprite() => CreateMarioTileSprite(120, 120);

    public ISprite CreatePipeLeftFacingUpperBodySprite() => CreateMarioTileSprite(103, 103);

    public ISprite CreatePipeLeftFacingLowerBodySprite() => CreateMarioTileSprite(103, 120);

    public ISprite CreatePipeLeftFacingUpperOpeningSprite() => CreateMarioTileSprite(86, 103);

    public ISprite CreatePipeLeftFacingLowerOpeningSprite() => CreateMarioTileSprite(86, 120);

    public ISprite CreateQuestionBlockSprite()
    {
        return new SpriteAnimation(CreateSheetSprite(), CellSize, CellSize, QuestionFrames,
            QuestionFrameDuration, Border, CellStride + Border, 2 * Border);
    }

    public ISprite CreateCheckpointRedSprite()
    {
        return CreateOldManSheetSprite(0, 0);
    }
    
    public ISprite CreateCheckpointGreenSprite()
    {
        return CreateOldManSheetSprite(16, 0);
    }

    private Sprite CreateStaticSprite(int column, int row)
    {
        var sprite = CreateSheetSprite();
        sprite.SourceRectangle = new Rectangle(column * CellStride + Border, row * CellStride + Border, CellSize,
            CellSize);
        return sprite;
    }

    private Sprite CreateSheetSprite()
    {
        return new Sprite(_tileSheet) { Scale = new Vector2(DrawScale) };
    }

    private Sprite CreateMarioTileSprite(int x, int y)
    {
        return new Sprite(_marioTileSheet)
        {
            Scale = new Vector2(DrawScale),
            SourceRectangle = new Rectangle(x, y, CellSize, CellSize)
        };
    }
    
    private Sprite CreateOldManSheetSprite(int x, int y)
    {
        return new Sprite(_oldManSheet)
        {
            Scale = new Vector2(DrawScale),
            SourceRectangle = new Rectangle(x, y, CellSize, CellSize)
        };
    }
}
