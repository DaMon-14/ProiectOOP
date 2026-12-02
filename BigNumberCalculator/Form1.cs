using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BigNumberCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void compute_Click(object sender, EventArgs e)
        {
            BigInt num1 = new BigInt(No1TextBox.Text);
            BigInt num2 = new BigInt(No2TextBox.Text);
            string op = operationTextBox.Text;
            switch (op)
            {
               case "+":
                    resultTextBox.Text = (num1 + num2).ToString();
                    break;
                case "-":
                    resultTextBox.Text = (num1 - num2).ToString();
                    break;
                default:
                    MessageBox.Show("Invalid operation");
                    break;
            }
        }
    }
}
