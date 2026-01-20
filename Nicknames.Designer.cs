namespace WinFormsApp3
{
    partial class Nicknames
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nicknames));
            textBox1 = new TextBox();
            menu_title = new Label();
            rules_return = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.DarkRed;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Cursor = Cursors.IBeam;
            textBox1.Font = new Font("Gabriola", 16F);
            textBox1.ForeColor = Color.DarkGoldenrod;
            textBox1.Location = new Point(84, 96);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(132, 37);
            textBox1.TabIndex = 0;
            // 
            // menu_title
            // 
            menu_title.AutoSize = true;
            menu_title.BackColor = Color.Transparent;
            menu_title.Cursor = Cursors.Cross;
            menu_title.Font = new Font("Gabriola", 27F, FontStyle.Italic);
            menu_title.ForeColor = Color.DarkGoldenrod;
            menu_title.Location = new Point(39, 27);
            menu_title.Name = "menu_title";
            menu_title.Size = new Size(223, 66);
            menu_title.TabIndex = 22;
            menu_title.Text = "Choose your nick:";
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
            rules_return.Location = new Point(84, 165);
            rules_return.Name = "rules_return";
            rules_return.Size = new Size(132, 37);
            rules_return.TabIndex = 25;
            rules_return.Text = "Confirum";
            rules_return.UseVisualStyleBackColor = false;
            rules_return.Click += rules_return_Click;
            // 
            // Nicknames
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(302, 235);
            Controls.Add(rules_return);
            Controls.Add(menu_title);
            Controls.Add(textBox1);
            Cursor = Cursors.Cross;
            ForeColor = Color.DarkGoldenrod;
            Name = "Nicknames";
            Text = "Nicknames";
            Load += Nicknames_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        public Label menu_title;
        public Button rules_return;
    }
}