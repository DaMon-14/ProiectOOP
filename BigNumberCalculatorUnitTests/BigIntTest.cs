using BigNumberCalculator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BigNumberCalculatorUnitTests
{
    [TestClass]
    internal class BigIntTest : BigInt
    {
        public BigIntTest MultiplyOperation(BigIntTest b)
        {
            BigInt result = base.MultiplyOperation((BigInt)b);
            return new BigIntTest(result.ToString());
        }
        public BigIntTest(string number) : base(number){}
        public BigIntTest() : base() {}
        public BigIntTest AddOperation(BigIntTest b)
        {
            BigInt result = base.AddOperation((BigInt)b);
            return new BigIntTest(result.ToString());
        }
        public BigIntTest SubtractOperation(BigIntTest b)
        {
            BigInt result = base.SubtractOperation((BigInt)b);
            return new BigIntTest(result.ToString());
        }

        public int CompareTo(BigIntTest b)
        {
            return base.CompareTo((BigInt)b);
        }
    }
}
