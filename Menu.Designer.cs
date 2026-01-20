namespace WinFormsApp1
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            panel2choiceButtons = new FlowLayoutPanel();
            menu_play = new Button();
            menu_rules = new Button();
            menu_title = new Label();
            panel2choiceButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panel2choiceButtons
            // 
            panel2choiceButtons.BackColor = Color.Transparent;
            panel2choiceButtons.Controls.Add(menu_play);
            panel2choiceButtons.Controls.Add(menu_rules);
            panel2choiceButtons.Cursor = Cursors.Cross;
            panel2choiceButtons.Location = new Point(90, 127);
            panel2choiceButtons.Name = "panel2choiceButtons";
            panel2choiceButtons.Size = new Size(160, 91);
            panel2choiceButtons.TabIndex = 16;
            // 
            // menu_play
            // 
            menu_play.BackColor = Color.Transparent;
            menu_play.BackgroundImage = (Image)resources.GetObject("menu_play.BackgroundImage");
            menu_play.BackgroundImageLayout = ImageLayout.Stretch;
            menu_play.Cursor = Cursors.PanNW;
            menu_play.FlatStyle = FlatStyle.Flat;
            menu_play.Font = new Font("Javanese Text", 11.25F);
            menu_play.ForeColor = Color.DarkGoldenrod;
            menu_play.Location = new Point(3, 3);
            menu_play.Name = "menu_play";
            menu_play.Size = new Size(157, 37);
            menu_play.TabIndex = 15;
            menu_play.Text = "Play";
            menu_play.UseVisualStyleBackColor = false;
            menu_play.Click += menu_play_Click;
            // 
            // menu_rules
            // 
            menu_rules.BackColor = Color.Transparent;
            menu_rules.BackgroundImage = (Image)resources.GetObject("menu_rules.BackgroundImage");
            menu_rules.BackgroundImageLayout = ImageLayout.Stretch;
            menu_rules.Cursor = Cursors.PanNW;
            menu_rules.FlatStyle = FlatStyle.Flat;
            menu_rules.Font = new Font("Javanese Text", 11.25F);
            menu_rules.ForeColor = Color.DarkGoldenrod;
            menu_rules.Location = new Point(3, 46);
            menu_rules.Name = "menu_rules";
            menu_rules.Size = new Size(157, 37);
            menu_rules.TabIndex = 16;
            menu_rules.Text = "Rules";
            menu_rules.UseVisualStyleBackColor = false;
            menu_rules.Click += menu_rules_Click;
            // 
            // menu_title
            // 
            menu_title.AutoSize = true;
            menu_title.BackColor = Color.Transparent;
            menu_title.Font = new Font("Gabriola", 30F, FontStyle.Italic);
            menu_title.ForeColor = Color.DarkGoldenrod;
            menu_title.Location = new Point(90, 38);
            menu_title.Name = "menu_title";
            menu_title.Size = new Size(158, 74);
            menu_title.TabIndex = 19;
            menu_title.Text = "BlackJack.";
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(346, 274);
            Controls.Add(menu_title);
            Controls.Add(panel2choiceButtons);
            Cursor = Cursors.Cross;
            Name = "Menu";
            Text = "Menu";
            Load += Menu_Load;
            panel2choiceButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public FlowLayoutPanel panel2choiceButtons;
        public Button menu_play;
        public Button menu_rules;
        public Label menu_title;
    }
}