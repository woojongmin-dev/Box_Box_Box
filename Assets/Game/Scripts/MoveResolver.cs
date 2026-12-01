
using System.Collections.Generic;
using UnityEngine;

public static class MoveResolver
{
    public static List<(Piece piece, Vector2Int to)> ResolveInput(Board board, Vector2Int dir)
    {
        var order = new List<Piece>(board.GetSelectedPiece());
        order.Sort((a, b) => Forward(b.Pos, dir).CompareTo(Forward(a.Pos, dir)));

        var canMove = new Dictionary<Piece, bool>();
        var result = new List<(Piece piece, Vector2Int to)>();

        foreach (var p in order)
        {
            Vector2Int to = p.Pos + dir;
            bool ok = false;

            if (board.CanEnter(to))
            {
                Piece occ = board.GetPieceAt(to);
                // 빈 칸이거나, 앞 기물이 이번에 움직일 수 있으면 이동
                // (후보가 아닌 기물, 즉 잠긴 기물이나 선택 안 된 기물은 canMove에 없어 장애물이 됨)
                ok = occ == null || (canMove.TryGetValue(occ, out bool occOk) && occOk);
            }

            canMove[p] = ok;
            if (ok) result.Add((p, to));
        }
        return result;
    }

    private static int Forward(Vector2Int pos, Vector2Int dir)
    {
        return pos.x * dir.x + pos.y * dir.y;
    }
}
