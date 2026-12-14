using DigitalChess.Enums;
using DigitalChess.Pieces;

namespace DigitalChess.Tests
{
    [TestClass]
    public class MoveTests
    {
        private static Cell At(string notation) => new Cell(notation[1] - '1', notation[0] - 'a');

        // ---------- Конструктор ----------

        [TestMethod]
        public void Constructor_SetsAllProperties()
        {
            Cell from = At("e2");
            Cell to = At("e4");
            IPiece pawn = new Pawn(PieceColor.White);

            Move move = new Move(from, to, pawn, null, MoveKind.Normal);

            Assert.AreSame(from, move.From);
            Assert.AreSame(to, move.To);
            Assert.AreSame(pawn, move.Piece);
            Assert.IsNull(move.Captured);
            Assert.AreEqual(MoveKind.Normal, move.Kind);
            Assert.IsNull(move.PromoteTo);
        }

        [TestMethod]
        public void Constructor_PromotionWithoutNewPiece_ThrowsArgumentException()
        {
            IPiece pawn = new Pawn(PieceColor.White);

            Assert.ThrowsExactly<ArgumentException>(
                () => new Move(At("a7"), At("a8"), pawn, null, MoveKind.Promotion));
        }

        [TestMethod]
        public void Constructor_PromotionStoresChosenPiece()
        {
            IPiece pawn = new Pawn(PieceColor.White);

            Move move = new Move(At("a7"), At("a8"), pawn, null, MoveKind.Promotion, PieceType.Rook);

            Assert.AreEqual(PieceType.Rook, move.PromoteTo);
            Assert.AreSame(pawn, move.Piece);
        }

        // ---------- IsCapture ----------

        [TestMethod]
        public void IsCapture_WithoutCapturedPiece_ReturnsFalse()
        {
            Move move = new Move(At("e2"), At("e4"), new Pawn(PieceColor.White), null, MoveKind.Normal);

            Assert.IsFalse(move.IsCapture);
        }

        [TestMethod]
        public void IsCapture_WithCapturedPiece_ReturnsTrue()
        {
            IPiece victim = new Pawn(PieceColor.Black);

            Move move = new Move(At("e4"), At("d5"), new Pawn(PieceColor.White), victim, MoveKind.Normal);

            Assert.IsTrue(move.IsCapture);
            Assert.AreSame(victim, move.Captured);
        }

        // ---------- GetDisplayText ----------

        [TestMethod]
        public void GetDisplayText_PawnMove_HasNoPieceLetter()
        {
            Move move = new Move(At("e2"), At("e4"), new Pawn(PieceColor.White), null, MoveKind.Normal);

            Assert.AreEqual("e2-e4", move.GetDisplayText());
        }

        [TestMethod]
        public void GetDisplayText_KnightMove_StartsWithLetter()
        {
            Move move = new Move(At("g1"), At("f3"), new Knight(PieceColor.White), null, MoveKind.Normal);

            Assert.AreEqual("Ng1-f3", move.GetDisplayText());
        }

        [TestMethod]
        public void GetDisplayText_PawnCapture_UsesCaptureSeparator()
        {
            Move move = new Move(At("e4"), At("d5"), new Pawn(PieceColor.White),
                                 new Pawn(PieceColor.Black), MoveKind.Normal);

            Assert.AreEqual("e4xd5", move.GetDisplayText());
        }

        [TestMethod]
        public void GetDisplayText_PieceCapture_ContainsLetterAndCaptureSeparator()
        {
            Move move = new Move(At("f1"), At("b5"), new Bishop(PieceColor.White),
                                 new Pawn(PieceColor.Black), MoveKind.Normal);

            Assert.AreEqual("Bf1xb5", move.GetDisplayText());
        }

        [TestMethod]
        public void GetDisplayText_EnPassant_IsWrittenAsCapture()
        {
            Move move = new Move(At("e5"), At("d6"), new Pawn(PieceColor.White),
                                 new Pawn(PieceColor.Black), MoveKind.EnPassant);

            Assert.AreEqual("e5xd6", move.GetDisplayText());
        }

        [TestMethod]
        [DataRow("e1", "g1", PieceColor.White, "O-O")]
        [DataRow("e1", "c1", PieceColor.White, "O-O-O")]
        [DataRow("e8", "g8", PieceColor.Black, "O-O")]
        [DataRow("e8", "c8", PieceColor.Black, "O-O-O")]
        public void GetDisplayText_Castling_ReturnsCastlingNotation(
            string from, string to, PieceColor color, string expected)
        {
            Move move = new Move(At(from), At(to), new King(color), null, MoveKind.Castling);

            Assert.AreEqual(expected, move.GetDisplayText());
        }

        [TestMethod]
        [DataRow(PieceType.Queen, "a7-a8=Q")]
        [DataRow(PieceType.Rook, "a7-a8=R")]
        [DataRow(PieceType.Bishop, "a7-a8=B")]
        [DataRow(PieceType.Knight, "a7-a8=N")]
        public void GetDisplayText_Promotion_ContainsChosenPieceLetter(PieceType chosen, string expected)
        {
            Move move = new Move(At("a7"), At("a8"), new Pawn(PieceColor.White), null,
                                 MoveKind.Promotion, chosen);

            Assert.AreEqual(expected, move.GetDisplayText());
        }

        [TestMethod]
        public void GetDisplayText_PromotionWithCapture_ContainsCaptureAndLetter()
        {
            Move move = new Move(At("a7"), At("b8"), new Pawn(PieceColor.White),
                                 new Knight(PieceColor.Black), MoveKind.Promotion, PieceType.Queen);

            Assert.AreEqual("a7xb8=Q", move.GetDisplayText());
        }

        // ---------- Поліморфізм через IPrintable ----------

        [TestMethod]
        public void IPrintable_DifferentImplementations_ReturnOwnText()
        {
            Player white = new Player("Alice", PieceColor.White);
            Player black = new Player("Bob", PieceColor.Black);

            IPrintable[] items =
            {
                new Rook(PieceColor.Black),
                new Move(At("e2"), At("e4"), new Pawn(PieceColor.White), null, MoveKind.Normal),
                new LogicChess(white, black)
            };

            Assert.AreEqual("r", items[0].GetDisplayText());
            Assert.AreEqual("e2-e4", items[1].GetDisplayText());
            StringAssert.Contains(items[2].GetDisplayText(), "Alice");
        }
    }
}