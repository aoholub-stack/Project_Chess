namespace DigitalChess
{
    public class Cell
    {
        public int Row { get; }        // 0–7, 0 відповідає першій горизонталі (rank 1)
        public int Column { get; }     // 0–7, 0 відповідає вертикалі «a»

        // асоціація: клітинка лише посилається на фігуру, яку їй задає зовнішній код
        public IPiece? Piece { get; set; }

        public bool IsEmpty
        {
            get { return Piece == null; }
        }

        public Cell(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public string GetNotation()
        {
            return $"{(char)('a' + Column)}{Row + 1}";
        }
    }
}
