using System;
using System.Drawing;
using System.Collections.Generic;

namespace Maze2D
{
    public enum Direction { Up, Down, Left, Right }

    public class MazeGame
    {
        private int[,] maze = null!;
        private Player player = null!;
        private List<NPC> npcs = null!;
        private readonly Random random;
        private int width, height;

        public MazeGame(int width, int height)
        {
            this.width = width;
            this.height = height;
            random = new Random();
            GenerateMaze();
            InitializeCharacters();
        }

        private void GenerateMaze()
        {
            maze = new int[width, height];
            // Initialize with walls
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    maze[x, y] = 1; // 1 represents wall

            // Use recursive backtracking to generate the maze
            GeneratePath(1, 1);

            // Create entrance and exit
            maze[1, 1] = 0; // entrance
            maze[width - 2, height - 2] = 0; // exit
        }

        private void GeneratePath(int x, int y)
        {
            maze[x, y] = 0; // 0 represents path

            Direction[] directions = { Direction.Up, Direction.Down, Direction.Left, Direction.Right };
            ShuffleArray(directions);

            foreach (Direction dir in directions)
            {
                int newX = x + (dir == Direction.Right ? 2 : (dir == Direction.Left ? -2 : 0));
                int newY = y + (dir == Direction.Down ? 2 : (dir == Direction.Up ? -2 : 0));

                if (newX > 0 && newX < width - 1 && newY > 0 && newY < height - 1 && maze[newX, newY] == 1)
                {
                    maze[x + (dir == Direction.Right ? 1 : (dir == Direction.Left ? -1 : 0)),
                         y + (dir == Direction.Down ? 1 : (dir == Direction.Up ? -1 : 0))] = 0;
                    GeneratePath(newX, newY);
                }
            }
        }

        private void ShuffleArray<T>(T[] array)
        {
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        private void InitializeCharacters()
        {
            // Initialize player at the entrance
            player = new Player(1, 1);

            // Initialize NPCs
            npcs = new List<NPC>();
            for (int i = 0; i < 3; i++) // Create 3 NPCs
            {
                int x, y;
                do
                {
                    x = random.Next(1, width - 1);
                    y = random.Next(1, height - 1);
                } while (maze[x, y] != 0 || IsPositionOccupied(x, y));

                npcs.Add(new NPC(x, y));
            }
        }

        private bool IsPositionOccupied(int x, int y)
        {
            if (player.X == x && player.Y == y) return true;
            foreach (var npc in npcs)
                if (npc.X == x && npc.Y == y) return true;
            return false;
        }

        public void MovePlayer(Direction direction)
        {
            int newX = player.X + (direction == Direction.Right ? 1 : (direction == Direction.Left ? -1 : 0));
            int newY = player.Y + (direction == Direction.Down ? 1 : (direction == Direction.Up ? -1 : 0));

            if (IsValidMove(newX, newY))
            {
                player.X = newX;
                player.Y = newY;
            }
        }

        public void UpdateNPCs()
        {
            foreach (var npc in npcs)
            {
                Direction[] possibleMoves = { Direction.Up, Direction.Down, Direction.Left, Direction.Right };
                List<Direction> validMoves = new List<Direction>();

                foreach (Direction dir in possibleMoves)
                {
                    int newX = npc.X + (dir == Direction.Right ? 1 : (dir == Direction.Left ? -1 : 0));
                    int newY = npc.Y + (dir == Direction.Down ? 1 : (dir == Direction.Up ? -1 : 0));

                    if (IsValidMove(newX, newY) && !IsPositionOccupied(newX, newY))
                        validMoves.Add(dir);
                }

                if (validMoves.Count > 0)
                {
                    Direction moveDir = validMoves[random.Next(validMoves.Count)];
                    npc.X += (moveDir == Direction.Right ? 1 : (moveDir == Direction.Left ? -1 : 0));
                    npc.Y += (moveDir == Direction.Down ? 1 : (moveDir == Direction.Up ? -1 : 0));
                }
            }
        }

        private bool IsValidMove(int x, int y)
        {
            return x >= 0 && x < width && y >= 0 && y < height && maze[x, y] == 0;
        }

        public void Draw(Graphics g, int cellSize)
        {
            // Draw maze
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (maze[x, y] == 1)
                    {
                        g.FillRectangle(Brushes.Black, x * cellSize, y * cellSize, cellSize, cellSize);
                    }
                }
            }

            // Draw player
            g.FillEllipse(Brushes.Blue, player.X * cellSize, player.Y * cellSize, cellSize, cellSize);

            // Draw NPCs
            foreach (var npc in npcs)
            {
                g.FillEllipse(Brushes.Red, npc.X * cellSize, npc.Y * cellSize, cellSize, cellSize);
            }

            // Draw exit
            g.FillRectangle(Brushes.Green, (width - 2) * cellSize, (height - 2) * cellSize, cellSize, cellSize);
        }
    }
}