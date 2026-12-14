using DigitalChess;
using DigitalChess.Enums;

namespace DigitalChess.Pieces
{
    public class Bishop : ChessPiece
    {
        public override PieceType Type
        {
            get { return PieceType.Bishop; }
        }

        public override int Value
        {
            get { return 3; }
        }

        protected override char Symbol
        {
            get { return 'B'; }
        }

        public Bishop(PieceColor color) : base(color) {}

        public override bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            return IsDiagonalLine(from, to);
        }
    }
}
