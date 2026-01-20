namespace WinFormsApp1
{
    partial class BlackJack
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlackJack));
            playingCardsSprites = new ImageList(components);
            trumpCardSprites = new ImageList(components);
            frame = new ImageList(components);
            panel1 = new Panel();
            p1plMainScore = new Label();
            p1opMainScore = new Label();
            panel1trumpCards = new FlowLayoutPanel();
            p1trC1 = new PictureBox();
            p1trC2 = new PictureBox();
            p1trC3 = new PictureBox();
            p1trC4 = new PictureBox();
            p1trC5 = new PictureBox();
            p1trC6 = new PictureBox();
            panel1choiceButtons = new FlowLayoutPanel();
            more = new Button();
            pass = new Button();
            trumps = new Button();
            panel1playerCards = new FlowLayoutPanel();
            p1plC1 = new PictureBox();
            p1plC2 = new PictureBox();
            p1plC3 = new PictureBox();
            p1plC4 = new PictureBox();
            p1plC5 = new PictureBox();
            p1plC6 = new PictureBox();
            panel1bottomText = new Label();
            panel1opponentCards = new FlowLayoutPanel();
            p1opC1 = new PictureBox();
            p1opC2 = new PictureBox();
            p1opC3 = new PictureBox();
            p1opC4 = new PictureBox();
            p1opC5 = new PictureBox();
            p1opC6 = new PictureBox();
            panel1opponentScore = new Label();
            panel1playerScore = new Label();
            p1Nick = new Label();
            panel1.SuspendLayout();
            panel1trumpCards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)p1trC1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1trC2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1trC3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1trC4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1trC5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1trC6).BeginInit();
            panel1choiceButtons.SuspendLayout();
            panel1playerCards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)p1plC1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1plC2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1plC3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1plC4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1plC5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1plC6).BeginInit();
            panel1opponentCards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)p1opC1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1opC2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1opC3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1opC4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1opC5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)p1opC6).BeginInit();
            SuspendLayout();
            // 
            // playingCardsSprites
            // 
            playingCardsSprites.ColorDepth = ColorDepth.Depth32Bit;
            playingCardsSprites.ImageStream = (ImageListStreamer)resources.GetObject("playingCardsSprites.ImageStream");
            playingCardsSprites.TransparentColor = Color.Transparent;
            playingCardsSprites.Images.SetKeyName(0, "sprites.jpg");
            playingCardsSprites.Images.SetKeyName(1, "1.jpg");
            playingCardsSprites.Images.SetKeyName(2, "2.jpg");
            playingCardsSprites.Images.SetKeyName(3, "3.jpg");
            playingCardsSprites.Images.SetKeyName(4, "4.jpg");
            playingCardsSprites.Images.SetKeyName(5, "5.jpg");
            playingCardsSprites.Images.SetKeyName(6, "6.jpg");
            playingCardsSprites.Images.SetKeyName(7, "7.jpg");
            playingCardsSprites.Images.SetKeyName(8, "8.jpg");
            playingCardsSprites.Images.SetKeyName(9, "9.jpg");
            playingCardsSprites.Images.SetKeyName(10, "10.jpg");
            playingCardsSprites.Images.SetKeyName(11, "11.jpg");
            playingCardsSprites.Images.SetKeyName(12, "unk.jpg");
            playingCardsSprites.Images.SetKeyName(13, "frame.png");
            // 
            // trumpCardSprites
            // 
            trumpCardSprites.ColorDepth = ColorDepth.Depth32Bit;
            trumpCardSprites.ImageStream = (ImageListStreamer)resources.GetObject("trumpCardSprites.ImageStream");
            trumpCardSprites.TransparentColor = Color.Transparent;
            trumpCardSprites.Images.SetKeyName(0, "1down.png");
            trumpCardSprites.Images.SetKeyName(1, "1up.png");
            trumpCardSprites.Images.SetKeyName(2, "2.png");
            trumpCardSprites.Images.SetKeyName(3, "3.png");
            trumpCardSprites.Images.SetKeyName(4, "4.png");
            trumpCardSprites.Images.SetKeyName(5, "5.png");
            trumpCardSprites.Images.SetKeyName(6, "6.png");
            trumpCardSprites.Images.SetKeyName(7, "7.png");
            trumpCardSprites.Images.SetKeyName(8, "17.png");
            trumpCardSprites.Images.SetKeyName(9, "24.png");
            trumpCardSprites.Images.SetKeyName(10, "27.png");
            trumpCardSprites.Images.SetKeyName(11, "destroy.png");
            trumpCardSprites.Images.SetKeyName(12, "disservice.png");
            trumpCardSprites.Images.SetKeyName(13, "prf.png");
            trumpCardSprites.Images.SetKeyName(14, "switch.png");
            trumpCardSprites.Images.SetKeyName(15, "frame.png");
            // 
            // frame
            // 
            frame.ColorDepth = ColorDepth.Depth32Bit;
            frame.ImageStream = (ImageListStreamer)resources.GetObject("frame.ImageStream");
            frame.TransparentColor = Color.Transparent;
            frame.Images.SetKeyName(0, "bright.png");
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 0, 0);
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(p1plMainScore);
            panel1.Controls.Add(p1opMainScore);
            panel1.Controls.Add(panel1trumpCards);
            panel1.Controls.Add(panel1choiceButtons);
            panel1.Controls.Add(panel1playerCards);
            panel1.Controls.Add(panel1bottomText);
            panel1.Controls.Add(panel1opponentCards);
            panel1.Controls.Add(panel1opponentScore);
            panel1.Controls.Add(panel1playerScore);
            panel1.Controls.Add(p1Nick);
            panel1.Location = new Point(4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(324, 453);
            panel1.TabIndex = 20;
            // 
            // p1plMainScore
            // 
            p1plMainScore.AutoSize = true;
            p1plMainScore.BackColor = Color.Transparent;
            p1plMainScore.Font = new Font("Gabriola", 17F);
            p1plMainScore.ForeColor = Color.Goldenrod;
            p1plMainScore.Location = new Point(46, 204);
            p1plMainScore.Name = "p1plMainScore";
            p1plMainScore.Size = new Size(41, 42);
            p1plMainScore.TabIndex = 28;
            p1plMainScore.Text = "/ 21";
            // 
            // p1opMainScore
            // 
            p1opMainScore.AutoSize = true;
            p1opMainScore.BackColor = Color.Transparent;
            p1opMainScore.Font = new Font("Gabriola", 17F);
            p1opMainScore.ForeColor = Color.Goldenrod;
            p1opMainScore.Location = new Point(46, 92);
            p1opMainScore.Name = "p1opMainScore";
            p1opMainScore.Size = new Size(66, 42);
            p1opMainScore.TabIndex = 27;
            p1opMainScore.Text = "+ ? / 21";
            // 
            // panel1trumpCards
            // 
            panel1trumpCards.BackColor = Color.Transparent;
            panel1trumpCards.Controls.Add(p1trC1);
            panel1trumpCards.Controls.Add(p1trC2);
            panel1trumpCards.Controls.Add(p1trC3);
            panel1trumpCards.Controls.Add(p1trC4);
            panel1trumpCards.Controls.Add(p1trC5);
            panel1trumpCards.Controls.Add(p1trC6);
            panel1trumpCards.Location = new Point(12, 144);
            panel1trumpCards.Name = "panel1trumpCards";
            panel1trumpCards.Size = new Size(300, 50);
            panel1trumpCards.TabIndex = 21;
            // 
            // p1trC1
            // 
            p1trC1.BackgroundImage = (Image)resources.GetObject("p1trC1.BackgroundImage");
            p1trC1.BackgroundImageLayout = ImageLayout.Stretch;
            p1trC1.Location = new Point(3, 3);
            p1trC1.Name = "p1trC1";
            p1trC1.Size = new Size(44, 44);
            p1trC1.TabIndex = 0;
            p1trC1.TabStop = false;
            // 
            // p1trC2
            // 
            p1trC2.BackgroundImage = (Image)resources.GetObject("p1trC2.BackgroundImage");
            p1trC2.BackgroundImageLayout = ImageLayout.Stretch;
            p1trC2.Location = new Point(53, 3);
            p1trC2.Name = "p1trC2";
            p1trC2.Size = new Size(44, 44);
            p1trC2.TabIndex = 1;
            p1trC2.TabStop = false;
            // 
            // p1trC3
            // 
            p1trC3.BackgroundImage = (Image)resources.GetObject("p1trC3.BackgroundImage");
            p1trC3.BackgroundImageLayout = ImageLayout.Stretch;
            p1trC3.Location = new Point(103, 3);
            p1trC3.Name = "p1trC3";
            p1trC3.Size = new Size(44, 44);
            p1trC3.TabIndex = 2;
            p1trC3.TabStop = false;
            // 
            // p1trC4
            // 
            p1trC4.BackgroundImage = (Image)resources.GetObject("p1trC4.BackgroundImage");
            p1trC4.BackgroundImageLayout = ImageLayout.Stretch;
            p1trC4.Location = new Point(153, 3);
            p1trC4.Name = "p1trC4";
            p1trC4.Size = new Size(44, 44);
            p1trC4.TabIndex = 3;
            p1trC4.TabStop = false;
            // 
            // p1trC5
            // 
            p1trC5.BackgroundImage = (Image)resources.GetObject("p1trC5.BackgroundImage");
            p1trC5.BackgroundImageLayout = ImageLayout.Stretch;
            p1trC5.Location = new Point(203, 3);
            p1trC5.Name = "p1trC5";
            p1trC5.Size = new Size(44, 44);
            p1trC5.TabIndex = 4;
            p1trC5.TabStop = false;
            // 
            // p1trC6
            // 
            p1trC6.BackgroundImage = (Image)resources.GetObject("p1trC6.BackgroundImage");
            p1trC6.BackgroundImageLayout = ImageLayout.Stretch;
            p1trC6.Location = new Point(253, 3);
            p1trC6.Name = "p1trC6";
            p1trC6.Size = new Size(44, 44);
            p1trC6.TabIndex = 5;
            p1trC6.TabStop = false;
            // 
            // panel1choiceButtons
            // 
            panel1choiceButtons.BackColor = Color.Transparent;
            panel1choiceButtons.Controls.Add(more);
            panel1choiceButtons.Controls.Add(pass);
            panel1choiceButtons.Controls.Add(trumps);
            panel1choiceButtons.Location = new Point(10, 372);
            panel1choiceButtons.Name = "panel1choiceButtons";
            panel1choiceButtons.Size = new Size(303, 48);
            panel1choiceButtons.TabIndex = 26;
            // 
            // more
            // 
            more.BackColor = Color.Transparent;
            more.BackgroundImage = (Image)resources.GetObject("more.BackgroundImage");
            more.BackgroundImageLayout = ImageLayout.Stretch;
            more.Cursor = Cursors.PanNW;
            more.FlatStyle = FlatStyle.Flat;
            more.Font = new Font("Javanese Text", 11.25F);
            more.ForeColor = Color.DarkGoldenrod;
            more.Location = new Point(3, 3);
            more.Name = "more";
            more.Size = new Size(95, 37);
            more.TabIndex = 12;
            more.Text = "One more";
            more.UseVisualStyleBackColor = false;
            more.Click += more_Click;
            // 
            // pass
            // 
            pass.BackColor = Color.Transparent;
            pass.BackgroundImage = (Image)resources.GetObject("pass.BackgroundImage");
            pass.BackgroundImageLayout = ImageLayout.Stretch;
            pass.Cursor = Cursors.PanNW;
            pass.FlatStyle = FlatStyle.Flat;
            pass.Font = new Font("Javanese Text", 11.25F);
            pass.ForeColor = Color.DarkGoldenrod;
            pass.Location = new Point(104, 3);
            pass.Name = "pass";
            pass.Size = new Size(95, 37);
            pass.TabIndex = 13;
            pass.Text = "Pass";
            pass.UseVisualStyleBackColor = false;
            pass.Click += pass_Click;
            // 
            // trumps
            // 
            trumps.BackColor = Color.Transparent;
            trumps.BackgroundImage = (Image)resources.GetObject("trumps.BackgroundImage");
            trumps.BackgroundImageLayout = ImageLayout.Stretch;
            trumps.Cursor = Cursors.PanNW;
            trumps.FlatStyle = FlatStyle.Flat;
            trumps.Font = new Font("Javanese Text", 11.25F);
            trumps.ForeColor = Color.DarkGoldenrod;
            trumps.Location = new Point(205, 3);
            trumps.Name = "trumps";
            trumps.Size = new Size(95, 37);
            trumps.TabIndex = 14;
            trumps.Text = "See trumps";
            trumps.UseVisualStyleBackColor = false;
            trumps.Click += trumps_Click;
            // 
            // panel1playerCards
            // 
            panel1playerCards.BackColor = Color.Transparent;
            panel1playerCards.Controls.Add(p1plC1);
            panel1playerCards.Controls.Add(p1plC2);
            panel1playerCards.Controls.Add(p1plC3);
            panel1playerCards.Controls.Add(p1plC4);
            panel1playerCards.Controls.Add(p1plC5);
            panel1playerCards.Controls.Add(p1plC6);
            panel1playerCards.Location = new Point(19, 249);
            panel1playerCards.Name = "panel1playerCards";
            panel1playerCards.Size = new Size(282, 75);
            panel1playerCards.TabIndex = 22;
            // 
            // p1plC1
            // 
            p1plC1.BackgroundImage = (Image)resources.GetObject("p1plC1.BackgroundImage");
            p1plC1.BackgroundImageLayout = ImageLayout.Stretch;
            p1plC1.Location = new Point(3, 3);
            p1plC1.Name = "p1plC1";
            p1plC1.Size = new Size(41, 69);
            p1plC1.TabIndex = 0;
            p1plC1.TabStop = false;
            // 
            // p1plC2
            // 
            p1plC2.BackgroundImage = (Image)resources.GetObject("p1plC2.BackgroundImage");
            p1plC2.BackgroundImageLayout = ImageLayout.Stretch;
            p1plC2.Location = new Point(50, 3);
            p1plC2.Name = "p1plC2";
            p1plC2.Size = new Size(41, 69);
            p1plC2.TabIndex = 1;
            p1plC2.TabStop = false;
            // 
            // p1plC3
            // 
            p1plC3.BackgroundImage = (Image)resources.GetObject("p1plC3.BackgroundImage");
            p1plC3.BackgroundImageLayout = ImageLayout.Stretch;
            p1plC3.Location = new Point(97, 3);
            p1plC3.Name = "p1plC3";
            p1plC3.Size = new Size(41, 69);
            p1plC3.TabIndex = 2;
            p1plC3.TabStop = false;
            // 
            // p1plC4
            // 
            p1plC4.BackgroundImage = (Image)resources.GetObject("p1plC4.BackgroundImage");
            p1plC4.BackgroundImageLayout = ImageLayout.Stretch;
            p1plC4.Location = new Point(144, 3);
            p1plC4.Name = "p1plC4";
            p1plC4.Size = new Size(41, 69);
            p1plC4.TabIndex = 3;
            p1plC4.TabStop = false;
            // 
            // p1plC5
            // 
            p1plC5.BackgroundImage = (Image)resources.GetObject("p1plC5.BackgroundImage");
            p1plC5.BackgroundImageLayout = ImageLayout.Stretch;
            p1plC5.Location = new Point(191, 3);
            p1plC5.Name = "p1plC5";
            p1plC5.Size = new Size(41, 69);
            p1plC5.TabIndex = 4;
            p1plC5.TabStop = false;
            // 
            // p1plC6
            // 
            p1plC6.BackgroundImage = (Image)resources.GetObject("p1plC6.BackgroundImage");
            p1plC6.BackgroundImageLayout = ImageLayout.Stretch;
            p1plC6.Location = new Point(238, 3);
            p1plC6.Name = "p1plC6";
            p1plC6.Size = new Size(41, 69);
            p1plC6.TabIndex = 5;
            p1plC6.TabStop = false;
            // 
            // panel1bottomText
            // 
            panel1bottomText.AutoSize = true;
            panel1bottomText.BackColor = Color.Transparent;
            panel1bottomText.Font = new Font("Gabriola", 14F);
            panel1bottomText.ForeColor = Color.Goldenrod;
            panel1bottomText.Location = new Point(18, 328);
            panel1bottomText.Name = "panel1bottomText";
            panel1bottomText.Size = new Size(169, 35);
            panel1bottomText.TabIndex = 25;
            panel1bottomText.Text = "Make your choice or loose.";
            panel1bottomText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1opponentCards
            // 
            panel1opponentCards.BackColor = Color.Transparent;
            panel1opponentCards.Controls.Add(p1opC1);
            panel1opponentCards.Controls.Add(p1opC2);
            panel1opponentCards.Controls.Add(p1opC3);
            panel1opponentCards.Controls.Add(p1opC4);
            panel1opponentCards.Controls.Add(p1opC5);
            panel1opponentCards.Controls.Add(p1opC6);
            panel1opponentCards.Location = new Point(19, 13);
            panel1opponentCards.Name = "panel1opponentCards";
            panel1opponentCards.Size = new Size(282, 75);
            panel1opponentCards.TabIndex = 20;
            // 
            // p1opC1
            // 
            p1opC1.BackgroundImage = (Image)resources.GetObject("p1opC1.BackgroundImage");
            p1opC1.BackgroundImageLayout = ImageLayout.Stretch;
            p1opC1.Location = new Point(3, 3);
            p1opC1.Name = "p1opC1";
            p1opC1.Size = new Size(41, 69);
            p1opC1.TabIndex = 0;
            p1opC1.TabStop = false;
            // 
            // p1opC2
            // 
            p1opC2.BackgroundImage = (Image)resources.GetObject("p1opC2.BackgroundImage");
            p1opC2.BackgroundImageLayout = ImageLayout.Stretch;
            p1opC2.Location = new Point(50, 3);
            p1opC2.Name = "p1opC2";
            p1opC2.Size = new Size(41, 69);
            p1opC2.TabIndex = 1;
            p1opC2.TabStop = false;
            // 
            // p1opC3
            // 
            p1opC3.BackgroundImage = (Image)resources.GetObject("p1opC3.BackgroundImage");
            p1opC3.BackgroundImageLayout = ImageLayout.Stretch;
            p1opC3.Location = new Point(97, 3);
            p1opC3.Name = "p1opC3";
            p1opC3.Size = new Size(41, 69);
            p1opC3.TabIndex = 2;
            p1opC3.TabStop = false;
            // 
            // p1opC4
            // 
            p1opC4.BackgroundImage = (Image)resources.GetObject("p1opC4.BackgroundImage");
            p1opC4.BackgroundImageLayout = ImageLayout.Stretch;
            p1opC4.Location = new Point(144, 3);
            p1opC4.Name = "p1opC4";
            p1opC4.Size = new Size(41, 69);
            p1opC4.TabIndex = 3;
            p1opC4.TabStop = false;
            // 
            // p1opC5
            // 
            p1opC5.BackgroundImage = (Image)resources.GetObject("p1opC5.BackgroundImage");
            p1opC5.BackgroundImageLayout = ImageLayout.Stretch;
            p1opC5.Location = new Point(191, 3);
            p1opC5.Name = "p1opC5";
            p1opC5.Size = new Size(41, 69);
            p1opC5.TabIndex = 4;
            p1opC5.TabStop = false;
            // 
            // p1opC6
            // 
            p1opC6.BackgroundImage = (Image)resources.GetObject("p1opC6.BackgroundImage");
            p1opC6.BackgroundImageLayout = ImageLayout.Stretch;
            p1opC6.Location = new Point(238, 3);
            p1opC6.Name = "p1opC6";
            p1opC6.Size = new Size(41, 69);
            p1opC6.TabIndex = 5;
            p1opC6.TabStop = false;
            // 
            // panel1opponentScore
            // 
            panel1opponentScore.AutoSize = true;
            panel1opponentScore.BackColor = Color.Transparent;
            panel1opponentScore.Font = new Font("Gabriola", 17F);
            panel1opponentScore.ForeColor = Color.Goldenrod;
            panel1opponentScore.Location = new Point(21, 92);
            panel1opponentScore.Name = "panel1opponentScore";
            panel1opponentScore.Size = new Size(36, 42);
            panel1opponentScore.TabIndex = 24;
            panel1opponentScore.Text = "00";
            // 
            // panel1playerScore
            // 
            panel1playerScore.AutoSize = true;
            panel1playerScore.BackColor = Color.Transparent;
            panel1playerScore.Font = new Font("Gabriola", 17F);
            panel1playerScore.ForeColor = Color.Goldenrod;
            panel1playerScore.Location = new Point(18, 204);
            panel1playerScore.Name = "panel1playerScore";
            panel1playerScore.Size = new Size(36, 42);
            panel1playerScore.TabIndex = 23;
            panel1playerScore.Text = "00";
            // 
            // p1Nick
            // 
            p1Nick.AutoSize = true;
            p1Nick.BackColor = Color.Transparent;
            p1Nick.Font = new Font("Gabriola", 14F);
            p1Nick.ForeColor = Color.Goldenrod;
            p1Nick.Location = new Point(235, 328);
            p1Nick.Name = "p1Nick";
            p1Nick.Size = new Size(24, 35);
            p1Nick.TabIndex = 29;
            p1Nick.Text = "...";
            p1Nick.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BlackJack
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(331, 458);
            Controls.Add(panel1);
            Cursor = Cursors.IBeam;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "BlackJack";
            Text = "BlackJack";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel1trumpCards.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)p1trC1).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1trC2).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1trC3).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1trC4).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1trC5).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1trC6).EndInit();
            panel1choiceButtons.ResumeLayout(false);
            panel1playerCards.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)p1plC1).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1plC2).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1plC3).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1plC4).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1plC5).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1plC6).EndInit();
            panel1opponentCards.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)p1opC1).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1opC2).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1opC3).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1opC4).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1opC5).EndInit();
            ((System.ComponentModel.ISupportInitialize)p1opC6).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public ImageList playingCardsSprites;
        public ImageList trumpCardSprites;
        public ImageList frame;
        private Panel panel1;
        public Label p1plMainScore;
        public Label p1opMainScore;
        public FlowLayoutPanel panel1trumpCards;
        public PictureBox p1trC1;
        public PictureBox p1trC2;
        public PictureBox p1trC3;
        public PictureBox p1trC4;
        public PictureBox p1trC5;
        public PictureBox p1trC6;
        public FlowLayoutPanel panel1choiceButtons;
        public Button more;
        public Button pass;
        public Button trumps;
        public FlowLayoutPanel panel1playerCards;
        public PictureBox p1plC1;
        public PictureBox p1plC2;
        public PictureBox p1plC3;
        public PictureBox p1plC4;
        public PictureBox p1plC5;
        public PictureBox p1plC6;
        public Label panel1bottomText;
        public FlowLayoutPanel panel1opponentCards;
        public PictureBox p1opC1;
        public PictureBox p1opC2;
        public PictureBox p1opC3;
        public PictureBox p1opC4;
        public PictureBox p1opC5;
        public PictureBox p1opC6;
        public Label panel1opponentScore;
        public Label panel1playerScore;
        public Label p1Nick;
    }
}
