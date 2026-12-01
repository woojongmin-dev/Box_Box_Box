using UnityEngine;

public enum PadType
{
    Goal_00,
    Goal_01,
    Goal_02,
}

public class Pad
{
    public PadData Data;
    public Vector2Int Pos;

    public Pad Clone()
    {
        var copy = new Pad
        {
            Data = Data,
            Pos = Pos,
        };
        return copy;
    }
}
