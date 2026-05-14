namespace flappy_bird
{
    partial class FlappyBird
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlappyBird));
            pictureBox2 = new PictureBox();
            bird = new PictureBox();
            Ground = new PictureBox();
            bottomPipe = new PictureBox();
            topPipe = new PictureBox();
            ScoreText = new Label();
            gameTimerEvent = new System.Windows.Forms.Timer(components);
            pictureBox1 = new PictureBox();
            restartBtn = new Button();
            exitBtn = new Button();
            gameOver = new PictureBox();
            redTopPipe = new PictureBox();
            redBottomPipe = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Ground).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bottomPipe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)topPipe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gameOver).BeginInit();
            ((System.ComponentModel.ISupportInitialize)redTopPipe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)redBottomPipe).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(0, 707);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(100, 50);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // bird
            // 
            bird.BackColor = Color.Transparent;
            bird.Image = Properties.Resources.bluebird_downflap;
            bird.Location = new Point(22, 298);
            bird.Name = "bird";
            bird.Size = new Size(64, 48);
            bird.SizeMode = PictureBoxSizeMode.StretchImage;
            bird.TabIndex = 2;
            bird.TabStop = false;
            // 
            // Ground
            // 
            Ground.Image = Properties.Resources._base;
            Ground.Location = new Point(1, 558);
            Ground.Name = "Ground";
            Ground.Size = new Size(397, 111);
            Ground.SizeMode = PictureBoxSizeMode.StretchImage;
            Ground.TabIndex = 3;
            Ground.TabStop = false;
            // 
            // bottomPipe
            // 
            bottomPipe.Image = Properties.Resources.pipe_green;
            bottomPipe.Location = new Point(267, 370);
            bottomPipe.Name = "bottomPipe";
            bottomPipe.Size = new Size(74, 273);
            bottomPipe.SizeMode = PictureBoxSizeMode.StretchImage;
            bottomPipe.TabIndex = 4;
            bottomPipe.TabStop = false;
            // 
            // topPipe
            // 
            topPipe.Image = (Image)resources.GetObject("topPipe.Image");
            topPipe.Location = new Point(139, -2);
            topPipe.Name = "topPipe";
            topPipe.Size = new Size(65, 229);
            topPipe.SizeMode = PictureBoxSizeMode.StretchImage;
            topPipe.TabIndex = 0;
            topPipe.TabStop = false;
            // 
            // ScoreText
            // 
            ScoreText.AutoSize = true;
            ScoreText.BackColor = Color.FromArgb(255, 255, 192);
            ScoreText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ScoreText.Location = new Point(22, 589);
            ScoreText.Name = "ScoreText";
            ScoreText.Size = new Size(65, 21);
            ScoreText.TabIndex = 5;
            ScoreText.Text = "Score: 0";
            // 
            // gameTimerEvent
            // 
            gameTimerEvent.Enabled = true;
            gameTimerEvent.Tick += gameTimerEvent_Tick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.background_day;
            pictureBox1.Location = new Point(1, -12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(397, 573);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // restartBtn
            // 
            restartBtn.Location = new Point(92, 298);
            restartBtn.Name = "restartBtn";
            restartBtn.Size = new Size(85, 30);
            restartBtn.TabIndex = 7;
            restartBtn.Text = "Restart Game";
            restartBtn.UseVisualStyleBackColor = true;
            restartBtn.Visible = false;
            restartBtn.Click += restartBtn_Click;
            // 
            // exitBtn
            // 
            exitBtn.Location = new Point(193, 298);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(93, 30);
            exitBtn.TabIndex = 8;
            exitBtn.Text = "exit button";
            exitBtn.UseVisualStyleBackColor = true;
            exitBtn.Visible = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // gameOver
            // 
            gameOver.BackColor = Color.Transparent;
            gameOver.Image = Properties.Resources.gameover;
            gameOver.Location = new Point(114, 243);
            gameOver.Name = "gameOver";
            gameOver.Size = new Size(109, 36);
            gameOver.SizeMode = PictureBoxSizeMode.StretchImage;
            gameOver.TabIndex = 9;
            gameOver.TabStop = false;
            gameOver.Visible = false;
            // 
            // redTopPipe
            // 
            redTopPipe.Image = Properties.Resources.pipe_red_rotate;
            redTopPipe.Location = new Point(139, -2);
            redTopPipe.Name = "redTopPipe";
            redTopPipe.Size = new Size(65, 229);
            redTopPipe.SizeMode = PictureBoxSizeMode.StretchImage;
            redTopPipe.TabIndex = 10;
            redTopPipe.TabStop = false;
            redTopPipe.Visible = false;
            // 
            // redBottomPipe
            // 
            redBottomPipe.Image = Properties.Resources.pipe_red;
            redBottomPipe.Location = new Point(267, 370);
            redBottomPipe.Name = "redBottomPipe";
            redBottomPipe.Size = new Size(74, 273);
            redBottomPipe.SizeMode = PictureBoxSizeMode.StretchImage;
            redBottomPipe.TabIndex = 11;
            redBottomPipe.TabStop = false;
            redBottomPipe.Visible = false;
            // 
            // FlappyBird
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(397, 669);
            Controls.Add(ScoreText);
            Controls.Add(Ground);
            Controls.Add(redBottomPipe);
            Controls.Add(redTopPipe);
            Controls.Add(gameOver);
            Controls.Add(exitBtn);
            Controls.Add(restartBtn);
            Controls.Add(bottomPipe);
            Controls.Add(bird);
            Controls.Add(pictureBox2);
            Controls.Add(topPipe);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FlappyBird";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FLappy Bird";
            KeyDown += gameKeyDawn;
            KeyUp += gameKeyUp;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)bird).EndInit();
            ((System.ComponentModel.ISupportInitialize)Ground).EndInit();
            ((System.ComponentModel.ISupportInitialize)bottomPipe).EndInit();
            ((System.ComponentModel.ISupportInitialize)topPipe).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gameOver).EndInit();
            ((System.ComponentModel.ISupportInitialize)redTopPipe).EndInit();
            ((System.ComponentModel.ISupportInitialize)redBottomPipe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox2;
        private PictureBox bird;
        private PictureBox Ground;
        private PictureBox bottomPipe;
        private PictureBox topPipe;
        private Label ScoreText;
        private System.Windows.Forms.Timer gameTimerEvent;
        private PictureBox pictureBox1;
        private Button restartBtn;
        private Button exitBtn;
        private PictureBox gameOver;
        private PictureBox redTopPipe;
        private PictureBox redBottomPipe;
    }
}
