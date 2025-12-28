using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird_Game
{
    public partial class Form1 : Form
    {
        int pipeSpeed = 5;
        int gravity = 5;
        int score = 0;
        Random rand = new Random();
        bool gameOver = false;

        public Form1()
        {
            InitializeComponent();

            btnRestart.Visible = false;
            btnRestart.Enabled = true;

            
            btnRestart.Click += btnRestart_Click;
            btnRestart.BringToFront();

           
            this.KeyDown += gamekeyisdown;
            this.KeyUp += gamekeyisup;

            
            gameTimer.Tick += gameTimerEvent;
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            flappyBird.Top += gravity;
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;
            scoreText.Text = "Score: " + score;

            if (pipeBottom.Left < -50)
            {
                pipeBottom.Left = 800;
                score++;
            }

            if (pipeTop.Left < -80)
            {
                pipeTop.Left = 950;
                score++;
            }

            Rectangle birdRect = flappyBird.Bounds;
            Rectangle pipeTopRect = pipeTop.Bounds;
            Rectangle pipeBottomRect = pipeBottom.Bounds;

            // Thoda buffer add karo (padding)
            pipeTopRect.Inflate(-5, -5);
            pipeBottomRect.Inflate(-5, -5);

            if (flappyBird.Bounds.IntersectsWith(pipeBottom.Bounds) ||
                flappyBird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flappyBird.Bounds.IntersectsWith(ground.Bounds) || flappyBird.Top < 0)
            {
                endGame();
                
            }

            if (score > 5)
            {
                pipeSpeed = 10;
                score += 2;
            }
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -15;
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 15;
            }
        }

        private void endGame()
        {
            if (gameOver) return;

            gameOver = true;
            gameTimer.Stop();
           

            btnRestart.Visible = true;
            btnRestart.Enabled = true;
            btnRestart.BringToFront();

            MessageBox.Show("Game Over!!!", "Flappy Bird");
        }



        private void RestartGame()
        {
            gameOver = false;

            btnRestart.Visible = false;
            ground.Enabled = true;   // ✅ ENABLE AGAIN

            flappyBird.Top = this.ClientSize.Height / 2;
            flappyBird.Left = 100;

            pipeBottom.Left = 800;
            pipeTop.Left = 950;

            score = 0;
            scoreText.Text = "Score: 0";

            pipeSpeed = 5;
            gravity = 5;

            gameTimer.Start();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            MessageBox.Show("RESTART CLICKED");
            RestartGame();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;   // 🔑 MOST IMPORTANT LINE
            btnRestart.Visible = false;
        }

        private void pipeTop_Click(object sender, EventArgs e)
        {

        }
    }
}
