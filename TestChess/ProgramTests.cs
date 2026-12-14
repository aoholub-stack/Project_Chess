using DigitalChess.Enums;

namespace DigitalChess.Tests
{
    [DoNotParallelize]
    [TestClass]
    public class ProgramTests
    {
        private static LogicChess CreateStartedGame()
        {
            LogicChess game = new LogicChess(
                new Player("Alice", PieceColor.White),
                new Player("Bob", PieceColor.Black));
            game.StartGame();
            return game;
        }

        private static void Play(LogicChess game, params string[] moves)
        {
            foreach (string move in moves)
            {
                Assert.IsTrue(game.TryMakeMove(move.Substring(0, 2), move.Substring(2, 2)),
                    $"Move {move} must be legal");
            }
        }

        [TestInitialize]
        public void ClearNotifications()
        {
            Program.TakeNotificationsText();
        }

        // ---------- TryParseMove ----------

        [TestMethod]
        [DataRow("e2e4", "e2", "e4", PieceType.Queen)]
        [DataRow("E2E4", "e2", "e4", PieceType.Queen)]      // великі літери приводяться до малих
        [DataRow("a7b8n", "a7", "b8", PieceType.Knight)]
        [DataRow("a7b8R", "a7", "b8", PieceType.Rook)]
        [DataRow("h2h1b", "h2", "h1", PieceType.Bishop)]
        [DataRow("a7a8q", "a7", "a8", PieceType.Queen)]
        public void TryParseMove_ValidInput_ReturnsSquaresAndPiece(
            string input, string from, string to, PieceType promoteTo)
        {
            Assert.IsTrue(Program.TryParseMove(input, out string actualFrom, out string actualTo,
                                               out PieceType actualPromoteTo));

            Assert.AreEqual(from, actualFrom);
            Assert.AreEqual(to, actualTo);
            Assert.AreEqual(promoteTo, actualPromoteTo);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("e2")]
        [DataRow("e2e")]
        [DataRow("e2e4n5")]
        [DataRow("a7b8x")]      // невідома літера фігури
        public void TryParseMove_InvalidInput_ReturnsFalse(string input)
        {
            Assert.IsFalse(Program.TryParseMove(input, out _, out _, out _));
        }

        // ---------- IsOptionAvailable ----------
        // 1 - нова партія, 2 - хід, 3 - фігури гравця, 4 - довідник, 5 - нічия, 0 - вихід

        [TestMethod]
        [DataRow(1, true)]
        [DataRow(0, true)]
        [DataRow(2, false)]
        [DataRow(3, false)]
        [DataRow(4, false)]
        [DataRow(5, false)]
        [DataRow(9, false)]
        public void IsOptionAvailable_NoGame_OnlyNewGameAndExit(int option, bool expected)
        {
            Assert.AreEqual(expected, Program.IsOptionAvailable(null, option));
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(0)]
        public void IsOptionAvailable_GameInProgress_AllOptionsAvailable(int option)
        {
            Assert.IsTrue(Program.IsOptionAvailable(CreateStartedGame(), option));
        }

        [TestMethod]
        [DataRow(1, true)]
        [DataRow(3, true)]
        [DataRow(4, true)]
        [DataRow(0, true)]
        [DataRow(2, false)]     // ходи після кінця партії неможливі
        [DataRow(5, false)]     // нічию після кінця партії оголошувати нікому
        public void IsOptionAvailable_GameOver_MoveAndDrawAreHidden(int option, bool expected)
        {
            LogicChess game = CreateStartedGame();
            Play(game, "f2f3", "e7e5", "g2g4", "d8h4");   // мат

            Assert.AreEqual(expected, Program.IsOptionAvailable(game, option));
        }

        // ---------- BuildMenuText ----------

        [TestMethod]
        public void BuildMenuText_NoGame_ShowsOnlyStartAndExit()
        {
            string text = Program.BuildMenuText(null);

            StringAssert.Contains(text, "Start game");
            StringAssert.Contains(text, "Exit");
            Assert.IsFalse(text.Contains("Make move"));
            Assert.IsFalse(text.Contains("Declare draw"));
        }

        [TestMethod]
        public void BuildMenuText_GameInProgress_ShowsAllOptions()
        {
            string text = Program.BuildMenuText(CreateStartedGame());

            StringAssert.Contains(text, "Restart game");
            StringAssert.Contains(text, "Make move");
            StringAssert.Contains(text, "Show pieces of a player");
            StringAssert.Contains(text, "Pieces reference");
            StringAssert.Contains(text, "Declare draw");
            StringAssert.Contains(text, "Exit");
        }

        [TestMethod]
        public void BuildMenuText_GameOver_HidesMoveAndDraw()
        {
            LogicChess game = CreateStartedGame();
            Play(game, "f2f3", "e7e5", "g2g4", "d8h4");

            string text = Program.BuildMenuText(game);

            Assert.IsFalse(text.Contains("Make move"));
            Assert.IsFalse(text.Contains("Declare draw"));
            StringAssert.Contains(text, "Pieces reference");
        }

        // ---------- BuildBoardText ----------

        [TestMethod]
        public void BuildBoardText_InitialPosition_ShowsStandardSetup()
        {
            string expected =
                "8 r n b q k b n r \n" +
                "7 p p p p p p p p \n" +
                "6 . . . . . . . . \n" +
                "5 . . . . . . . . \n" +
                "4 . . . . . . . . \n" +
                "3 . . . . . . . . \n" +
                "2 P P P P P P P P \n" +
                "1 R N B Q K B N R \n" +
                "  a b c d e f g h\n";

            Assert.AreEqual(expected, Program.BuildBoardText(CreateStartedGame().Board));
        }

        [TestMethod]
        public void BuildBoardText_AfterMove_ShowsPieceOnNewCell()
        {
            LogicChess game = CreateStartedGame();
            Play(game, "e2e4");

            string text = Program.BuildBoardText(game.Board);

            StringAssert.Contains(text, "4 . . . . P . . . \n");
            StringAssert.Contains(text, "2 P P P P . P P P \n");
        }

        // ---------- BuildGameScreenText ----------

        [TestMethod]
        public void BuildGameScreenText_ContainsBoardAndState()
        {
            LogicChess game = CreateStartedGame();

            string text = Program.BuildGameScreenText(game);

            StringAssert.StartsWith(text, Program.BuildBoardText(game.Board));
            StringAssert.Contains(text, "Current player: Alice");
            StringAssert.Contains(text, "Status: InProgress");
        }

        // ---------- BuildPlayerPiecesText ----------

        [TestMethod]
        [DataRow(PieceColor.White, "K")]
        [DataRow(PieceColor.Black, "k")]
        public void BuildPlayerPiecesText_InitialPosition_ShowsKingFirstAndFullMaterial(
            PieceColor color, string kingLetter)
        {
            string text = Program.BuildPlayerPiecesText(CreateStartedGame().Board, color);

            StringAssert.StartsWith(text, $"{color} pieces by value (highest first):\n{kingLetter} - King, value 100\n");
            StringAssert.Contains(text, "Total: 16 piece(s), material without king: 39");
        }

        [TestMethod]
        public void BuildPlayerPiecesText_AfterCapture_OpponentLosesMaterial()
        {
            LogicChess game = CreateStartedGame();
            Play(game, "e2e4", "d7d5", "e4d5");   // білий пішак зняв чорного пішака

            string black = Program.BuildPlayerPiecesText(game.Board, PieceColor.Black);
            string white = Program.BuildPlayerPiecesText(game.Board, PieceColor.White);

            StringAssert.Contains(black, "Total: 15 piece(s), material without king: 38");
            StringAssert.Contains(white, "Total: 16 piece(s), material without king: 39");
        }

        // ---------- BuildPieceGuideText ----------

        [TestMethod]
        public void BuildPieceGuideText_ShowsEveryPieceWithItsProperties()
        {
            string text = Program.BuildPieceGuideText();

            StringAssert.Contains(text, "K\tKing\t100\tFalse\tK\n");
            StringAssert.Contains(text, "Q\tQueen\t9\tFalse\tQ\n");
            StringAssert.Contains(text, "N\tKnight\t3\tTrue\tN\n");   // лише кінь перестрибує
            StringAssert.Contains(text, "P\tPawn\t1\tFalse\t-\n");    // у пішака немає літери в нотації
        }

        // ---------- Події партії та черга повідомлень ----------

        [TestMethod]
        public void Notifications_AfterMove_ContainMoveText()
        {
            LogicChess game = CreateStartedGame();
            Program.SubscribeToGame(game);

            Play(game, "e2e4");

            StringAssert.Contains(Program.TakeNotificationsText(), "Move made: e2-e4");
            Program.UnsubscribeFromGame(game);
        }

        [TestMethod]
        public void Notifications_AfterCapture_ContainCapturedPiece()
        {
            LogicChess game = CreateStartedGame();
            Program.SubscribeToGame(game);

            Play(game, "e2e4", "d7d5", "e4d5");

            string text = Program.TakeNotificationsText();
            StringAssert.Contains(text, "Captured: Black Pawn");
            StringAssert.Contains(text, "Move made: e4xd5");
            Program.UnsubscribeFromGame(game);
        }

        [TestMethod]
        public void Notifications_StatusUnchanged_HaveNoStatusLine()
        {
            LogicChess game = CreateStartedGame();
            Program.SubscribeToGame(game);

            Play(game, "e2e4");

            Assert.IsFalse(Program.TakeNotificationsText().Contains("Status changed"));
            Program.UnsubscribeFromGame(game);
        }

        [TestMethod]
        public void Notifications_Checkmate_ContainStatusChange()
        {
            LogicChess game = CreateStartedGame();
            Program.SubscribeToGame(game);

            Play(game, "f2f3", "e7e5", "g2g4", "d8h4");

            StringAssert.Contains(Program.TakeNotificationsText(), "Status changed: InProgress -> Checkmate");
            Program.UnsubscribeFromGame(game);
        }

        [TestMethod]
        public void TakeNotificationsText_SecondCall_ReturnsEmptyString()
        {
            LogicChess game = CreateStartedGame();
            Program.SubscribeToGame(game);
            Play(game, "e2e4");

            Program.TakeNotificationsText();

            Assert.AreEqual(string.Empty, Program.TakeNotificationsText());
            Program.UnsubscribeFromGame(game);
        }

        [TestMethod]
        public void UnsubscribeFromGame_AfterUnsubscribe_NoNotifications()
        {
            LogicChess game = CreateStartedGame();
            Program.SubscribeToGame(game);
            Program.UnsubscribeFromGame(game);

            Play(game, "e2e4");

            Assert.AreEqual(string.Empty, Program.TakeNotificationsText());
        }
    }
}