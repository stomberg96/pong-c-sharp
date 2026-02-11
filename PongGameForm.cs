namespace Pong_Game_C_
{
    public partial class PongGameForm : Form
    {

        int ballXSpeed = 4;
        int ballYSpeed = 4;
        int speed = 2;
        Random random = new Random();
        bool goDown, goUp;
        int computerSpeedChange = 50;
        int playerScore = 0;
        int computerScore = 0;
        int playerSpeed = 8;
        int[] computerSpeedArray = { 5, 6, 8, 9 };
        int[] ballSpeedArray = { 10, 9, 8, 11, 12 };

        public PongGameForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Ball_Click(object sender, EventArgs e)
        {

        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            ball.Top -= ballYSpeed;
            ball.Left -= ballXSpeed;

            this.Text = "Player Score: " + playerScore + " -- Computer Score: " + computerScore;

            if (ball.Top < 0 || ball.Bottom > this.ClientSize.Height)
            {
                ballYSpeed = -ballYSpeed;
            }
            if (ball.Left < -2)
            {
                ball.Left = 300;
                ballXSpeed = -ballXSpeed;
                computerScore++;
            }
            if (ball.Right > this.ClientSize.Width + 2)
            {
                ball.Left = 300;
                ballXSpeed = -ballXSpeed;
                playerScore++;
            }

            if (computer.Top <= 1)
            {
                computer.Top = 0;
            }
            else if (computer.Bottom >= this.ClientSize.Height )
            {
                computer.Top = this.ClientSize.Height - computer.Height;
            }

            if (ball.Top < computer.Top + (computer.Height / 2) && ball.Left > 300)
            {
                computer.Top -= speed;
            }
            if (ball.Top > computer.Top + (computer.Height / 2) && ball.Left > 300)
            {
                computer.Top += speed;
            }

            computerSpeedChange -= 1;

            if (computerSpeedChange < 0)
            {
                speed = computerSpeedArray[random.Next(computerSpeedArray.Length)];
                computerSpeedChange = 50;
            }

            if (goDown && player.Top + player.Height < this.ClientSize.Height)
            {
                player.Top += playerSpeed;
            }

            if (goUp && player.Top > 0)
            {
                player.Top -= playerSpeed;
            }

            CheckCollision(ball, player, player.Right + 5);
            CheckCollision(ball, computer, computer.Left - 35);

            if (computerScore > 5)
            {
                GameOver("Sorry you lost ...");
            }
            else if (playerScore > 5)
            {
                GameOver("You Win!");
            }
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down) { goDown = true; }
            if (e.KeyCode == Keys.Up) { goUp = true; }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down) { goDown = false; }
            if (e.KeyCode == Keys.Up) { goUp = false; }
        }

        private void CheckCollision(PictureBox pictureBox1, PictureBox pictureBox2, int offset)
        {
            if (pictureBox1.Bounds.IntersectsWith(pictureBox2.Bounds))
            {
                pictureBox1.Left = offset;

                int x = ballSpeedArray[random.Next(ballSpeedArray.Length)];
                int y = ballSpeedArray[random.Next(ballSpeedArray.Length)];

                if (ballXSpeed < 0) { ballXSpeed = x; }
                else { ballXSpeed = -x; }

                if (ballYSpeed < 0) { ballYSpeed = -y; }
                else { ballYSpeed = y; }
            }
        }

        private void GameOver(string message)
        {
            GameTimer.Stop();
            MessageBox.Show(message, "Game Over: ");
            computerScore = 0;
            playerScore = 0;
            ballXSpeed = ballYSpeed = 4;
            computerSpeedChange = 50;
            GameTimer.Start();
        }
    }
}
