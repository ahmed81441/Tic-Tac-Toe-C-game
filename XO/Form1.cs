using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XO.Properties;

namespace XO
{
    public partial class Form1 : Form
    {
        MainForm _mainForm;

        public Form1(MainForm mainForm)
        {
            InitializeComponent();
            this._mainForm = mainForm;
            Game.GameCount = 0;
        }
        public enum enPlayer { Player1, Player2};
        public enum enWinner { Player1, Player2 , Draw };
        public struct GameInfo
        {
            public enWinner Winner;
            public bool GameOver;
            public int GameCount;
            public string Player1Name;
            public string Player2Name;
            public int RoundsNumber;
            public int CurrentRound;
            public int Player1Score;
            public int Player2Score;
            public int DrawScore;
            public bool IsFinalRound;
            

        }
        public enPlayer Player = enPlayer.Player1;
        public GameInfo Game = new GameInfo();
        
       
        public bool CheckValues(Button Btn1,Button Btn2,Button Btn3)
        {
            if (Btn1.Tag.ToString() != "?" && Btn1.Tag.ToString() == Btn2.Tag.ToString() && Btn1.Tag.ToString() == Btn3.Tag.ToString())
            {


                Btn1.BackColor = Color.DarkOliveGreen;
                Btn2.BackColor = Color.DarkOliveGreen;
                Btn3.BackColor = Color.DarkOliveGreen;
                gbGame.Enabled = false;
                if (Btn1.Tag.ToString() == "X")
                {
                    Game.Player1Score++;
                    lblPlayer1Score.Text = Game.Player1Score.ToString();
                    Game.Winner = enWinner.Player1;
                    lblWinner.Text = Game.Player1Name;
                    bool GameOver = true;
                    return true;
                }
                else if(Btn1.Tag.ToString() == "O")
                {
                    Game.Player2Score++;
                    lblPlayer2Score.Text = Game.Player2Score.ToString();
                    Game.Winner = enWinner.Player2;
                    lblWinner.Text = Game.Player2Name;
                    bool GameOver = true;
                    return true;
                }
            };
            if(Game.GameCount == 9)
            {
                Game.DrawScore++;
                lblDrawScore.Text = Game.DrawScore.ToString();
                gbGame.Enabled = false;
                Game.Winner = enWinner.Draw;
                lblWinner.Text = "Draw";
                bool GameOver = true;
                return true;
            }
            
            return false;
        }
        public void CheckIsFinalRound()
        {
            if (Game.CurrentRound == Game.RoundsNumber)
            {
                btnNextRound.Enabled = false;
            }
            else
            {
                btnNextRound.Enabled = true;
            }
        }
        public bool CheckWinner()
        {
           if(CheckValues(button1, button2, button3))
            {
                return true;
            }
            if (CheckValues(button4, button5, button6))
            {
                return true;
            }
            if (CheckValues(button7, button8, button9))
            {
                return true;
            }
            if (CheckValues(button1, button4, button7))
            {
                return true;
            }
            if (CheckValues(button2, button5, button8))
            {
                return true;
            }
            if (CheckValues(button3, button6, button9))
            {
                return true;
            }
            if (CheckValues(button1, button5, button9))
            {
                return true;
            }
            if (CheckValues(button3, button5, button7))
            {
                return true;
            }
            return false ;
        }
       
        
        public void ClickButton(Button Btn)
        {
            if (Btn.Tag != "?")
            {
                MessageBox.Show("Error Button", "Please Choose Another Button");
            }
            if (Btn.Tag == "?") {
                switch (Player)
                {
                    case enPlayer.Player1:

                        lblTurn.Text = Game.Player2Name;
                        Player = enPlayer.Player2;
                        Game.GameCount++;
                        Btn.Image = Resources.X1;
                        Btn.Tag = "X";
                        if (CheckWinner())
                        {
                            if (Game.CurrentRound == Game.RoundsNumber)
                            {
                                btnNextRound.Enabled = false;
                                
                                if (Game.Player1Score > Game.Player2Score)
                                {
                                    MessageBox.Show( Game.Player1Name, "Winner");
                                }
                                else if(Game.Player2Score > Game.Player1Score)
                                {
                                    MessageBox.Show( Game.Player2Name, "Winner");
                                }
                                else
                                {
                                    MessageBox.Show("Draw", "Winner");
                                }
                            }
                            else
                            {
                                btnNextRound.Enabled = true;
                            }
                        }
                            
                        break;
                    case enPlayer.Player2:
                        Player = enPlayer.Player1;
                        lblTurn.Text = Game.Player1Name;
                        Game.GameCount++;
                        Btn.Image = Resources.O1;
                        Btn.Tag = "O";
                        if (CheckWinner())
                        {
                            if (Game.CurrentRound == Game.RoundsNumber)
                            {
                                Game.IsFinalRound = true;
                                btnNextRound.Enabled = false;
                                if (Game.Player1Score > Game.Player2Score)
                                {
                                    MessageBox.Show( Game.Player1Name,"Winner");
                                }
                                else if (Game.Player2Score > Game.Player1Score)
                                {
                                    MessageBox.Show(Game.Player2Name, "Winner");
                                }
                                else
                                {
                                    MessageBox.Show("Draw", "Winner");
                                }
                            }
                            else
                            {
                                Game.IsFinalRound = false;
                                btnNextRound.Enabled = true;
                            }
                        }
                        break;
                default:
                    break;
                }
        }   }
            
        void ResetButton(Button Btn)
        {
            Btn.Tag = "?";
            Btn.Image = Resources.question_mark_96;
            Btn.BackColor = Color.Black;
        }
        public void NextRound()
        {

            ResetButton(button1);
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);
            gbGame.Enabled = true;
            lblTurn.Text = Game.Player1Name;
            lblWinner.Text = "In Progress";
            Game.GameOver = false;
            Game.GameCount = 0;
            Game.Winner = enWinner.Draw;
            Player = enPlayer.Player1;
            btnNextRound.Enabled = false;
            Game.CurrentRound++;
            lblCurrentRound.Text = Game.CurrentRound.ToString() + "/" + Game.RoundsNumber.ToString();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Form Main = new MainForm();
            if (string.IsNullOrEmpty(_mainForm.TextBoxPlayer1()))
            {
                Game.Player1Name = "Player1";
            }
            else
                Game.Player1Name = _mainForm.TextBoxPlayer1();

            if (string.IsNullOrEmpty(_mainForm.TextBoxPlayer2()))
            {
                Game.Player2Name = "Player2";
            }
            else
                Game.Player2Name = _mainForm.TextBoxPlayer2();
            Game.RoundsNumber = _mainForm.RoundsNumber();
            Game.CurrentRound = 1;
            lblCurrentRound.Text = Game.CurrentRound.ToString() + "/" + Game.RoundsNumber.ToString();
            lblTurn.Text = Game.Player1Name;
            lblPlayer1NameScore.Text = Game.Player1Name;
            lblPlayer2NameScore.Text = Game.Player2Name;
            btnNextRound.Enabled = false;
        }

        private void button_Click(object sender, EventArgs e)
        {
            ClickButton((Button) sender);
        }
        

        private void btnNextRound_Click(object sender, EventArgs e)
        {
            NextRound();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                this.Close();
            }
            
            
        }
    }
}
