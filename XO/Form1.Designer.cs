namespace XO
{
    partial class Form1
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
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lblTurn = new System.Windows.Forms.Label();
            this.lblWinner = new System.Windows.Forms.Label();
            this.gbGame = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblDrawScore = new System.Windows.Forms.Label();
            this.lblPlayer1Score = new System.Windows.Forms.Label();
            this.lblPlayer2Score = new System.Windows.Forms.Label();
            this.lblPlayer2NameScore = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.lblPlayer1NameScore = new System.Windows.Forms.Label();
            this.btnNextRound = new System.Windows.Forms.Button();
            this.lblCurrentRound = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button10 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.gbGame.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.Crimson;
            this.lbl1.Location = new System.Drawing.Point(84, 84);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(114, 51);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "Turn";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.Crimson;
            this.lbl2.Location = new System.Drawing.Point(76, 195);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(142, 42);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "Winner";
            // 
            // lblTurn
            // 
            this.lblTurn.AutoSize = true;
            this.lblTurn.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurn.ForeColor = System.Drawing.Color.White;
            this.lblTurn.Location = new System.Drawing.Point(63, 135);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Size = new System.Drawing.Size(169, 51);
            this.lblTurn.TabIndex = 2;
            this.lblTurn.Text = "Player1";
            this.lblTurn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWinner
            // 
            this.lblWinner.AutoSize = true;
            this.lblWinner.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinner.ForeColor = System.Drawing.Color.White;
            this.lblWinner.Location = new System.Drawing.Point(23, 256);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(242, 51);
            this.lblWinner.TabIndex = 3;
            this.lblWinner.Text = "In Progress";
            this.lblWinner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbGame
            // 
            this.gbGame.Controls.Add(this.button5);
            this.gbGame.Controls.Add(this.button9);
            this.gbGame.Controls.Add(this.button1);
            this.gbGame.Controls.Add(this.button8);
            this.gbGame.Controls.Add(this.button2);
            this.gbGame.Controls.Add(this.button7);
            this.gbGame.Controls.Add(this.button3);
            this.gbGame.Controls.Add(this.button6);
            this.gbGame.Controls.Add(this.button4);
            this.gbGame.Location = new System.Drawing.Point(315, 124);
            this.gbGame.Name = "gbGame";
            this.gbGame.Size = new System.Drawing.Size(545, 400);
            this.gbGame.TabIndex = 14;
            this.gbGame.TabStop = false;
            this.gbGame.Text = "groupBox1";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.groupBox1.Controls.Add(this.lblDrawScore);
            this.groupBox1.Controls.Add(this.lblPlayer1Score);
            this.groupBox1.Controls.Add(this.lblPlayer2Score);
            this.groupBox1.Controls.Add(this.lblPlayer2NameScore);
            this.groupBox1.Controls.Add(this.lbl);
            this.groupBox1.Controls.Add(this.lblPlayer1NameScore);
            this.groupBox1.ForeColor = System.Drawing.Color.Coral;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(727, 55);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Score";
            // 
            // lblDrawScore
            // 
            this.lblDrawScore.AutoSize = true;
            this.lblDrawScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.lblDrawScore.ForeColor = System.Drawing.Color.Crimson;
            this.lblDrawScore.Location = new System.Drawing.Point(617, 18);
            this.lblDrawScore.Name = "lblDrawScore";
            this.lblDrawScore.Size = new System.Drawing.Size(30, 31);
            this.lblDrawScore.TabIndex = 22;
            this.lblDrawScore.Text = "0";
            // 
            // lblPlayer1Score
            // 
            this.lblPlayer1Score.AutoSize = true;
            this.lblPlayer1Score.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.lblPlayer1Score.ForeColor = System.Drawing.Color.Crimson;
            this.lblPlayer1Score.Location = new System.Drawing.Point(142, 18);
            this.lblPlayer1Score.Name = "lblPlayer1Score";
            this.lblPlayer1Score.Size = new System.Drawing.Size(30, 31);
            this.lblPlayer1Score.TabIndex = 21;
            this.lblPlayer1Score.Text = "0";
            // 
            // lblPlayer2Score
            // 
            this.lblPlayer2Score.AutoSize = true;
            this.lblPlayer2Score.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.lblPlayer2Score.ForeColor = System.Drawing.Color.Crimson;
            this.lblPlayer2Score.Location = new System.Drawing.Point(395, 18);
            this.lblPlayer2Score.Name = "lblPlayer2Score";
            this.lblPlayer2Score.Size = new System.Drawing.Size(30, 31);
            this.lblPlayer2Score.TabIndex = 20;
            this.lblPlayer2Score.Text = "0";
            // 
            // lblPlayer2NameScore
            // 
            this.lblPlayer2NameScore.AutoSize = true;
            this.lblPlayer2NameScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.lblPlayer2NameScore.ForeColor = System.Drawing.Color.White;
            this.lblPlayer2NameScore.Location = new System.Drawing.Point(267, 18);
            this.lblPlayer2NameScore.Name = "lblPlayer2NameScore";
            this.lblPlayer2NameScore.Size = new System.Drawing.Size(122, 31);
            this.lblPlayer2NameScore.TabIndex = 19;
            this.lblPlayer2NameScore.Text = "Player2:";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.lbl.ForeColor = System.Drawing.Color.White;
            this.lbl.Location = new System.Drawing.Point(520, 18);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(91, 31);
            this.lbl.TabIndex = 18;
            this.lbl.Text = "Draw:";
            // 
            // lblPlayer1NameScore
            // 
            this.lblPlayer1NameScore.AutoSize = true;
            this.lblPlayer1NameScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.lblPlayer1NameScore.ForeColor = System.Drawing.Color.White;
            this.lblPlayer1NameScore.Location = new System.Drawing.Point(14, 18);
            this.lblPlayer1NameScore.Name = "lblPlayer1NameScore";
            this.lblPlayer1NameScore.Size = new System.Drawing.Size(122, 31);
            this.lblPlayer1NameScore.TabIndex = 17;
            this.lblPlayer1NameScore.Text = "Player1:";
            // 
            // btnNextRound
            // 
            this.btnNextRound.BackColor = System.Drawing.Color.Black;
            this.btnNextRound.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextRound.ForeColor = System.Drawing.Color.Lime;
            this.btnNextRound.Location = new System.Drawing.Point(23, 327);
            this.btnNextRound.Name = "btnNextRound";
            this.btnNextRound.Size = new System.Drawing.Size(252, 55);
            this.btnNextRound.TabIndex = 15;
            this.btnNextRound.Text = "Next Round";
            this.btnNextRound.UseVisualStyleBackColor = false;
            this.btnNextRound.Click += new System.EventHandler(this.btnNextRound_Click);
            // 
            // lblCurrentRound
            // 
            this.lblCurrentRound.AutoSize = true;
            this.lblCurrentRound.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.lblCurrentRound.ForeColor = System.Drawing.Color.Crimson;
            this.lblCurrentRound.Location = new System.Drawing.Point(154, 473);
            this.lblCurrentRound.Name = "lblCurrentRound";
            this.lblCurrentRound.Size = new System.Drawing.Size(55, 31);
            this.lblCurrentRound.TabIndex = 24;
            this.lblCurrentRound.Text = "0/3";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.8F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(26, 473);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 31);
            this.label2.TabIndex = 23;
            this.label2.Text = "Round:";
            // 
            // button10
            // 
            this.button10.BackColor = System.Drawing.Color.Black;
            this.button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button10.ForeColor = System.Drawing.Color.Red;
            this.button10.Location = new System.Drawing.Point(63, 399);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(169, 56);
            this.button10.TabIndex = 25;
            this.button10.Text = "Reset";
            this.button10.UseVisualStyleBackColor = false;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button5
            // 
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Image = global::XO.Properties.Resources.question_mark_96;
            this.button5.Location = new System.Drawing.Point(206, 148);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(144, 112);
            this.button5.TabIndex = 9;
            this.button5.Tag = "?";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button_Click);
            // 
            // button9
            // 
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Image = global::XO.Properties.Resources.question_mark_96;
            this.button9.Location = new System.Drawing.Point(368, 275);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(144, 112);
            this.button9.TabIndex = 13;
            this.button9.Tag = "?";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button_Click);
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::XO.Properties.Resources.question_mark_96;
            this.button1.Location = new System.Drawing.Point(44, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(144, 112);
            this.button1.TabIndex = 5;
            this.button1.Tag = "?";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button_Click);
            // 
            // button8
            // 
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Image = global::XO.Properties.Resources.question_mark_96;
            this.button8.Location = new System.Drawing.Point(206, 275);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(144, 112);
            this.button8.TabIndex = 12;
            this.button8.Tag = "?";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button_Click);
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = global::XO.Properties.Resources.question_mark_96;
            this.button2.Location = new System.Drawing.Point(206, 21);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(144, 112);
            this.button2.TabIndex = 6;
            this.button2.Tag = "?";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button_Click);
            // 
            // button7
            // 
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Image = global::XO.Properties.Resources.question_mark_96;
            this.button7.Location = new System.Drawing.Point(44, 275);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(144, 112);
            this.button7.TabIndex = 11;
            this.button7.Tag = "?";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button_Click);
            // 
            // button3
            // 
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Image = global::XO.Properties.Resources.question_mark_96;
            this.button3.Location = new System.Drawing.Point(368, 21);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(144, 112);
            this.button3.TabIndex = 7;
            this.button3.Tag = "?";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button_Click);
            // 
            // button6
            // 
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Image = global::XO.Properties.Resources.question_mark_96;
            this.button6.Location = new System.Drawing.Point(368, 148);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(144, 112);
            this.button6.TabIndex = 10;
            this.button6.Tag = "?";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button_Click);
            // 
            // button4
            // 
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Image = global::XO.Properties.Resources.question_mark_96;
            this.button4.Location = new System.Drawing.Point(44, 148);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(144, 112);
            this.button4.TabIndex = 8;
            this.button4.Tag = "?";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(896, 574);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.lblCurrentRound);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnNextRound);
            this.Controls.Add(this.gbGame);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.lblTurn);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbGame.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.GroupBox gbGame;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblPlayer1NameScore;
        private System.Windows.Forms.Label lblPlayer2NameScore;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label lblDrawScore;
        private System.Windows.Forms.Label lblPlayer1Score;
        private System.Windows.Forms.Label lblPlayer2Score;
        private System.Windows.Forms.Button btnNextRound;
        private System.Windows.Forms.Label lblCurrentRound;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button10;
    }
}

