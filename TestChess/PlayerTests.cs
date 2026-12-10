using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using ProjectA_DigitalChess.Enums;
using ProjectA_DigitalChess.Pieces;

namespace ProjectA_DigitalChess.Tests
{

    [TestClass]
    public class PlayerTests
    {
        private static IPiece[] CreateAllPieces(PieceColor color) => new IPiece[]
        {
                new King(color), new Queen(color), new Rook(color),
                new Bishop(color), new Knight(color), new Pawn(color)
        };

        // ---------- Конструктор ----------

        [TestMethod]
        [DataRow("Anna", PieceColor.White)]
        [DataRow("Bob", PieceColor.Black)]
        public void Constructor_SetsNameAndColor(string name, PieceColor color)
        {
            Player player = new Player(name, color);

            Assert.AreEqual(name, player.Name);
            Assert.AreEqual(color, player.Color);
        }

        // ---------- CanControl ----------

        [TestMethod]
        [DataRow(PieceColor.White)]
        [DataRow(PieceColor.Black)]
        public void CanControl_PiecesOfOwnColor_ReturnsTrue(PieceColor color)
        {
            Player player = new Player("Player", color);

            foreach (IPiece piece in CreateAllPieces(color))
            {
                Assert.IsTrue(player.CanControlPiece(piece));
            }
        }

        [TestMethod]
        [DataRow(PieceColor.White, PieceColor.Black)]
        [DataRow(PieceColor.Black, PieceColor.White)]
        public void CanControl_PiecesOfOpponentColor_ReturnsFalse(PieceColor playerColor, PieceColor pieceColor)
        {
            Player player = new Player("Player", playerColor);

            foreach (IPiece piece in CreateAllPieces(pieceColor))
            {
                Assert.IsFalse(player.CanControlPiece(piece));
            }
        }
    }
}
