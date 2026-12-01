using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardAuthoring : MonoBehaviour
{
    [SerializeField] private Tilemap floorTilemap;
    [SerializeField] private Vector2Int originCell;
    [SerializeField] private Vector2Int size;

    public Board BuildBoard()
    {
        var board = new Board(size.x, size.y);

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                var local = new Vector2Int(x, y);
                Vector3Int cell = ToCell(local);

                if (floorTilemap.HasTile(cell))
                    board.SetCell(local, CellType.Floor);
            }
        }

        int nextId = 1;
        foreach (var marker in GetComponentsInChildren<PieceAuthoring>(true))
        {
            Vector2Int local = WorldToLocal(marker.transform.position);
            board.AddPiece(marker.CreatePiece(nextId++, local));
            marker.gameObject.SetActive(false);
        }

        foreach(var marker in GetComponentsInChildren<PadAuthoring>(true))
        {
            Vector2Int local = WorldToLocal(marker.transform.position);
            board.AddPad(marker.CreatePad(local));
        }

        return board;
    }

    public Vector3 SnapToCell(Vector3 world)
    {
        return LocalToWorld(WorldToLocal(world));
    }
    public Vector3 LocalToWorld(Vector2Int local)
    {
        return floorTilemap.GetCellCenterWorld(ToCell(local));
    }

    public Vector2Int WorldToLocal(Vector3 world)
    {
        Vector3Int cell = floorTilemap.WorldToCell(world);
        return new Vector2Int(cell.x - originCell.x, cell.y - originCell.y);
    }

    private Vector3Int ToCell(Vector2Int local)
    {
        return new Vector3Int(originCell.x + local.x, originCell.y + local.y, 0);
    }

    private void OnDrawGizmos()
    {
        if (floorTilemap == null) return;

        Vector3 cellSize = floorTilemap.layoutGrid.cellSize;
        Vector3 start = floorTilemap.CellToWorld(ToCell(Vector2Int.zero));
        Vector3 boxSize = new Vector3(size.x * cellSize.x, size.y * cellSize.y, 0.1f);

        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(start + boxSize / 2f, boxSize);
    }
}
