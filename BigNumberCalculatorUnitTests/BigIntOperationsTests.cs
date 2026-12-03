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
            //small + big
            BigInt num1 = new BigInt("12345678901234567890");
            BigInt num2 = new BigInt("98765432109876543210");
            BigInt expected = new BigInt("111111111011111111100");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //big + small
            num1 = new BigInt("99999999999999999999");
            num2 = new BigInt("1");
            expected = new BigInt("100000000000000000000");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //equal numbers
            num1 = new BigInt("12");
            num2 = new BigInt("12");
            expected = new BigInt("24");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddPozNeg()
        {
            //small + -big
            BigInt num1 = new BigInt("12587257278");
            BigInt num2 = new BigInt("-53725797327");
            BigInt expected = new BigInt("-41138540049");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //big + -small
            num1 = new BigInt("53725797327");
            num2 = new BigInt("-12587257278");
            expected = new BigInt("41138540049");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //equal numbers
            num1 = new BigInt("12");
            num2 = new BigInt("-12");
            expected = new BigInt("0");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddNegNeg()
        {
            //small + big
            BigInt num1 = new BigInt("-12345678901234567890");
            BigInt num2 = new BigInt("-98765432109876543210");
            BigInt expected = new BigInt("-111111111011111111100");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //big + small
            num1 = new BigInt("-99999999999999999999");
            num2 = new BigInt("-1");
            expected = new BigInt("-100000000000000000000");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //equal numbers
            num1 = new BigInt("-12");
            num2 = new BigInt("-12");
            expected = new BigInt("-24");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddNegPoz()
        {
            BigInt num1 = new BigInt("-12");
            BigInt num2 = new BigInt("12");
            BigInt expected = new BigInt("0");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }
    }
}
