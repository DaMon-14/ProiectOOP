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
        
        private void DigitButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string digit = btn.Text; // "0" through "9"
                Console.WriteLine($"Digit button clicked: {digit}");
            }
        }
    }
}
