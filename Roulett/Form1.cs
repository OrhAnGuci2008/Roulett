using System;
using System.Windows.Forms;

namespace Roulett
{
    public partial class Form1 : Form
    {
        int balance = 1000;

        Random rng = new Random();


        public Form1()
        {
            InitializeComponent();


            lblBalance.Text = $"Saldo: {balance} kr";

            comboColor.Items.Add("Red");
            comboColor.Items.Add("Black");
            comboColor.SelectedIndex = 0;

            numBet.Minimum = 10;
            numBet.Maximum = 1000;
            numBet.Value = 10;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            balance += 500;
            lblBalance.Text = $"Balance: {balance} kr";
            MessageBox.Show("You deposited 500 kr");
        }


        private void btnSpin_Click(object sender, EventArgs e)
        {
            int bet = (int)numBet.Value;

            if (bet > balance)
            {
                MessageBox.Show("You don't have enough money");
                return;
            }

            int number = rng.Next(0, 37);

            string color;
            if (number == 0)
                color = "Green";
            else if (number % 2 == 0)
                color = "Black";
            else
                color = "Red";

            string chosenColor = comboColor.SelectedItem.ToString();

            if (chosenColor == color)
            {
                int win = bet * 2;
                balance += win;
                lblResult.Text = $"Result: {number} ({color}) - YOU WIN {win} kr!";
                lblResult.ForeColor = System.Drawing.Color.Gold;
            }
            else
            {
                balance -= bet;
                lblResult.Text = $"Result: {number} ({color}) - YOU LOSE {bet} kr!";
                lblResult.ForeColor = System.Drawing.Color.White;
            }

            lblBalance.Text = $"Balance: {balance} kr";

        }
    }
}

