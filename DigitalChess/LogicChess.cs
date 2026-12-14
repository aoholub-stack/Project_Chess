using DigitalChess.Enums;
using DigitalChess.Pieces;

namespace DigitalChess
{
    // власний делегат: сигнатура обробника оновлення статусу партії
    public delegate void StatusUpdatedHandler(GameStatus oldStatus, GameStatus newStatus);

    public class LogicChess : IPrintable
    {
        // агрегація: гравці створюються поза партією і лише передаються в неї
        private readonly Player whitePlayer;
        private readonly Player blackPlayer;
        // пояснення завершення партії (наприклад, "мат", "нічиї", "партія триває")
        private string lastMessage = string.Empty;

        // композиція: партія створює дошку і володіє нею
        public Board Board { get; }
        public Player CurrentPlayer { get; private set; }
        public GameStatus Status { get; private set; }

        // останній виконаний хід (для перевірки взяття на проході)
        private Move? lastMove;
        public event Action<Move>? MoveMade;              // хід виконано
        public event Action<Move>? PieceCaptured;         // знято фігуру (зокрема взяття на проході)
        public event StatusUpdatedHandler? StatusUpdated; // статус партії оновлено

        public bool IsGameOver
        {
            get
            {
                return Status == GameStatus.Checkmate ||
                       Status == GameStatus.Stalemate ||
                       Status == GameStatus.Draw;
            }
        }

        public LogicChess(Player white, Player black)
        {
            if (white == null)
            {
                throw new ArgumentNullException(nameof(white));
            }
            else if (black == null)
            {
                throw new ArgumentNullException(nameof(black));
            }
            else if (white.Color != PieceColor.White || black.Color != PieceColor.Black)
            {
                throw new ArgumentException("The white player must have White color and the black player must have Black color.");
            }

            whitePlayer = white;
            blackPlayer = black;
            Board = new Board();
            CurrentPlayer = whitePlayer;
            Status = GameStatus.NotStarted;
        }

        // ---- Керування партією ----

        public void StartGame()
        {
            if (Status != GameStatus.NotStarted)
            {
                throw new InvalidOperationException("The game has already started.");
            }

            SetStatus(GameStatus.InProgress);
            CurrentPlayer = whitePlayer;
        }

        // Метод для оголошення нічиєї (draw) у шаховій партії
        public void DeclareDraw()
        {
            if (Status == GameStatus.NotStarted || IsGameOver)
            {
                throw new InvalidOperationException("A draw can only be declared during a game.");
            }

            lastMessage = "The game ended in a draw by agreement.";
            SetStatus(GameStatus.Draw);
        }

        // Передає право ходу іншому гравцю
        private void SwitchPlayer()
        {
            CurrentPlayer = CurrentPlayer == whitePlayer ? blackPlayer : whitePlayer;
        }

        // ---- Текст (реалізація IPrintable) ----

        public string GetDisplayText()
        {
            string text = $"Current player: {CurrentPlayer.Name} ({CurrentPlayer.Color})\n";
            if (lastMove != null)
            {
                text += $"Last move: {lastMove.GetDisplayText()}\n";
            }

            text += $"Status: {Status}\n";

            if (lastMessage != string.Empty)
            {
                text += $"\n{lastMessage}";
            }

            return text;
        }

        // ---- Перевірка шаху ----

        // Клітинка під боєм, якщо хоч одна фігура byColor може на неї "взяти"
        private bool IsCellAttacked(Cell cell, PieceColor byColor)
        {
            foreach (Cell source in Board.GetCellsWithPieces(byColor))
            {
                IPiece piece = source.Piece!;
                if (!piece.MatchesMovePattern(source, cell, true))
                    continue;
                if (piece.CanJump || Board.IsPathClear(source, cell))
                    return true;
            }

            return false;
        }
        // Перевіряє, чи король даного кольору знаходиться під шахом
        private bool IsKingInCheck(PieceColor color)
        {
            Cell king = Board.FindKing(color);
            return IsCellAttacked(king, GetOpponent(color));
        }

        private static PieceColor GetOpponent(PieceColor color)
        {
            return color == PieceColor.White ? PieceColor.Black : PieceColor.White;
        }

        // ---- Допоміжні методи ----

        // нотація може бути некоректною: для гравця це відмова, а не помилка програми
        private bool TryGetCell(string notation, out Cell cell)
        {
            try
            {
                cell = Board.GetCellByNotation(notation);
                return true;
            }
            catch (ArgumentException)
            {
                cell = null!;
                return false;
            }
        }

        private static bool IsPromotionMove(IPiece piece, Cell to)
        {
            return piece.Type == PieceType.Pawn &&
                   to.Row == (piece.Color == PieceColor.White ? Board.Size - 1 : 0);
        }

        // ---- Спроба зробити хід ----

        // Метод для спроби зробити хід з клітинки from на клітинку to.
        public bool TryMakeMove(string from, string to, PieceType promoteTo = PieceType.Queen)
        {
            if (Status == GameStatus.NotStarted || IsGameOver)
                return false;

            if (!TryGetCell(from, out Cell fromCell) || !TryGetCell(to, out Cell toCell))
                return false;

            IPiece? piece = fromCell.Piece;
            if (piece == null || !CurrentPlayer.CanControlPiece(piece))
                return false;

            if (!IsMoveLegal(fromCell, toCell))
                return false;

            // Пішак може стати лише ферзем, турою, слоном або конем
            if (IsPromotionMove(piece, toCell) &&
                (promoteTo == PieceType.King || promoteTo == PieceType.Pawn))
                return false;
            lastMove = ApplyMove(fromCell, toCell, promoteTo);
            SwitchPlayer();

            if (lastMove.IsCapture)
                PieceCaptured?.Invoke(lastMove);
            MoveMade?.Invoke(lastMove);
            
            UpdateStatus();
            return true;
        }

        // ---- Перевірка ходу ----
        // Чи відповідає хід правилам для фігури на from; чергу ходу перевіряє TryMakeMove
        private bool IsMoveLegal(Cell from, Cell to)
        {
            IPiece? piece = from.Piece;
            if (piece == null || from == to)
                return false;

            // рокіровка перевіряється повністю у власному методі
            if (IsCastlingMove(from, to))
                return true;

            if (!to.IsEmpty && to.Piece!.Color == piece.Color)
                return false;

            bool isCapture = !to.IsEmpty || IsEnPassantMove(from, to);

            if (!piece.MatchesMovePattern(from, to, isCapture))
                return false;

            if (!piece.CanJump && !Board.IsPathClear(from, to))
                return false;

            return !WouldLeaveKingInCheck(from, to);
        }
        // Пробно виконує хід на дошці, перевіряє шах і повністю відкочує
        private bool WouldLeaveKingInCheck(Cell from, Cell to)
        {
            IPiece mover = from.Piece!;
            IPiece? captured = to.Piece;

            Cell? enPassantCell = null;
            IPiece? enPassantPiece = null;
            if (IsEnPassantMove(from, to))
            {
                enPassantCell = Board.GetCellAt(from.Row, to.Column);
                enPassantPiece = enPassantCell.Piece;
                enPassantCell.Piece = null;
            }

            to.Piece = mover;
            from.Piece = null;

            bool inCheck = IsKingInCheck(mover.Color);

            from.Piece = mover;
            to.Piece = captured;
            if (enPassantCell != null)
                enPassantCell.Piece = enPassantPiece;

            return inCheck;
        }

        // ---- Спецходи ----

        // повна перевірка рокіровки: король і тура не ходили, між ними порожньо,
        // король не під шахом, не проходить і не стає на клітинку під боєм
        private bool IsCastlingMove(Cell from, Cell to)
        {
            IPiece? king = from.Piece;
            if (king == null || king.Type != PieceType.King || king.HasMoved)
                return false;
            if (from.Row != to.Row || Math.Abs(to.Column - from.Column) != 2)
                return false;

            bool kingside = to.Column > from.Column;
            Cell rookCell = Board.GetCellAt(from.Row, kingside ? Board.Size - 1 : 0);
            IPiece? rook = rookCell.Piece;
            if (rook == null || rook.Type != PieceType.Rook ||
                rook.Color != king.Color || rook.HasMoved)
                return false;

            if (!Board.IsPathClear(from, rookCell))
                return false;

            PieceColor opponent = GetOpponent(king.Color);
            Cell passed = Board.GetCellAt(from.Row, from.Column + (kingside ? 1 : -1));

            return !IsCellAttacked(from, opponent) &&
                   !IsCellAttacked(passed, opponent) &&
                   !IsCellAttacked(to, opponent);
        }

        // пішак іде по діагоналі на порожню клітинку, а суперник щойно зробив подвійний хід пішаком поруч
        private bool IsEnPassantMove(Cell from, Cell to)
        {
            IPiece? pawn = from.Piece;
            if (pawn == null || pawn.Type != PieceType.Pawn || !to.IsEmpty || lastMove == null)
                return false;

            int direction = pawn.Color == PieceColor.White ? 1 : -1;
            if (Math.Abs(to.Column - from.Column) != 1 || to.Row - from.Row != direction)
                return false;

            IPiece? victim = Board.GetCellAt(from.Row, to.Column).Piece;

            return victim != null &&
                   victim.Type == PieceType.Pawn &&
                   victim.Color != pawn.Color &&
                   victim == lastMove.Piece &&
                   Math.Abs(lastMove.To.Row - lastMove.From.Row) == 2;
        }

        // Створення нової фігури під час перетворення (promotion) пішаків
        private IPiece CreatePiece(PieceType type, PieceColor color)
        {
            switch (type)
            {
                case PieceType.Queen: return new Queen(color);
                case PieceType.Rook: return new Rook(color);
                case PieceType.Bishop: return new Bishop(color);
                case PieceType.Knight: return new Knight(color);
                default:
                    throw new ArgumentException(
                        "A pawn can only be promoted to a queen, rook, bishop or knight.", nameof(type));
            }
        }

        // ---- Виконання коду ----
        // виконує хід на дошці: зняття ворожої фігури, додаткові дії спецходів, переміщення
        private Move ApplyMove(Cell from, Cell to, PieceType promoteTo)
        {
            IPiece piece = from.Piece!;
            MoveKind kind = MoveKind.Normal;
            Cell? captureCell = to.IsEmpty ? null : to;

            // вид ходу визначається до зміни позиції
            if (IsCastlingMove(from, to))
            {
                kind = MoveKind.Castling;
            }
            else if (IsEnPassantMove(from, to))
            {
                kind = MoveKind.EnPassant;
                captureCell = Board.GetCellAt(from.Row, to.Column);
            }
            else if (IsPromotionMove(piece, to))
            {
                kind = MoveKind.Promotion;
            }

            IPiece? captured = captureCell?.Piece;
            if (captureCell != null)
                CapturePiece(captureCell);

            Board.TransferPiece(from, to);
            piece.RegisterMove();

            if (kind == MoveKind.Castling)
            {
                bool kingside = to.Column > from.Column;
                Cell rookFrom = Board.GetCellAt(from.Row, kingside ? Board.Size - 1 : 0);
                Cell rookTo = Board.GetCellAt(from.Row, (from.Column + to.Column) / 2);
                Board.TransferPiece(rookFrom, rookTo);
                rookTo.Piece!.RegisterMove();
            }

            if (kind == MoveKind.Promotion)
                to.Piece = CreatePiece(promoteTo, piece.Color);

            return new Move(from, to, piece, captured, kind,
                            kind == MoveKind.Promotion ? promoteTo : null);
        }
        // знімає з дошки ворожу фігуру на клітинці target
        private void CapturePiece(Cell target)
        {
            if (target.IsEmpty)
                throw new InvalidOperationException("There is no piece to capture on the cell.");

            target.Piece = null;
        }

        // ---- Стан партії ----
        // Перевіряє, чи гравець даного кольору має хоча б один легальний хід
        private bool HasAnyLegalMove(PieceColor color)
        {
            foreach (Cell from in Board.GetCellsWithPieces(color))
            {
                foreach (Cell to in Board)
                {
                    if (IsMoveLegal(from, to))
                        return true;
                }
            }

            return false;
        }

        private void SetStatus(GameStatus newStatus)
        {
            GameStatus oldStatus = Status;
            Status = newStatus;
            StatusUpdated?.Invoke(oldStatus, newStatus);
        }

        // викликається після SwitchPlayer: перевіряє гравця, чия тепер черга
        private void UpdateStatus()
        {
            PieceColor color = CurrentPlayer.Color;
            bool inCheck = IsKingInCheck(color);
            bool hasMove = HasAnyLegalMove(color);
            Player previous = CurrentPlayer == whitePlayer ? blackPlayer : whitePlayer;

            GameStatus newStatus;
            lastMessage = string.Empty;

            if (!hasMove && inCheck)
            {
                newStatus = GameStatus.Checkmate;
                lastMessage = $"Checkmate. {previous.Name} wins.";
            }
            else if (!hasMove)
            {
                newStatus = GameStatus.Stalemate;
                lastMessage = "Stalemate: there are no legal moves, but the king is not in check.";
            }
            else
            {
                newStatus = inCheck ? GameStatus.Check : GameStatus.InProgress;
            }

            SetStatus(newStatus);
        }
    }
}
