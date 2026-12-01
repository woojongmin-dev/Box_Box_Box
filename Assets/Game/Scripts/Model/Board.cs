using System.Collections.Generic;
using UnityEngine;

public enum CellType
{
    Void,
    Floor,
}

public class Board
{
    private int width;
    private int height;
    private CellType[,] cells;
    private List<Piece> pieces = new List<Piece>();
    public IReadOnlyList<Piece> Pieces => pieces;
    private Dictionary<Vector2Int, Pad> pads = new Dictionary<Vector2Int, Pad>();
    public IReadOnlyDictionary<Vector2Int, Pad> Pads => pads;

    public Board(int width, int height)
    {
        this.width = width;
        this.height = height;
        cells = new CellType[width, height];
    }

    public void SetCell(Vector2Int pos, CellType type)
    {
        if(InBounds(pos)) cells[pos.x, pos.y] = type;
    }

    public bool CanEnter(Vector2Int pos)
    {
        return InBounds(pos) && cells[pos.x, pos.y] == CellType.Floor;
    }

    public bool InBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
    }

    public void AddPiece(Piece piece)
    {
        pieces.Add(piece);
    }
    public void RemovePiece(Piece piece)
    {
        pieces.Remove(piece);
    }
    public Piece GetPieceAt(Vector2Int pos)
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i].Pos == pos) return pieces[i];
        }
        return null;
    }
    public List<Piece> GetSelectedPiece()
    {
        var result = new List<Piece>();
        for(int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i].IsSelected) result.Add(pieces[i]);
        }
        return result;
    }

    public void AddPad(Pad pad)
    {
        pads[pad.Pos] = pad;
    }

    public Board Clone()
    {
        var copy = new Board(width, height);
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                copy.cells[x, y] = cells[x, y];

        foreach (var p in pieces)
            copy.pieces.Add(p.Clone());
        foreach (var p in pads)
            copy.pads[p.Key] = p.Value.Clone();

        return copy;
    }
}
