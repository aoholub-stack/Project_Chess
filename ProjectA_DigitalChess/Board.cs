using ProjectA_DigitalChess.Enums;

namespace ProjectA_DigitalChess
{
    public class Board
    {
        public const int Size = 8;

        // композиція: дошка створює клітинки і володіє ними
        private readonly Cell[,] cells = new Cell[Size, Size];

        public Board()
        {
            throw new NotImplementedException();
        }

        public Cell GetCellAt(int row, int column)
        {
            throw new NotImplementedException();
        }

        public Cell GetCellByNotation(string notation)
        {
            throw new NotImplementedException();
        }

        public bool IsPathClear(Cell from, Cell to)
        {
            throw new NotImplementedException();
        }

        public void TransferPiece(Cell from, Cell to)
        {
            throw new NotImplementedException();
        }

        public Cell FindKing(PieceColor color)
        {
            throw new NotImplementedException();
        }

        public List<Cell> GetCellsWithPieces(PieceColor color)
        {
            throw new NotImplementedException();
        }

        private void SetupInitialPosition()
        {
            throw new NotImplementedException();
        }
    }
}
