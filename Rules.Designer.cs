namespace WinFormsApp1
{
    partial class Rules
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rules));
            p1opMainScore = new Label();
            menu_title = new Label();
            rules_return = new Button();
            SuspendLayout();
            // 
            // p1opMainScore
            // 
            p1opMainScore.AutoSize = true;
            p1opMainScore.BackColor = Color.Transparent;
            p1opMainScore.Cursor = Cursors.Cross;
            p1opMainScore.Font = new Font("Gabriola", 12F);
            p1opMainScore.ForeColor = Color.DarkGoldenrod;
            p1opMainScore.Location = new Point(42, 67);
            p1opMainScore.Name = "p1opMainScore";
            p1opMainScore.Size = new Size(306, 261);
            p1opMainScore.TabIndex = 18;
            p1opMainScore.Text = resources.GetString("p1opMainScore.Text");
            p1opMainScore.Click += p1opMainScore_Click;
            // 
            // menu_title
            // 
            menu_title.AutoSize = true;
            menu_title.BackColor = Color.Transparent;
            menu_title.Cursor = Cursors.Cross;
            menu_title.Font = new Font("Gabriola", 30F, FontStyle.Italic);
            menu_title.ForeColor = Color.DarkGoldenrod;
            menu_title.Location = new Point(137, 9);
            menu_title.Name = "menu_title";
            menu_title.Size = new Size(107, 74);
            menu_title.TabIndex = 20;
            menu_title.Text = "Rules:";
            // 
            // rules_return
            // 
            rules_return.BackColor = Color.Transparent;
            rules_return.BackgroundImage = (Image)resources.GetObject("rules_return.BackgroundImage");
            rules_return.BackgroundImageLayout = ImageLayout.Stretch;
            rules_return.Cursor = Cursors.PanNW;
            rules_return.FlatStyle = FlatStyle.Flat;
            rules_return.Font = new Font("Javanese Text", 11.25F);
            rules_return.ForeColor = Color.DarkGoldenrod;
            rules_return.Location = new Point(123, 346);
            rules_return.Name = "rules_return";
            rules_return.Size = new Size(132, 37);
            rules_return.TabIndex = 21;
            rules_return.Text = "Return";
            rules_return.UseVisualStyleBackColor = false;
            rules_return.Click += rules_return_Click;
            // 
            // Rules
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(392, 395);
            Controls.Add(rules_return);
            Controls.Add(p1opMainScore);
            Controls.Add(menu_title);
            Cursor = Cursors.Cross;
            Name = "Rules";
            Text = "Rules";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label p1opMainScore;
        public Label menu_title;
        public Button rules_return;
    }
}