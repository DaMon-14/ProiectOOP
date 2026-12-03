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
        private void RemoveLeadingZeros()
        {
            while (digits.Count > 1 && digits[digits.Count - 1] == 0)
            {
                digits.RemoveAt(digits.Count - 1);
            }
        }

        protected override BigInt Subtract(BigInt b)
        {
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
        }

        protected override BigInt Add(BigInt b)
        {
            BigInt result = new BigInt();
            BigInt a = this;
            byte carry=0;

            if (a < b)
            {
                result.isNegative = b.isNegative;
            }
            else if (a > b)
            {
                result.isNegative = a.isNegative;
            }

            if (a.digits.Count < b.digits.Count)
            {
                BigInt aux = a;
                a = b;
                b = aux;
            }

            for (int i = 0; i < b.digits.Count; i++)
            {
                int partialSum = a.digits[i] + b.digits[i] + carry;
                carry = partialSum >= 10 ? (byte)1 : (byte)0;
                result.digits.Add((byte)(partialSum % 10));
            }
            for (int i = b.digits.Count; i < a.digits.Count; i++)
            {
                int partialSum = a.digits[i] + carry;
                carry = partialSum >= 10 ? (byte)1 : (byte)0;
                result.digits.Add((byte)(partialSum % 10));
            }
            if (carry > 0)
            {
                result.digits.Add(carry);
            }
            result.RemoveLeadingZeros();
            return result;
        }

        protected override int Compare(BigInt b)
        {
            if (this.digits.Count != b.digits.Count)
            {
                return this.digits.Count - b.digits.Count;
            }
            for (int i = this.digits.Count - 1; i >= 0; i--)
            {
                if (this.digits[i] != b.digits[i])
                {
                    return this.digits[i] - b.digits[i];
                }
            }
            return 0;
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
