using System;
using System.Collections.Generic;
using CSE3902Project.Game.Collision;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project.Game.Tiles;

/// The level the player walks around in.
public class Stage
{
    private readonly int _mapTop;
    private Vector2 _playerSpawnPosition;

    public Stage(int screenHeight, string levelFileName)
    {
        var data = new StageLoader().Load(screenHeight, levelFileName);

        _mapTop = data.MapTop;
        _playerSpawnPosition = data.PlayerSpawnPosition;
        GroundY = data.GroundY;
        Bounds = data.Bounds;
        CameraBounds = data.CameraBounds;
        PipeEntrances = data.PipeEntrances;
        SolidTiles = data.SolidTiles;
        DeathZoneBounds = data.DeathZoneBounds;
        EnemySpawns = data.EnemySpawns;
        ItemSpawns = data.ItemSpawns;
        PoppedItems = data.PoppedItems;
        MapRows = data.MapRows;

        BuildSolidRectangles();
    }

    public int GroundY { get; }
    public Rectangle Bounds { get; }
    public IReadOnlyList<CameraBoundsArea> CameraBounds { get; }
    public List<PipeEntranceTile> PipeEntrances { get; }

    public List<Rectangle> PipeEntranceBounds =>
        PipeEntrances.Select(entrance => entrance.InteractionBounds).ToList();

    public List<Rectangle> PipeExitBounds =>
        PipeEntrances.Select(GetPipeExitBounds).ToList();

    public List<ITile> SolidTiles { get; }
    public List<Rectangle> SolidRectangles { get; } = new();
    public List<Rectangle> DeathZoneBounds { get; }
    public List<EnemySpawn> EnemySpawns { get; }
    public List<ItemSpawn> ItemSpawns { get; }

    //items that popped out of blocks, the game turns these into real items
    public List<ItemSpawn> PoppedItems { get; }
    public string[] MapRows { get; }

    public void Update(GameTime gameTime)
    {
        foreach (var tile in SolidTiles) tile.Update(gameTime);
        RemoveBrokenTiles();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var tile in SolidTiles) tile.Draw(spriteBatch);
    }

    public void DrawPipeTilesInForeground(SpriteBatch spriteBatch)
    {
        foreach (var tile in SolidTiles.OfType<PipeTile>()) tile.Draw(spriteBatch);
    }

    public Vector2 GetPipeExitPosition(PipeEntranceTile entrance)
    {
        ArgumentNullException.ThrowIfNull(entrance);
        return new Vector2(
            entrance.Signature.ExitColumn * Tile.Size,
            _mapTop + entrance.Signature.ExitRow * Tile.Size);
    }

    private Rectangle GetPipeExitBounds(PipeEntranceTile entrance)
    {
        var position = GetPipeExitPosition(entrance);
        return new Rectangle(
            (int)position.X,
            (int)position.Y,
            entrance.Signature.ExitWidth * Tile.Size,
            entrance.Signature.ExitHeight * Tile.Size);
    }

    private void RemoveBrokenTiles()
    {
        var removedAny = false;

        for (var i = SolidTiles.Count - 1; i >= 0; i--)
            if (SolidTiles[i].IsBroken)
            {
                SolidTiles.RemoveAt(i);
                removedAny = true;
            }

        if (removedAny) BuildSolidRectangles();
    }

    private void BuildSolidRectangles()
    {
        SolidRectangles.Clear();
        var rectangles = new List<Rectangle>();

        var grouped = SolidTiles
            .Select(tile => tile.Bounds)
            .OrderBy(rectangle => rectangle.Y)
            .ThenBy(rectangle => rectangle.X)
            .ToList();

        foreach (var rectangle in grouped)
        {
            if (rectangles.Count == 0)
            {
                rectangles.Add(rectangle);
                continue;
            }

            var lastRectangle = rectangles.Last();

            if (lastRectangle.Y == rectangle.Y && lastRectangle.Right == rectangle.X)
            {
                rectangles[^1] = new Rectangle(
                    lastRectangle.X,
                    lastRectangle.Y,
                    lastRectangle.Width + rectangle.Width,
                    lastRectangle.Height);
                continue;
            }

            rectangles.Add(rectangle);
        }

        SolidRectangles.AddRange(rectangles);
    }

    public void ExplodeBlocks(Rectangle explosionBounds)
    {
        foreach (var tile in SolidTiles)
        {
            if (explosionBounds.Intersects(tile.Bounds) && tile.Type is TileType.Brick)
            {
                tile.Hit(CollisionSide.Top);//simulates player hitting the block from below (destroys it)
            }
        }
    }

    /// <summary>
    ///     If a checkpoint tile is activated in the current level, the rightmost checkpoint is returned. Otherwise, returns
    ///     the default player spawn position defined in the level CSV. Checkpoint data does not persist between levels,
    ///     so to have the player respawn at the checkpoint, this must be called before the original stage is cleared.
    /// </summary>
    /// <returns>The position where the player should spawn.</returns>
    public Vector2 GetPlayerSpawnPosition()
    {
        CheckpointTile rightmostCheckpoint = null;

        foreach (var tile in SolidTiles.Where(tile => tile.Type is TileType.Checkpoint))
        {
            var checkpointTile = (CheckpointTile)tile;
            if (checkpointTile.IsActivated && (rightmostCheckpoint is null ||
                                               checkpointTile.Position.X > rightmostCheckpoint.Position.X))
                rightmostCheckpoint = checkpointTile;
        }

        return rightmostCheckpoint?.Position ?? _playerSpawnPosition;
    }
}
