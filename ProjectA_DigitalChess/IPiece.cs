using ProjectA_DigitalChess.Enums;

namespace ProjectA_DigitalChess
{
    public interface IPiece
    {
        PieceColor Color { get; }
        PieceType Type { get; }
        bool CanJump { get; }
        bool MatchesMovePattern(Cell from, Cell to, bool isCapture);
    }
}
