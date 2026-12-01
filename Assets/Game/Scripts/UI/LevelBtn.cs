using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelBtn : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Sprite closeNormal;
    [SerializeField] private Sprite closeHover;
    [SerializeField] private Sprite openNormal;
    [SerializeField] private Sprite openHover;
    private Image image;
    private Button button;
    public bool isClear;

    private void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
    }

    private int level;
    private bool isLock;

    public void Init(int level)
    {
        this.level = level;
        isClear = false;
        isLock = true;
        levelText.text = "Lock";
        SetSprite();
    }

    public void SetState(bool isLock, bool isClear)
    {
        this.isLock = isLock;
        this.isClear = isClear;
        levelText.text = (level + 1).ToString();
        SetSprite();
    }

    public void OnClickLevelBtn()
    {
        if (!isLock)
        {
            GameManager.Instance.Click();
            GameManager.Instance.LoadLevel(level);
        }
            
    }

    private void SetSprite()
    {
        Sprite normal = isClear ? openNormal : closeNormal;
        Sprite hover = isClear ? openHover : isLock ? closeNormal : closeHover;

        image.sprite = normal;

        SpriteState state = button.spriteState;
        state.highlightedSprite = hover;          
        state.selectedSprite = normal;
        button.spriteState = state;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!isLock)
            GameManager.Instance.Hover();
    }
}
