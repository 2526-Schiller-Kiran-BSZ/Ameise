using System; // Added for Random
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms; // Added for MessageBox

namespace Ameise
{
    public class AntSimulationGrid
    {
        public const int GRID_SIZE = 11;
        public GridFieldState[,] GridData { get; }
        public Point NestLocation { get; }
        public List<FoodSource> FoodSources { get; } = new List<FoodSource>();

        // --- NEW ---
        // A single Random instance for the class to avoid reseeding.
        private readonly Random _random = new Random();

        public AntSimulationGrid()
        {
            GridData = new GridFieldState[GRID_SIZE, GRID_SIZE];

            for (int i = 0; i < GRID_SIZE; i++)
            {
                for (int j = 0; j < GRID_SIZE; j++)
                {
                    GridData[i, j] = GridFieldState.Empty;
                }
            }

            NestLocation = new Point(GRID_SIZE / 2, GRID_SIZE / 2);
            GridData[NestLocation.X, NestLocation.Y] = GridFieldState.Nest;
        }

        public void AddFoodSource(int x, int y, int amount)
        {
            if (x < 0 || x >= GRID_SIZE || y < 0 || y >= GRID_SIZE || GridData[x, y] == GridFieldState.Nest)
            {
                MessageBox.Show("Invalid food source position or position is the nest.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FoodSource existingFood = FoodSources.FirstOrDefault(f => f.Location.X == x && f.Location.Y == y);
            if (existingFood != null)
            {
                existingFood.Amount += amount;
            }
            else
            {
                FoodSources.Add(new FoodSource(x, y, amount));
                GridData[x, y] = GridFieldState.Food;
            }
        }

        // --- NEW METHOD ---
        /// <summary>
        /// Finds a random empty spot on the grid and adds a food source there.
        /// </summary>
        /// <param name="amount">The amount of food to add.</param>
        public void SpawnRandomFoodSource(int amount)
        {
            // Failsafe to prevent an infinite loop if the grid is full.
            int maxTries = GRID_SIZE * GRID_SIZE;
            for (int i = 0; i < maxTries; i++)
            {
                int x = _random.Next(GRID_SIZE);
                int y = _random.Next(GRID_SIZE);

                // Check if the random spot is empty.
                if (GridData[x, y] == GridFieldState.Empty)
                {
                    AddFoodSource(x, y, amount);
                    return; // Exit after successfully adding food.
                }
            }
            // Optional: Handle the case where no empty spot was found.
            MessageBox.Show("Could not find an empty spot to spawn food.", "Grid Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public FoodSource GetFoodSourceAt(Point location)
        {
            return FoodSources.FirstOrDefault(f => f.Location.Equals(location));
        }

        public void RemoveEmptyFoodSources()
        {
            var emptyFoodSources = FoodSources.Where(f => f.Amount <= 0).ToList();
            if (emptyFoodSources.Any())
            {
                foreach (var food in emptyFoodSources)
                {
                    GridData[food.Location.X, food.Location.Y] = GridFieldState.Empty;
                }
                FoodSources.RemoveAll(f => f.Amount <= 0);
            }
        }
    }
}