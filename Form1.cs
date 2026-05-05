using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Classic_Snakes_Game
{
    public partial class Form1 : Form
    {
        private GameEngine gameEngine;
        private int segmentSize = 16;
        private int highScore = 0;

        public Form1()
        {
            InitializeComponent();

            int gridWidth = picCanvas.Width / segmentSize;
            int gridHeight = picCanvas.Height / segmentSize;

            gameEngine = new GameEngine(gridWidth, gridHeight);

            this.KeyDown += KeyIsDown;
            picCanvas.Paint += UpdatePictureBoxGraphics;
            gameTimer.Tick += GameTimerEvent;
            startButton.Click += StartGame;
        }

        private void StartGame(object sender, EventArgs e)
        {
            ((IResettable)gameEngine).Reset();

            startButton.Enabled = false;
            txtScore.Text = "Score: 0";
            this.Focus();
            gameTimer.Start();
        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            gameEngine.Update();

            if (gameEngine.IsGameOver)
            {
                GameOver();
            }
            else
            {
                txtScore.Text = $"Score: {gameEngine.Score}";
                picCanvas.Invalidate();
            }
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left: gameEngine.SetDirection(Direction.Left); break;
                case Keys.Right: gameEngine.SetDirection(Direction.Right); break;
                case Keys.Up: gameEngine.SetDirection(Direction.Up); break;
                case Keys.Down: gameEngine.SetDirection(Direction.Down); break;
            }
        }

        private void UpdatePictureBoxGraphics(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;

            if (gameEngine.Snake == null) return;

            foreach (var segment in gameEngine.Snake)
            {
                segment.Draw(canvas, segmentSize);
            }

            gameEngine.CurrentFood?.Draw(canvas, segmentSize);
        }

        private void GameOver()
        {
            gameTimer.Stop();
            startButton.Enabled = true;

            if (gameEngine.Score > highScore)
            {
                highScore = gameEngine.Score;
                txtHighScore.Text = $"High Score:\n{highScore}";
                txtHighScore.ForeColor = Color.Maroon;
            }

            MessageBox.Show(
                $"Гра закінчена! Ваш рахунок: {gameEngine.Score}",
                "Кінець",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}