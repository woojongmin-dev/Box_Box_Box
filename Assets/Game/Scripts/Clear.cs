using UnityEngine;

public static class Clear
{
    public static bool IsClear(Board board)
    {
        foreach(var pad in board.Pads)
        {
            Piece piece = board.GetPieceAt(pad.Key);
            if (piece == null) return false;
            if((int)pad.Value.Data.Type != (int)piece.Data.Type) return false;
        }
        return true;
    }
}
