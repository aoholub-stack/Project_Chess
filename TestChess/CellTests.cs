using System;
using System.Collections.Generic;
using System.Text;
using ProjectA_DigitalChess.Enums;
using ProjectA_DigitalChess.Pieces;

namespace ProjectA_DigitalChess.Tests
{
    [TestClass]
    public class CellTests
    {
        // ---------- Конструктор ----------

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(3, 4)]
        [DataRow(7, 7)]
        public void Constructor_SetsRowAndColumn(int row, int column)
        {
            Cell cell = new Cell(row, column);

            Assert.AreEqual(row, cell.Row);
            Assert.AreEqual(column, cell.Column);
        }

        [TestMethod]
        public void Constructor_CreatesEmptyCell()
        {
            Cell cell = new Cell(0, 0);

            Assert.IsNull(cell.Piece);
            Assert.IsTrue(cell.IsEmpty);
        }

        // ---------- Piece ----------

        [TestMethod]
        public void Piece_AfterAssignment_ReturnsAssignedPiece()
        {
            Cell cell = new Cell(0, 4);
            IPiece king = new King(PieceColor.White);

            cell.Piece = king;

            Assert.AreSame(king, cell.Piece);
        }

        [TestMethod]
        public void Piece_AssignedNull_CellHasNoPiece()
        {
            Cell cell = new Cell(0, 4);
            cell.Piece = new King(PieceColor.White);

            cell.Piece = null;

            Assert.IsNull(cell.Piece);
        }

        // ---------- IsEmpty ----------

        [TestMethod]
        public void IsEmpty_NewCell_ReturnsTrue()
        {
            Cell cell = new Cell(2, 2);

            Assert.IsTrue(cell.IsEmpty);
        }

        [TestMethod]
        public void IsEmpty_CellWithPiece_ReturnsFalse()
        {
            Cell cell = new Cell(2, 2);
            cell.Piece = new King(PieceColor.Black);

            Assert.IsFalse(cell.IsEmpty);
        }

        [TestMethod]
        public void IsEmpty_AfterPieceRemoved_ReturnsTrue()
        {
            Cell cell = new Cell(2, 2);
            cell.Piece = new King(PieceColor.Black);

            cell.Piece = null;

            Assert.IsTrue(cell.IsEmpty);
        }

        // ---------- GetNotation ----------

        [TestMethod]
        [DataRow(0, 0, "a1")]
        [DataRow(1, 4, "e2")]
        [DataRow(6, 3, "d7")]
        [DataRow(7, 7, "h8")]
        public void GetNotation_ReturnsChessNotation(int row, int column, string expected)
        {
            Cell cell = new Cell(row, column);

            Assert.AreEqual(expected, cell.GetNotation());
        }
    }
}
