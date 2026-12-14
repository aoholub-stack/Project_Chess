using Microsoft.VisualStudio.TestTools.UnitTesting;
using DigitalChess.Enums;

namespace DigitalChess.Tests
{
    [DoNotParallelize]
    [TestClass]
    public class BoardTests
    {
        private Board board = null!;

        [TestInitialize]
        public void Setup()
        {
            board = new Board();
        }
        [TestCleanup]
        public void Cleanup()
        {
            board = null!;
        }

        private Cell At(string notation) => board.GetCellByNotation(notation);

        // ---------- Початкова розстановка (конструктор) ----------

        [TestMethod]
        public void Constructor_CreatesAllSixtyFourCells()
        {
            for (int row = 0; row < Board.Size; row++)
            {
                for (int column = 0; column < Board.Size; column++)
                {
                    Cell cell = board.GetCellAt(row, column);
                    Assert.IsNotNull(cell);
                    Assert.AreEqual(row, cell.Row);
                    Assert.AreEqual(column, cell.Column);
                }
            }
        }

        [TestMethod]
        public void Constructor_PlacesBackRanksInCorrectOrder()
        {
            PieceType[] order =
            {
                PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
                PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook
            };

            for (int column = 0; column < Board.Size; column++)
            {
                IPiece? white = board.GetCellAt(0, column).Piece;
                IPiece? black = board.GetCellAt(7, column).Piece;

                Assert.IsNotNull(white);
                Assert.IsNotNull(black);
                Assert.AreEqual(order[column], white.Type);
                Assert.AreEqual(PieceColor.White, white.Color);
                Assert.AreEqual(order[column], black.Type);
                Assert.AreEqual(PieceColor.Black, black.Color);
            }
        }

        [TestMethod]
        [DataRow(1, PieceColor.White)]
        [DataRow(6, PieceColor.Black)]
        public void Constructor_FillsPawnRankWithPawnsOfOneColor(int row, PieceColor color)
        {
            for (int column = 0; column < Board.Size; column++)
            {
                IPiece? piece = board.GetCellAt(row, column).Piece;

                Assert.IsNotNull(piece);
                Assert.AreEqual(PieceType.Pawn, piece.Type);
                Assert.AreEqual(color, piece.Color);
            }
        }

        [TestMethod]
        public void Constructor_LeavesMiddleRanksEmpty()
        {
            for (int row = 2; row <= 5; row++)
            {
                for (int column = 0; column < Board.Size; column++)
                {
                    Assert.IsTrue(board.GetCellAt(row, column).IsEmpty);
                }
            }
        }

        [TestMethod]
        [DataRow(PieceColor.White)]
        [DataRow(PieceColor.Black)]
        public void Constructor_PlacesSixteenPiecesPerColor(PieceColor color)
        {
            Assert.AreEqual(16, board.GetCellsWithPieces(color).Count);
        }

        // ---------- GetCellAt ----------

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(3, 4)]
        [DataRow(7, 7)]
        public void GetCellAt_ValidCoordinates_ReturnsCellWithSameCoordinates(int row, int column)
        {
            Cell cell = board.GetCellAt(row, column);

            Assert.AreEqual(row, cell.Row);
            Assert.AreEqual(column, cell.Column);
        }

        [TestMethod]
        [DataRow(-1, 0)]
        [DataRow(0, -1)]
        [DataRow(8, 0)]
        [DataRow(0, 8)]
        public void GetCellAt_CoordinatesOutOfRange_ThrowsArgumentOutOfRangeException(int row, int column)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => board.GetCellAt(row, column));
        }

        // ---------- GetCellByNotation ----------

        [TestMethod]
        [DataRow("a1", 0, 0)]
        [DataRow("e2", 1, 4)]
        [DataRow("d7", 6, 3)]
        [DataRow("h8", 7, 7)]
        public void GetCellByNotation_ValidNotation_ReturnsMatchingCell(string notation, int row, int column)
        {
            Cell cell = board.GetCellByNotation(notation);

            Assert.AreEqual(row, cell.Row);
            Assert.AreEqual(column, cell.Column);
        }

        [TestMethod]
        [DataRow("i1")]
        [DataRow("a9")]
        [DataRow("a0")]
        [DataRow("e")]
        [DataRow("e22")]
        [DataRow("")]
        public void GetCellByNotation_InvalidNotation_ThrowsArgumentException(string notation)
        {
            Assert.ThrowsExactly<ArgumentException>(() => board.GetCellByNotation(notation));
        }

        // ---------- IsPathClear ----------

        [TestMethod]
        [DataRow("a3", "a6")]   // вертикаль через порожні клітинки
        [DataRow("a3", "d6")]   // діагональ через порожні клітинки
        [DataRow("e2", "e3")]   // сусідні клітинки, між ними нічого немає
        [DataRow("a3", "a7")]   // зайнята кінцева клітинка не заважає
        public void IsPathClear_NoPiecesBetween_ReturnsTrue(string from, string to)
        {
            Assert.IsTrue(board.IsPathClear(At(from), At(to)));
        }

        [TestMethod]
        [DataRow("a1", "a4")]   // a2 зайнята пішаком
        [DataRow("a1", "d1")]   // b1 і c1 зайняті
        [DataRow("c1", "f4")]   // d2 зайнята пішаком
        [DataRow("a8", "a5")]   // a7 зайнята пішаком
        public void IsPathClear_PieceBetween_ReturnsFalse(string from, string to)
        {
            Assert.IsFalse(board.IsPathClear(At(from), At(to)));
        }

        [TestMethod]
        [DataRow("a6", "a3")]   // вертикаль у зворотному напрямку
        [DataRow("d6", "a3")]   // діагональ у зворотному напрямку
        [DataRow("h4", "e4")]   // горизонталь у зворотному напрямку
        public void IsPathClear_ReverseDirectionNoPiecesBetween_ReturnsTrue(string from, string to)
        {
            Assert.IsTrue(board.IsPathClear(At(from), At(to)));
        }

        [TestMethod]
        [DataRow("a4", "a1")]   // a2 зайнята пішаком
        [DataRow("f4", "c1")]   // d2 зайнята пішаком
        [DataRow("d1", "a1")]   // b1 і c1 зайняті
        public void IsPathClear_ReverseDirectionPieceBetween_ReturnsFalse(string from, string to)
        {
            Assert.IsFalse(board.IsPathClear(At(from), At(to)));
        }

        [TestMethod]
        public void IsPathClear_SameCell_ReturnsTrue()
        {
            Assert.IsTrue(board.IsPathClear(At("e4"), At("e4")));   // між клітинками нічого немає
        }

        // ---------- TransferPiece ----------

        [TestMethod]
        public void TransferPiece_ToEmptyCell_MovesPiece()
        {
            Cell from = At("e2");
            Cell to = At("e4");
            IPiece? pawn = from.Piece;

            board.TransferPiece(from, to);

            Assert.IsTrue(from.IsEmpty);
            Assert.AreSame(pawn, to.Piece);
        }

        [TestMethod]
        public void TransferPiece_ToOccupiedCell_ThrowsInvalidOperationException()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => board.TransferPiece(At("e2"), At("e7")));
        }

        [TestMethod]
        public void TransferPiece_FromEmptyCell_ThrowsInvalidOperationException()
        {
            Cell empty = At("e4");
            Cell target = At("e5");

            Assert.ThrowsExactly<InvalidOperationException>(() => board.TransferPiece(empty, target));
        }

        // ---------- FindKing ----------

        [TestMethod]
        [DataRow(PieceColor.White, 0, 4)]
        [DataRow(PieceColor.Black, 7, 4)]
        public void FindKing_InitialPosition_ReturnsKingCell(PieceColor color, int row, int column)
        {
            Cell cell = board.FindKing(color);

            Assert.AreEqual(row, cell.Row);
            Assert.AreEqual(column, cell.Column);
        }

        [TestMethod]
        public void FindKing_AfterKingMoved_ReturnsNewCell()
        {
            Cell target = At("e3");

            board.TransferPiece(At("e1"), target);

            Assert.AreSame(target, board.FindKing(PieceColor.White));
        }

        [TestMethod]
        public void FindKing_KingIsCaptured_ThrowsInvalidOperationException()
        {
            At("e8").Piece = null;                        // чорного короля знято

            Assert.ThrowsExactly<InvalidOperationException>(() => board.FindKing(PieceColor.Black));
        }

        // ---------- GetCellsWithPieces ----------

        [TestMethod]
        [DataRow(PieceColor.White)]
        [DataRow(PieceColor.Black)]
        public void GetCellsWithPieces_ReturnsOnlyCellsWithPiecesOfRequestedColor(PieceColor color)
        {
            List<Cell> cells = board.GetCellsWithPieces(color);

            Assert.AreNotEqual(0, cells.Count);
            foreach (Cell cell in cells)
            {
                Assert.IsNotNull(cell.Piece);
                Assert.AreEqual(color, cell.Piece.Color);
            }
        }

        [TestMethod]
        public void GetCellsWithPieces_AfterCapture_OpponentLosesOnePiece()
        {
            Cell target = At("e7");
            target.Piece = null;                          // ворожу фігуру знято
            board.TransferPiece(At("e2"), target);

            Assert.AreEqual(16, board.GetCellsWithPieces(PieceColor.White).Count);
            Assert.AreEqual(15, board.GetCellsWithPieces(PieceColor.Black).Count);
        }

        [TestMethod]
        [DataRow("a1", "b3")]   // хід коня, не лінія
        [DataRow("a1", "c2")]
        public void IsPathClear_CellsNotOnOneLine_ThrowsArgumentException(string from, string to)
        {
            Assert.ThrowsExactly<ArgumentException>(() => board.IsPathClear(At(from), At(to)));
        }

        [TestMethod]
        public void GetCellByNotation_UppercaseLetter_ThrowsArgumentException()
        {
            Assert.ThrowsExactly<ArgumentException>(() => board.GetCellByNotation("E2"));
        }

        // ---------- Обхід (IEnumerable<Cell>) ----------

        [TestMethod]
        public void Enumeration_ReturnsSixtyFourCells()
        {
            int count = 0;
            foreach (Cell cell in board)
            {
                count++;
            }

            Assert.AreEqual(Board.Size * Board.Size, count);
        }

        [TestMethod]
        public void Enumeration_GoesRowByRowFromA1ToH8()
        {
            List<string> notations = new List<string>();
            foreach (Cell cell in board)
            {
                notations.Add(cell.GetNotation());
            }

            Assert.AreEqual("a1", notations[0]);
            Assert.AreEqual("b1", notations[1]);
            Assert.AreEqual("a2", notations[8]);
            Assert.AreEqual("h8", notations[63]);
        }

        [TestMethod]
        public void Enumeration_ReturnsTheBoardsOwnCells()
        {
            int index = 0;
            foreach (Cell cell in board)
            {
                Assert.AreSame(board.GetCellAt(index / Board.Size, index % Board.Size), cell);
                index++;
            }
        }

        [TestMethod]
        public void Enumeration_ThroughNonGenericInterface_ReturnsSixtyFourCells()
        {
            System.Collections.IEnumerable cells = board;

            int count = 0;
            foreach (object item in cells)
            {
                Assert.IsInstanceOfType<Cell>(item);
                count++;
            }

            Assert.AreEqual(64, count);
        }

        // ---------- GetCells (Predicate<Cell>) ----------

        [TestMethod]
        public void GetCells_PredicateByPieceType_ReturnsAllMatchingCells()
        {
            List<Cell> knights = board.GetCells(cell => cell.Piece?.Type == PieceType.Knight);

            Assert.AreEqual(4, knights.Count);
        }

        [TestMethod]
        public void GetCells_PredicateForEmptyCells_ReturnsThirtyTwoCells()
        {
            Assert.AreEqual(32, board.GetCells(cell => cell.IsEmpty).Count);
        }

        [TestMethod]
        public void GetCells_PredicateAlwaysFalse_ReturnsEmptyList()
        {
            Assert.AreEqual(0, board.GetCells(cell => false).Count);
        }

        [TestMethod]
        public void GetCells_NullPredicate_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => board.GetCells(null!));
        }
    }
}
