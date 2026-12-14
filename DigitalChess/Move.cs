using DigitalChess.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace DigitalChess
{
    public class Move : IPrintable
    {
        public Cell From { get; }
        public Cell To { get; }
        public IPiece Piece { get; }
        public IPiece? Captured { get; }
        public MoveKind Kind { get; }
        public PieceType? PromoteTo { get; }

        public bool IsCapture
        {
            get { return Captured != null; }
        }

        public Move(Cell from, Cell to, IPiece piece, IPiece? captured,
                    MoveKind kind, PieceType? promoteTo = null)
        {
            if (kind == MoveKind.Promotion && promoteTo == null)
            {
                throw new ArgumentException("A new piece must be specified for promotion.", nameof(promoteTo));
            }
            From = from;
            To = to;
            Piece = piece;
            Captured = captured;
            Kind = kind;
            PromoteTo = promoteTo;
        }

        // наприклад: "e2-e4", "e4xd5", "O-O"
        public string GetDisplayText()
        {
            if (Kind == MoveKind.Castling)
            {
                return To.Column == 6 ? "O-O" : "O-O-O";
            }

            string separator = IsCapture ? "x" : "-";
            string text = Piece.GetNotationPrefix() + From.GetNotation() + separator + To.GetNotation();
            
            if (Kind == MoveKind.Promotion)
            {
                text += "=" + GetPromotionLetter(PromoteTo!.Value);
            }

            return text;
        }

        // метод для отримання літери фігури при перетворенні
        // створений для уникнення зайвих створень об'єктів і збереження продуктивності
        private static char GetPromotionLetter(PieceType type)
        {
            switch (type)
            {
                case PieceType.Rook:
                    return 'R';
                case PieceType.Bishop:
                    return 'B';
                case PieceType.Knight:
                    return 'N';
                default:
                    return 'Q';
            }
        }
    }
}