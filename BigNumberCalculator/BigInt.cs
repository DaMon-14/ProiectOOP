using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace BigNumberCalculator
{
    internal class BigInt:BigNumber<BigInt>
    {
        protected override BigInt MultiplyOperation(BigInt b)
        {
            int numberBase = 10;
            BigInt result = new BigInt();
            for (int i = 0; i < this.digits.Count; i++)
            {
                int carry = 0;
                for (int j = 0; j < b.digits.Count || carry > 0; j++)
                {
                    int digitA = this.digits[i];
                    int digitB = j < b.digits.Count ? b.digits[j] : 0;
                    int existingValue = (i + j) < result.digits.Count ? result.digits[i + j] : 0;

                    int product = digitA * digitB + existingValue + carry;
                    if ((i + j) < result.digits.Count)
                    {
                        result.digits[i + j] = product % numberBase;
                    }
                    else
                    {
                        result.digits.Add(product % numberBase);
                    }
                    carry = product / numberBase;
                }
            }
            result.FixFormat();
            return result;
        }

        private void FixFormat()
        {
            //Remove leading zeros
            while (digits.Count > 1 && digits[digits.Count - 1] == 0)
            {
                digits.RemoveAt(digits.Count - 1);
            }

            if(digits.Count == 1 && digits[0] == 0)
            {
                isNegative = false;
            }
        }

        protected override BigInt SubtractOperation(BigInt b)
        {
            BigInt result = new BigInt();
            BigInt a = this;
            if (a.abs().CompareTo(b.abs()) < 0)
            {
                result = b.SubtractOperation(a);
                result.isNegative = !result.isNegative;
                result.FixFormat();
                return result;
            }
            int carry = 0;

            int mostDigits = Math.Max(a.digits.Count, b.digits.Count);
            for (int i = 0; i < mostDigits; i++)
            {
                int digitA = i < a.digits.Count ? a.digits[i] : 0;
                int digitB = i < b.digits.Count ? b.digits[i] : 0;
                int sum = digitA - digitB;
                
                sum-= carry;
                if (sum < 0)
                {
                    carry = 1;
                    sum += 10;
                }
                else
                {
                    carry = 0;
                }

                result.digits.Add(sum);
            }
            if (carry != 0)
            {
                result.isNegative = true;
            }
            result.FixFormat();
            return result;
        }

        protected override BigInt AddOperation(BigInt b)
        {
            BigInt result = new BigInt();
            BigInt a = this;
            byte carry = 0;

            int mostDigits = Math.Max(a.digits.Count, b.digits.Count);
            for(int i = 0; i < mostDigits; i++)
            {
                byte digitA = i < a.digits.Count ? (byte)a.digits[i] : (byte)0;
                byte digitB = i < b.digits.Count ? (byte)b.digits[i] : (byte)0;
                int sum = digitA + digitB + carry;
                if (sum >= 10)
                {
                    carry = 1;
                    sum -= 10;
                }
                else
                {
                    carry = 0;
                }

                result.digits.Add((byte)sum);
            }
            if(carry > 0)
            {
                result.digits.Add(carry);
            }
            result.FixFormat();
            return result;
        }

        protected override int CompareTo(BigInt b)
        {
            if(this.isNegative && !b.isNegative)return -1;
            if (!this.isNegative && b.isNegative) return 1;
            int ret = 0;
            int mostDigits = Math.Max(this.digits.Count, b.digits.Count);
            for (int i = mostDigits-1; i >=0; i--)
            {
                int digitA = i < this.digits.Count ? (byte)this.digits[i] : (byte)0;
                int digitB = i < b.digits.Count ? (byte)b.digits[i] : (byte)0;
                int diff = digitA - digitB;
                if(diff != 0)
                {
                    ret = diff < 0 ? -1 : 1;
                    break;
                }
            }
            if(this.isNegative || b.isNegative)
            {
                ret = -ret;
            }
            return ret;
        }

        public BigInt()
        {
            digits = new List<int>();
            isNegative = false;
        }

        public BigInt(string s) : this()
        {
            parse(s);
            FixFormat();
        }

        public override bool parse(string s)
        {
            if (string.IsNullOrEmpty(s))
                return false;

            int startIndex = 0;
            if (s[0] == '-')
            {
                isNegative = true;
                startIndex = 1;
            }
            else if (s[0] == '+')
            {
                isNegative = false;
                startIndex = 1;
            }

            for (int i = s.Length - 1; i >= startIndex; i--)
            {
                if (!char.IsDigit(s[i]))
                    return false;

                digits.Add((byte)(s[i] - '0'));
            }
            this.FixFormat();
            return true;
        }

        public override string ToString()
        {
            string result = isNegative ? "-" : "";
            for (int i = digits.Count() - 1; i >= 0; i--)
            {
                result += digits[i].ToString();
            }
            return result;
        }
    }
}
