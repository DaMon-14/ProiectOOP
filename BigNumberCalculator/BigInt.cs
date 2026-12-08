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

        protected override BigInt Subtract(BigInt b)
        {
            BigInt result = new BigInt();
            BigInt a = this;
            if (a.CompareTo(b) < 0)
            {
                result = b.Subtract(a);
                result.isNegative = !result.isNegative;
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
            /*
            BigInt result = new BigInt();
            BigInt a = this;
            byte carry = 0;

            if (a < b)
            {
                result.isNegative = b.isNegative;
            }
            else if (a > b)
            {
                result.isNegative = a.isNegative;
            }
            else
            {
                result.isNegative = false;
            }

            if (a.digits.Count < b.digits.Count)
            {
                BigInt aux = a;
                a = b;
                b = aux;
            }

            for (int i = 0; i < b.digits.Count; i++)
            {
                int partialDiff = a.digits[i] - b.digits[i] - carry;
                if (partialDiff < 0)
                {
                    partialDiff += 10;
                    carry = 1;
                }
                else
                {
                    carry = 0;
                }
                result.digits.Add(partialDiff);
            }
            for (int i = b.digits.Count; i < a.digits.Count; i++)
            {
                int partialDiff = a.digits[i] - carry;
                if (partialDiff < 0)
                {
                    partialDiff += 10;
                    carry = 1;
                }
                else
                {
                    carry = 0;
                }
                result.digits.Add(partialDiff);
            }
            result.RemoveLeadingZeros();
            return result;
            */
        }

        protected override BigInt Add(BigInt b)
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
            if (this.digits.Count != b.digits.Count)
            {
                return this.digits.Count - b.digits.Count<0?-1:1;
            }

            int mostDigits = Math.Max(this.digits.Count, b.digits.Count);
            for (int i = 0; i < mostDigits; i++)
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
