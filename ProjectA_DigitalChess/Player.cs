using ProjectA_DigitalChess.Enums;
using System;

namespace ProjectA_DigitalChess
{
    public class Player
    {
        public string Name { get; }
        public PieceColor Color { get; }

        public Player(string name, PieceColor color)
        {
            throw new NotImplementedException();
        }

        // Цей метод перевіряє, чи може гравець контролювати дану фігуру. Реалізація цього методу залежить від логіки гри та правил шахів.
        public bool CanControlPiece(IPiece piece)
        {
            throw new NotImplementedException();
        }
    }
}
