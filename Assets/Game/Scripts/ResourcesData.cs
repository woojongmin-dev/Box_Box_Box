
using UnityEngine;

public static class ResourcesData
{
    public static PieceData GetPieceData(PieceType type)
    {
        return Resources.Load<PieceData>("Data/" + type.ToString());
    }

    public static PadData GetPadData(PadType type)
    {
        return Resources.Load<PadData>("Data/" + type.ToString());
    }
}
