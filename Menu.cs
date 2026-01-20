using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp3;

namespace WinFormsApp1
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void menu_play_Click(object sender, EventArgs e)
        {
            Nicknames nicks = new Nicknames();
            this.Hide();
            nicks.ShowDialog();
            BlackJack game = new BlackJack(nicks.debtor);
            game.ShowDialog();
            this.Show();
        }

        private void menu_rules_Click(object sender, EventArgs e)
        {
            Rules rules = new Rules();
            this.Hide();
            rules.ShowDialog();
            this.Show();
        }

        private void menu_leaders_Click(object sender, EventArgs e)
        {
            Leaders leaders = new Leaders();
            this.Hide();
            leaders.ShowDialog();
            this.Show();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }
    }
}
