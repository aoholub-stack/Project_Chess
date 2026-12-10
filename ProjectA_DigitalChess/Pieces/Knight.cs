using ProjectA_DigitalChess.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectA_DigitalChess.Pieces
{
    public class Knight : IPiece
    {
        public PieceColor Color { get; }
        public PieceType Type
        {
            get { throw new NotImplementedException(); }
        }
        public bool CanJump
        {
            get { throw new NotImplementedException(); }
        }

        public Knight(PieceColor color)
        {
            throw new NotImplementedException();
        }

        public bool MatchesMovePattern(Cell from, Cell to, bool isCapture)
        {
            throw new NotImplementedException();
        }
    }
}