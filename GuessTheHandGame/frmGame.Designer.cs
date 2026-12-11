namespace guessWhichHandGame_Complete
{
    partial class frmGame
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
            this.picbox_golRight = new System.Windows.Forms.PictureBox();
            this.picbox_golLeft = new System.Windows.Forms.PictureBox();
            this.picbox_pouchRight = new System.Windows.Forms.PictureBox();
            this.picbox_pouchLeft = new System.Windows.Forms.PictureBox();
            this.picbox_closeRight = new System.Windows.Forms.PictureBox();
            this.picbox_closeLeft = new System.Windows.Forms.PictureBox();
            this.statusStripLBL = new System.Windows.Forms.StatusStrip();
            this.stripLBL_Player1_Name = new System.Windows.Forms.ToolStripStatusLabel();
            this.stripLBL_Player1_Score = new System.Windows.Forms.ToolStripStatusLabel();
            this.stripLBL_Player2_Name = new System.Windows.Forms.ToolStripStatusLabel();
            this.stripLBL_Player2_Score = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl_PlayerTurn = new System.Windows.Forms.Label();
            this.lbl_Turn = new System.Windows.Forms.Label();
            this.lblgol = new System.Windows.Forms.Label();
            this.lbl_statusMessage = new System.Windows.Forms.Label();
            this.btn_continueGame = new System.Windows.Forms.Button();
            this.stripLBL_winningScore = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_golRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_golLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_pouchRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_pouchLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_closeRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_closeLeft)).BeginInit();
            this.statusStripLBL.SuspendLayout();
            this.SuspendLayout();
            // 
            // picbox_golRight
            // 
            this.picbox_golRight.Image = global::guessWhichHandGame_Complete.Properties.Resources.gol_right;
            this.picbox_golRight.Location = new System.Drawing.Point(681, 73);
            this.picbox_golRight.Name = "picbox_golRight";
            this.picbox_golRight.Size = new System.Drawing.Size(345, 211);
            this.picbox_golRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbox_golRight.TabIndex = 5;
            this.picbox_golRight.TabStop = false;
            this.picbox_golRight.Visible = false;
            // 
            // picbox_golLeft
            // 
            this.picbox_golLeft.Image = global::guessWhichHandGame_Complete.Properties.Resources.gol_left;
            this.picbox_golLeft.Location = new System.Drawing.Point(76, 73);
            this.picbox_golLeft.Name = "picbox_golLeft";
            this.picbox_golLeft.Size = new System.Drawing.Size(345, 211);
            this.picbox_golLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbox_golLeft.TabIndex = 4;
            this.picbox_golLeft.TabStop = false;
            this.picbox_golLeft.Visible = false;
            // 
            // picbox_pouchRight
            // 
            this.picbox_pouchRight.Image = global::guessWhichHandGame_Complete.Properties.Resources.pouch_right;
            this.picbox_pouchRight.Location = new System.Drawing.Point(711, 43);
            this.picbox_pouchRight.Name = "picbox_pouchRight";
            this.picbox_pouchRight.Size = new System.Drawing.Size(345, 211);
            this.picbox_pouchRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbox_pouchRight.TabIndex = 3;
            this.picbox_pouchRight.TabStop = false;
            this.picbox_pouchRight.Visible = false;
            // 
            // picbox_pouchLeft
            // 
            this.picbox_pouchLeft.Image = global::guessWhichHandGame_Complete.Properties.Resources.pouch_left;
            this.picbox_pouchLeft.Location = new System.Drawing.Point(47, 43);
            this.picbox_pouchLeft.Name = "picbox_pouchLeft";
            this.picbox_pouchLeft.Size = new System.Drawing.Size(345, 211);
            this.picbox_pouchLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbox_pouchLeft.TabIndex = 2;
            this.picbox_pouchLeft.TabStop = false;
            this.picbox_pouchLeft.Visible = false;
            // 
            // picbox_closeRight
            // 
            this.picbox_closeRight.Image = global::guessWhichHandGame_Complete.Properties.Resources.close_right;
            this.picbox_closeRight.Location = new System.Drawing.Point(743, 12);
            this.picbox_closeRight.Name = "picbox_closeRight";
            this.picbox_closeRight.Size = new System.Drawing.Size(345, 211);
            this.picbox_closeRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbox_closeRight.TabIndex = 1;
            this.picbox_closeRight.TabStop = false;
            this.picbox_closeRight.Click += new System.EventHandler(this.picbox_closeRight_Click);
            // 
            // picbox_closeLeft
            // 
            this.picbox_closeLeft.Image = global::guessWhichHandGame_Complete.Properties.Resources.close_left;
            this.picbox_closeLeft.Location = new System.Drawing.Point(12, 12);
            this.picbox_closeLeft.Name = "picbox_closeLeft";
            this.picbox_closeLeft.Size = new System.Drawing.Size(345, 211);
            this.picbox_closeLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picbox_closeLeft.TabIndex = 0;
            this.picbox_closeLeft.TabStop = false;
            this.picbox_closeLeft.Click += new System.EventHandler(this.picbox_closeLeft_Click);
            // 
            // statusStripLBL
            // 
            this.statusStripLBL.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStripLBL.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stripLBL_Player1_Name,
            this.stripLBL_Player1_Score,
            this.stripLBL_Player2_Name,
            this.stripLBL_Player2_Score,
            this.stripLBL_winningScore});
            this.statusStripLBL.Location = new System.Drawing.Point(0, 536);
            this.statusStripLBL.Name = "statusStripLBL";
            this.statusStripLBL.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStripLBL.Size = new System.Drawing.Size(1100, 26);
            this.statusStripLBL.TabIndex = 6;
            this.statusStripLBL.Text = "statusStrip1";
            // 
            // stripLBL_Player1_Name
            // 
            this.stripLBL_Player1_Name.Name = "stripLBL_Player1_Name";
            this.stripLBL_Player1_Name.Size = new System.Drawing.Size(107, 20);
            this.stripLBL_Player1_Name.Text = "نام بازیکن اول : ";
            // 
            // stripLBL_Player1_Score
            // 
            this.stripLBL_Player1_Score.Margin = new System.Windows.Forms.Padding(0, 4, 30, 2);
            this.stripLBL_Player1_Score.Name = "stripLBL_Player1_Score";
            this.stripLBL_Player1_Score.Size = new System.Drawing.Size(17, 20);
            this.stripLBL_Player1_Score.Text = "0";
            // 
            // stripLBL_Player2_Name
            // 
            this.stripLBL_Player2_Name.Name = "stripLBL_Player2_Name";
            this.stripLBL_Player2_Name.Size = new System.Drawing.Size(110, 20);
            this.stripLBL_Player2_Name.Text = "نام بازیکن دوم : ";
            // 
            // stripLBL_Player2_Score
            // 
            this.stripLBL_Player2_Score.Margin = new System.Windows.Forms.Padding(0, 4, 30, 2);
            this.stripLBL_Player2_Score.Name = "stripLBL_Player2_Score";
            this.stripLBL_Player2_Score.Size = new System.Drawing.Size(17, 20);
            this.stripLBL_Player2_Score.Text = "0";
            // 
            // lbl_PlayerTurn
            // 
            this.lbl_PlayerTurn.AutoSize = true;
            this.lbl_PlayerTurn.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_PlayerTurn.Location = new System.Drawing.Point(498, 13);
            this.lbl_PlayerTurn.Name = "lbl_PlayerTurn";
            this.lbl_PlayerTurn.Size = new System.Drawing.Size(59, 20);
            this.lbl_PlayerTurn.TabIndex = 9;
            this.lbl_PlayerTurn.Text = "label2";
            // 
            // lbl_Turn
            // 
            this.lbl_Turn.AutoSize = true;
            this.lbl_Turn.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Turn.Location = new System.Drawing.Point(552, 12);
            this.lbl_Turn.Name = "lbl_Turn";
            this.lbl_Turn.Size = new System.Drawing.Size(58, 20);
            this.lbl_Turn.TabIndex = 8;
            this.lbl_Turn.Text = " : نوبت";
            // 
            // lblgol
            // 
            this.lblgol.AutoSize = true;
            this.lblgol.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblgol.Location = new System.Drawing.Point(43, 427);
            this.lblgol.Name = "lblgol";
            this.lblgol.Size = new System.Drawing.Size(0, 20);
            this.lblgol.TabIndex = 13;
            // 
            // lbl_statusMessage
            // 
            this.lbl_statusMessage.AutoSize = true;
            this.lbl_statusMessage.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_statusMessage.Location = new System.Drawing.Point(43, 368);
            this.lbl_statusMessage.Name = "lbl_statusMessage";
            this.lbl_statusMessage.Size = new System.Drawing.Size(176, 20);
            this.lbl_statusMessage.TabIndex = 12;
            this.lbl_statusMessage.Text = "lbl_status_message";
            this.lbl_statusMessage.Visible = false;
            // 
            // btn_continueGame
            // 
            this.btn_continueGame.Location = new System.Drawing.Point(450, 427);
            this.btn_continueGame.Name = "btn_continueGame";
            this.btn_continueGame.Size = new System.Drawing.Size(202, 66);
            this.btn_continueGame.TabIndex = 14;
            this.btn_continueGame.Text = "...برو بعدی";
            this.btn_continueGame.UseVisualStyleBackColor = true;
            this.btn_continueGame.Click += new System.EventHandler(this.btn_continueGame_Click);
            // 
            // stripLBL_winningScore
            // 
            this.stripLBL_winningScore.Name = "stripLBL_winningScore";
            this.stripLBL_winningScore.Size = new System.Drawing.Size(77, 20);
            this.stripLBL_winningScore.Text = "امتیاز برنده";
            // 
            // frmGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrange;
            this.ClientSize = new System.Drawing.Size(1100, 562);
            this.Controls.Add(this.btn_continueGame);
            this.Controls.Add(this.lblgol);
            this.Controls.Add(this.lbl_statusMessage);
            this.Controls.Add(this.lbl_PlayerTurn);
            this.Controls.Add(this.lbl_Turn);
            this.Controls.Add(this.statusStripLBL);
            this.Controls.Add(this.picbox_golRight);
            this.Controls.Add(this.picbox_golLeft);
            this.Controls.Add(this.picbox_pouchRight);
            this.Controls.Add(this.picbox_pouchLeft);
            this.Controls.Add(this.picbox_closeRight);
            this.Controls.Add(this.picbox_closeLeft);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmGame";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "گل یا پوچ";
            this.Load += new System.EventHandler(this.frmGame_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picbox_golRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_golLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_pouchRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_pouchLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_closeRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_closeLeft)).EndInit();
            this.statusStripLBL.ResumeLayout(false);
            this.statusStripLBL.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picbox_closeLeft;
        private System.Windows.Forms.PictureBox picbox_closeRight;
        private System.Windows.Forms.PictureBox picbox_pouchLeft;
        private System.Windows.Forms.PictureBox picbox_pouchRight;
        private System.Windows.Forms.PictureBox picbox_golLeft;
        private System.Windows.Forms.PictureBox picbox_golRight;
        private System.Windows.Forms.StatusStrip statusStripLBL;
        private System.Windows.Forms.ToolStripStatusLabel stripLBL_Player1_Name;
        private System.Windows.Forms.ToolStripStatusLabel stripLBL_Player1_Score;
        private System.Windows.Forms.ToolStripStatusLabel stripLBL_Player2_Name;
        private System.Windows.Forms.ToolStripStatusLabel stripLBL_Player2_Score;
        private System.Windows.Forms.Label lbl_PlayerTurn;
        private System.Windows.Forms.Label lbl_Turn;
        private System.Windows.Forms.Label lblgol;
        private System.Windows.Forms.Label lbl_statusMessage;
        private System.Windows.Forms.Button btn_continueGame;
        private System.Windows.Forms.ToolStripStatusLabel stripLBL_winningScore;
    }
}