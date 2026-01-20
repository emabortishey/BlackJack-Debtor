using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic.ApplicationServices;
using WinFormsApp1;
using WinFormsApp3;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static WinFormsApp1.Leaders;

namespace WinFormsApp1
{
    public partial class BlackJack : Form
    {
        private UdpClient udpClient;
        private IPEndPoint serverEndPoint;

        private string nickname;
        bool whos_turn = false;
        //public int[] cards_op;
        //public int[] cards_pl;
        //public int[] trumps_tbl;
        public int[] trumps_sp;
        public string[] trumps_info;

        public BlackJack(string nick)
        {
            InitializeComponent();

            nickname = nick; 
            
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            foreach (Control control in panel1.Controls)
            {
                control.BackColor = Color.Transparent;
                control.Cursor = Cursors.Cross;
            }

            foreach (System.Windows.Forms.Button but in panel1choiceButtons.Controls)
            {
                but.Cursor = Cursors.PanNW;
            }

            Game();

            ConnectServer();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void ConnectServer()
        {
            //try
            //{
                udpClient = new UdpClient(0);
                serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8888);

                p1Nick.Text = nickname;

                byte[] data = Encoding.UTF8.GetBytes(nickname);
                udpClient.Send(data, data.Length, serverEndPoint);

                //MessageBox.Show($"* Вы подключились к диллеру под ником {nickname} в [{DateTime.Now:HH:mm}] ! *");

                await ReceiveMessages();

                this.Close();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("oshibk");
            //}
        }

        private async Task ReceiveMessages()
        {
            while (true)
            {
                var result = await udpClient.ReceiveAsync();
                var message = Encoding.UTF8.GetString(result.Buffer);

                if (message.StartsWith("UPDATE_OP_CARDS~"))
                {
                    refresh_cards(2);

                    try
                    {
                        string[] parts = message.Split('~');

                        for (int i = 1; i < parts.Length; i++)
                        {
                            panel1opponentCards.Controls[i - 1].BackgroundImage = playingCardsSprites.Images[int.Parse(parts[i])];
                        }
                    }
                    catch { }

                }
                else if (message.StartsWith("UPDATE_MY_CARDS~"))
                {
                    refresh_cards(1);

                    try
                    {
                        string[] parts = message.Split('~');

                        for (int i = 1; i < parts.Length; i++)
                        {
                            panel1playerCards.Controls[i - 1].BackgroundImage = playingCardsSprites.Images[int.Parse(parts[i])];
                        }
                    }
                    catch { }
                }
                else if (message.StartsWith("UPDATE_TBL_TRUMPS~"))
                {
                    refresh_cards(3);

                    try
                    {
                        string[] parts = message.Split('~');

                        for (int i = 1; i < parts.Length; i++)
                        {
                            panel1trumpCards.Controls[i - 1].BackgroundImage = trumpCardSprites.Images[int.Parse(parts[i])];
                        }
                    }
                    catch { }
                }
                else if (message.StartsWith("UPDATE_MY_TRUMPS~"))
                {
                    try
                    {
                        string[] parts = message.Split('~');
                        int count = 0;

                        trumps_sp = new int[(parts.Length - 1) / 3];
                        trumps_info = new string[(parts.Length - 1) / 3];

                        for (int i = 1; i < parts.Length; i += 3)
                        {
                            trumps_sp[count] = int.Parse(parts[i]);
                            trumps_info[count] = $"{parts[i + 1]}\n{parts[i + 2]}";

                            count++;
                        }
                    }
                    catch { }
                }
                else if (message.StartsWith("UPDATE_PLANK~"))
                {
                    string[] parts = message.Split('~');

                    p1opMainScore.Text = $"+ ? / {parts[1]}";
                    p1plMainScore.Text = $"/ {parts[1]}";
                }
                else if(message.StartsWith("UPDATE_SCORES~"))
                {
                    string[] parts = message.Split('~');

                    panel1opponentScore.Text = parts[1];
                    panel1playerScore.Text = parts[2];
                }
                else if (message.StartsWith("UPDATE_WHOS_TURN~"))
                {
                    whos_turn = true;

                    Game();
                }
            }

        }

        private void SendNewNotif(string notif)
        {
            byte[] data = Encoding.UTF8.GetBytes(notif);
            udpClient.Send(data, data.Length, serverEndPoint);
        }

        public async Task Game()
        {
            if (whos_turn == false)
            {
                panel1bottomText.Text = "Wait to take your turn.";
            }
            else
            {
                panel1bottomText.Text = "It's your turn to start now.";
            }
        }


        private void panel1bottomText_Click(object sender, EventArgs e)
        {

        }

        private void more_Click(object sender, EventArgs e)
        {
            if (whos_turn == true)
            {
                whos_turn = false;

                SendNewNotif("MORE~");
            }

            Game();
        }

        private void pass_Click(object sender, EventArgs e)
        {
            if (whos_turn == true)
            {
                whos_turn = false;

                SendNewNotif("PASS~");
            }

            Game();
        }

        public void refresh_cards(int a)
        {
            for (int i = 0; i < panel1playerCards.Controls.Count; i++)
            {
                if (a == 1) panel1playerCards.Controls[i].BackgroundImage = frame.Images[0];
                if (a == 2) panel1opponentCards.Controls[i].BackgroundImage = frame.Images[0];
                if (a == 3) panel1trumpCards.Controls[i].BackgroundImage = frame.Images[0];
            }
        }

        private async void trumps_Click(object sender, EventArgs e)
        {
            if (whos_turn == true)
            {

                TrumpsWindow trumpwind = new TrumpsWindow();
                trumpwind.PrintTrumps(trumps_sp, trumps_info);
                trumpwind.Show();

                while (trumpwind.use_idx < 0)
                {
                    await Task.Delay(20);

                    if (trumpwind.use_idx == -2)
                    {
                        MessageBox.Show(trumps_info[trumpwind.show_idx], "Информация о карте должника:", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        trumpwind.use_idx = -1;
                    }
                }

                SendNewNotif($"TRUMP~{trumpwind.use_idx}");
                trumpwind.Close();
            }
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}