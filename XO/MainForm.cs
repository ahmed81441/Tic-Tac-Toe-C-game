using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace XO
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        public string TextBoxPlayer1()
        {
            return tbPlayer1Name.Text;
        }

        public string TextBoxPlayer2()
        {
            return tbPlayer2Name.Text;
        }
        public int RoundsNumber()
        {
            return (int)nudRoundsNumber.Value;
        }


        private void button10_Click(object sender, EventArgs e)
        {
            Form Second = new Form1(this);
            Second.ShowDialog();
        }

        private void tbPlayer1Name_TextChanged(object sender, EventArgs e)
        {
           
        }
        private void tbPlayer2Name_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}
