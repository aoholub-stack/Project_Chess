using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ProjectA_DigitalChess.Enums;
using ProjectA_DigitalChess.Pieces;

namespace ProjectA_DigitalChess.Tests
{
    [TestClass]
    public class PieceTests
    {
        private static readonly PieceColor[] Colors = { PieceColor.White, PieceColor.Black };

        private static IPiece Create(PieceType type, PieceColor color) => type switch
        {
            PieceType.King => new King(color),
            PieceType.Queen => new Queen(color),
            PieceType.Rook => new Rook(color),
            PieceType.Bishop => new Bishop(color),
            PieceType.Knight => new Knight(color),
            PieceType.Pawn => new Pawn(color),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        // нотація "e4" -> клітинка (рядок 3, стовпець 4)
        private static Cell At(string notation) => new Cell(notation[1] - '1', notation[0] - 'a');

        // ---------- Спільні властивості ----------

        [TestMethod]
        [DataRow(PieceType.King)]
        [DataRow(PieceType.Queen)]
        [DataRow(PieceType.Rook)]
        [DataRow(PieceType.Bishop)]
        [DataRow(PieceType.Knight)]
        [DataRow(PieceType.Pawn)]
        public void Constructor_SetsColor(PieceType type)
        {
            foreach (PieceColor color in Colors)
            {
                Assert.AreEqual(color, Create(type, color).Color);
            }
        }

        [TestMethod]
        [DataRow(PieceType.King)]
        [DataRow(PieceType.Queen)]
        [DataRow(PieceType.Rook)]
        [DataRow(PieceType.Bishop)]
        [DataRow(PieceType.Knight)]
        [DataRow(PieceType.Pawn)]
        public void Type_ReturnsPieceTypeOfItsClass(PieceType type)
        {
            Assert.AreEqual(type, Create(type, PieceColor.White).Type);
        }

        [TestMethod]
        [DataRow(PieceType.King, false)]
        [DataRow(PieceType.Queen, false)]
        [DataRow(PieceType.Rook, false)]
        [DataRow(PieceType.Bishop, false)]
        [DataRow(PieceType.Knight, true)]
        [DataRow(PieceType.Pawn, false)]
        public void CanJump_OnlyKnightJumpsOverPieces(PieceType type, bool expected)
        {
            Assert.AreEqual(expected, Create(type, PieceColor.White).CanJump);
        }

        // ---------- MatchesMovePattern: спільне правило ----------

        [TestMethod]
        [DataRow(PieceType.King)]
        [DataRow(PieceType.Queen)]
        [DataRow(PieceType.Rook)]
        [DataRow(PieceType.Bishop)]
        [DataRow(PieceType.Knight)]
        [DataRow(PieceType.Pawn)]
        public void MatchesMovePattern_SameCell_ReturnsFalse(PieceType type)
        {
            foreach (PieceColor color in Colors)
            {
                foreach (bool isCapture in new[] { false, true })
                {
                    Assert.IsFalse(Create(type, color).MatchesMovePattern(At("e4"), At("e4"), isCapture));
                }
            }
        }

        // ---------- MatchesMovePattern: король, ферзь, тура, слон, кінь ----------
        // результат не залежить ні від кольору, ні від ознаки взяття

        [TestMethod]
        // король
        [DataRow(PieceType.King, "e4", "e5", true)]
        [DataRow(PieceType.King, "e4", "f5", true)]
        [DataRow(PieceType.King, "e4", "d3", true)]
        [DataRow(PieceType.King, "e4", "d4", true)]
        [DataRow(PieceType.King, "a1", "b2", true)]
        [DataRow(PieceType.King, "e4", "e6", false)]
        [DataRow(PieceType.King, "e4", "g4", false)]
        [DataRow(PieceType.King, "e4", "g6", false)]
        [DataRow(PieceType.King, "e4", "f6", false)]
        // ферзь
        [DataRow(PieceType.Queen, "d4", "d8", true)]
        [DataRow(PieceType.Queen, "d4", "d1", true)]
        [DataRow(PieceType.Queen, "d4", "a4", true)]
        [DataRow(PieceType.Queen, "d4", "h4", true)]
        [DataRow(PieceType.Queen, "d4", "a7", true)]
        [DataRow(PieceType.Queen, "d4", "g1", true)]
        [DataRow(PieceType.Queen, "d4", "h8", true)]
        [DataRow(PieceType.Queen, "d4", "a1", true)]
        [DataRow(PieceType.Queen, "d4", "e6", false)]
        [DataRow(PieceType.Queen, "d4", "b3", false)]
        [DataRow(PieceType.Queen, "d4", "c6", false)]
        [DataRow(PieceType.Queen, "d4", "e7", false)]
        // тура
        [DataRow(PieceType.Rook, "d4", "d8", true)]
        [DataRow(PieceType.Rook, "d4", "d1", true)]
        [DataRow(PieceType.Rook, "d4", "a4", true)]
        [DataRow(PieceType.Rook, "d4", "h4", true)]
        [DataRow(PieceType.Rook, "d4", "e5", false)]
        [DataRow(PieceType.Rook, "d4", "a7", false)]
        [DataRow(PieceType.Rook, "d4", "f6", false)]
        [DataRow(PieceType.Rook, "d4", "e6", false)]
        // слон
        [DataRow(PieceType.Bishop, "d4", "a7", true)]
        [DataRow(PieceType.Bishop, "d4", "g1", true)]
        [DataRow(PieceType.Bishop, "d4", "h8", true)]
        [DataRow(PieceType.Bishop, "d4", "a1", true)]
        [DataRow(PieceType.Bishop, "d4", "d5", false)]
        [DataRow(PieceType.Bishop, "d4", "e4", false)]
        [DataRow(PieceType.Bishop, "d4", "e6", false)]
        [DataRow(PieceType.Bishop, "d4", "d8", false)]
        // кінь
        [DataRow(PieceType.Knight, "d4", "b3", true)]
        [DataRow(PieceType.Knight, "d4", "b5", true)]
        [DataRow(PieceType.Knight, "d4", "c2", true)]
        [DataRow(PieceType.Knight, "d4", "c6", true)]
        [DataRow(PieceType.Knight, "d4", "e2", true)]
        [DataRow(PieceType.Knight, "d4", "e6", true)]
        [DataRow(PieceType.Knight, "d4", "f3", true)]
        [DataRow(PieceType.Knight, "d4", "f5", true)]
        [DataRow(PieceType.Knight, "d4", "d5", false)]
        [DataRow(PieceType.Knight, "d4", "d6", false)]
        [DataRow(PieceType.Knight, "d4", "f6", false)]
        [DataRow(PieceType.Knight, "d4", "e5", false)]
        public void MatchesMovePattern_NonPawn_ReturnsExpectedResult(PieceType type, string from, string to, bool expected)
        {
            foreach (PieceColor color in Colors)
            {
                foreach (bool isCapture in new[] { false, true })
                {
                    Assert.AreEqual(expected, Create(type, color).MatchesMovePattern(At(from), At(to), isCapture));
                }
            }
        }

        // ---------- MatchesMovePattern: пішак ----------
        // білі ходять у бік зростання номера горизонталі, чорні у бік спадання

        [TestMethod]
        // білі, без взяття
        [DataRow(PieceColor.White, "e2", "e3", false, true)]
        [DataRow(PieceColor.White, "e2", "e4", false, true)]
        [DataRow(PieceColor.White, "e3", "e4", false, true)]
        [DataRow(PieceColor.White, "e3", "e5", false, false)]   // подвійний хід не зі стартової горизонталі
        [DataRow(PieceColor.White, "e2", "e5", false, false)]
        [DataRow(PieceColor.White, "e4", "e3", false, false)]   // назад
        [DataRow(PieceColor.White, "e2", "f2", false, false)]   // вбік
        [DataRow(PieceColor.White, "e2", "d3", false, false)]   // діагональ без взяття
        // білі, зі взяттям
        [DataRow(PieceColor.White, "e4", "d5", true, true)]
        [DataRow(PieceColor.White, "e4", "f5", true, true)]
        [DataRow(PieceColor.White, "e2", "d3", true, true)]
        [DataRow(PieceColor.White, "e4", "e5", true, false)]    // уперед не б'є
        [DataRow(PieceColor.White, "e4", "d3", true, false)]    // назад по діагоналі
        [DataRow(PieceColor.White, "e4", "c6", true, false)]    // діагональ на дві клітинки
        [DataRow(PieceColor.White, "e2", "e4", true, false)]    // подвійний хід не буває зі взяттям
        // чорні, без взяття
        [DataRow(PieceColor.Black, "e7", "e6", false, true)]
        [DataRow(PieceColor.Black, "e7", "e5", false, true)]
        [DataRow(PieceColor.Black, "e6", "e5", false, true)]
        [DataRow(PieceColor.Black, "e6", "e4", false, false)]
        [DataRow(PieceColor.Black, "e5", "e6", false, false)]   // назад
        // чорні, зі взяттям
        [DataRow(PieceColor.Black, "e5", "d4", true, true)]
        [DataRow(PieceColor.Black, "e5", "f4", true, true)]
        [DataRow(PieceColor.Black, "e5", "d6", true, false)]    // назад по діагоналі
        [DataRow(PieceColor.Black, "e5", "e4", true, false)]    // уперед не б'є
        public void MatchesMovePattern_Pawn_ReturnsExpectedResult(
            PieceColor color, string from, string to, bool isCapture, bool expected)
        {
            Assert.AreEqual(expected, new Pawn(color).MatchesMovePattern(At(from), At(to), isCapture));
        }
    }
}
