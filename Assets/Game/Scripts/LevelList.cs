using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level List")]
public class LevelList : ScriptableObject
{
    public List<Level> levels = new List<Level>();
}