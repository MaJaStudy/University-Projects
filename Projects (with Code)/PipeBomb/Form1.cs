using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PipeBomb
{
    public partial class Form1 : Form
    {
        GameLogic gameLogic;
        Point selectedChicken = Point.Empty;
        bool isChickenSelected = false;
        List<Point> possibleMoves = new List<Point>();
        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            gameLogic = new GameLogic();
            ExpandDomain();
            UpdateBoard();
            UpdateStatus();
            timer1.Stop();
            timer2.Stop();
            SetDgvEnabledState(true);
        }

        private void ExpandDomain() //Подготовка игральной доски
        {
            int size = GameLogic.BoardSize;
            dgv1.RowCount = size;
            dgv1.ColumnCount = size;
            int h = dgv1.Size.Width / dgv1.ColumnCount;
            for (int i = 0; i < size; i++)
            {
                dgv1.Rows[i].Height = h - 10;
                dgv1.Columns[i].Width = h;
            }
        }
        private void UpdateBoard() //Обновление доски во всех смыслах после каждого действия.
        {
            for (int i = 0; i < GameLogic.BoardSize; i++)
            {
                for (int j = 0; j < GameLogic.BoardSize; j++)
                {
                    if (!gameLogic.IsValidPosition(i, j))
                    {
                        dgv1.Rows[i].Cells[j].Style.BackColor = Color.Gray;
                        dgv1.Rows[i].Cells[j].Value = "";

                        continue;
                    }
                    bool winFields = (i < 3) && (j >= 2 && j <= 4);

                    var cellType = gameLogic.Board[i, j];

                    bool isPossibleMove = possibleMoves.Contains(new Point(j, i));

                    Color backgroundColor;

                    if (winFields) backgroundColor = Color.LightGray;
                    //else if (isPossibleMove) backgroundColor = Color.LightGreen;
                    else
                    {
                        backgroundColor = Color.White;
                    }

                    switch (cellType)
                    {
                        case CellType.Empty:
                            dgv1.Rows[i].Cells[j].Style.BackColor = backgroundColor;
                            if (isPossibleMove)
                                dgv1.Rows[i].Cells[j].Style.BackColor = Color.LightGreen;
                            dgv1.Rows[i].Cells[j].Value = isPossibleMove ? GetMoveDirectionSymbol(selectedChicken, new Point(j, i)) : "";
                            break;
                        case CellType.Chicken:
                            dgv1.Rows[i].Cells[j].Style.BackColor = isChickenSelected && selectedChicken.X == j && selectedChicken.Y == i ? Color.Green : Color.YellowGreen;
                            dgv1.Rows[i].Cells[j].Value = "🐔";
                            break;
                        case CellType.Fox:
                            dgv1.Rows[i].Cells[j].Style.BackColor = Color.LightCoral;
                            dgv1.Rows[i].Cells[j].Value = "🦊";
                            break;
                    }
                }
            }
        }
        private void UpdateStatus() // Статус в имени окна, так же отвечает за победу.
        {
            //string status = gameLogic.IsFoxTurn ? "Ход лис (ИИ)" : "Ход кур";
            //status += $"; Съедено кур: {gameLogic.EatenChickens}/12";

            //string winner = gameLogic.CheckWinCondition();
            //if (!string.IsNullOrEmpty(winner))
            //{
            //    MessageBox.Show(winner, "Игра окончена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    dgv1.Enabled = false;
            //    status = winner;
            //}
            //this.Text = $"Лисы и Куры - {status}";

            string status;

            if (gameLogic.GameOver)
            {
                status = $"Игра окончена! {gameLogic.Winner}";
                SetDgvEnabledState(false);
            }
            else if (gameLogic.IsExecutingChain)
            {
                status = "Лиса ест куриц...";
            }
            else
            {
                status = gameLogic.IsFoxTurn ? "Ход лис (ИИ)..." : "Ход кур...";
                status += $"\nСъедено кур: {gameLogic.EatenChickens}/12";
            }

            this.Text = $"Лисы и Куры - {status}";
        }
        private string GetMoveDirectionSymbol(Point from, Point to)
        {
            if (to.Y < from.Y) return "↑";
            if (to.X < from.X) return "←";
            if (to.X > from.X) return "→";
            return "•"; //fallback на случай непредвиденных ошибок
        }

        private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (gameLogic.GameOver || gameLogic.IsExecutingChain) return;

            //dgv1.ClearSelection();
            int row = e.RowIndex;
            int col = e.ColumnIndex;

            if (!gameLogic.IsValidPosition(row, col)) return;

            // Ход кур
            if (gameLogic.Board[row, col] == CellType.Chicken)
            {
                Point clickedChicken = new Point(col, row);

                // Отмена выделения при нажатии на уже выбранную курицу. Иначе - отображаем перемещение
                if (isChickenSelected && selectedChicken.X == clickedChicken.X && selectedChicken.Y == clickedChicken.Y) 
                {
                    isChickenSelected = false;
                    selectedChicken = Point.Empty;
                    possibleMoves.Clear();
                }
                else
                {
                    selectedChicken = clickedChicken;
                    isChickenSelected = true;
                    possibleMoves = gameLogic.GetPossibleChickenMoves(row, col);
                }

                UpdateBoard();
            }
            else if (isChickenSelected && gameLogic.Board[row, col] == CellType.Empty)
            {
                // Пытаемся переместить выбранную курицу
                if (gameLogic.MoveChicken(selectedChicken.Y, selectedChicken.X, row, col))
                {
                    isChickenSelected = false;
                    selectedChicken = Point.Empty;
                    possibleMoves.Clear();
                    UpdateBoard();
                    //UpdateStatus();

                    // После хода кур автоматически ходит ИИ
                    if (gameLogic.IsFoxTurn)
                    {
                        timer1.Start();
                    }
                }
            }
        }

        private void SetDgvEnabledState(bool enabled)
        {
            dgv1.Enabled = enabled;

            if (!enabled)
            {
                // Добавляем эффект "затемнения" для визуального отключения
                dgv1.DefaultCellStyle.BackColor = Color.LightGray;
                dgv1.DefaultCellStyle.SelectionBackColor = Color.LightGray;
                dgv1.DefaultCellStyle.SelectionForeColor = Color.DarkGray;
                dgv1.BackgroundColor = Color.LightGray;
                button1.Visible = true;
            }
            else
            {
                // Восстанавливаем нормальные цвета
                dgv1.DefaultCellStyle.BackColor = Color.White;
                dgv1.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
                dgv1.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
                dgv1.BackgroundColor = SystemColors.Control;
                button1.Visible = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgv1.ClearSelection();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SetDgvEnabledState(true);
            timer1.Stop();
            gameLogic.ResetGame();
            isChickenSelected = false;
            selectedChicken = Point.Empty;
            possibleMoves.Clear();
            UpdateBoard();
            UpdateStatus();
        }

        private void TruthToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("На создание этой игры ушёл весь бюджет г.Саратов", "Правда", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgv1_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgv1.ClearSelection();
        }

        private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dgv1_CellClick(sender, e); //чтобы выключить задержку из за потенциального двойного нажатия.
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            if (gameLogic.GameOver) return;

            gameLogic.MakeAIMove();
            UpdateBoard();
            UpdateStatus();
            possibleMoves.Clear();

            if (gameLogic.HasPendingChain)
            {
                timer2.Start();
            }
            else if (!gameLogic.GameOver && gameLogic.IsFoxTurn)
            {
                timer1.Start();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();

            // Проверяем, не окончена ли игра
            if (gameLogic.GameOver) return;

            // Выполняем следующий ход в цепочке
            gameLogic.ExecuteNextChainMove();
            UpdateBoard();
            UpdateStatus();

            // Если в цепочке еще есть ходы, продолжаем
            if (gameLogic.HasPendingChain && !gameLogic.GameOver)
            {
                timer2.Start();
            }
        }
    }
}
