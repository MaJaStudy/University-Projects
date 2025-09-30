using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PipeBomb
{
    public enum CellType
    {
        Empty,
        Chicken,
        Fox
    }

    public class Move
    {
        public Point From { get; set; }
        public Point To { get; set; }
        public List<Point> EatenChickens { get; set; } = new List<Point>();
        public int ChainLength => EatenChickens.Count;
        public int ThreatScore { get; set; } // Оценка угрозы для будущих поеданий

        public Move(Point from, Point to)
        {
            From = from;
            To = to;
        }
    }

    public class GameLogic
    {
        private CellType[,] board;
        private int eatenChickens;
        private bool isFoxTurn;
        private bool gameOver;
        private string winner;
        private Queue<Move> eatingChain;
        private bool isExecutingChain;

        public const int BoardSize = 7;
        public const int MaxChickens = 20;
        public const int WinChickenCount = 12;
        // Создание свойств "read only" (что-то связанное с expression bodied method)
        public CellType[,] Board => board;
        public int EatenChickens => eatenChickens;
        public bool IsFoxTurn => isFoxTurn;
        public bool GameOver => gameOver;
        public bool IsExecutingChain => isExecutingChain;
        public bool HasPendingChain => eatingChain?.Count > 0;
        public string Winner => winner;

        public GameLogic()
        {
            board = new CellType[BoardSize, BoardSize];
            eatingChain = new Queue<Move>();
            InitializeBoard();
        }
// v Technical Methods v
# region Technical
        private void InitializeBoard()
        {
            for (int i = 0; i < BoardSize; i++)
            {
                for (int j = 0; j < BoardSize; j++)
                {
                    // Убираем углы 2x2
                    if ((i < 2 && j < 2) || (i < 2 && j >= BoardSize - 2) ||
                        (i >= BoardSize - 2 && j < 2) || (i >= BoardSize - 2 && j >= BoardSize - 2))
                    {
                        board[i, j] = CellType.Empty;
                        continue;
                    }
                    // Лисы
                    if (i == 2 && (j == 2 || j == 4))
                    {
                        board[i, j] = CellType.Fox;
                    }
                    // Курицы
                    else if (i > 2 && i <= 6)
                    {
                        board[i, j] = CellType.Chicken;
                    }
                    else
                    {
                        board[i, j] = CellType.Empty;
                    }
                }
            }

            eatenChickens = 0;
            isFoxTurn = false;
            gameOver = false;
            winner = "";
            eatingChain.Clear();
            isExecutingChain = false;
        }

        public bool IsValidPosition(int row, int col)
        {
            // Проверяем, что позиция не в углах 2x2
            return row >= 0 && row < BoardSize && col >= 0 && col < BoardSize &&
                   !((row < 2 && col < 2) || (row < 2 && col >= BoardSize - 2) ||
                     (row >= BoardSize - 2 && col < 2) || (row >= BoardSize - 2 && col >= BoardSize - 2));
        }

        public string CheckWinCondition()
        {
            // Проверяем победу лис
            if (eatenChickens >= WinChickenCount)
            {
                gameOver = true;
                winner = "Лисы победили!";
                return winner;
            }

            // Проверяем победу кур (9 верхних полей заняты курами)
            int topChickens = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 2; j < 5; j++)
                {
                    if (board[i, j] == CellType.Chicken)
                        topChickens++;
                }
            }

            if (topChickens >= 9)
            {
                gameOver = true;
                winner = "Куры победили!";
                return winner;
            }
            return winner;
        }

        public void ResetGame()
        {
            InitializeBoard();
        }

#endregion
// v Chickens v
#region Chicken Things
        public bool MoveChicken(int fromRow, int fromCol, int toRow, int toCol)
        {
            if (gameOver || isFoxTurn || board[fromRow, fromCol] != CellType.Chicken)
                return false;

            bool isUpMove = toRow == fromRow - 1 && toCol == fromCol; // Т.к колонка не меняется, а ряд уменьшается
            bool isLeftMove = toRow == fromRow && toCol == fromCol - 1; // ряд не меняется, колонка уменьшается
            bool isRightMove = toRow == fromRow && toCol == fromCol + 1; // ряд не меняется, колонка увеличивается

            if (!isUpMove && !isLeftMove && !isRightMove)
                return false;

            if (!IsValidPosition(toRow, toCol) || board[toRow, toCol] != CellType.Empty)
                return false;

            // Ход
            board[fromRow, fromCol] = CellType.Empty;
            board[toRow, toCol] = CellType.Chicken;

            isFoxTurn = true;

            // Проверяем победу кур после хода
            CheckWinCondition();

            return true;
        }

        public List<Point> GetPossibleChickenMoves(int row, int col)
        {
            var moves = new List<Point>();

            if (board[row, col] != CellType.Chicken)
                return moves;

            // Куры могут двигаться вверх, влево и вправо
            // Вверх
            int newRow = row - 1;
            int newCol = col;
            if (IsValidPosition(newRow, newCol) && board[newRow, newCol] == CellType.Empty)
            {
                moves.Add(new Point(newCol, newRow));
            }

            // Влево
            newRow = row;
            newCol = col - 1;
            if (IsValidPosition(newRow, newCol) && board[newRow, newCol] == CellType.Empty)
            {
                moves.Add(new Point(newCol, newRow));
            }

            // Вправо
            newRow = row;
            newCol = col + 1;
            if (IsValidPosition(newRow, newCol) && board[newRow, newCol] == CellType.Empty)
            {
                moves.Add(new Point(newCol, newRow));
            }

            return moves;
        }
        private List<Point> GetChickenPositions()
        {
            var chickens = new List<Point>();
            for (int i = 0; i < BoardSize; i++)
            {
                for (int j = 0; j < BoardSize; j++)
                {
                    if (board[i, j] == CellType.Chicken)
                    {
                        chickens.Add(new Point(j, i));
                    }
                }
            }
            return chickens;
        }
        #endregion
// v Foxes v
#region FoxFinder
        public List<Point> GetPossibleFoxMoves(int row, int col)
        {
            var moves = new List<Point>();

            if (board[row, col] != CellType.Fox)
                return moves;

            // Проверяем обычные ходы (влево, вправо, вверх, вниз)
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int newRow = row + dy[i];
                int newCol = col + dx[i];

                if (IsValidPosition(newRow, newCol) && board[newRow, newCol] == CellType.Empty)
                {
                    moves.Add(new Point(newCol, newRow));
                }
            }

            return moves;
        }
        private List<Move> FindAllEatingMoves()
        {
            var allEatingMoves = new List<Move>();
            var foxPositions = GetFoxPositions();

            foreach (var fox in foxPositions)
            {
                var moves = FindEatingMovesForFox(fox);
                allEatingMoves.AddRange(moves);
            }

            return allEatingMoves;
        }
        private List<Point> GetFoxPositions()
        {
            var foxes = new List<Point>();
            for (int i = 0; i < BoardSize; i++)
            {
                for (int j = 0; j < BoardSize; j++)
                {
                    if (board[i, j] == CellType.Fox)
                    {
                        foxes.Add(new Point(j, i));
                    }
                }
            }
            return foxes;
        }
        private List<Move> FindEatingMovesForFox(Point foxPos, List<Point> alreadyEaten = null)
        {
            var moves = new List<Move>();
            if (alreadyEaten == null)
                alreadyEaten = new List<Point>();

            int[] dx = { -2, 2, 0, 0 };
            int[] dy = { 0, 0, -2, 2 };
            int[] dxChicken = { -1, 1, 0, 0 };
            int[] dyChicken = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int jumpRow = foxPos.Y + dy[i];
                int jumpCol = foxPos.X + dx[i];
                int chickenRow = foxPos.Y + dyChicken[i];
                int chickenCol = foxPos.X + dxChicken[i];

                Point chickenPos = new Point(chickenCol, chickenRow);
                Point jumpPos = new Point(jumpCol, jumpRow);

                if (IsValidPosition(jumpRow, jumpCol) &&
                    board[chickenRow, chickenCol] == CellType.Chicken &&
                    board[jumpRow, jumpCol] == CellType.Empty &&
                    !alreadyEaten.Contains(chickenPos))
                {

                    // Создаем временную доску
                    var tempBoard = (CellType[,])board.Clone();
                    tempBoard[foxPos.Y, foxPos.X] = CellType.Empty;
                    tempBoard[chickenRow, chickenCol] = CellType.Empty;
                    tempBoard[jumpRow, jumpCol] = CellType.Fox;

                    // Сохраняем ориг.доску и заменяем
                    var originalBoard = board;
                    board = tempBoard;

                    // Рекурсивно ищем продолжение
                    var newEaten = new List<Point>(alreadyEaten) { chickenPos };
                    var continuationMoves = FindEatingMovesForFox(jumpPos, newEaten);

                    // Восстанавливаем ориг.доску
                    board = originalBoard;

                    if (continuationMoves.Count > 0)
                    {
                        // Продолжение
                        foreach (var contMove in continuationMoves)
                        {
                            var move = new Move(foxPos, contMove.To);
                            move.EatenChickens.Add(chickenPos);
                            move.EatenChickens.AddRange(contMove.EatenChickens);
                            moves.Add(move);
                        }
                    }
                    else
                    {
                        // Конечный ход в цепочке
                        var move = new Move(foxPos, jumpPos);
                        move.EatenChickens.Add(chickenPos);
                        moves.Add(move);
                    }
                }
            }

            return moves;
        }
        #endregion
// ^stuff that foxes use in order for foxes to find stuff   
#region FoxMovement
        public void MakeAIMove()
        {
            if (gameOver || !isFoxTurn) return;

            // Ищем все возможные ходы с поеданием
            var eatingMoves = FindAllEatingMoves();

            if (eatingMoves.Count > 0)
            {
                // Выбираем ход с самой длинной цепочкой поедания
                var bestMove = eatingMoves.OrderByDescending(m => m.ChainLength)
                                        .ThenBy(m => m.EatenChickens.Count)
                                        .FirstOrDefault();
                if (bestMove != null)
                {
                    if (bestMove.ChainLength > 1)
                    {
                        PrepareEatingChain(bestMove);
                        ExecuteNextChainMove();
                    }
                    else
                    {
                        // Одиночное поедание
                        ExecuteAIMove(bestMove);
                        CheckWinCondition();
                    }
                    return;
                }
            }

            // Если нет ходов с поеданием, делаем стратегический ход
            MakeStrategicAIMove();

            CheckWinCondition();
        }

        private void PrepareEatingChain(Move chainMove)
        {
            eatingChain.Clear();

            // Разбиваем цепочку на отдельные ходы
            Point currentPos = chainMove.From;
            foreach (var chicken in chainMove.EatenChickens)
            {
                // Вычисляем позицию прыжка для этой курицы
                int jumpRow = currentPos.Y + 2 * (chicken.Y - currentPos.Y);
                int jumpCol = currentPos.X + 2 * (chicken.X - currentPos.X);
                Point jumpPos = new Point(jumpCol, jumpRow);

                var singleMove = new Move(currentPos, jumpPos);
                singleMove.EatenChickens.Add(chicken);
                eatingChain.Enqueue(singleMove);

                currentPos = jumpPos;
            }

            isExecutingChain = true;
        }

        public void ExecuteNextChainMove()
        {
            var nextMove = eatingChain.Dequeue();
            ExecuteSingleEatingMove(nextMove);
            if (eatingChain.Count == 0)
            {
                isExecutingChain = false;
                isFoxTurn = false;
                CheckWinCondition();
                return;
            }

            

            // Проверяем победу после каждого съедания
            CheckWinCondition();
        }

        private void ExecuteSingleEatingMove(Move move)
        {
            // Перемещаем лису
            board[move.From.Y, move.From.X] = CellType.Empty;
            board[move.To.Y, move.To.X] = CellType.Fox;

            // Убираем съеденную курицу
            foreach (var chicken in move.EatenChickens)
            {
                board[chicken.Y, chicken.X] = CellType.Empty;
            }

            eatenChickens += move.EatenChickens.Count;
        }

        private void ExecuteAIMove(Move move)
        {
            // Перемещаем
            board[move.From.Y, move.From.X] = CellType.Empty;
            board[move.To.Y, move.To.X] = CellType.Fox;

            // Убираем кур
            foreach (var chicken in move.EatenChickens)
            {
                board[chicken.Y, chicken.X] = CellType.Empty;
            }

            eatenChickens += move.EatenChickens.Count;
            isFoxTurn = false;
        }
        private void MakeStrategicAIMove()
        {
            var foxPositions = GetFoxPositions();
            var allPossibleMoves = new List<Move>();

            // Собираем все возможные ходы
            foreach (var fox in foxPositions)
            {
                var moves = GetPossibleFoxMoves(fox.Y, fox.X);
                foreach (var move in moves)
                {
                    var strategicMove = new Move(fox, move);
                    strategicMove.ThreatScore = CalculateThreatScore(strategicMove);
                    allPossibleMoves.Add(strategicMove);
                }
            }

            if (allPossibleMoves.Count > 0)
            {
                // Выбираем ход, что поставит кур в наибольшую угрозу
                var bestMove = allPossibleMoves.OrderByDescending(m => m.ThreatScore)
                                             .ThenBy(m => CalculateDistanceToChickens(m.To))
                                             .FirstOrDefault();

                if (bestMove != null)
                {
                    board[bestMove.From.Y, bestMove.From.X] = CellType.Empty;
                    board[bestMove.To.Y, bestMove.To.X] = CellType.Fox;

                    isFoxTurn = false;
                }
            }
        }
        #endregion
// ^stuff that foxes use in order for foxes to move around
#region FoxScoring
        private int CalculateThreatScore(Move move)
        {
            int score = 0;
            Point newPos = move.To;

            // Проверяем, сколько кур можно съесть с новой позиции
            int[] dx = { -2, 2, 0, 0 };
            int[] dy = { 0, 0, -2, 2 };
            int[] dxChicken = { -1, 1, 0, 0 };
            int[] dyChicken = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int jumpRow = newPos.Y + dy[i];
                int jumpCol = newPos.X + dx[i];
                int chickenRow = newPos.Y + dyChicken[i];
                int chickenCol = newPos.X + dxChicken[i];

                if (IsValidPosition(jumpRow, jumpCol) &&
                    board[chickenRow, chickenCol] == CellType.Chicken &&
                    board[jumpRow, jumpCol] == CellType.Empty)
                {
                    score += 10; // Высокий балл за непосредственную угрозу съедания
                }
            }

            // Добавляем баллы за близость к курицам
            score += CalculateProximityScore(newPos);

            // Добавляем баллы за позиционное преимущество
            score += CalculatePositionalAdvantage(newPos);

            return score;
        }

        private int CalculateProximityScore(Point foxPos)
        {
            int score = 0;
            var chickenPositions = GetChickenPositions();

            foreach (var chicken in chickenPositions)
            {
                int distance = Math.Abs(foxPos.X - chicken.X) + Math.Abs(foxPos.Y - chicken.Y);
                if (distance <= 2)
                {
                    score += (3 - distance); // Близкие куры получают больше баллов
                }
            }

            return score;
        }

        private int CalculatePositionalAdvantage(Point foxPos)
        {
            int score = 0;

            // Лисы в центре имеют лучшее позиционное преимущество
            int centerX = 3;
            int centerY = 3;
            int distanceToCenter = Math.Abs(foxPos.X - centerX) + Math.Abs(foxPos.Y - centerY);
            score += (BoardSize - distanceToCenter);

            // Лисы ближе к верху доски получают больше очков(т.к туда стремятся курицы)
            score += (BoardSize - foxPos.Y);
            return score;
        }

        private int CalculateDistanceToChickens(Point foxPos)
        {
            var chickenPositions = GetChickenPositions();
            if (chickenPositions.Count == 0) return 0;

            int minDistance = int.MaxValue;
            foreach (var chicken in chickenPositions)
            {
                int distance = Math.Abs(foxPos.X - chicken.X) + Math.Abs(foxPos.Y - chicken.Y);
                if (distance < minDistance)
                {
                    minDistance = distance;
                }
            }

            return minDistance;
        }
        #endregion
// ^stuff that exists for sole purpose of foxes not being dumb
    }
}