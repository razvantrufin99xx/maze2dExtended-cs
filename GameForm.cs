using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Maze2D
{
    public partial class GameForm : Form
    {
        private MazeGame game = null!;
        private System.Windows.Forms.Timer gameTimer = null!;
        private const int CELL_SIZE = 30;

        public GameForm()
        {
            InitializeComponents();
            InitializeGame();
        }

        private void InitializeComponents()
        {
            this.DoubleBuffered = true;
            this.ClientSize = new Size(600, 600);
            this.Text = "2D Maze Game";
            this.KeyPreview = true;
            this.KeyDown += GameForm_KeyDown;

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 50; // 50ms = 20fps
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        private void InitializeGame()
        {
            game = new MazeGame(20, 20); // 20x20 maze
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    game.MovePlayer(Direction.Up);
                    break;
                case Keys.Down:
                    game.MovePlayer(Direction.Down);
                    break;
                case Keys.Left:
                    game.MovePlayer(Direction.Left);
                    break;
                case Keys.Right:
                    game.MovePlayer(Direction.Right);
                    break;
            }
            this.Invalidate();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            game.UpdateNPCs();
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            game.Draw(e.Graphics, CELL_SIZE);
        }
    }
}