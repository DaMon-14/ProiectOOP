using Microsoft.VisualStudio.TestTools.UnitTesting;
using BigNumberCalculator;
using System;

namespace BigNumberCalculatorUnitTests
{
    [TestClass]
    public class BigIntOperationsTests
    {
        [TestMethod] 
        void SubtractPozPoz()
        {
            //small - big
            BigInt num1 = new BigInt("12345678901234567890");
            BigInt num2 = new BigInt("98765432109876543210");
            BigInt expected = new BigInt("-86419753208641975320");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //big - small
            num1 = new BigInt("98765432109876543210");
            num2 = new BigInt("12345678901234567890");
            expected = new BigInt("86419753208641975320");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //equal numbers
            num1 = new BigInt("12");
            num2 = new BigInt("12");
            expected = new BigInt("0");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractPozNeg()
        {
            //small - -big
            BigInt num1 = new BigInt("12345678901234567890");
            BigInt num2 = new BigInt("-98765432109876543210");
            BigInt expected = new BigInt("111111111011111111100");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //big - -small
            num1 = new BigInt("98765432109876543210");
            num2 = new BigInt("-12345678901234567890");
            expected = new BigInt("111111111011111111100");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //equal numbers
            num1 = new BigInt("12");
            num2 = new BigInt("-12");
            expected = new BigInt("24");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractNegPoz()
        {
            //-small - big
            BigInt num1 = new BigInt("-12345678901234567890");
            BigInt num2 = new BigInt("98765432109876543210");
            BigInt expected = new BigInt("-111111111011111111100");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //-big - small
            num1 = new BigInt("-98765432109876543210");
            num2 = new BigInt("12345678901234567890");
            expected = new BigInt("-111111111011111111100");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //equal numbers
            num1 = new BigInt("-12");
            num2 = new BigInt("12");
            expected = new BigInt("-24");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractNegNeg()
        {
            //-small - -big
            BigInt num1 = new BigInt("-12345678901234567890");
            BigInt num2 = new BigInt("-98765432109876543210");
            BigInt expected = new BigInt("86419753208641975320");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //-big - -small
            num1 = new BigInt("-98765432109876543210");
            num2 = new BigInt("-12345678901234567890");
            expected = new BigInt("-86419753208641975320");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            //equal numbers
            num1 = new BigInt("-12");
            num2 = new BigInt("-12");
            expected = new BigInt("0");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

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

        [TestMethod]
        public void TestAddOperation()
        {
            BigIntTest num1 = new BigIntTest("123");
            BigIntTest num2 = new BigIntTest("1934");
            BigIntTest expected = new BigIntTest("2057");
            BigIntTest result = new BigIntTest();
            result = num1.Add(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void TestSubtractOperation()
        {
            BigIntTest num1 = new BigIntTest("235");
            BigIntTest num2 = new BigIntTest("1234");
            BigIntTest expected = new BigIntTest("-999");
            BigIntTest result = new BigIntTest();
            result = num1.Subtract(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void TestCompareOperation()
        {
            //pozitive comparations
            BigIntTest num1 = new BigIntTest("1235");
            BigIntTest num2 = new BigIntTest("1235");
            int expected = 0;
            int result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            num1 = new BigIntTest("1235");
            num2 = new BigIntTest("1234");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            num1 = new BigIntTest("1235");
            num2 = new BigIntTest("1236");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            //negative comparations
            num1 = new BigIntTest("-1235");
            num2 = new BigIntTest("-1235");
            expected = 0;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            num1 = new BigIntTest("-1235");
            num2 = new BigIntTest("-1236");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            num1 = new BigIntTest("-1235");
            num2 = new BigIntTest("-1234");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            //poz + neg comparations
            num1 = new BigIntTest("1235");
            num2 = new BigIntTest("-1234");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            num1 = new BigIntTest("-1235");
            num2 = new BigIntTest("1234");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);
        }
    }
}
