using DigitalChess;
using DigitalChess.Enums;

namespace DigitalChess.Pieces
{
    public class Knight : ChessPiece
    {
        public override PieceType Type
        {
            get { return PieceType.Knight; }
        }

        public override bool CanJump
        {
            get { return true; }
        }

        public override int Value
        {
            get { return 3; }
        }

        protected override char Symbol
        {
            get { return 'N'; }
        }

        public Knight(PieceColor color) : base(color) {}

        public override bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            int rows = Math.Abs(from.Row - to.Row);
            int cols = Math.Abs(from.Column - to.Column);
            return (rows == 1 && cols == 2) || (rows == 2 && cols == 1);
        }
    }
}