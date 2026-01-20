namespace WinFormsApp1
{
    partial class TrumpsWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrumpsWindow));
            trumps1 = new FlowLayoutPanel();
            tr1 = new PictureBox();
            tr2 = new PictureBox();
            tr3 = new PictureBox();
            tr4 = new PictureBox();
            tr5 = new PictureBox();
            tr6 = new PictureBox();
            tr7 = new PictureBox();
            tr8 = new PictureBox();
            TrumpsText = new Label();
            TrumpsShowDesc = new CheckBox();
            TrumpExitButt = new Button();
            trumpCardSprites = new ImageList(components);
            trumps1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tr1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tr2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tr3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tr4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tr5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tr6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tr7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tr8).BeginInit();
            SuspendLayout();
            // 
            // trumps1
            // 
            trumps1.BackColor = Color.Transparent;
            trumps1.Controls.Add(tr1);
            trumps1.Controls.Add(tr2);
            trumps1.Controls.Add(tr3);
            trumps1.Controls.Add(tr4);
            trumps1.Controls.Add(tr5);
            trumps1.Controls.Add(tr6);
            trumps1.Controls.Add(tr7);
            trumps1.Controls.Add(tr8);
            trumps1.Cursor = Cursors.Cross;
            trumps1.Location = new Point(77, 73);
            trumps1.Name = "trumps1";
            trumps1.Size = new Size(200, 102);
            trumps1.TabIndex = 7;
            // 
            // tr1
            // 
            tr1.BackgroundImage = (Image)resources.GetObject("tr1.BackgroundImage");
            tr1.BackgroundImageLayout = ImageLayout.Stretch;
            tr1.Cursor = Cursors.PanNW;
            tr1.Location = new Point(3, 3);
            tr1.Name = "tr1";
            tr1.Size = new Size(44, 44);
            tr1.TabIndex = 0;
            tr1.TabStop = false;
            tr1.Click += tr1_Click;
            // 
            // tr2
            // 
            tr2.BackgroundImage = (Image)resources.GetObject("tr2.BackgroundImage");
            tr2.BackgroundImageLayout = ImageLayout.Stretch;
            tr2.Cursor = Cursors.PanNW;
            tr2.Location = new Point(53, 3);
            tr2.Name = "tr2";
            tr2.Size = new Size(44, 44);
            tr2.TabIndex = 1;
            tr2.TabStop = false;
            tr2.Click += tr2_Click;
            // 
            // tr3
            // 
            tr3.BackgroundImage = (Image)resources.GetObject("tr3.BackgroundImage");
            tr3.BackgroundImageLayout = ImageLayout.Stretch;
            tr3.Cursor = Cursors.PanNW;
            tr3.Location = new Point(103, 3);
            tr3.Name = "tr3";
            tr3.Size = new Size(44, 44);
            tr3.TabIndex = 2;
            tr3.TabStop = false;
            tr3.Click += tr3_Click;
            // 
            // tr4
            // 
            tr4.BackgroundImage = (Image)resources.GetObject("tr4.BackgroundImage");
            tr4.BackgroundImageLayout = ImageLayout.Stretch;
            tr4.Cursor = Cursors.PanNW;
            tr4.Location = new Point(153, 3);
            tr4.Name = "tr4";
            tr4.Size = new Size(44, 44);
            tr4.TabIndex = 3;
            tr4.TabStop = false;
            tr4.Click += tr4_Click;
            // 
            // tr5
            // 
            tr5.BackgroundImage = (Image)resources.GetObject("tr5.BackgroundImage");
            tr5.BackgroundImageLayout = ImageLayout.Stretch;
            tr5.Cursor = Cursors.PanNW;
            tr5.Location = new Point(3, 53);
            tr5.Name = "tr5";
            tr5.Size = new Size(44, 44);
            tr5.TabIndex = 4;
            tr5.TabStop = false;
            tr5.Click += tr5_Click;
            // 
            // tr6
            // 
            tr6.BackgroundImage = (Image)resources.GetObject("tr6.BackgroundImage");
            tr6.BackgroundImageLayout = ImageLayout.Stretch;
            tr6.Cursor = Cursors.PanNW;
            tr6.Location = new Point(53, 53);
            tr6.Name = "tr6";
            tr6.Size = new Size(44, 44);
            tr6.TabIndex = 5;
            tr6.TabStop = false;
            tr6.Click += tr6_Click;
            // 
            // tr7
            // 
            tr7.BackgroundImage = (Image)resources.GetObject("tr7.BackgroundImage");
            tr7.BackgroundImageLayout = ImageLayout.Stretch;
            tr7.Cursor = Cursors.PanNW;
            tr7.Location = new Point(103, 53);
            tr7.Name = "tr7";
            tr7.Size = new Size(44, 44);
            tr7.TabIndex = 0;
            tr7.TabStop = false;
            tr7.Click += tr7_Click;
            // 
            // tr8
            // 
            tr8.BackgroundImage = (Image)resources.GetObject("tr8.BackgroundImage");
            tr8.BackgroundImageLayout = ImageLayout.Stretch;
            tr8.Cursor = Cursors.PanNW;
            tr8.Location = new Point(153, 53);
            tr8.Name = "tr8";
            tr8.Size = new Size(44, 44);
            tr8.TabIndex = 1;
            tr8.TabStop = false;
            tr8.Click += tr8_Click;
            // 
            // TrumpsText
            // 
            TrumpsText.AutoSize = true;
            TrumpsText.BackColor = Color.Transparent;
            TrumpsText.Cursor = Cursors.Cross;
            TrumpsText.Font = new Font("Gabriola", 14F);
            TrumpsText.ForeColor = Color.Goldenrod;
            TrumpsText.Location = new Point(77, 23);
            TrumpsText.Name = "TrumpsText";
            TrumpsText.Size = new Size(214, 35);
            TrumpsText.TabIndex = 12;
            TrumpsText.Text = "Choose trump from the list below.";
            // 
            // TrumpsShowDesc
            // 
            TrumpsShowDesc.Appearance = Appearance.Button;
            TrumpsShowDesc.AutoSize = true;
            TrumpsShowDesc.BackColor = Color.Transparent;
            TrumpsShowDesc.BackgroundImage = (Image)resources.GetObject("TrumpsShowDesc.BackgroundImage");
            TrumpsShowDesc.BackgroundImageLayout = ImageLayout.Stretch;
            TrumpsShowDesc.Cursor = Cursors.PanNW;
            TrumpsShowDesc.FlatStyle = FlatStyle.Flat;
            TrumpsShowDesc.ForeColor = Color.DarkGoldenrod;
            TrumpsShowDesc.Location = new Point(107, 199);
            TrumpsShowDesc.Name = "TrumpsShowDesc";
            TrumpsShowDesc.Size = new Size(136, 25);
            TrumpsShowDesc.TabIndex = 13;
            TrumpsShowDesc.Text = "Show description first?";
            TrumpsShowDesc.UseVisualStyleBackColor = false;
            // 
            // TrumpExitButt
            // 
            TrumpExitButt.BackColor = Color.Transparent;
            TrumpExitButt.BackgroundImage = (Image)resources.GetObject("TrumpExitButt.BackgroundImage");
            TrumpExitButt.BackgroundImageLayout = ImageLayout.Stretch;
            TrumpExitButt.Cursor = Cursors.PanNW;
            TrumpExitButt.FlatStyle = FlatStyle.Flat;
            TrumpExitButt.ForeColor = Color.DarkGoldenrod;
            TrumpExitButt.Location = new Point(137, 241);
            TrumpExitButt.Name = "TrumpExitButt";
            TrumpExitButt.Size = new Size(75, 23);
            TrumpExitButt.TabIndex = 14;
            TrumpExitButt.Text = "Exit";
            TrumpExitButt.UseVisualStyleBackColor = false;
            TrumpExitButt.Click += TrumpExitButt_Click;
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
            trumpCardSprites.Images.SetKeyName(15, "Bez_nazvania13_20250929023044.png");
            // 
            // TrumpsWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Goldenrod;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(372, 276);
            Controls.Add(TrumpExitButt);
            Controls.Add(TrumpsShowDesc);
            Controls.Add(TrumpsText);
            Controls.Add(trumps1);
            Cursor = Cursors.PanNW;
            Name = "TrumpsWindow";
            Text = "Trumps";
            Load += Trumps_Load;
            trumps1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tr1).EndInit();
            ((System.ComponentModel.ISupportInitialize)tr2).EndInit();
            ((System.ComponentModel.ISupportInitialize)tr3).EndInit();
            ((System.ComponentModel.ISupportInitialize)tr4).EndInit();
            ((System.ComponentModel.ISupportInitialize)tr5).EndInit();
            ((System.ComponentModel.ISupportInitialize)tr6).EndInit();
            ((System.ComponentModel.ISupportInitialize)tr7).EndInit();
            ((System.ComponentModel.ISupportInitialize)tr8).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public FlowLayoutPanel trumps1;
        public PictureBox tr1;
        public PictureBox tr2;
        public PictureBox tr3;
        public PictureBox tr4;
        public PictureBox tr5;
        public PictureBox tr6;
        public PictureBox tr7;
        public PictureBox tr8;
        public Label TrumpsText;
        private CheckBox TrumpsShowDesc;
        private Button TrumpExitButt;
        public ImageList trumpCardSprites;
    }
}