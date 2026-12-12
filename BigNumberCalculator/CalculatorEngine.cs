using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BigNumberCalculator
{
    internal class CalculatorEngine
    {
        private string Number1 = string.Empty;
        private string Number2 = string.Empty;
        private bool whichButton = true; // true for Number1, false for Number2
        private string operation = string.Empty;
        private string result = string.Empty;

        public event EventHandler StateChanged;

        // Standard C# pattern for raising an event safely
        protected virtual void OnStateChanged()
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }

        public string GetNumber1()
        {
            return Number1;
        }
        public string GetNumber2() {
            return Number2;
            }
        public string GetResult() {
            return result;
        }

        public void ButtonPressed(object sender,  EventArgs e)
        {
            Button btn = (Button)sender;
            int buttonFunction = ButtonFunction(btn);
            switch (buttonFunction)
            {
                case 1: // Number button
                    if (whichButton)
                    {
                        Number1 += btn.Text;
                    }
                    else
                    {
                        Number2 += btn.Text;
                    }
                    break;
                case 2: // Operator button
                    whichButton = false; // Switch to Number2
                    operation = btn.Text;
                    if(operation == "v") operation = "sqrt"; // Change the operation to "sqrt" for square root
                    break;
                case 3: // Equals button
                    BigInt num1 = new BigInt(Number1);
                    BigInt num2 = new BigInt(Number2);
                    BigInt result = new BigInt();
                    switch (operation)
                    {
                        case "+":
                            result = num1 + num2;
                            break;
                        case "-":
                            result = num1 - num2;
                            break;
                        case "*":
                            //result = num1 * num2;
                            break;
                        case "/":
                            //result = num1 / num2;
                            break;
                        case "sqrt":
                            //result = BigInt.Sqrt(num1);
                            break;
                        default:
                            break;
                    }
                    this.result = result.ToString();
                    break;
                case 4: // Clear button
                    Number1 = string.Empty;
                    Number2 = string.Empty;
                    whichButton = true; // Reset to Number1
                    break;
                default:
                    break;
            }
            OnStateChanged();
        }

        private int ButtonFunction(Button btn)
        {
            if ("1234567890".Contains(btn.Text))
            {
                return 1; // Number button
            }
            else if ("+-*/v".Contains(btn.Text))
            {
                return 2; // Operator button
            }else if ("=".Contains(btn.Text))
            {
                return 3; // Equals button
            }
            else if ("C".Contains(btn.Text))
            {
                return 4; // Clear button
            }
            else
            {
                return 0; // Unknown button
            }
        }
    }
}
