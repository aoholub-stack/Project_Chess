using DigitalChess.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalChess.Tests
{
    [TestClass]
    public class LogicChessTests
    {
        private Player white = null!;
        private Player black = null!;
        private LogicChess game = null!;

        [TestInitialize]
        public void Setup()
        {
            white = new Player("Alice", PieceColor.White);
            black = new Player("Bob", PieceColor.Black);
            game = new LogicChess(white, black);
            game.StartGame();
        }

        private Cell At(string notation) => game.Board.GetCellByNotation(notation);

        // "e2e4" означає хід з e2 на e4; усі ходи в послідовності мають бути допустимими
        private void Play(params string[] moves)
        {
            foreach (string move in moves)
            {
                Assert.IsTrue(game.TryMakeMove(move.Substring(0, 2), move.Substring(2, 2)),
                    $"Хід {move} має бути допустимим");
            }
        }

        // ---------- Створення й початок партії ----------

        [TestMethod]
        public void Constructor_InitialState_GameNotStarted()
        {
            LogicChess newGame = new LogicChess(white, black);

            Assert.IsNotNull(newGame.Board);
            Assert.AreEqual(GameStatus.NotStarted, newGame.Status);
            Assert.AreSame(white, newGame.CurrentPlayer);
            Assert.IsFalse(newGame.IsGameOver);
        }

        [TestMethod]
        public void StartGame_SetsStatusInProgressAndWhiteMovesFirst()
        {
            LogicChess newGame = new LogicChess(white, black);

            newGame.StartGame();

            Assert.AreEqual(GameStatus.InProgress, newGame.Status);
            Assert.AreSame(white, newGame.CurrentPlayer);
            Assert.IsFalse(newGame.IsGameOver);
        }

        [TestMethod]
        public void TryMakeMove_BeforeGameStarted_ReturnsFalse()
        {
            LogicChess newGame = new LogicChess(white, black);

            Assert.IsFalse(newGame.TryMakeMove("e2", "e4"));
            Assert.IsTrue(newGame.Board.GetCellByNotation("e4").IsEmpty);
        }

        // ---------- Звичайні ходи ----------

        [TestMethod]
        [DataRow("e2", "e3")]
        [DataRow("e2", "e4")]
        [DataRow("b1", "c3")]   // кінь перестрибує пішаків
        [DataRow("g1", "f3")]
        public void TryMakeMove_LegalFirstMove_ReturnsTrueAndMovesPiece(string from, string to)
        {
            IPiece? piece = At(from).Piece;

            Assert.IsTrue(game.TryMakeMove(from, to));

            Assert.IsTrue(At(from).IsEmpty);
            Assert.AreSame(piece, At(to).Piece);
        }

        [TestMethod]
        public void TryMakeMove_AfterLegalMove_PassesTurnAndKeepsGameInProgress()
        {
            Play("e2e4");

            Assert.AreSame(black, game.CurrentPlayer);
            Assert.AreEqual(GameStatus.InProgress, game.Status);

            Play("e7e5");

            Assert.AreSame(white, game.CurrentPlayer);
        }

        [TestMethod]
        [DataRow("e7", "e5")]   // чужа фігура (черга білих)
        [DataRow("e4", "e5")]   // порожня початкова клітинка
        [DataRow("e2", "e5")]   // пішак не ходить на три клітинки
        [DataRow("e2", "d3")]   // пішак не ходить по діагоналі без взяття
        [DataRow("a1", "a3")]   // тура: шлях перекритий пішаком
        [DataRow("a1", "a2")]   // тура: кінцева клітинка зайнята власною фігурою
        [DataRow("c1", "e3")]   // слон: шлях перекритий пішаком
        [DataRow("b1", "b3")]   // кінь так не ходить
        [DataRow("d1", "d4")]   // ферзь: шлях перекритий
        [DataRow("e1", "e2")]   // король: кінцева клітинка зайнята власною фігурою
        public void TryMakeMove_IllegalMove_ReturnsFalseAndKeepsPosition(string from, string to)
        {
            IPiece? movedPiece = At(from).Piece;
            IPiece? targetPiece = At(to).Piece;

            Assert.IsFalse(game.TryMakeMove(from, to));

            Assert.AreSame(movedPiece, At(from).Piece);
            Assert.AreSame(targetPiece, At(to).Piece);
            Assert.AreSame(white, game.CurrentPlayer);
        }

        [TestMethod]
        [DataRow("z9", "e4")]
        [DataRow("e2", "")]
        [DataRow("", "")]
        [DataRow("e2", "e22")]
        public void TryMakeMove_InvalidNotation_ReturnsFalseWithoutException(string from, string to)
        {
            Assert.IsFalse(game.TryMakeMove(from, to));
            Assert.AreSame(white, game.CurrentPlayer);
        }

        // ---------- Взяття ----------

        [TestMethod]
        public void TryMakeMove_CaptureEnemyPiece_RemovesItFromBoard()
        {
            Play("e2e4", "d7d5");
            IPiece? pawn = At("e4").Piece;

            Assert.IsTrue(game.TryMakeMove("e4", "d5"));

            Assert.AreSame(pawn, At("d5").Piece);
            Assert.IsTrue(At("e4").IsEmpty);
            Assert.AreEqual(16, game.Board.GetCellsWithPieces(PieceColor.White).Count);
            Assert.AreEqual(15, game.Board.GetCellsWithPieces(PieceColor.Black).Count);
        }

        [TestMethod]
        public void TryMakeMove_PawnForwardIntoEnemyPiece_ReturnsFalse()
        {
            Play("e2e4", "e7e5");

            Assert.IsFalse(game.TryMakeMove("e4", "e5"));
        }

        // ---------- Шах ----------

        [TestMethod]
        public void TryMakeMove_MoveGivingCheck_SetsStatusCheck()
        {
            Play("e2e4", "d7d5", "f1b5");

            Assert.AreEqual(GameStatus.Check, game.Status);
            Assert.AreSame(black, game.CurrentPlayer);
        }

        [TestMethod]
        [DataRow("a7", "a6")]   // не усуває шах
        [DataRow("e8", "d7")]   // король ходить під шах
        public void TryMakeMove_MoveThatDoesNotResolveCheck_ReturnsFalse(string from, string to)
        {
            Play("e2e4", "d7d5", "f1b5");

            Assert.IsFalse(game.TryMakeMove(from, to));

            Assert.AreEqual(GameStatus.Check, game.Status);
            Assert.AreSame(black, game.CurrentPlayer);
        }

        [TestMethod]
        public void TryMakeMove_BlockingCheck_RestoresStatusInProgress()
        {
            Play("e2e4", "d7d5", "f1b5", "c7c6");

            Assert.AreEqual(GameStatus.InProgress, game.Status);
            Assert.AreSame(white, game.CurrentPlayer);
        }

        [TestMethod]
        public void TryMakeMove_CapturingCheckingPiece_ResolvesCheck()
        {
            Play("e2e4", "e7e5", "d1h5", "b8c6", "h5f7");
            Assert.AreEqual(GameStatus.Check, game.Status);

            Assert.IsTrue(game.TryMakeMove("e8", "f7"));

            Assert.AreEqual(GameStatus.InProgress, game.Status);
            Assert.AreSame(white, game.CurrentPlayer);
        }

        [TestMethod]
        public void TryMakeMove_KingStepsOutOfCheck_ResolvesCheck()
        {
            Play("e2e4", "e7e5", "f1c4", "b8c6", "c4f7");
            Assert.AreEqual(GameStatus.Check, game.Status);

            Assert.IsTrue(game.TryMakeMove("e8", "e7"));

            Assert.AreEqual(GameStatus.InProgress, game.Status);
        }

        [TestMethod]
        public void TryMakeMove_KnightGivingCheck_SetsStatusCheck()
        {
            Play("g1f3", "h7h6", "f3d4", "h6h5", "d4b5", "g7g6", "b5c7");

            Assert.AreEqual(GameStatus.Check, game.Status);
        }

        [TestMethod]
        public void TryMakeMove_PawnGivingCheck_SetsStatusCheck()
        {
            Play("e2e4", "a7a6", "e4e5", "b7b6", "e5e6", "c7c6", "e6f7");

            Assert.AreEqual(GameStatus.Check, game.Status);
        }

        [TestMethod]
        public void TryMakeMove_KingMovingToAttackedSquare_ReturnsFalse()
        {
            Play("e2e4", "d7d6", "a2a3", "c8g4");

            Assert.IsFalse(game.TryMakeMove("e1", "e2"));   // e2 під боєм слона g4
        }

        [TestMethod]
        [DataRow("d7", "d6")]
        [DataRow("d7", "d5")]
        public void TryMakeMove_PinnedPiece_CannotLeaveLineOfAttack(string from, string to)
        {
            Play("e2e4", "e7e5", "f1b5");   // пішак d7 зв'язаний слоном із королем

            Assert.IsFalse(game.TryMakeMove(from, to));
        }

        // ---------- Завершення партії ----------

        [TestMethod]
        public void TryMakeMove_FoolsMate_SetsCheckmateAndEndsGame()
        {
            Play("f2f3", "e7e5", "g2g4", "d8h4");

            Assert.AreEqual(GameStatus.Checkmate, game.Status);
            Assert.IsTrue(game.IsGameOver);
            Assert.AreSame(white, game.CurrentPlayer);   // гравець, якому поставили мат
        }

        [TestMethod]
        public void TryMakeMove_ScholarsMate_SetsCheckmate()
        {
            Play("e2e4", "e7e5", "f1c4", "b8c6", "d1h5", "g8f6", "h5f7");

            Assert.AreEqual(GameStatus.Checkmate, game.Status);
            Assert.IsTrue(game.IsGameOver);
            Assert.AreSame(black, game.CurrentPlayer);
        }

        [TestMethod]
        public void TryMakeMove_AfterGameOver_ReturnsFalse()
        {
            Play("f2f3", "e7e5", "g2g4", "d8h4");

            Assert.IsFalse(game.TryMakeMove("a2", "a3"));
        }

        [TestMethod]
        public void TryMakeMove_LoydsStalemate_SetsStalemateAndEndsGame()
        {
            Play("e2e3", "a7a5", "d1h5", "a8a6", "h5a5", "h7h5", "h2h4", "a6h6",
                 "a5c7", "f7f6", "c7d7", "e8f7", "d7b7", "d8d3", "b7b8", "d3h7",
                 "b8c8", "f7g6", "c8e6");

            Assert.AreEqual(GameStatus.Stalemate, game.Status);
            Assert.IsTrue(game.IsGameOver);
        }

        [TestMethod]
        public void DeclareDraw_EndsGameWithDrawStatus()
        {
            game.DeclareDraw();

            Assert.AreEqual(GameStatus.Draw, game.Status);
            Assert.IsTrue(game.IsGameOver);
            Assert.IsFalse(game.TryMakeMove("e2", "e4"));
        }

        [TestMethod]
        public void IsGameOver_GameInProgress_ReturnsFalse()
        {
            Play("e2e4");

            Assert.IsFalse(game.IsGameOver);
        }

        // ---------- Рокіровка ----------

        [TestMethod]
        public void TryMakeMove_KingsideCastling_MovesKingAndRook()
        {
            Play("e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "f8c5");

            Assert.IsTrue(game.TryMakeMove("e1", "g1"));

            Assert.AreEqual(PieceType.King, At("g1").Piece?.Type);
            Assert.AreEqual(PieceType.Rook, At("f1").Piece?.Type);
            Assert.IsTrue(At("e1").IsEmpty);
            Assert.IsTrue(At("h1").IsEmpty);
        }

        [TestMethod]
        [DataRow("e1", "g1")]
        [DataRow("e1", "c1")]
        public void TryMakeMove_CastlingWithPiecesInBetween_ReturnsFalse(string from, string to)
        {
            Assert.IsFalse(game.TryMakeMove(from, to));
        }
        [TestMethod]
        public void TryMakeMove_QueensideCastling_MovesKingAndRook()
        {
            Play("d2d4", "d7d5", "b1c3", "b8c6", "c1f4", "c8f5", "d1d2", "d8d7");

            Assert.IsTrue(game.TryMakeMove("e1", "c1"));

            Assert.AreEqual(PieceType.King, At("c1").Piece?.Type);
            Assert.AreEqual(PieceType.Rook, At("d1").Piece?.Type);
            Assert.IsTrue(At("e1").IsEmpty);
            Assert.IsTrue(At("a1").IsEmpty);
        }

        [TestMethod]
        public void TryMakeMove_BlackKingsideCastling_MovesKingAndRook()
        {
            Play("e2e4", "e7e5", "g1f3", "g8f6", "f1c4", "f8c5", "d2d3");

            Assert.IsTrue(game.TryMakeMove("e8", "g8"));

            Assert.AreEqual(PieceType.King, At("g8").Piece?.Type);
            Assert.AreEqual(PieceType.Rook, At("f8").Piece?.Type);
            Assert.IsTrue(At("e8").IsEmpty);
            Assert.IsTrue(At("h8").IsEmpty);
        }

        [TestMethod]
        public void TryMakeMove_CastlingAfterKingMoved_ReturnsFalse()
        {
            Play("e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "f8c5", "e1e2", "a7a6", "e2e1", "a6a5");

            Assert.IsFalse(game.TryMakeMove("e1", "g1"));
        }

        [TestMethod]
        public void TryMakeMove_CastlingAfterRookMoved_ReturnsFalse()
        {
            Play("e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "f8c5", "h1g1", "a7a6", "g1h1", "a6a5");

            Assert.IsFalse(game.TryMakeMove("e1", "g1"));
        }

        [TestMethod]
        public void TryMakeMove_CastlingWhileInCheck_ReturnsFalse()
        {
            Play("e2e4", "c7c6", "g1f3", "a7a6", "f1e2", "h7h6", "d2d3", "d8a5");

            Assert.AreEqual(GameStatus.Check, game.Status);
            Assert.IsFalse(game.TryMakeMove("e1", "g1"));
        }

        [TestMethod]
        public void TryMakeMove_CastlingThroughAttackedSquare_ReturnsFalse()
        {
            Play("e2e4", "g8f6", "g1f3", "f6h5", "f1e2", "h5g3");

            Assert.IsFalse(game.TryMakeMove("e1", "g1"));   // поле f1 під боєм коня g3
        }

        [TestMethod]
        public void TryMakeMove_CastlingOntoAttackedSquare_ReturnsFalse()
        {
            Play("f2f4", "e7e5", "e2e4", "f8c5", "g1f3", "a7a6", "f1e2", "h7h6");

            Assert.IsFalse(game.TryMakeMove("e1", "g1"));   // поле g1 під боєм слона c5
        }

        // ---------- Взяття на проході ----------

        [TestMethod]
        public void TryMakeMove_EnPassantRightAfterDoubleStep_CapturesPawn()
        {
            Play("e2e4", "a7a6", "e4e5", "d7d5");
            IPiece? pawn = At("e5").Piece;

            Assert.IsTrue(game.TryMakeMove("e5", "d6"));

            Assert.AreSame(pawn, At("d6").Piece);
            Assert.IsTrue(At("d5").IsEmpty);
            Assert.AreEqual(15, game.Board.GetCellsWithPieces(PieceColor.Black).Count);
        }

        [TestMethod]
        public void TryMakeMove_EnPassantOneMoveLater_ReturnsFalse()
        {
            Play("e2e4", "a7a6", "e4e5", "d7d5", "a2a3", "h7h6");

            Assert.IsFalse(game.TryMakeMove("e5", "d6"));
        }

        [TestMethod]
        public void TryMakeMove_BlackEnPassantRightAfterDoubleStep_CapturesPawn()
        {
            Play("a2a3", "e7e5", "a3a4", "e5e4", "d2d4");
            IPiece? pawn = At("e4").Piece;

            Assert.IsTrue(game.TryMakeMove("e4", "d3"));

            Assert.AreSame(pawn, At("d3").Piece);
            Assert.IsTrue(At("d4").IsEmpty);
            Assert.AreEqual(15, game.Board.GetCellsWithPieces(PieceColor.White).Count);
        }

        [TestMethod]
        public void TryMakeMove_EnPassantAfterTwoSingleSteps_ReturnsFalse()
        {
            Play("e2e4", "a7a6", "e4e5", "d7d6", "a2a3", "d6d5");

            Assert.IsFalse(game.TryMakeMove("e5", "d6"));
        }

        // ---------- Перетворення пішака ----------

        // білий пішак стоїть на a7, чорні ходили лише c-пішаком; далі білі беруть на b8
        private void ReachPromotionSquare()
        {
            Play("a2a4", "b7b5", "a4b5", "a7a6", "b5a6", "c7c6", "a6a7", "c6c5");
        }

        [TestMethod]
        [DataRow(PieceType.Queen)]
        [DataRow(PieceType.Rook)]
        [DataRow(PieceType.Bishop)]
        [DataRow(PieceType.Knight)]
        public void TryMakeMove_PawnReachesLastRank_PromotesToChosenPiece(PieceType chosen)
        {
            ReachPromotionSquare();

            Assert.IsTrue(game.TryMakeMove("a7", "b8", chosen));

            IPiece? promoted = At("b8").Piece;
            Assert.IsNotNull(promoted);
            Assert.AreEqual(chosen, promoted.Type);
            Assert.AreEqual(PieceColor.White, promoted.Color);
            Assert.IsTrue(At("a7").IsEmpty);
        }

        [TestMethod]
        public void TryMakeMove_PromotionWithoutChoice_PromotesToQueen()
        {
            ReachPromotionSquare();

            Assert.IsTrue(game.TryMakeMove("a7", "b8"));

            Assert.AreEqual(PieceType.Queen, At("b8").Piece?.Type);
        }

        [TestMethod]
        [DataRow(PieceType.King)]
        [DataRow(PieceType.Pawn)]
        public void TryMakeMove_PromotionToKingOrPawn_ReturnsFalse(PieceType chosen)
        {
            ReachPromotionSquare();

            Assert.IsFalse(game.TryMakeMove("a7", "b8", chosen));

            Assert.AreEqual(PieceType.Pawn, At("a7").Piece?.Type);
        }

        // чорний пішак стоїть на g2; g1 порожнє, на h1 стоїть біла тура
        private void ReachBlackPromotionSquare()
        {
            Play("g1f3", "h7h5", "b2b3", "h5h4", "c2c3", "h4h3", "d2d3", "h3g2", "e2e3");
        }

        [TestMethod]
        public void TryMakeMove_BlackPawnPromotesWithoutCapture_ToChosenPiece()
        {
            ReachBlackPromotionSquare();

            Assert.IsTrue(game.TryMakeMove("g2", "g1", PieceType.Rook));

            IPiece? promoted = At("g1").Piece;
            Assert.IsNotNull(promoted);
            Assert.AreEqual(PieceType.Rook, promoted.Type);
            Assert.AreEqual(PieceColor.Black, promoted.Color);
            Assert.IsTrue(At("g2").IsEmpty);
        }

        [TestMethod]
        public void TryMakeMove_BlackPawnPromotesWithCapture_RemovesCapturedPiece()
        {
            ReachBlackPromotionSquare();

            Assert.IsTrue(game.TryMakeMove("g2", "h1", PieceType.Knight));

            Assert.AreEqual(PieceType.Knight, At("h1").Piece?.Type);
            Assert.AreEqual(PieceColor.Black, At("h1").Piece?.Color);
            Assert.AreEqual(14, game.Board.GetCellsWithPieces(PieceColor.White).Count);
        }

        // ---------- Текст ----------

        [TestMethod]
        public void GetDisplayText_ReturnsNonEmptyText()
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(game.GetDisplayText()));
        }

        [TestMethod]
        public void GetDisplayText_AfterLegalMove_ContainsMoveNotation()
        {
            Play("e2e4");

            string text = game.GetDisplayText();

            StringAssert.Contains(text, "e2");
            StringAssert.Contains(text, "e4");
        }

        [TestMethod]
        public void GetDisplayText_AfterRejectedMove_ShowsCurrentPlayer()
        {
            Assert.IsFalse(game.TryMakeMove("e2", "e5"));

            string text = game.GetDisplayText();

            Assert.IsFalse(string.IsNullOrWhiteSpace(text));
            StringAssert.Contains(text, "Alice");   // хід лишився за білими
        }

        [TestMethod]
        public void GetDisplayText_AfterCheck_ContainsStatus()
        {
            Play("e2e4", "d7d5", "f1b5");

            StringAssert.Contains(game.GetDisplayText(), nameof(GameStatus.Check));
        }

        [TestMethod]
        public void GetDisplayText_ContainsNameOfCurrentPlayer()
        {
            StringAssert.Contains(game.GetDisplayText(), "Alice");

            Play("e2e4");

            StringAssert.Contains(game.GetDisplayText(), "Bob");
        }

        // ---------- HasMoved ----------

        [TestMethod]
        public void TryMakeMove_AfterMove_MovedPieceHasMoved()
        {
            Play("e2e4");

            Assert.IsTrue(At("e4").Piece!.HasMoved);
            Assert.IsFalse(At("d2").Piece!.HasMoved);   // інші фігури не зачеплені
        }

        [TestMethod]
        public void TryMakeMove_RejectedMove_PieceHasNotMoved()
        {
            IPiece pawn = At("e2").Piece!;

            Assert.IsFalse(game.TryMakeMove("e2", "e5"));

            Assert.IsFalse(pawn.HasMoved);
        }

        [TestMethod]
        public void TryMakeMove_AfterLegalMoves_PiecesOfOpponentAreNotMarkedMoved()
        {
            Play("e2e4", "e7e5");

            // перевірки шаху пробно переставляють фігури, але не мають залишати слідів
            foreach (Cell cell in game.Board)
            {
                IPiece? piece = cell.Piece;
                if (piece != null && piece.Type != PieceType.Pawn)
                {
                    Assert.IsFalse(piece.HasMoved);
                }
            }
        }

        [TestMethod]
        public void TryMakeMove_Castling_MarksKingAndRookAsMoved()
        {
            Play("e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "f8c5");

            Assert.IsTrue(game.TryMakeMove("e1", "g1"));

            Assert.IsTrue(At("g1").Piece!.HasMoved);
            Assert.IsTrue(At("f1").Piece!.HasMoved);
        }

        // ---------- Текст останнього ходу ----------

        [TestMethod]
        public void GetDisplayText_AfterCapture_ContainsCaptureNotation()
        {
            Play("e2e4", "d7d5", "e4d5");

            StringAssert.Contains(game.GetDisplayText(), "e4xd5");
        }

        [TestMethod]
        public void GetDisplayText_AfterCastling_ContainsCastlingNotation()
        {
            Play("e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "f8c5");
            game.TryMakeMove("e1", "g1");

            StringAssert.Contains(game.GetDisplayText(), "O-O");
        }

        // ---------- Захисні перевірки ----------

        [TestMethod]
        public void Constructor_NullWhitePlayer_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => new LogicChess(null!, black));
        }

        [TestMethod]
        public void Constructor_NullBlackPlayer_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => new LogicChess(white, null!));
        }

        [TestMethod]
        public void Constructor_SwappedColors_ThrowsArgumentException()
        {
            Assert.ThrowsExactly<ArgumentException>(() => new LogicChess(black, white));
        }

        [TestMethod]
        public void Constructor_TwoWhitePlayers_ThrowsArgumentException()
        {
            Player other = new Player("Eve", PieceColor.White);

            Assert.ThrowsExactly<ArgumentException>(() => new LogicChess(white, other));
        }

        [TestMethod]
        public void StartGame_CalledTwice_ThrowsInvalidOperationException()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => game.StartGame());   // Setup вже розпочав партію
        }

        [TestMethod]
        public void DeclareDraw_BeforeGameStarted_ThrowsInvalidOperationException()
        {
            LogicChess newGame = new LogicChess(white, black);

            Assert.ThrowsExactly<InvalidOperationException>(() => newGame.DeclareDraw());
        }

        [TestMethod]
        public void DeclareDraw_AfterGameOver_ThrowsInvalidOperationException()
        {
            Play("f2f3", "e7e5", "g2g4", "d8h4");   // мат

            Assert.ThrowsExactly<InvalidOperationException>(() => game.DeclareDraw());
            Assert.AreEqual(GameStatus.Checkmate, game.Status);   // статус не перезаписано
        }

        // ---------- Текст завершення партії ----------

        [TestMethod]
        public void GetDisplayText_AfterCheckmate_ContainsWinnerNameAndStatus()
        {
            Play("f2f3", "e7e5", "g2g4", "d8h4");   // чорні (Bob) поставили мат

            string text = game.GetDisplayText();

            StringAssert.Contains(text, "Bob");
            StringAssert.Contains(text, nameof(GameStatus.Checkmate));
        }

        [TestMethod]
        public void GetDisplayText_AfterStalemate_ContainsStatus()
        {
            Play("e2e3", "a7a5", "d1h5", "a8a6", "h5a5", "h7h5", "h2h4", "a6h6",
                 "a5c7", "f7f6", "c7d7", "e8f7", "d7b7", "d8d3", "b7b8", "d3h7",
                 "b8c8", "f7g6", "c8e6");

            StringAssert.Contains(game.GetDisplayText(), nameof(GameStatus.Stalemate));
        }

        [TestMethod]
        public void GetDisplayText_AfterDraw_ContainsStatus()
        {
            game.DeclareDraw();

            StringAssert.Contains(game.GetDisplayText(), nameof(GameStatus.Draw));
        }

        // ---------- Вид ходу в тексті ----------

        [TestMethod]
        public void GetDisplayText_AfterEnPassant_IsWrittenAsCapture()
        {
            Play("e2e4", "a7a6", "e4e5", "d7d5", "e5d6");

            StringAssert.Contains(game.GetDisplayText(), "e5xd6");
        }

        [TestMethod]
        public void GetDisplayText_AfterPromotionWithCapture_ContainsChosenPiece()
        {
            ReachPromotionSquare();

            Assert.IsTrue(game.TryMakeMove("a7", "b8", PieceType.Knight));

            StringAssert.Contains(game.GetDisplayText(), "a7xb8=N");
        }

        // ---------- Параметр promoteTo ----------

        [TestMethod]
        public void TryMakeMove_NonPromotionMoveWithPromoteTo_IgnoresIt()
        {
            Assert.IsTrue(game.TryMakeMove("e2", "e4", PieceType.King));

            Assert.AreEqual(PieceType.Pawn, At("e4").Piece!.Type);
        }

        // ---------- Події ----------

        [TestMethod]
        public void MoveMade_AfterLegalMove_IsRaisedWithThisMove()
        {
            Move? received = null;
            game.MoveMade += move => received = move;

            Play("e2e4");

            Assert.IsNotNull(received);
            Assert.AreEqual("e2-e4", received.GetDisplayText());
        }

        [TestMethod]
        public void MoveMade_RejectedMove_IsNotRaised()
        {
            bool raised = false;
            game.MoveMade += move => raised = true;

            Assert.IsFalse(game.TryMakeMove("e2", "e5"));

            Assert.IsFalse(raised);
        }

        [TestMethod]
        public void PieceCaptured_AfterCapture_IsRaisedWithCapturedPiece()
        {
            Play("e2e4", "d7d5");
            Move? received = null;
            game.PieceCaptured += move => received = move;

            Play("e4d5");

            Assert.IsNotNull(received);
            Assert.AreEqual(PieceType.Pawn, received.Captured!.Type);
            Assert.AreEqual(PieceColor.Black, received.Captured.Color);
        }

        [TestMethod]
        public void PieceCaptured_NormalMove_IsNotRaised()
        {
            bool raised = false;
            game.PieceCaptured += move => raised = true;

            Play("e2e4");

            Assert.IsFalse(raised);
        }

        [TestMethod]
        public void PieceCaptured_EnPassant_IsRaised()
        {
            Play("e2e4", "a7a6", "e4e5", "d7d5");
            Move? received = null;
            game.PieceCaptured += move => received = move;

            Play("e5d6");

            Assert.IsNotNull(received);
            Assert.AreEqual(MoveKind.EnPassant, received.Kind);
        }

        [TestMethod]
        public void StatusUpdated_MoveGivingCheck_ReportsOldAndNewStatus()
        {
            GameStatus oldStatus = GameStatus.NotStarted;
            GameStatus newStatus = GameStatus.NotStarted;
            Play("e2e4", "d7d5");
            game.StatusUpdated += (o, n) => { oldStatus = o; newStatus = n; };

            Play("f1b5");

            Assert.AreEqual(GameStatus.InProgress, oldStatus);
            Assert.AreEqual(GameStatus.Check, newStatus);
        }

        [TestMethod]
        public void StatusUpdated_StatusUnchanged_IsStillRaised()
        {
            int count = 0;
            game.StatusUpdated += (o, n) => count++;

            Play("e2e4", "e7e5");

            Assert.AreEqual(2, count);   // подія спрацьовує після кожного ходу, навіть без зміни статусу
        }

        [TestMethod]
        public void StatusUpdated_StartGame_ReportsNotStartedToInProgress()
        {
            LogicChess newGame = new LogicChess(white, black);
            GameStatus oldStatus = GameStatus.Draw;
            GameStatus newStatus = GameStatus.Draw;
            newGame.StatusUpdated += (o, n) => { oldStatus = o; newStatus = n; };

            newGame.StartGame();

            Assert.AreEqual(GameStatus.NotStarted, oldStatus);
            Assert.AreEqual(GameStatus.InProgress, newStatus);
        }

        [TestMethod]
        public void StatusUpdated_DeclareDraw_HandlerAlreadySeesDrawMessage()
        {
            string text = string.Empty;
            game.StatusUpdated += (o, n) => text = game.GetDisplayText();

            game.DeclareDraw();

            StringAssert.Contains(text, "draw by agreement");   // lastMessage готовий до виклику події
        }

        [TestMethod]
        public void Events_AfterCapturingMove_AreRaisedInDocumentedOrder()
        {
            Play("e2e4", "d7d5");
            List<string> order = new List<string>();
            game.PieceCaptured += move => order.Add("captured");
            game.MoveMade += move => order.Add("move");
            game.StatusUpdated += (o, n) => order.Add("status");

            Play("e4d5");

            CollectionAssert.AreEqual(new[] { "captured", "move", "status" }, order);
        }

        [TestMethod]
        public void Events_AfterUnsubscribe_HandlerIsNotCalled()
        {
            int count = 0;
            Action<Move> handler = move => count++;
            game.MoveMade += handler;
            Play("e2e4");

            game.MoveMade -= handler;
            Play("e7e5");

            Assert.AreEqual(1, count);
        }
    }
}