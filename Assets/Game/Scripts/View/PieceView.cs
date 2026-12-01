using UnityEngine;
[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public class PieceView : MonoBehaviour
{
    private SpriteRenderer sr;
    private Animator animator;
    public Piece Piece { get; private set; }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    public void Init(Piece piece)
    {
        Piece = piece;
        sr.sprite = piece.Data.Sprite;
        animator.runtimeAnimatorController = piece.Data.AC;
    }
    
    public void PlayMoveAni()
    {
        // 애니메이션 실행
        animator.Play(Piece.Data.Type + "Move", 0, 0f);
    }
}
