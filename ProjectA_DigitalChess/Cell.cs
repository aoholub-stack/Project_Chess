using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectA_DigitalChess
{
    public class Cell
    {
        public int Row { get; }        // 0–7, 0 відповідає першій горизонталі (rank 1)
        public int Column { get; }     // 0–7, 0 відповідає вертикалі «a»

        // асоціація: клітинка лише посилається на фігуру, яку їй задає зовнішній код
        public IPiece? Piece { get; set; }

        public bool IsEmpty
        {
            get { throw new NotImplementedException(); }
        }

        public Cell(int row, int column)
        {
            throw new NotImplementedException();
        }

        public string GetNotation()
        {
            throw new NotImplementedException();
        }
    }
}
