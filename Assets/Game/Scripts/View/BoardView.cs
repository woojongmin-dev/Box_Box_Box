using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoardAuthoring))]
public class BoardView : MonoBehaviour
{
    [SerializeField] private PieceView pieceViewPrefab;
    public BoardAuthoring BoardAuthoring { get; private set; }
    private Board board;
    private Dictionary<int, PieceView> pieceViews = new Dictionary<int, PieceView>();

    private void Awake()
    {
        BoardAuthoring = GetComponent<BoardAuthoring>();
    }
    public void Build(Board board, bool isFirst)
    {
        this.board = board;

        foreach(var piece in board.Pieces)
        {
            PieceView pieceView;
            if (isFirst)
                pieceView = Instantiate(pieceViewPrefab, transform);
            else
                pieceView = pieceViews[piece.Id];

            pieceView.Init(piece);
            pieceView.transform.position = BoardAuthoring.LocalToWorld(piece.Pos);
            pieceViews[piece.Id] = pieceView;
        }
    }

    public void MovePieceView(int id)
    {
        if(pieceViews.TryGetValue(id, out PieceView value))
        {
            value.PlayMoveAni();
            value.transform.position = BoardAuthoring.LocalToWorld(value.Piece.Pos);
        }
    }
}
