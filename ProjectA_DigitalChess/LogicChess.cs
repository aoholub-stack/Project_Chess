using ProjectA_DigitalChess.Enums;

namespace ProjectA_DigitalChess
{
    public class LogicChess : IPrintable
    {
        // агрегація: гравці створюються поза партією і лише передаються в неї
        private readonly Player whitePlayer;
        private readonly Player blackPlayer;
        // Повідомлення про останній хід (для відображення у текстовому інтерфейсі)
        private string lastMessage = string.Empty;
        // асоціація: логіка лише посилається на клітинки, які їй задає зовнішній код
        private Cell? lastMoveFrom;
        private Cell? lastMoveTo;
        // асоціація: партія пам'ятає фігури, які вже ходили (для рокіровки)
        private readonly HashSet<IPiece> movedPieces = new();

        // композиція: партія створює дошку і володіє нею
        public Board Board { get; }
        public Player CurrentPlayer { get; private set; }
        public GameStatus Status { get; private set; }

        public bool IsGameOver
        {
            get { throw new NotImplementedException(); }
        }

        public LogicChess(Player white, Player black)
        {
            throw new NotImplementedException();
        }

        // ---- Керування партією ----

        public void StartGame()
        {
            throw new NotImplementedException();
        }
        // Метод для спроби зробити хід з клітинки from на клітинку to. Повертає true, якщо хід успішний, і false, якщо хід не є легальним або не відповідає правилам шахів.
        public bool TryMakeMove(string from, string to, PieceType promoteTo = PieceType.Queen)
        {
            throw new NotImplementedException();
        }
        // Метод для оголошення нічиєї (draw) у шаховій партії
        public void DeclareDraw()
        {
            throw new NotImplementedException();
        }

        // ---- Текст (реалізація IPrintable) ----

        public string GetDisplayText()
        {
            throw new NotImplementedException();
        }

        // ---- Логіка шахів ----

        // виконує хід на дошці: зняття ворожої фігури, додаткові дії спецходів, переміщення
        private void ApplyMove(Cell from, Cell to, PieceType promoteTo)
        {
            throw new NotImplementedException();
        }
        // знімає з дошки ворожу фігуру на клітинці target
        private void CapturePiece(Cell target)
        {
            throw new NotImplementedException();
        }

        // ---- Перевірка ходу ----
        // Перевіряє, чи хід з клітинки from на клітинку to є легальним (тобто чи відповідає правилам шахів)
        private bool IsMoveLegal(Cell from, Cell to)
        {
            throw new NotImplementedException();
        }
        // Перевіряє, чи після ходу з from на to король гравця, що ходить, опиниться під шахом
        private bool WouldLeaveKingInCheck(Cell from, Cell to)
        {
            throw new NotImplementedException();
        }
        // Перевіряє, чи король даного кольору знаходиться під шахом
        private bool IsKingInCheck(PieceColor color)
        {
            throw new NotImplementedException();
        }

        // Перевірки спеціальних ходів (рокіровка, взяття на проході)
        private bool IsCellAttacked(Cell cell, PieceColor byColor) => throw new NotImplementedException();
        private bool IsCastlingMove(Cell from, Cell to) => throw new NotImplementedException();
        private bool IsEnPassantMove(Cell from, Cell to) => throw new NotImplementedException();
        
        // Створення нової фігури під час перетворення (promotion) пішаків
        private IPiece CreatePiece(PieceType type, PieceColor color) => throw new NotImplementedException();

        // ---- Стан партії ----
        // Перевіряє, чи гравець даного кольору має хоча б один легальний хід
        private bool HasAnyLegalMove(PieceColor color)
        {
            throw new NotImplementedException();
        }

        // Перевіряє, чи гравець даного кольору знаходиться під шахом і не має жодного легального ходу (тобто чи є мат)
        // Також оновлює статус партії (Status) та lastMessage з поясненням, чому партія закінчилась
        private void UpdateStatus()
        {
            throw new NotImplementedException();
        }
        // Передає право ходу іншому гравцю
        private void SwitchPlayer()
        {
            throw new NotImplementedException();
        }
    }
}
