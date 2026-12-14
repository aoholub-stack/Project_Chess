using DigitalChess;
using DigitalChess.Enums;

namespace DigitalChess.Pieces
{
    public class Rook : ChessPiece
    {
        public override PieceType Type
        {
            get { return PieceType.Rook; }
        }

        public override int Value
        {
            get { return 5; }
        }

        protected override char Symbol
        {
            get { return 'R'; }
        }

        public Rook(PieceColor color) : base(color) {}

        public override bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            return IsStraightLine(from, to);
        }
    }
}
