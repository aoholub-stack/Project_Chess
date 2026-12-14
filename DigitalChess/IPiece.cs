using DigitalChess.Enums;

namespace DigitalChess
{
    public interface IPiece : IPrintable
    {
        PieceColor Color { get; }
        PieceType Type { get; }
        bool CanJump { get; }
        bool HasMoved { get; }
        bool MatchesMovePattern(Cell from, Cell to, bool isCapture);
        // викликається один раз, після того як хід перевірено й виконано
        void RegisterMove();
        // літера фігури для запису ходу.
        string GetNotationPrefix();
    }
}
