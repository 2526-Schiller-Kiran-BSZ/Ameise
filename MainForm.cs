using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Ameise
{
    public enum GridFieldState
    {
        Empty,
        Nest,
        Food,
        Ant
    }

    public partial class MainForm : Form
    {
        private readonly AntSimulationGrid _grid;
        private readonly Ant _ant;
        private readonly System.Windows.Forms.Timer _simulationTimer;
        private readonly Random _random = new Random();

        private const int CELL_SIZE = 40;
        private const int GRID_PADDING = 10;

        private int _foodInNest = 0;
        private int _totalFoodCollected = 0;
        private int _stepsTaken = 0;
        private bool _isRunning = false;

        public MainForm()
        {
            InitializeComponent();
            this.Text = "Ant Foraging Simulation";
            this.DoubleBuffered = true;

            _grid = new AntSimulationGrid();
            _ant = new Ant(_grid.NestLocation);

            _simulationTimer = new System.Windows.Forms.Timer
            {
                Interval = 200
            };
            _simulationTimer.Tick += SimulationTimer_Tick;

            this.ClientSize = new Size(
                (CELL_SIZE * AntSimulationGrid.GRID_SIZE) + (2 * GRID_PADDING) + 250,
                (CELL_SIZE * AntSimulationGrid.GRID_SIZE) + (2 * GRID_PADDING) + 50
            );
        }

        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            if (!_isRunning) return;

            _stepsTaken++;

            if (_ant.HasFood)
            {
                MoveAntToNest();
            }
            else
            {
                SearchForFood();
            }

            UpdateStats();
            drawingPanel.Invalidate();
        }

        /// <summary>
        /// Handles the ant's behavior when it is carrying food.
        /// It calculates the path to the nest once and follows it.
        /// </summary>
        private void MoveAntToNest()
        {
            // If the ant is at the nest, drop the food.
            if (_ant.Position.Equals(_grid.NestLocation))
            {
                _foodInNest += _ant.FoodCarryingCapacity;
                _totalFoodCollected += _ant.FoodCarryingCapacity;
                _ant.DropFood();
                return;
            }

            // If path to nest is not yet calculated or is finished, calculate it.
            if (_ant.CurrentPath.Count == 0)
            {
                _ant.FindPathTo(_grid.NestLocation, _grid.GridData, AntSimulationGrid.GRID_SIZE);
            }

            _ant.FollowPath();
        }

        /// <summary>
        /// Handles the ant's behavior when it is searching for food.
        /// It moves randomly and checks if it has found a food source.
        /// </summary>
        private void SearchForFood()
        {
            MoveAntRandomly();

            FoodSource foundFood = _grid.GetFoodSourceAt(_ant.Position);
            if (foundFood != null && foundFood.Amount > 0)
            {
                _ant.PickUpFood();
                foundFood.Amount -= _ant.FoodCarryingCapacity;
                _grid.RemoveEmptyFoodSources();
            }
        }

        private void MoveAntRandomly()
        {
            Point newPosition = _ant.Position;
            int direction = _random.Next(4); // 0: up, 1: down, 2: left, 3: right

            switch (direction)
            {
                case 0: newPosition.Y--; break; // Up
                case 1: newPosition.Y++; break; // Down
                case 2: newPosition.X--; break; // Left
                case 3: newPosition.X++; break; // Right
            }

            // Keep ant within grid boundaries.
            if (newPosition.X >= 0 && newPosition.X < AntSimulationGrid.GRID_SIZE &&
                newPosition.Y >= 0 && newPosition.Y < AntSimulationGrid.GRID_SIZE)
            {
                _ant.Position = newPosition;
            }
        }

        private void UpdateStats()
        {
            txtFoodInNest.Text = _foodInNest.ToString();
            txtTotalFoodCollected.Text = _totalFoodCollected.ToString();
            txtStepsTaken.Text = _stepsTaken.ToString();
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw grid cells
            for (int x = 0; x < AntSimulationGrid.GRID_SIZE; x++)
            {
                for (int y = 0; y < AntSimulationGrid.GRID_SIZE; y++)
                {
                    Rectangle rect = new Rectangle(x * CELL_SIZE, y * CELL_SIZE, CELL_SIZE, CELL_SIZE);
                    Brush brush;
                    string text = "";

                    if (_grid.NestLocation.X == x && _grid.NestLocation.Y == y)
                    {
                        brush = Brushes.Red; // Nest
                        text = "Nest";
                        if (_foodInNest > 0) text += $" ({_foodInNest})";
                    }
                    else
                    {
                        FoodSource fs = _grid.GetFoodSourceAt(new Point(x, y));
                        if (fs != null && fs.Amount > 0)
                        {
                            brush = Brushes.Yellow; // Food
                            text = $"Food ({fs.Amount})";
                        }
                        else
                        {
                            brush = Brushes.Green; // Empty
                        }
                    }

                    g.FillRectangle(brush, rect);
                    g.DrawRectangle(Pens.Black, rect);

                    if (!string.IsNullOrEmpty(text))
                    {
                        using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        using (Font font = new Font("Arial", 8))
                        {
                            g.DrawString(text, font, Brushes.Black, rect, sf);
                        }
                    }
                }
            }

            // Draw the ant
            Rectangle antRect = new Rectangle(_ant.Position.X * CELL_SIZE, _ant.Position.Y * CELL_SIZE, CELL_SIZE, CELL_SIZE);
            g.FillEllipse(Brushes.SaddleBrown, antRect);
            g.DrawEllipse(Pens.Black, antRect);

            if (_ant.HasFood)
            {
                Rectangle foodOnAntRect = new Rectangle(antRect.X + CELL_SIZE / 4, antRect.Y + CELL_SIZE / 4, CELL_SIZE / 2, CELL_SIZE / 2);
                g.FillEllipse(Brushes.White, foodOnAntRect);
                g.DrawEllipse(Pens.DarkGray, foodOnAntRect);
            }
        }

        private void btnLoadFood_Click(object sender, EventArgs e)
        {
            _grid.AddFoodSource((int)numXPos.Value, (int)numYPos.Value, (int)numAmount.Value);
            drawingPanel.Invalidate();
        }

        private void trackBarSpeed_ValueChanged(object sender, EventArgs e)
        {
            _simulationTimer.Interval = trackBarSpeed.Value;
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            _isRunning = true;
            _simulationTimer.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _isRunning = false;
            _simulationTimer.Stop();
        }

        private void btnGoHome_Click(object sender, EventArgs e)
        {
            _ant.Position = _grid.NestLocation;
            _ant.DropFood();
            drawingPanel.Invalidate();
        }

        private void btnSpawnRandomFood_Click(object sender, EventArgs e)
        {
            // Use the amount from the NumericUpDown control.
            int amount = (int)numAmount.Value;
            _grid.SpawnRandomFoodSource(amount);
            drawingPanel.Invalidate(); // Redraw the panel to show the new food.
        }
    }
}