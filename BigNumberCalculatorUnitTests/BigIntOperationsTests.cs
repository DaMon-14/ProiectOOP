using Microsoft.VisualStudio.TestTools.UnitTesting;
using BigNumberCalculator;
using System;

namespace BigNumberCalculatorUnitTests
{
    [TestClass]
    public class BigIntOperationsTests
    {
        [TestMethod]
        public void AddPozPoz()
        {
            BigInt num1 = new BigInt("12345678901234567890");
            BigInt num2 = new BigInt("98765432109876543210");
            BigInt expected = new BigInt("111111111011111111100");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }
    }
}
