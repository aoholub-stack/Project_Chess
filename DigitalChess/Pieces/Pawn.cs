using DigitalChess;
using DigitalChess.Enums;
using System.Data.Common;

namespace DigitalChess.Pieces
{
    public class Pawn : ChessPiece
    {
        public override PieceType Type
        {
            get { return PieceType.Pawn; }
        }

        public override int Value
        {
            get { return 1; }
        }

        protected override char Symbol
        {
            get { return 'P'; }
        }

        public Pawn(PieceColor color) : base(color) {}

        public override bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            int direction = Color == PieceColor.White ? 1 : -1;
            int startRow = Color == PieceColor.White ? 1 : 6;
            int rows = to.Row - from.Row;
            int cols = Math.Abs(to.Column - from.Column);

            if (isCapture)
            {
                return rows == direction && cols == 1;
            }

            if (cols != 0) return false;

            return rows == direction || (rows == 2 * direction && from.Row == startRow);
        }

        public override string GetNotationPrefix()
        {
            return string.Empty;
        }
    }
}
