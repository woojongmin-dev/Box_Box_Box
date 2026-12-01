
using UnityEngine;
public enum PieceType
{
    Chest_00,
    Chest_01,
    Chest_02,
}

public class Piece
{
    public PieceData    Data;
    public int          Id;
    public Vector2Int   Pos;
    public bool         IsSelected;

    public Piece Clone()
    {
        var copy = new Piece
        {
            Data = Data,
            Id = Id,
            Pos = Pos,
            IsSelected = IsSelected,
        };
        return copy;
    }
}