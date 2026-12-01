using UnityEngine;

public class PadAuthoring : MonoBehaviour
{
    public PadType type;
    public PadData data;

    public Pad CreatePad(Vector2Int pos)
    {
        var pad = new Pad
        {
            Data = data,
            Pos = pos,
        };

        return pad;
    }
    private void OnValidate()
    {
        data = ResourcesData.GetPadData(type);
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && data != null) sr.sprite = data.Sprite;
    }

    [ContextMenu("Snap To Cell")]
    private void SnapToCell()
    {
        var layout = GetComponentInParent<BoardAuthoring>();
        if (layout != null) transform.position = layout.SnapToCell(transform.position);
    }
}
