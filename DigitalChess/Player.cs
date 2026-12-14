using DigitalChess.Enums;
using System;
using System.Security.Cryptography.X509Certificates;

namespace DigitalChess
{
    public class Player
    {
        public string Name { get; }
        public PieceColor Color { get; }

        public Player(string name, PieceColor color)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(name);
            }
            Name = name;
            Color = color;
        }

        // Цей метод перевіряє, чи може гравець контролювати дану фігуру. Реалізація цього методу залежить від логіки гри та правил шахів.
        public bool CanControlPiece(IPiece piece)
        {
            return piece.Color == Color;
        }
    }
}
