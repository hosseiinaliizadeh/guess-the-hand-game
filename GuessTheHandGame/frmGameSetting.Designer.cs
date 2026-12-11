namespace guessWhichHandGame_Complete
{
    partial class frmGameSetting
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
            this.upDown_winningScore = new System.Windows.Forms.NumericUpDown();
            this.btn_StartGame = new System.Windows.Forms.Button();
            this.lbl_HowMuch = new System.Windows.Forms.Label();
            this.txtbox_Player2_Name = new System.Windows.Forms.TextBox();
            this.lbl_Player2 = new System.Windows.Forms.Label();
            this.txtbox_Player1_Name = new System.Windows.Forms.TextBox();
            this.lbl_Player1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.upDown_winningScore)).BeginInit();
            this.SuspendLayout();
            // 
            // upDown_winningScore
            // 
            this.upDown_winningScore.BackColor = System.Drawing.Color.DarkOrange;
            this.upDown_winningScore.Location = new System.Drawing.Point(101, 69);
            this.upDown_winningScore.Name = "upDown_winningScore";
            this.upDown_winningScore.Size = new System.Drawing.Size(76, 27);
            this.upDown_winningScore.TabIndex = 16;
            this.upDown_winningScore.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.upDown_winningScore.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            // 
            // btn_StartGame
            // 
            this.btn_StartGame.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_StartGame.Location = new System.Drawing.Point(189, 443);
            this.btn_StartGame.Margin = new System.Windows.Forms.Padding(4);
            this.btn_StartGame.Name = "btn_StartGame";
            this.btn_StartGame.Size = new System.Drawing.Size(234, 69);
            this.btn_StartGame.TabIndex = 15;
            this.btn_StartGame.Text = "!!!بکوب روم بازی کنیم";
            this.btn_StartGame.UseVisualStyleBackColor = false;
            this.btn_StartGame.Click += new System.EventHandler(this.btn_StartGame_Click);
            this.btn_StartGame.MouseEnter += new System.EventHandler(this.btn_GameSetting_MouseEnter);
            this.btn_StartGame.MouseLeave += new System.EventHandler(this.btn_GameSetting_MouseLeave);
            // 
            // lbl_HowMuch
            // 
            this.lbl_HowMuch.AutoSize = true;
            this.lbl_HowMuch.BackColor = System.Drawing.Color.Transparent;
            this.lbl_HowMuch.ForeColor = System.Drawing.Color.DarkOrange;
            this.lbl_HowMuch.Location = new System.Drawing.Point(184, 73);
            this.lbl_HowMuch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_HowMuch.Name = "lbl_HowMuch";
            this.lbl_HowMuch.Size = new System.Drawing.Size(63, 20);
            this.lbl_HowMuch.TabIndex = 14;
            this.lbl_HowMuch.Text = "تا چند ؟";
            // 
            // txtbox_Player2_Name
            // 
            this.txtbox_Player2_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.txtbox_Player2_Name.Location = new System.Drawing.Point(296, 89);
            this.txtbox_Player2_Name.Margin = new System.Windows.Forms.Padding(4);
            this.txtbox_Player2_Name.Name = "txtbox_Player2_Name";
            this.txtbox_Player2_Name.Size = new System.Drawing.Size(176, 27);
            this.txtbox_Player2_Name.TabIndex = 13;
            this.txtbox_Player2_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_Player2
            // 
            this.lbl_Player2.AutoSize = true;
            this.lbl_Player2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Player2.ForeColor = System.Drawing.Color.DarkOrange;
            this.lbl_Player2.Location = new System.Drawing.Point(481, 93);
            this.lbl_Player2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Player2.Name = "lbl_Player2";
            this.lbl_Player2.Size = new System.Drawing.Size(79, 20);
            this.lbl_Player2.TabIndex = 12;
            this.lbl_Player2.Text = "بازیکن دوم";
            // 
            // txtbox_Player1_Name
            // 
            this.txtbox_Player1_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.txtbox_Player1_Name.Location = new System.Drawing.Point(296, 54);
            this.txtbox_Player1_Name.Margin = new System.Windows.Forms.Padding(4);
            this.txtbox_Player1_Name.Name = "txtbox_Player1_Name";
            this.txtbox_Player1_Name.Size = new System.Drawing.Size(176, 27);
            this.txtbox_Player1_Name.TabIndex = 11;
            this.txtbox_Player1_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_Player1
            // 
            this.lbl_Player1.AutoSize = true;
            this.lbl_Player1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Player1.ForeColor = System.Drawing.Color.DarkOrange;
            this.lbl_Player1.Location = new System.Drawing.Point(481, 58);
            this.lbl_Player1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Player1.Name = "lbl_Player1";
            this.lbl_Player1.Size = new System.Drawing.Size(80, 20);
            this.lbl_Player1.TabIndex = 10;
            this.lbl_Player1.Text = "بازیکن اول";
            // 
            // frmGameSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::guessWhichHandGame_Complete.Properties.Resources.bg_setting;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(663, 566);
            this.Controls.Add(this.upDown_winningScore);
            this.Controls.Add(this.btn_StartGame);
            this.Controls.Add(this.lbl_HowMuch);
            this.Controls.Add(this.txtbox_Player2_Name);
            this.Controls.Add(this.lbl_Player2);
            this.Controls.Add(this.txtbox_Player1_Name);
            this.Controls.Add(this.lbl_Player1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmGameSetting";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تنظیمات بازی";
            ((System.ComponentModel.ISupportInitialize)(this.upDown_winningScore)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown upDown_winningScore;
        private System.Windows.Forms.Button btn_StartGame;
        private System.Windows.Forms.Label lbl_HowMuch;
        private System.Windows.Forms.TextBox txtbox_Player2_Name;
        private System.Windows.Forms.Label lbl_Player2;
        private System.Windows.Forms.TextBox txtbox_Player1_Name;
        private System.Windows.Forms.Label lbl_Player1;
    }
}

