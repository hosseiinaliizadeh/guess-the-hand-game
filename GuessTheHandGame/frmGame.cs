using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace guessWhichHandGame_Complete
{
    public partial class frmGame : Form
    {
        int winningScore = StartGameSetting.winningScore_setSetting; // امتیاز هدف برای برنده شدن
        int player1Score = 0;
        int player2Score = 0;
        int turn = 1; // بازیکن اول = 1 ، بازیکن دوم = 2

        public frmGame()
        {
            InitializeComponent();
        }

        int rnd_selected_Hand_with_gol; // قراردادن گل در یکی از دست ها رندوم ، 1 = دست چپ ، 2 = دست راست
        private void frmGame_Load(object sender, EventArgs e)
        {
            lbl_PlayerTurn.Text = StartGameSetting.player1_Name_setSetting; // ست شدن نوبت روی بازیکن 1 در ابتدا 

            // ایجاد یک نوار وضعیت حاوی نام بازیکن ها و امتیاز آن ها و امتیاز برنده
            stripLBL_Player1_Name.Text = "امتیاز " + StartGameSetting.player1_Name_setSetting + " : ";
            stripLBL_Player2_Name.Text = "امتیاز " + StartGameSetting.player2_Name_setSetting + " : ";
            stripLBL_winningScore.Text = "بازی تا " + StartGameSetting.winningScore_setSetting.ToString() + " امتیاز";

            Random rndm_whichHand = new Random();
            rnd_selected_Hand_with_gol = rndm_whichHand.Next(1, 3);

            ///////////////////

            lblgol.Text = rnd_selected_Hand_with_gol.ToString(); // (اعلام دستی که توش گل هست (فقط جهت تست
        }

        private void picbox_closeLeft_Click(object sender, EventArgs e)
        {
            if (turn == 1)
            {
                if (rnd_selected_Hand_with_gol == 1)
                {
                    picbox_closeLeft.Visible = false;
                    picbox_golLeft.Visible = true;
                    player1Score++;
                    stripLBL_Player1_Score.Text = player1Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "آفرین ، درست تشخیص دادی";
                }
                else
                {
                    picbox_closeLeft.Visible = false;
                    picbox_pouchLeft.Visible = true;
                    player1Score--;
                    stripLBL_Player1_Score.Text = player1Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "عیب نداره ، دوباره سعی کن";
                }
                turn = 2;
                lbl_PlayerTurn.Text = StartGameSetting.player2_Name_setSetting;
            }
            else
            {
                if (rnd_selected_Hand_with_gol == 1)
                {
                    picbox_closeLeft.Visible = false;
                    picbox_golLeft.Visible = true;
                    player2Score++;
                    stripLBL_Player2_Score.Text = player2Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "آفرین ، درست تشخیص دادی";
                }
                else
                {
                    picbox_closeLeft.Visible = false;
                    picbox_pouchLeft.Visible = true;
                    player2Score--;
                    stripLBL_Player2_Score.Text = player2Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "عیب نداره ، دوباره سعی کن";
                }
                turn = 1;
                lbl_PlayerTurn.Text = StartGameSetting.player1_Name_setSetting;
            }
        }

        private void picbox_closeRight_Click(object sender, EventArgs e)
        {
            if (turn == 1)
            {
                if (rnd_selected_Hand_with_gol == 1)
                {
                    picbox_closeRight.Visible = false;
                    picbox_pouchRight.Visible = true;
                    player1Score--;
                    stripLBL_Player1_Score.Text = player1Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "عیب نداره ، دوباره سعی کن";
                }
                else
                {
                    picbox_closeRight.Visible = false;
                    picbox_golRight.Visible = true;
                    player1Score++;
                    stripLBL_Player1_Score.Text = player1Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "آفرین ، درست تشخیص دادی";
                }
                turn = 2;
                lbl_PlayerTurn.Text = StartGameSetting.player2_Name_setSetting;
            }
            else
            {
                if (rnd_selected_Hand_with_gol == 1)
                {
                    picbox_closeRight.Visible = false;
                    picbox_pouchRight.Visible = true;
                    player2Score--;
                    stripLBL_Player2_Score.Text = player2Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "عیب نداره ، دوباره سعی کن";
                }
                else
                {
                    picbox_closeRight.Visible = false;
                    picbox_golRight.Visible = true;
                    player2Score++;
                    stripLBL_Player2_Score.Text = player2Score.ToString();
                    lbl_statusMessage.Visible = true;
                    lbl_statusMessage.Text = "آفرین ، درست تشخیص دادی";
                }
                turn = 1;
                lbl_PlayerTurn.Text = StartGameSetting.player1_Name_setSetting;
            }
        }

        private void btn_continueGame_Click(object sender, EventArgs e)
        {
            picbox_golLeft.Visible = false;
            picbox_golRight.Visible = false;
            picbox_pouchLeft.Visible = false;
            picbox_pouchRight.Visible = false;
            picbox_closeLeft.Visible = true;
            picbox_closeRight.Visible = true;
            lbl_statusMessage.Visible = false;

            Random rndm_whichHand = new Random();
            rnd_selected_Hand_with_gol = rndm_whichHand.Next(1, 3);

            ///////////////////

            lblgol.Text = rnd_selected_Hand_with_gol.ToString(); // (اعلام دستی که توش گل هست (فقط جهت تست

            if (stripLBL_Player1_Score.Text == winningScore.ToString())
            {
                MessageBox.Show(StartGameSetting.player1_Name_setSetting + " برنده شد");
                this.Close();
            }
            else if (stripLBL_Player2_Score.Text == winningScore.ToString())
            {
                MessageBox.Show(StartGameSetting.player2_Name_setSetting + " برنده شد");
                this.Close();
            }
        }
    }
}
