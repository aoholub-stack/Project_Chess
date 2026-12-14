using DigitalChess.Enums;
using DigitalChess.Pieces;
using System.Text;

namespace DigitalChess
{
    public class Program
    {
        // Номери пунктів меню (фіксовані, змінюється лише їх доступність)
        const int MENU_NEW_GAME = 1;
        const int MENU_MAKE_MOVE = 2;
        const int MENU_PLAYER_PIECES = 3;
        const int MENU_PIECE_GUIDE = 4;
        const int MENU_DECLARE_DRAW = 5;
        const int MENU_EXIT = 0;

        private static readonly int[] MenuOptions =
        {
            MENU_NEW_GAME, MENU_MAKE_MOVE, MENU_PLAYER_PIECES,
            MENU_PIECE_GUIDE, MENU_DECLARE_DRAW, MENU_EXIT
        };

        // події партії не друкують самі: обробники лише додають повідомлення в чергу
        private static readonly Queue<string> notifications = new Queue<string>();

        // стандартний делегат Action<string>: єдина точка, через яку обробники передають повідомлення
        private static readonly Action<string> notify = message => notifications.Enqueue(message);

        private static void Main(string[] args)
        {
            // кирилиця в тексті партії та в іменах гравців
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Digital Chess");

            // партії ще немає: доступні лише початок гри та вихід
            LogicChess? game = null;

            Dictionary<int, Action> menuActions = new Dictionary<int, Action>
            {
                [MENU_NEW_GAME] = () => game = StartNewGame(game),
                [MENU_MAKE_MOVE] = () => MakeMove(game!),
                [MENU_PLAYER_PIECES] = () => ShowPlayerPieces(game!),
                [MENU_PIECE_GUIDE] = ShowPieceGuide,
                [MENU_DECLARE_DRAW] = () => DeclareDraw(game!)
            };

            while (true)
            {
                Console.WriteLine();
                if (game != null)
                {
                    Console.WriteLine(BuildGameScreenText(game));
                }
                Console.Write(TakeNotificationsText());
                Console.Write(BuildMenuText(game));

                int choice = SafeReadInt("Choose: ");

                if (choice == MENU_EXIT)
                    break;

                if (!IsOptionAvailable(game, choice))
                {
                    Console.WriteLine("This option is not available now.");
                    continue;
                }

                menuActions[choice]();
            }

            Console.WriteLine("Program closed.");
            Console.ReadKey();
        }

        // ---- Стани меню (без виводу в консоль) ----

        // Дошка та стан партії: виводяться над меню на кожному проході циклу
        public static string BuildGameScreenText(LogicChess game)
        {
            return BuildBoardText(game.Board) + "\n" + game.GetDisplayText();
        }

        // Чи доступний пункт у поточному стані: партії немає, партія триває, партію завершено
        public static bool IsOptionAvailable(LogicChess? game, int option)
        {
            switch (option)
            {
                case MENU_NEW_GAME:
                case MENU_EXIT:
                    return true;
                case MENU_PLAYER_PIECES:
                case MENU_PIECE_GUIDE:
                    return game != null;
                case MENU_MAKE_MOVE:
                case MENU_DECLARE_DRAW:
                    return game != null && !game.IsGameOver;
                default:
                    return false;
            }
        }

        // Формує текст меню лише з доступних пунктів
        public static string BuildMenuText(LogicChess? game)
        {
            string text = "";
            foreach (int option in MenuOptions)
            {
                if (IsOptionAvailable(game, option))
                {
                    text += $"{option} - {GetMenuTitle(option, game)}\n";
                }
            }
            return text;
        }

        private static string GetMenuTitle(int option, LogicChess? game)
        {
            switch (option)
            {
                case MENU_NEW_GAME:
                    return game == null ? "Start game" : "Restart game";
                case MENU_MAKE_MOVE:
                    return "Make move";
                case MENU_PLAYER_PIECES:
                    return "Show pieces of a player";
                case MENU_PIECE_GUIDE:
                    return "Pieces reference";
                case MENU_DECLARE_DRAW:
                    return "Declare draw";
                default:
                    return "Exit";
            }
        }

        // ---- Нова партія ----

        // Створює й розпочинає партію. Якщо поточна ще триває, спершу просить підтвердження
        private static LogicChess StartNewGame(LogicChess? current)
        {
            if (current != null && !current.IsGameOver &&
                !SafeReadYesNo("The current game will be lost. Restart? (y/n): "))
            {
                return current;
            }
            if (current != null)
            {
                UnsubscribeFromGame(current);
            }

            string whiteName = ReadPlayerName("White player name: ");
            string blackName = ReadPlayerName("Black player name: ");

            LogicChess game = new LogicChess(
                new Player(whiteName, PieceColor.White),
                new Player(blackName, PieceColor.Black));
            game.StartGame();
            SubscribeToGame(game);

            Console.WriteLine("Game started. White moves first.");
            return game;
        }

        // Ім'я не може складатися лише з пробілів, бо Player такі імена відхиляє
        private static string ReadPlayerName(string prompt)
        {
            while (true)
            {
                string name = ReadStringInRange(1, 20, prompt, "Name must contain from 1 to 20 characters.").Trim();
                if (name != string.Empty)
                    return name;
                Console.WriteLine("Name cannot consist of spaces only.");
            }
        }

        // ---- Показати дошку ----

        // Формує текст дошки: зверху 8-а горизонталь, знизу 1-а, порожні клітинки позначені крапкою
        public static string BuildBoardText(Board board)
        {
            string[] ranks = new string[Board.Size];
            for (int row = 0; row < Board.Size; row++)
            {
                ranks[row] = $"{row + 1} ";
            }

            // обхід по Board (IEnumerable<Cell>): клітинки йдуть від a1 до h8
            foreach (Cell cell in board)
            {
                IPiece? piece = cell.Piece;
                ranks[cell.Row] += (piece == null ? "." : piece.GetDisplayText()) + " ";
            }

            string text = "";
            for (int row = Board.Size - 1; row >= 0; row--)
            {
                text += ranks[row] + "\n";
            }
            text += "  a b c d e f g h\n";
            return text;
        }

        // ---- Довідник фігур ----

        private static void ShowPieceGuide()
        {
            Console.WriteLine();
            Console.Write(BuildPieceGuideText());
        }

        // Формує таблицю по одній фігурі кожного типу. Кожна фігура використовується
        // через змінну базового класу, а текст і літера нотації береться через інтерфейс
        public static string BuildPieceGuideText()
        {
            ChessPiece[] pieces =
            {
                new King(PieceColor.White),
                new Queen(PieceColor.White),
                new Rook(PieceColor.White),
                new Bishop(PieceColor.White),
                new Knight(PieceColor.White),
                new Pawn(PieceColor.White)
            };

            string text = "Letter\tPiece\tValue\tJumps\tNotation\n";

            foreach (ChessPiece chessPiece in pieces)
            {
                IPiece piece = chessPiece;

                string prefix = piece.GetNotationPrefix();
                text += piece.GetDisplayText() + "\t" +
                        piece.Type + "\t" +
                        chessPiece.Value + "\t" +
                        chessPiece.CanJump + "\t" +
                        (prefix == string.Empty ? "-" : prefix) + "\n";
            }

            text += "White pieces are shown in upper case, black pieces in lower case.\n";
            return text;
        }

        // ---- Зробити хід ----

        private static void MakeMove(LogicChess game)
        {
            Console.WriteLine("Enter a move as 'e2e4'. For pawn promotion add a letter: 'a7b8n' (q, r, b, n; queen by default).");
            Console.WriteLine("Leave the line empty to go back.");
            string input = ReadStringInRange(0, 10, "Move: ", "The move is too long.");

            if (input == "")
                return;

            if (!TryParseMove(input, out string from, out string to, out PieceType promoteTo))
            {
                Console.WriteLine("Invalid format. Use, for example, e2e4 or a7b8n.");
                return;
            }

            if (!game.TryMakeMove(from, to, promoteTo))
                Console.WriteLine("This move is not allowed.");
        }

        // Розбирає рядок ходу: 4 символи ("e2e4") або 5 з літерою фігури ("a7b8n").
        // Літери приводяться до малих, бо дошка приймає лише малі. За замовчуванням ферзь
        public static bool TryParseMove(string input, out string from, out string to, out PieceType promoteTo)
        {
            from = "";
            to = "";
            promoteTo = PieceType.Queen;

            if (input.Length != 4 && input.Length != 5)
                return false;

            from = "" + char.ToLower(input[0]) + input[1];
            to = "" + char.ToLower(input[2]) + input[3];

            if (input.Length == 5)
            {
                switch (char.ToLower(input[4]))
                {
                    case 'q':
                        promoteTo = PieceType.Queen;
                        break;
                    case 'r':
                        promoteTo = PieceType.Rook;
                        break;
                    case 'b':
                        promoteTo = PieceType.Bishop;
                        break;
                    case 'n':
                        promoteTo = PieceType.Knight;
                        break;
                    default:
                        return false;
                }
            }

            return true;
        }

        // ---- Фігури гравця за цінністю ----

        private static void ShowPlayerPieces(LogicChess game)
        {
            Console.WriteLine("1 - White");
            Console.WriteLine("2 - Black");
            int choice = ReadIntInRange(1, 2, "Choose color: ", "The value for color");
            PieceColor color = choice == 1 ? PieceColor.White : PieceColor.Black;

            Console.WriteLine();
            Console.Write(BuildPlayerPiecesText(game.Board, color));
        }

        // Формує список фігур кольору від найціннішої до найменш цінної
        public static string BuildPlayerPiecesText(Board board, PieceColor color)
        {
            List<ChessPiece> pieces = new List<ChessPiece>();
            foreach (Cell cell in board.GetCellsWithPieces(color))
            {
                ChessPiece? piece = cell.Piece as ChessPiece;
                if (piece != null)
                    pieces.Add(piece);
            }

            // Sort використовує IComparable<ChessPiece>: порядок за зростанням цінності
            pieces.Sort();

            Predicate<ChessPiece> countsAsMaterial = piece => piece.Type != PieceType.King;

            string text = $"{color} pieces by value (highest first):\n";
            
            for (int i = pieces.Count - 1; i >= 0; i--)
            {
                ChessPiece piece = pieces[i];
                text += $"{piece.GetDisplayText()} - {piece.Type}, value {piece.Value}\n";
            }

            int material = 0;
            foreach (ChessPiece piece in pieces.FindAll(countsAsMaterial))
            {
                material += piece.Value;
            }

            text += $"Total: {pieces.Count} piece(s), material without king: {material}\n";
            return text;
        }

        // ---- Нічия ----

        private static void DeclareDraw(LogicChess game)
        {
            if (!SafeReadYesNo("Both players agree to a draw? (y/n): "))
            {
                Console.WriteLine("Draw was not declared.");
                return;
            }

            game.DeclareDraw();
        }

        // ---- Обробка подій партії ----

        private static void OnMoveMade(Move move)
        {
            notify($"Move made: {move.GetDisplayText()}");
        }

        private static void OnPieceCaptured(Move move)
        {
            notify($"Captured: {move.Captured!.Color} {move.Captured.Type}");
        }

        private static void OnStatusUpdated(GameStatus oldStatus, GameStatus newStatus)
        {
            // подія приходить при кожній перевірці, тому повідомляємо лише про справжню зміну
            if (oldStatus != newStatus)
            {
                notify($"Status changed: {oldStatus} -> {newStatus}");
            }
        }

        public static void SubscribeToGame(LogicChess game)
        {
            game.MoveMade += OnMoveMade;
            game.PieceCaptured += OnPieceCaptured;
            game.StatusUpdated += OnStatusUpdated;
        }

        public static void UnsubscribeFromGame(LogicChess game)
        {
            game.MoveMade -= OnMoveMade;
            game.PieceCaptured -= OnPieceCaptured;
            game.StatusUpdated -= OnStatusUpdated;
        }

        // Віддає накопичені повідомлення одним текстом і очищає чергу
        public static string TakeNotificationsText()
        {
            string text = "";
            while (notifications.Count > 0)
            {
                text += "> " + notifications.Dequeue() + "\n";
            }
            return text;
        }

        // ---- Введення ----

        private static int ReadIntInRange(int minValue = 0, int maxValue = 0, string enterText = "", string nameParam = "The value")
        {
            while (true)
            {
                int value = SafeReadInt(enterText);
                if (value < minValue || value > maxValue)
                    Console.WriteLine($"Error! {nameParam} out of bounds!");
                else
                    return value;
            }
        }

        private static string ReadStringInRange(int minLength, int maxLength, string enterText = "",
            string errorMessage = "Invalid input. Please enter a valid string.")
        {
            while (true)
            {
                Console.Write(enterText);
                string input = Console.ReadLine()!;

                if (input.Length < minLength || input.Length > maxLength)
                    Console.WriteLine(errorMessage);
                else
                    return input;
            }
        }

        private static int SafeReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }

        private static bool SafeReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()!;

                if (input.Length == 1)
                {
                    char answer = char.ToLower(input[0]);
                    if (answer == 'y') return true;
                    if (answer == 'n') return false;
                }
                Console.WriteLine("Invalid input. Please enter y or n.");
            }
        }
    }
}