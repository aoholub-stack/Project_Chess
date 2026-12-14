using DigitalChess;
using DigitalChess.Enums;

namespace DigitalChess
{
    // Абстрактний клас, який представляє шахову фігуру
    public abstract class ChessPiece : IPiece, IComparable<ChessPiece>, ICloneable
    {
        public PieceColor Color { get; }
        public bool HasMoved { get; private set; }

        public abstract PieceType Type { get; }
        public abstract int Value { get; }
        // Завжди велика літера для білих, мала для чорних (для друку на дошці)
        protected abstract char Symbol { get; }
        
        // віртуальна властивість: чи може фігура перестрибувати через інші (для knight true, для інших false)
        public virtual bool CanJump { get; } = false;
        
        protected ChessPiece(PieceColor color)
        {
            Color = color;
        }

        // абстрактний метод: реалізує член інтерфейсу IPiece, кожна фігура задає його сама
        public abstract bool MatchesMovePattern(Cell from, Cell to, bool isCapture);

        public void RegisterMove()
        {
            HasMoved = true;
        }

        public virtual string GetNotationPrefix()
        {
            return Symbol.ToString();
        }

        // IPrintable (через IPiece): білі великою літерою, чорні малою
        public string GetDisplayText()
        {
            if (Color == PieceColor.White)
            {
                return char.ToUpper(Symbol).ToString();
            }
            else
            {
                return char.ToLower(Symbol).ToString();
            }
        }

        // IComparable<ChessPiece>: порівняння фігур за цінністю
        public int CompareTo(ChessPiece? other)
        {
            if (other == null) return 1;

            return Value.CompareTo(other.Value);
        }

        // ICloneable: незалежна копія фігури того самого типу й кольору
        public object Clone()
        {
            // копія переносить увесь стан, зокрема HasMoved
            return MemberwiseClone();
        }

        // спільна геометрія для тури, слона й ферзя; нульова відстань дає false
        protected static bool IsStraightLine(Cell from, Cell to)
        {
            bool sameRow = from.Row == to.Row;
            bool sameColumn = from.Column == to.Column;

            // рівно одна координата збігається: збіг обох означає ту саму клітинку
            return sameRow != sameColumn;
        }

        protected static bool IsDiagonalLine(Cell from, Cell to)
        {
            int rows = Math.Abs(to.Row - from.Row);
            int cols = Math.Abs(to.Column - from.Column);
            return rows == cols && rows > 0;
        }
    }
}
