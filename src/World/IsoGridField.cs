using Godot;

namespace MyRTS.World;

public partial class IsoGridField : Node2D
{
    [Export] public int GridSize { get; set; } = 10;
    [Export] public float TileWidth { get; set; } = 96.0f;
    [Export] public float TileHeight { get; set; } = 48.0f;
    [Export] public Color PrimaryTileColor { get; set; } = new(0.23f, 0.52f, 0.34f);
    [Export] public Color SecondaryTileColor { get; set; } = new(0.18f, 0.44f, 0.30f);
    [Export] public Color EdgeColor { get; set; } = new(0.08f, 0.18f, 0.14f, 0.85f);

    public override void _Draw()
    {
        for (int y = 0; y < GridSize; y++)
        {
            for (int x = 0; x < GridSize; x++)
            {
                DrawTile(x, y);
            }
        }
    }

    public bool ContainsWorldPosition(Vector2 worldPosition)
    {
        Vector2 localPosition = ToLocal(worldPosition);
        Vector2 gridPosition = LocalToGrid(localPosition);
        const float halfTilePadding = 0.5f;

        return gridPosition.X >= -halfTilePadding
            && gridPosition.Y >= -halfTilePadding
            && gridPosition.X <= GridSize - halfTilePadding
            && gridPosition.Y <= GridSize - halfTilePadding;
    }

    public Vector2 GridToLocal(Vector2 gridPosition)
    {
        return new Vector2(
            (gridPosition.X - gridPosition.Y) * TileWidth * 0.5f,
            (gridPosition.X + gridPosition.Y) * TileHeight * 0.5f);
    }

    public Vector2 LocalToGrid(Vector2 localPosition)
    {
        return new Vector2(
            localPosition.Y / TileHeight + localPosition.X / TileWidth,
            localPosition.Y / TileHeight - localPosition.X / TileWidth);
    }

    private void DrawTile(int gridX, int gridY)
    {
        Vector2 center = GridToLocal(new Vector2(gridX, gridY));
        Vector2[] points =
        {
            center + new Vector2(0.0f, -TileHeight * 0.5f),
            center + new Vector2(TileWidth * 0.5f, 0.0f),
            center + new Vector2(0.0f, TileHeight * 0.5f),
            center + new Vector2(-TileWidth * 0.5f, 0.0f)
        };

        Color fillColor = (gridX + gridY) % 2 == 0 ? PrimaryTileColor : SecondaryTileColor;
        DrawColoredPolygon(points, fillColor);
        DrawPolyline([points[0], points[1], points[2], points[3], points[0]], EdgeColor, 1.25f);
    }
}
