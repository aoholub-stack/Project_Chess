using ProjectA_DigitalChess.Enums;

namespace ProjectA_DigitalChess.Pieces
{
    public class Bishop : IPiece
    {
        public PieceColor Color { get; }
        public PieceType Type
        {
            get { throw new NotImplementedException(); }
        }
        public bool CanJump
        {
            get { throw new NotImplementedException(); }
        }

        public Bishop(PieceColor color)
        {
            throw new NotImplementedException();
        }

        public bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            throw new NotImplementedException();
        }
    }
}
