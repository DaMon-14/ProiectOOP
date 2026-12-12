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
    public partial class CalculatorForm : Form
    {
        private readonly CalculatorEngine calculatorEngine = new CalculatorEngine();
        public CalculatorForm()
        {
            InitializeComponent();
            calculatorEngine.StateChanged += CalculatorEngine_StateChange;
        }

        private void CalculatorEngine_StateChange(object sender, EventArgs e)
        {
            if (sender is CalculatorEngine engine)
            {
                no1TextBox.Text = engine.GetNumber1();
                no2TextBox.Text = engine.GetNumber2();
                resultTextBox.Text = engine.GetResult();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
        private void CalculatorButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                calculatorEngine.ButtonPressed(sender, e);
            }
        }
    }
}
