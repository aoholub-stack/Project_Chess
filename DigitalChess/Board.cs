using DigitalChess.Enums;
using DigitalChess.Pieces;
using System.Collections;
using System.Collections.Generic;

namespace DigitalChess
{
    public class Board : IEnumerable<Cell>
    {
        public const int Size = 8;

        // композиція: дошка створює клітинки і володіє ними
        private readonly Cell[,] cells = new Cell[Size, Size];

        public Board()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    cells[row, column] = new Cell(row, column);
                }
            }

            SetupInitialPosition();
        }

        public Cell GetCellAt(int row, int column)
        {
            if (row < 0 || row >= Size)
            {
                throw new ArgumentOutOfRangeException(nameof(row));
            }
            else if (column < 0 || column >= Size)
            {
                throw new ArgumentOutOfRangeException(nameof(column));
            }

            return cells[row, column];
        }

        // нотація: літера a-h і цифра 1-8, наприклад "e4"
        public Cell GetCellByNotation(string notation)
        {
            if (string.IsNullOrWhiteSpace(notation) || notation.Length != 2)
            {
                throw new ArgumentException("Notation must consist of a letter and a digit.", nameof(notation));
            }

            int column = notation[0] - 'a';
            int row = notation[1] - '1';

            if (column < 0 || column >= Size || row < 0 || row >= Size)
            {
                throw new ArgumentException("The cell is outside the board.", nameof(notation));
            }

            return cells[row, column];
        }

        // перевіряє клітинки між from і to, самі кінці не враховуються
        public bool IsPathClear(Cell from, Cell to)
        {
            int rowDelta = to.Row - from.Row;
            int columnDelta = to.Column - from.Column;

            bool onLine = rowDelta == 0 || columnDelta == 0 || Math.Abs(rowDelta) == Math.Abs(columnDelta);
            if (!onLine)
            {
                throw new ArgumentException("The cells do not lie on one line.");
            }

            // Math.Sign повертає -1, 0 або 1 залежно від знаку числа
            int rowStep = Math.Sign(rowDelta);
            int columnStep = Math.Sign(columnDelta);

            int row = from.Row + rowStep;
            int column = from.Column + columnStep;

            while (row != to.Row || column != to.Column)
            {
                if (cells[row, column].Piece != null)
                {
                    return false;
                }

                row += rowStep;
                column += columnStep;
            }

            return true;
        }

        // переносить фігуру лише на порожню клітинку; взяття виконує логіка партії
        public void TransferPiece(Cell from, Cell to)
        {
            if (from.IsEmpty)
                throw new InvalidOperationException("There is no piece on the source cell.");
            if (!to.IsEmpty)
                throw new InvalidOperationException("The target cell is occupied.");

            to.Piece = from.Piece;
            from.Piece = null;
        }

        public Cell FindKing(PieceColor color)
        {
            foreach (Cell cell in this)
            {
                if (cell.Piece?.Type is PieceType.King && cell.Piece.Color == color)
                {
                    return cell;
                }
            }

            throw new InvalidOperationException("The king is not on the board.");
        }

        // Повертає список клітинок, на яких стоять фігури певного кольору
        public List<Cell> GetCellsWithPieces(PieceColor color)
        {
            List<Cell> cellsWithPieces = new List<Cell>();
            foreach (Cell cell in this)
            {
                if (cell.Piece?.Color == color)
                {
                    cellsWithPieces.Add(cell);
                }
            }
            return cellsWithPieces;
        }

        // обхід клітинок за рядками: від a1 до h8
        public IEnumerator<Cell> GetEnumerator()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    yield return cells[row, column];
                }
            }
        }

        // явна реалізація необ'єктного інтерфейсу IEnumerable
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // метод для встановлення початкової позиції фігур на дошці
        private void SetupInitialPosition()
        {
            //Func<PieceColor, IPiece>[] backRank =
            //{
            //    color => new Rook(color),   color => new Knight(color),
            //    color => new Bishop(color), color => new Queen(color),
            //    color => new King(color),   color => new Bishop(color),
            //    color => new Knight(color), color => new Rook(color)
            //};

            //foreach (PieceColor color in Enum.GetValues<PieceColor>())
            //{
            //    int backRow = color == PieceColor.White ? 0 : 7;
            //    int pawnRow = color == PieceColor.White ? 1 : 6;

            //    for (int column = 0; column < Size; column++)
            //    {
            //        cells[backRow, column].Piece = backRank[column](color);
            //        cells[pawnRow, column].Piece = new Pawn(color);
            //    }
            //}

            foreach (PieceColor color in Enum.GetValues<PieceColor>())
            {
                int backRow = color == PieceColor.White ? 0 : 7;
                int pawnRow = color == PieceColor.White ? 1 : 6;
                cells[backRow, 0].Piece = new Rook(color);
                cells[backRow, 1].Piece = new Knight(color);
                cells[backRow, 2].Piece = new Bishop(color);
                cells[backRow, 3].Piece = new Queen(color);
                cells[backRow, 4].Piece = new King(color);
                cells[backRow, 5].Piece = new Bishop(color);
                cells[backRow, 6].Piece = new Knight(color);
                cells[backRow, 7].Piece = new Rook(color);
                for (int column = 0; column < Size; column++)
                {
                    cells[pawnRow, column].Piece = new Pawn(color);
                }
            }
        }
    }
}
