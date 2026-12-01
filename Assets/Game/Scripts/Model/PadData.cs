using UnityEngine;

[CreateAssetMenu(menuName = "Game/PadData")]
public class PadData : ScriptableObject
{
    [field: SerializeField] public PieceType Type { get; private set; }
    [field: SerializeField] public Sprite Sprite { get; private set; }
}
