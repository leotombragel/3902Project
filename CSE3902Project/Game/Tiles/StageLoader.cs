using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Tiles;

internal sealed class StageLoader
{
    private readonly List<PipeEntranceTile> _pipeEntrances = new();
    private readonly List<ITile> _solidTiles = new();
    private readonly List<Rectangle> _deathZoneBounds = new();
    private readonly List<EnemySpawn> _enemySpawns = new();
    private readonly List<ItemSpawn> _itemSpawns = new();
    private readonly List<ItemSpawn> _poppedItems = new();

    private Vector2 _playerSpawnPosition;
    private bool _hasPlayerSpawn;

    public StageLoadData Load(int screenHeight, string levelFileName)
    {
        var mapPath = Path.Combine(AppContext.BaseDirectory, "Content", "levelFiles", levelFileName);
        var mapRows = File.ReadAllLines(mapPath);
        var mapRowCount = mapRows.Length;
        while (mapRowCount > 0 && string.IsNullOrWhiteSpace(mapRows[mapRowCount - 1])) mapRowCount--;

        mapRows = mapRows[..mapRowCount];
        var mapTokens = new string[mapRows.Length][];
        var mapWidthInTiles = 0;
        for (var row = 0; row < mapRows.Length; row++)
        {
            mapTokens[row] = mapRows[row].Split(',').Select(NormalizeCsvCell).ToArray();
            mapWidthInTiles = Math.Max(mapWidthInTiles, mapTokens[row].Length);
        }

        var mapHeight = mapRows.Length * Tile.Size;
        var mapTop = Math.Max(0, screenHeight - mapHeight);
        var bounds = new Rectangle(
            0,
            0,
            mapWidthInTiles * Tile.Size,
            Math.Max(screenHeight, mapHeight));
        var cameraBoundsMarkers = new Dictionary<string, List<Point>>(StringComparer.Ordinal);
        var groundY = LoadStageFromCsv(mapTokens, mapTop, cameraBoundsMarkers);
        var cameraBounds = BuildCameraBounds(cameraBoundsMarkers);

        return new StageLoadData(
            groundY,
            bounds,
            cameraBounds,
            _pipeEntrances,
            _solidTiles,
            _deathZoneBounds,
            _enemySpawns,
            _itemSpawns,
            _poppedItems,
            mapRows,
            mapTop,
            _playerSpawnPosition);
    }

    private static string NormalizeCsvCell(string cell)
    {
        cell = cell.Trim().TrimStart('\uFEFF');
        return cell.Length >= 2 && cell[0] == '"' && cell[^1] == '"'
            ? cell[1..^1]
            : cell;
    }

    private int LoadStageFromCsv(
        string[][] mapTokens,
        int mapTop,
        Dictionary<string, List<Point>> cameraBoundsMarkers)
    {
        var groundY = -1;
        for (var row = 0; row < mapTokens.Length; row++)
        for (var column = 0; column < mapTokens[row].Length; column++)
        {
            var position = new Vector2(column * Tile.Size, mapTop + row * Tile.Size);
            var cellTokens = mapTokens[row][column].Split(new[] { "//" }, StringSplitOptions.None);
            foreach (var cellToken in cellTokens)
                LoadStageCellToken(
                    cellToken.Trim().TrimStart('\uFEFF'),
                    row,
                    column,
                    position,
                    cameraBoundsMarkers,
                    ref groundY);
        }

        if (groundY < 0) throw new InvalidDataException("The stage CSV does not contain any ground tiles.");

        if (!_hasPlayerSpawn) throw new InvalidDataException("The stage CSV does not contain a player spawn.");

        return groundY;
    }

    private void LoadStageCellToken(
        string token,
        int row,
        int column,
        Vector2 position,
        Dictionary<string, List<Point>> cameraBoundsMarkers,
        ref int groundY)
    {
        if (!StageCellMap.TryGetCellType(token, out var cellType))
        {
            Console.WriteLine(
                $"Unknown stage token '{token}' at row {row + 1}, column {column + 1}; treating it as air.");
            return;
        }

        if (cellType == StageCellType.CameraBoundsMarker)
        {
            string id;
            try
            {
                id = StageCellMap.ParseCameraBoundsId(token);
            }
            catch (FormatException exception)
            {
                throw new InvalidDataException(
                    $"Invalid camera bounds marker at row {row + 1}, column {column + 1}: {exception.Message}",
                    exception);
            }

            if (!cameraBoundsMarkers.TryGetValue(id, out var markers))
            {
                markers = new List<Point>();
                cameraBoundsMarkers.Add(id, markers);
            }

            markers.Add(new Point((int)position.X, (int)position.Y));
            return;
        }

        if (cellType == StageCellType.PipeEntrance)
        {
            try
            {
                _pipeEntrances.Add((PipeEntranceTile)CreateTile(
                    cellType,
                    position,
                    PipeSignature.Parse(token)));
            }
            catch (FormatException exception)
            {
                throw new InvalidDataException(
                    $"Invalid pipe signature at row {row + 1}, column {column + 1}: {exception.Message}",
                    exception);
            }

            return;
        }

        if (cellType == StageCellType.PlayerSpawn)
        {
            _playerSpawnPosition = position;
            _hasPlayerSpawn = true;
            return;
        }

        if (IsEnemy(cellType))
        {
            _enemySpawns.Add(new EnemySpawn(cellType, position));
            return;
        }

        if (IsItem(cellType))
        {
            _itemSpawns.Add(new ItemSpawn(cellType, position));
            return;
        }

        if (cellType == StageCellType.DeathZone)
        {
            _deathZoneBounds.Add(new Rectangle(
                (int)position.X,
                (int)position.Y,
                Tile.Size,
                Tile.Size));
            return;
        }

        var tile = CreateTile(cellType, position);
        if (tile is null) return;

        _solidTiles.Add(tile);
        if (cellType is StageCellType.Ground or StageCellType.UnderGround && groundY < 0)
            groundY = (int)position.Y;
    }

    private static IReadOnlyList<CameraBoundsArea> BuildCameraBounds(
        Dictionary<string, List<Point>> cameraBoundsMarkers)
    {
        var areas = new List<CameraBoundsArea>();
        foreach (var (id, markers) in cameraBoundsMarkers)
        {
            if (markers.Count != 2)
                throw new InvalidDataException(
                    $"Camera bounds area '{id}' must have exactly two corner markers; found {markers.Count}.");

            var left = Math.Min(markers[0].X, markers[1].X);
            var top = Math.Min(markers[0].Y, markers[1].Y);
            var right = Math.Max(markers[0].X, markers[1].X) + Tile.Size;
            var bottom = Math.Max(markers[0].Y, markers[1].Y) + Tile.Size;
            var area = new CameraBoundsArea(id, new Rectangle(left, top, right - left, bottom - top));

            var overlappingArea = areas.FirstOrDefault(existing => existing.Bounds.Intersects(area.Bounds));
            if (overlappingArea.Id is not null)
                throw new InvalidDataException(
                    $"Camera bounds areas '{overlappingArea.Id}' and '{id}' overlap.");

            areas.Add(area);
        }

        return areas;
    }

    private static bool IsEnemy(StageCellType cellType)
    {
        return cellType is StageCellType.Aquamentus
            or StageCellType.Keese
            or StageCellType.Stalfo
            or StageCellType.Wizzrobe
            or StageCellType.WallMaster;
    }

    private static bool IsItem(StageCellType cellType)
    {
        return cellType is StageCellType.BoomerangItem
            or StageCellType.BowItem
            or StageCellType.ArrowItem
            or StageCellType.BombItem
            or StageCellType.RupeeItem
            or StageCellType.TriforceItem
            or StageCellType.KeyItem
            or StageCellType.HeartItem
            or StageCellType.TorchItem;
    }

    private ITile CreateTile(StageCellType cellType, Vector2 position, PipeSignature pipeSignature = null)
    {
        return TileFactory.Create(cellType, position, _poppedItems, pipeSignature);
    }
}

internal sealed record StageLoadData(
    int GroundY,
    Rectangle Bounds,
    IReadOnlyList<CameraBoundsArea> CameraBounds,
    List<PipeEntranceTile> PipeEntrances,
    List<ITile> SolidTiles,
    List<Rectangle> DeathZoneBounds,
    List<EnemySpawn> EnemySpawns,
    List<ItemSpawn> ItemSpawns,
    List<ItemSpawn> PoppedItems,
    string[] MapRows,
    int MapTop,
    Vector2 PlayerSpawnPosition);
