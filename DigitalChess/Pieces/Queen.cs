using DigitalChess;
using DigitalChess.Enums;

namespace DigitalChess.Pieces
{
    public class Queen : ChessPiece
    {
        public override PieceType Type
        {
            get { return PieceType.Queen; }
        }

        public override int Value
        {
            get { return 9; }
        }

        protected override char Symbol
        {
            get { return 'Q'; }
        }

        public Queen(PieceColor color) : base(color) {}

        public override bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            return IsStraightLine(from, to) || IsDiagonalLine(from, to);
        }
    }
}
