using System.Collections.Generic;
using System.Linq;

namespace Ameise
{
    public class Ant
    {
        public Point Position { get; set; }
        public bool HasFood { get; private set; }
        public int FoodCarryingCapacity { get; set; } = 1;
        public List<Point> CurrentPath { get; private set; } = new List<Point>();

        public Ant(Point startPosition)
        {
            Position = startPosition;
            HasFood = false;
        }

        public void PickUpFood()
        {
            HasFood = true;
            CurrentPath.Clear();
        }

        public void DropFood()
        {
            HasFood = false;
            CurrentPath.Clear();
        }

        /// <summary>
        /// Moves the ant to the next point in its current path.
        /// </summary>
        public void FollowPath()
        {
            if (CurrentPath.Count > 0)
            {
                Position = CurrentPath[0];
                CurrentPath.RemoveAt(0);
            }
        }

        /// <summary>
        /// Finds the shortest path to a target and updates the ant's CurrentPath.
        /// </summary>
        public void FindPathTo(Point target, GridFieldState[,] grid, int gridSize)
        {
            // Simple Breadth-First Search (BFS) implementation
            Queue<List<Point>> queue = new Queue<List<Point>>();
            HashSet<Point> visited = new HashSet<Point>();

            List<Point> initialPath = new List<Point> { Position };
            queue.Enqueue(initialPath);
            visited.Add(Position);

            int[] dx = { 0, 0, 1, -1 }; // Moves: right, left, down, up
            int[] dy = { 1, -1, 0, 0 };

            while (queue.Count > 0)
            {
                List<Point> currentPath = queue.Dequeue();
                Point current = currentPath.Last();

                if (current.Equals(target))
                {
                    currentPath.RemoveAt(0); // Remove the starting point from the path
                    CurrentPath = currentPath;
                    return;
                }

                for (int i = 0; i < 4; i++)
                {
                    Point next = new Point(current.X + dx[i], current.Y + dy[i]);

                    if (next.X >= 0 && next.X < gridSize &&
                        next.Y >= 0 && next.Y < gridSize &&
                        !visited.Contains(next))
                    {
                        visited.Add(next);
                        List<Point> newPath = new List<Point>(currentPath);
                        newPath.Add(next);
                        queue.Enqueue(newPath);
                    }
                }
            }

            CurrentPath = new List<Point>(); // No path found
        }
    }
}