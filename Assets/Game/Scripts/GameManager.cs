using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public enum GameState
{
    Select,
    Play,
}

public class SaveData
{
    public int openLevel;
    public int clearLevel;

    public SaveData()
    {
        openLevel = 0;
        clearLevel = -1;
    }

    public void save(int openLevel, int clearLevel)
    {
        if (this.openLevel < openLevel) this.openLevel = openLevel;
        if (this.clearLevel < clearLevel) this.clearLevel = clearLevel;
    }
}

public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip moveClip;
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip undoClip;
    [SerializeField] private AudioClip clearlip;
    private const string KEY = "boxboxbox_save";
    private static SaveData data;
    [SerializeField] private LevelList levelList;
    [SerializeField] private LevelPanel levels;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private TextMeshProUGUI moveCountTxt;
    [SerializeField] private GameObject inGamePanel;
    private Level currentLevel;
    private int levelIndex;
    private BoardView boardView;
    private Board board;
    private bool cleared;
    private readonly Stack<Board> history = new Stack<Board>();
    private int moveCount;
    private GameState gameState;

    private void LoadSaveData()
    {
        string json = PlayerPrefs.GetString(KEY, "");
        data = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<SaveData>(json);
        if (data == null) data = new SaveData();
    }
    private void SaveSaveData()
    {
        PlayerPrefs.SetString(KEY, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private void Start()
    {
        LoadSaveData();
        gameState = GameState.Select;
        levels.Init(levelList.levels.Count);
        levels.openLevelPanel(data.openLevel, data.clearLevel);
    }

    void Update()
    {
        var kb = Keyboard.current;

        switch (gameState)
        {
            case GameState.Play:
                if (kb.zKey.wasPressedThisFrame)
                {
                    Undo();
                    return;
                }
                if (kb.rKey.wasPressedThisFrame)
                {
                    LoadLevel(levelIndex);
                    return;
                }
                if (kb.qKey.wasPressedThisFrame)
                {
                    audioSource.PlayOneShot(undoClip);
                    GoLevelSelect();
                    return;
                }
                if (kb.eKey.wasPressedThisFrame && cleared == true)
                {
                    int nextIndex = levelIndex + 1;
                    if (nextIndex >= levelList.levels.Count) return;
                    LoadLevel(nextIndex);
                }
                HandleMove();
                break;
        }
    }

    private void GoLevelSelect()
    {
        gameState = GameState.Select;

        levelSelectPanel.gameObject.SetActive(true);
        inGamePanel.gameObject.SetActive(false);
        levels.openLevelPanel(data.openLevel, data.clearLevel);
    }

    void HandleMove()
    {
        if (cleared) return;
        var kb = Keyboard.current;
        Vector2Int dir = Vector2Int.zero;

        if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) dir = Vector2Int.up;
        else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) dir = Vector2Int.down;
        else if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) dir = Vector2Int.left;
        else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) dir = Vector2Int.right;

        if (dir == Vector2Int.zero) return;
        InputMove(dir);
    }

    void InputMove(Vector2Int dir)
    {
        var result = MoveResolver.ResolveInput(board, dir);
        if (result.Count == 0) return;
        history.Push(board.Clone());
        UpdateMoveCount(moveCount + 1);
        audioSource.PlayOneShot(moveClip);
        for (int i = 0; i < result.Count; i++)
        {
            result[i].piece.Pos = result[i].to;
            boardView.MovePieceView(result[i].piece.Id);
        }

        if (Clear.IsClear(board))
        {
            audioSource.PlayOneShot(clearlip);
            int nextlevel = levelIndex + 1;
            if (nextlevel >= levelList.levels.Count) nextlevel -= 1;

            data.save(nextlevel, levelIndex);
            SaveSaveData();
            cleared = true;
        }
    }

    public void Hover()
    {
        audioSource.PlayOneShot(hoverClip);
    }
    public void Click()
    {
        audioSource.PlayOneShot(clickClip);
    }
    public void LoadLevel(int index)
    {
        audioSource.PlayOneShot(undoClip);
        levelSelectPanel.gameObject.SetActive(false);
        inGamePanel.gameObject.SetActive(true);
        if (currentLevel != null) Destroy(currentLevel.gameObject);

        levelIndex = index;
        currentLevel = Instantiate(levelList.levels[index]);

        boardView = currentLevel.BoardView;
        board = boardView.BoardAuthoring.BuildBoard();
        
        boardView.Build(board, true);

        cleared = false;
        history.Clear();
        UpdateMoveCount(0);
        gameState = GameState.Play;
    }
    private void UpdateMoveCount(int value)
    {
        moveCount = value;
        if (value > 99)
            return;
        string txt = value < 10 ?  "0" + value.ToString() : value.ToString();
        moveCountTxt.text = txt;
    }
    void Undo()
    {
        if (history.Count == 0) return;
        audioSource.PlayOneShot(undoClip);
        board = history.Pop();
        UpdateMoveCount(moveCount - 1);
        cleared = false;
        boardView.Build(board, false);
    }
}
