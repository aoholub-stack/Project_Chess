using DigitalChess.Enums;
using DigitalChess.Pieces;

namespace DigitalChess.Tests
{
    [TestClass]
    public class ChessPieceTests
    {
        private static ChessPiece Create(PieceType type, PieceColor color)
        {
            switch (type)
            {
                case PieceType.King: return new King(color);
                case PieceType.Queen: return new Queen(color);
                case PieceType.Rook: return new Rook(color);
                case PieceType.Bishop: return new Bishop(color);
                case PieceType.Knight: return new Knight(color);
                case PieceType.Pawn: return new Pawn(color);
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        // ---------- HasMoved / RegisterMove ----------

        [TestMethod]
        [DataRow(PieceType.King)]
        [DataRow(PieceType.Queen)]
        [DataRow(PieceType.Rook)]
        [DataRow(PieceType.Bishop)]
        [DataRow(PieceType.Knight)]
        [DataRow(PieceType.Pawn)]
        public void HasMoved_NewPiece_ReturnsFalse(PieceType type)
        {
            Assert.IsFalse(Create(type, PieceColor.White).HasMoved);
        }

        [TestMethod]
        public void RegisterMove_SetsHasMoved()
        {
            ChessPiece rook = new Rook(PieceColor.White);

            rook.RegisterMove();

            Assert.IsTrue(rook.HasMoved);
        }

        [TestMethod]
        public void RegisterMove_CalledTwice_HasMovedStaysTrue()
        {
            ChessPiece rook = new Rook(PieceColor.Black);

            rook.RegisterMove();
            rook.RegisterMove();

            Assert.IsTrue(rook.HasMoved);
        }

        // ---------- GetNotationPrefix (віртуальний метод) ----------

        [TestMethod]
        [DataRow(PieceType.King, "K")]
        [DataRow(PieceType.Queen, "Q")]
        [DataRow(PieceType.Rook, "R")]
        [DataRow(PieceType.Bishop, "B")]
        [DataRow(PieceType.Knight, "N")]
        [DataRow(PieceType.Pawn, "")]   // пішак перевизначає метод: літери в нотації немає
        public void GetNotationPrefix_ReturnsLetterRegardlessOfColor(PieceType type, string expected)
        {
            Assert.AreEqual(expected, Create(type, PieceColor.White).GetNotationPrefix());
            Assert.AreEqual(expected, Create(type, PieceColor.Black).GetNotationPrefix());
        }

        // ---------- GetDisplayText ----------

        [TestMethod]
        [DataRow(PieceType.King, "K")]
        [DataRow(PieceType.Queen, "Q")]
        [DataRow(PieceType.Rook, "R")]
        [DataRow(PieceType.Bishop, "B")]
        [DataRow(PieceType.Knight, "N")]
        [DataRow(PieceType.Pawn, "P")]
        public void GetDisplayText_WhiteUppercaseBlackLowercase(PieceType type, string letter)
        {
            Assert.AreEqual(letter, Create(type, PieceColor.White).GetDisplayText());
            Assert.AreEqual(letter.ToLower(), Create(type, PieceColor.Black).GetDisplayText());
        }

        // ---------- CompareTo (IComparable<ChessPiece>) ----------

        [TestMethod]
        [DataRow(PieceType.Queen, PieceType.Rook)]
        [DataRow(PieceType.Rook, PieceType.Knight)]
        [DataRow(PieceType.Bishop, PieceType.Pawn)]
        [DataRow(PieceType.King, PieceType.Queen)]
        public void CompareTo_MoreValuablePiece_ReturnsPositive(PieceType greater, PieceType lesser)
        {
            ChessPiece a = Create(greater, PieceColor.White);
            ChessPiece b = Create(lesser, PieceColor.Black);

            Assert.IsTrue(a.CompareTo(b) > 0);
            Assert.IsTrue(b.CompareTo(a) < 0);
        }

        [TestMethod]
        public void CompareTo_EqualValue_ReturnsZero()
        {
            ChessPiece bishop = new Bishop(PieceColor.White);
            ChessPiece knight = new Knight(PieceColor.Black);

            Assert.AreEqual(0, bishop.CompareTo(knight));
        }

        [TestMethod]
        public void CompareTo_Null_ReturnsPositive()
        {
            Assert.IsTrue(new Pawn(PieceColor.White).CompareTo(null) > 0);
        }

        [TestMethod]
        public void Sort_ListOfPieces_OrdersByValueAscending()
        {
            List<ChessPiece> pieces = new List<ChessPiece>
            {
                new Queen(PieceColor.White),
                new Pawn(PieceColor.Black),
                new King(PieceColor.White),
                new Rook(PieceColor.Black),
                new Knight(PieceColor.White)
            };

            pieces.Sort();

            PieceType[] expected =
            {
                PieceType.Pawn, PieceType.Knight, PieceType.Rook, PieceType.Queen, PieceType.King
            };
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], pieces[i].Type);
            }
        }

        // ---------- Clone (ICloneable) ----------

        [TestMethod]
        [DataRow(PieceType.King)]
        [DataRow(PieceType.Queen)]
        [DataRow(PieceType.Rook)]
        [DataRow(PieceType.Bishop)]
        [DataRow(PieceType.Knight)]
        [DataRow(PieceType.Pawn)]
        public void Clone_ReturnsNewObjectOfSameTypeAndColor(PieceType type)
        {
            ChessPiece original = Create(type, PieceColor.Black);

            ChessPiece copy = (ChessPiece)original.Clone();

            Assert.AreNotSame(original, copy);
            Assert.AreEqual(original.GetType(), copy.GetType());
            Assert.AreEqual(original.Color, copy.Color);
            Assert.AreEqual(original.Type, copy.Type);
        }

        [TestMethod]
        public void Clone_CopiesHasMoved()
        {
            ChessPiece original = new Rook(PieceColor.White);
            original.RegisterMove();

            ChessPiece copy = (ChessPiece)original.Clone();

            Assert.IsTrue(copy.HasMoved);
        }

        [TestMethod]
        public void Clone_IsIndependentFromOriginal()
        {
            ChessPiece original = new Rook(PieceColor.White);

            ChessPiece copy = (ChessPiece)original.Clone();
            copy.RegisterMove();

            Assert.IsTrue(copy.HasMoved);
            Assert.IsFalse(original.HasMoved);
        }

        // ---------- Поліморфізм ----------

        [TestMethod]
        public void Polymorphism_BaseClassVariable_CallsOverriddenMembers()
        {
            ChessPiece knight = new Knight(PieceColor.White);
            ChessPiece rook = new Rook(PieceColor.White);

            Assert.IsTrue(knight.CanJump);       // перевизначена віртуальна властивість
            Assert.IsFalse(rook.CanJump);        // типова реалізація базового класу
        }

        [TestMethod]
        public void Polymorphism_InterfaceVariable_CallsRuntimeTypeImplementation()
        {
            IPiece[] pieces =
            {
                new Pawn(PieceColor.White),
                new Knight(PieceColor.White),
                new Rook(PieceColor.White)
            };
            string[] expectedPrefixes = { "", "N", "R" };

            for (int i = 0; i < pieces.Length; i++)
            {
                Assert.AreEqual(expectedPrefixes[i], pieces[i].GetNotationPrefix());
            }
        }
    }
}
