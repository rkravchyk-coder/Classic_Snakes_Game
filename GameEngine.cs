using System;
using System.Collections.Generic;

namespace Classic_Snakes_Game
{
    public class GameEngine : IResettable
    {
        public List<SnakeSegment> Snake { get; private set; }
        public Food CurrentFood { get; private set; }
        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }
        public Direction CurrentDirection { get; private set; }

        private int gridWidth;
        private int gridHeight;
        private Random random;
        private Direction lastMovedDirection;

        public GameEngine(int gridWidth, int gridHeight)
        {
            this.gridWidth = gridWidth;
            this.gridHeight = gridHeight;
            this.random = new Random();
            StartNewGame();
        }
        public void Reset()
        {
            StartNewGame();
        }

        public void StartNewGame()
        {
            Snake = new List<SnakeSegment>();
            Snake.Add(new SnakeSegment(gridWidth / 2, gridHeight / 2, isHead: true));
            Score = 0;
            IsGameOver = false;
            CurrentDirection = Direction.Right;
            lastMovedDirection = Direction.None;
            GenerateFood();
        }

        public void SetDirection(Direction newDirection)
        {
            if (lastMovedDirection == Direction.Left && newDirection == Direction.Right) return;
            if (lastMovedDirection == Direction.Right && newDirection == Direction.Left) return;
            if (lastMovedDirection == Direction.Up && newDirection == Direction.Down) return;
            if (lastMovedDirection == Direction.Down && newDirection == Direction.Up) return;
            CurrentDirection = newDirection;
        }

        public void Update()
        {
            if (IsGameOver) return;
            MoveSnake();
            CheckCollisions();
        }

        private void MoveSnake()
        {
            for (int i = Snake.Count - 1; i > 0; i--)
            {
                Snake[i].X = Snake[i - 1].X;
                Snake[i].Y = Snake[i - 1].Y;
            }

            var head = Snake[0];
            switch (CurrentDirection)
            {
                case Direction.Up: head.Y--; break;
                case Direction.Down: head.Y++; break;
                case Direction.Left: head.X--; break;
                case Direction.Right: head.X++; break;
            }

            if (head.X < 0) head.X = gridWidth - 1;
            if (head.X >= gridWidth) head.X = 0;
            if (head.Y < 0) head.Y = gridHeight - 1;
            if (head.Y >= gridHeight) head.Y = 0;

            lastMovedDirection = CurrentDirection;
        }

        private void CheckCollisions()
        {
            var head = Snake[0];

            for (int i = 1; i < Snake.Count; i++)
            {
                if (head.X == Snake[i].X && head.Y == Snake[i].Y)
                {
                    IsGameOver = true;
                    return;
                }
            }

            if (head.X == CurrentFood.X && head.Y == CurrentFood.Y)
            {
                Score++;
                GrowSnake();
                GenerateFood();
            }
        }

        private void GrowSnake()
        {
            var tail = Snake[Snake.Count - 1];
            Snake.Add(new SnakeSegment(tail.X, tail.Y));
        }

        private void GenerateFood()
        {
            int newX, newY;
            bool onSnake;
            do
            {
                newX = random.Next(0, gridWidth);
                newY = random.Next(0, gridHeight);
                onSnake = false;
                foreach (var segment in Snake)
                {
                    if (segment.X == newX && segment.Y == newY)
                    {
                        onSnake = true;
                        break;
                    }
                }
            } while (onSnake);

            CurrentFood = new Food(newX, newY);
        }
    }
}