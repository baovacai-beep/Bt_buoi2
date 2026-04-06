using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bt_buoi2
{
    public partial class Game1 : Form
    {
        List<Image> cardImages = new List<Image>();
        PictureBox firstClicked = null;
        PictureBox secondClicked = null;

        int p1Score = 0;
        int p2Score = 0;
        int currentPlayer = 1;
        int pairsFound = 0;
        public Game1()
        {
            InitializeComponent();
            SetupGame();
        }
        private void SetupGame()
        {
            Image[] pool = {
        Properties.Resources.ClassIn_20251101202147,
        Properties.Resources.ClassIn_20251101202535,
        Properties.Resources.ClassIn_20251101202859,
        Properties.Resources.ClassIn_20260117201205,
        Properties.Resources.ClassIn_20260117202244,
        Properties.Resources.ClassIn_20260117204438,
        Properties.Resources.ClassIn_20260130212929,
        Properties.Resources.ClassIn_20260208204407,
        Properties.Resources.screenshot_1770124026,
        Properties.Resources.screenshot_1774793228
    };
            cardImages.Clear();

            foreach (var img in pool)
            {
                cardImages.Add(img);
                cardImages.Add(img);
            }

            Random rnd = new Random();
            cardImages = cardImages.OrderBy(x => rnd.Next()).ToList();

            int index = 0;
            foreach (Control control in tableLayoutPanel2.Controls)
            {
                if (control is PictureBox pic)
                {
                    if (index < 20)
                    {
                        pic.Tag = cardImages[index];
                        pic.Image = null; 
                        pic.BackColor = Color.LightSteelBlue;
                        pic.SizeMode = PictureBoxSizeMode.StretchImage;
                        pic.Visible = true;
                        pic.Click -= PictureBox_Click;
                        pic.Click += PictureBox_Click;
                        index++;
                    }
                    else
                    {
                        pic.Visible = false;
                    }
                }
            }
            UpdateUI();
        }
        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox clickedPic = sender as PictureBox;
            if (timer1.Enabled || clickedPic == null || clickedPic.Image != null) return;

            clickedPic.Image = (Image)clickedPic.Tag;

            if (firstClicked == null)
            {
                firstClicked = clickedPic;
                return;
            }

            secondClicked = clickedPic;

            if (firstClicked.Tag == secondClicked.Tag) 
            {
                if (currentPlayer == 1) p1Score++; else p2Score++;
                pairsFound++;

                firstClicked = null;
                secondClicked = null;

                UpdateUI();
                if (pairsFound == 10)
                {
                    string winner = p1Score > p2Score ? "Player 1" : (p2Score > p1Score ? "Player 2" : "Hòa");
                    MessageBox.Show($"Kết thúc! Người thắng là: {winner}", "Thông báo");
                }
            }
            else
            {
                timer1.Start(); 
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            firstClicked.Image = null;
            secondClicked.Image = null;
            firstClicked = null;
            secondClicked = null;

            currentPlayer = (currentPlayer == 1) ? 2 : 1;
            UpdateUI();
        }

        private void UpdateUI()
        {
            lbscore1.Text = p1Score.ToString();
            lbscore2.Text = p2Score.ToString();
            lbplayerturn.Text = $"Lượt: Player {currentPlayer}";
            lbplayerturn.ForeColor = (currentPlayer == 1) ? Color.Blue : Color.Red;
        }
        private void CheckWinner()
        {
            if (pairsFound == 12) // Khi đã tìm thấy hết 12 cặp
            {
                string finalMessage = "";
                if (p1Score > p2Score) finalMessage = "Chúc mừng Player 1 thắng!";
                else if (p2Score > p1Score) finalMessage = "Chúc mừng Player 2 thắng!";
                else finalMessage = "Hai người chơi hòa nhau!";

                MessageBox.Show(finalMessage, "Kết thúc trò chơi");
            }
        }

        private void lbplayerturn_Click(object sender, EventArgs e)
        {

        }

        private void lbscore2_Click(object sender, EventArgs e)
        {

        }
    }
}
