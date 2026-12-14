using DigitalChess;
using DigitalChess.Enums;

namespace DigitalChess.Pieces
{
    public class King : ChessPiece
    {
        public override PieceType Type
        {
            get { return PieceType.King; }
        }

        // Короля не знімають з дошки, тому його значення можна визначити як дуже велике число, наприклад, 100.
        public override int Value
        {
            get { return 100; }
        }

        protected override char Symbol
        {
            get { return 'K'; }
        }

        public King(PieceColor color) : base(color) {}

        public override bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            int rows = Math.Abs(from.Row - to.Row);
            int cols = Math.Abs(from.Column - to.Column);
            return Math.Max(rows, cols) == 1;
        }
    }
}
