using UnityEngine;

public class PieceAuthoring : MonoBehaviour
{
    public PieceType type;
    public PieceData data;
    public bool isSelected;
    public Piece CreatePiece(int id, Vector2Int pos)
    {
        var piece = new Piece
        {
            Data = data,
            Id =id,
            Pos = pos,
            IsSelected = isSelected,
        };

        return piece;
    }

    private void OnValidate()
    {
        data = ResourcesData.GetPieceData(type);
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && data != null) sr.sprite = data.Sprite;
    }
}
