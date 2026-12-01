using System.Collections.Generic;
using UnityEngine;

public class LevelPanel : MonoBehaviour
{
    [SerializeField] private LevelBtn levelBtnPrefab;
    private List<LevelBtn> levelBtns = new List<LevelBtn>();

    public void Init(int value)
    {
        for(int i = 0; i < value; i++)
        {
            var levelBtn = Instantiate(levelBtnPrefab, transform);
            levelBtns.Add(levelBtn);
            levelBtn.Init(i);
        }
    }

    public void openLevelPanel(int openLevel, int clearLevel)
    {
        for (int i = 0; i <= openLevel; i++)
        {
            if(i > clearLevel)
                levelBtns[i].SetState(false, false);
            else
                levelBtns[i].SetState(false, true);
        }
    }
}
