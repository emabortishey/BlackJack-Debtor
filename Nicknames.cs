using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Nicknames : Form
    {
        public string debtor = "Debtor";

        public Nicknames()
        {
            InitializeComponent();
        }

        private void Nicknames_Load(object sender, EventArgs e)
        {

        }

        private void rules_return_Click(object sender, EventArgs e)
        {
            debtor = textBox1.Text;

            this.Close();
        }
    }
}
