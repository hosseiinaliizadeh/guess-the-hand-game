using System;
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
    public partial class frmGameSetting : Form
    {
        public frmGameSetting()
        {
            InitializeComponent();
        }

        private void btn_GameSetting_MouseEnter(object sender, EventArgs e)
        {
            btn_StartGame.BackColor = Color.Chocolate;
        }

        private void btn_GameSetting_MouseLeave(object sender, EventArgs e)
        {
            btn_StartGame.BackColor = Color.DarkOrange;
        }

        private void btn_StartGame_Click(object sender, EventArgs e)
        {
            StartGameSetting.player1_Name_setSetting = txtbox_Player1_Name.Text;
            StartGameSetting.player2_Name_setSetting = txtbox_Player2_Name.Text;
            StartGameSetting.winningScore_setSetting = Convert.ToInt32(upDown_winningScore.Value);

            if (txtbox_Player1_Name.Text != "" && txtbox_Player2_Name.Text != "" && upDown_winningScore.Value != 0)
            {
                Form frmGame = new frmGame();
                frmGame.ShowDialog();
                //txtbox_Player1_Name.Text = "";
                //txtbox_Player2_Name.Text = "";
                //upDown_winningScore.Value = 0;
                //txtbox_Player1_Name.Focus();
            }
            else
            {
                MessageBox.Show("!لطفا همه موارد را پر کنید", "!خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtbox_Player1_Name.Text = "";
            txtbox_Player2_Name.Text = "";
            upDown_winningScore.Value = 0;
            txtbox_Player1_Name.Focus();
        }
    }
}
