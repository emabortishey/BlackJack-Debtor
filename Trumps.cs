
namespace WinFormsApp1
{
    public partial class TrumpsWindow : Form
    {
        public int use_idx = -1;
        public int show_idx = -1;
        public string[] tr_info;

        public TrumpsWindow()
        {
            InitializeComponent();
        }

        private void Trumps_Load(object sender, EventArgs e)
        {

        }

        public void PrintTrumps(int[] trmps, string[] info)
        {
            for (int i = 0; i < trmps.Length; i++)
            {
                trumps1.Controls[i].BackgroundImage =trumpCardSprites.Images[trmps[i]];

                tr_info = info;
            }
        }

        private void TrumpExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tr1_Click(object sender, EventArgs e)
        {
            if (tr1.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 0;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 0;
            }
        }

        private void tr2_Click(object sender, EventArgs e)
        {
            if (tr2.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 1;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 1;
            }
        }

        private void tr3_Click(object sender, EventArgs e)
        {
            if (tr3.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 2;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 2;
            }
        }

        private void tr4_Click(object sender, EventArgs e)
        {
            if (tr4.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 3;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 3;
            }
        }

        private void tr5_Click(object sender, EventArgs e)
        {
            if (tr5.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 4;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 4;
            }
        }

        private void tr6_Click(object sender, EventArgs e)
        {
            if (tr6.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 5;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 5;
            }
        }

        private void tr7_Click(object sender, EventArgs e)
        {
            if (tr7.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 6;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 6;
            }
        }

        private void tr8_Click(object sender, EventArgs e)
        {
            if (tr8.BackgroundImage != trumpCardSprites.Images[15] && TrumpsShowDesc.Checked == false)
            {
                use_idx = 7;
            }
            else if (TrumpsShowDesc.Checked == true)
            {
                use_idx = -2;
                show_idx = 7;
            }
        }

    }
}
