namespace flappy_bird
{
    public partial class FlappyBird : Form
    {
        int gravity = 8;
        int score = 0;
        int pipeSpeed = 15;
        public FlappyBird()
        {
            InitializeComponent();
        }

        private void gameTimerEvent_Tick(object sender, EventArgs e)
        {
            bird.Top += gravity;
            topPipe.Left -= pipeSpeed;
            redTopPipe.Left -= pipeSpeed;
            bottomPipe.Left -= pipeSpeed;
            redBottomPipe.Left -= pipeSpeed;


            if (topPipe.Left < -80)
            {
                topPipe.Left = this.ClientSize.Width;
                redTopPipe.Left = this.ClientSize.Width;
            }



            if (bottomPipe.Left < -80)
            {
                bottomPipe.Left = this.ClientSize.Width;
                redBottomPipe.Left = this.ClientSize.Width;
                score ++;
                ScoreText.Text = $"Score : {score}";
            }

            if (score > 4)
            {
                //add red pipe 
                redTopPipe.Visible = true;
                redBottomPipe.Visible = true;
                //remove default green pipe
                topPipe.Visible = false;
                bottomPipe.Visible = false;              
            }

            if(score > 8)
            {
                pipeSpeed = 20;
            }

            if(score > 10)
            {
                pipeSpeed = 25;
            }

            if (bird.Bounds.IntersectsWith(Ground.Bounds) ||
                bird.Bounds.IntersectsWith(topPipe.Bounds) ||
                bird.Bounds.IntersectsWith(bottomPipe.Bounds) ||
                bird.Top < 5
                )
            {
                endGame();
                restartBtn.Visible = true;
                exitBtn.Visible = true;
                gameOver.Visible = true;
            }
        }

        private void gameKeyDawn(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -18;

            }
        }

        private void gameKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 15;

            }

        }
        private void endGame()
        {
            gameTimerEvent.Stop();
        }

        private void restartBtn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
