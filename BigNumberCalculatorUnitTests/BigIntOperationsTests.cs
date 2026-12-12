using Microsoft.VisualStudio.TestTools.UnitTesting;
using BigNumberCalculator;
using System;

namespace BigNumberCalculatorUnitTests
{
    [TestClass]
    public class BigIntOperationsTests
    {
        [TestMethod] 
        public void SubtractPozPoz()
        {
            // small - big (negative result)
            BigInt num1 = new BigInt("12345678901234567890");
            BigInt num2 = new BigInt("98765432109876543210");
            BigInt expected = new BigInt("-86419753208641975320");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // big - small (with borrows)
            num1 = new BigInt("98765432109876543210");
            num2 = new BigInt("12345678901234567890");
            expected = new BigInt("86419753208641975320");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow chain across multiple zeros
            num1 = new BigInt("100000000000000000000");
            num2 = new BigInt("1");
            expected = new BigInt("99999999999999999999");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // leading zero stripping (result shrinks to 1 digit)
            num1 = new BigInt("10000");
            num2 = new BigInt("9999");
            expected = new BigInt("1");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // different lengths, small - big
            num1 = new BigInt("999");
            num2 = new BigInt("1000");
            expected = new BigInt("-1");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // equal numbers (must be "0", never "-0")
            num1 = new BigInt("12345678901234567890");
            num2 = new BigInt("12345678901234567890");
            expected = new BigInt("0");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractPozNeg()
        {
            // a - (-b) = a + b
            BigInt num1 = new BigInt("1234567890");
            BigInt num2 = new BigInt("-9876543210");
            BigInt expected = new BigInt("11111111100");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // verify b.abs() did NOT mutate num2
            Assert.AreEqual("-9876543210", num2.ToString());

            // carry expanding digit count
            num1 = new BigInt("9999999999");
            num2 = new BigInt("-1");
            expected = new BigInt("10000000000");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractNegPoz()
        {
            // (-a) - b = -(a + b)
            BigInt num1 = new BigInt("-1234567890");
            BigInt num2 = new BigInt("9876543210");
            BigInt expected = new BigInt("-11111111100");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // carry expanding digit count
            num1 = new BigInt("-9999999999");
            num2 = new BigInt("1");
            expected = new BigInt("-10000000000");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // different lengths
            num1 = new BigInt("-500");
            num2 = new BigInt("75");
            expected = new BigInt("-575");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractNegNeg()
        {
            // |a| > |b| (stays negative)
            BigInt num1 = new BigInt("-1000");
            BigInt num2 = new BigInt("-250");
            BigInt expected = new BigInt("-750");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // verify b.abs() did NOT mutate num2
            Assert.AreEqual("-250", num2.ToString());

            // |a| < |b| (flips to positive)
            num1 = new BigInt("-250");
            num2 = new BigInt("-1000");
            expected = new BigInt("750");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // |a| == |b| (must be "0", never "-0")
            num1 = new BigInt("-1234567890");
            num2 = new BigInt("-1234567890");
            expected = new BigInt("0");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow chain across zeros
            num1 = new BigInt("-100000");
            num2 = new BigInt("-1");
            expected = new BigInt("-99999");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractZeroEdgeCases()
        {
            // 0 - 0
            BigInt num1 = new BigInt("0");
            BigInt num2 = new BigInt("0");
            BigInt expected = new BigInt("0");
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // positive - 0
            num1 = new BigInt("12345");
            num2 = new BigInt("0");
            expected = new BigInt("12345");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 0 - positive
            num1 = new BigInt("0");
            num2 = new BigInt("12345");
            expected = new BigInt("-12345");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // negative - 0
            num1 = new BigInt("-12345");
            num2 = new BigInt("0");
            expected = new BigInt("-12345");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 0 - negative
            num1 = new BigInt("0");
            num2 = new BigInt("-12345");
            expected = new BigInt("12345");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void SubtractLargeNumbers()
        {
            // 10^100 - 1 = 100 nines (full 100-digit borrow cascade)
            BigInt num1 = new BigInt("1" + new string('0', 100));
            BigInt num2 = new BigInt("1");
            BigInt expected = new BigInt(new string('9', 100));
            BigInt result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 1 - 10^100 = -(100 nines)
            num1 = new BigInt("1");
            num2 = new BigInt("1" + new string('0', 100));
            expected = new BigInt("-" + new string('9', 100));
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // equal 100-digit numbers -> 0
            num1 = new BigInt(new string('9', 100));
            num2 = new BigInt(new string('9', 100));
            expected = new BigInt("0");
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // -(100 nines) - 1 = -10^100
            num1 = new BigInt("-" + new string('9', 100));
            num2 = new BigInt("1");
            expected = new BigInt("-1" + new string('0', 100));
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // (100 nines) - (-1) = 10^100
            num1 = new BigInt(new string('9', 100));
            num2 = new BigInt("-1");
            expected = new BigInt("1" + new string('0', 100));
            result = num1 - num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddPozPoz()
        {
            // small + big (20-digit carry across the middle)
            BigInt num1 = new BigInt("12345678901234567890");
            BigInt num2 = new BigInt("98765432109876543210");
            BigInt expected = new BigInt("111111111011111111100");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // big + small (different lengths)
            num1 = new BigInt("9876543210");
            num2 = new BigInt("12345");
            expected = new BigInt("9876555555");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // small + big (different lengths)
            num1 = new BigInt("12345");
            num2 = new BigInt("9876543210");
            expected = new BigInt("9876555555");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // carry cascade expanding digit count
            num1 = new BigInt("9999999999");
            num2 = new BigInt("1");
            expected = new BigInt("10000000000");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // carry on every digit
            num1 = new BigInt("99999");
            num2 = new BigInt("99999");
            expected = new BigInt("199998");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // no carry
            num1 = new BigInt("12345");
            num2 = new BigInt("54321");
            expected = new BigInt("66666");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddNegNeg()
        {
            // (-a) + (-b) with carry across 20 digits
            BigInt num1 = new BigInt("-12345678901234567890");
            BigInt num2 = new BigInt("-98765432109876543210");
            BigInt expected = new BigInt("-111111111011111111100");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // carry cascade expanding digit count
            num1 = new BigInt("-9999999999");
            num2 = new BigInt("-1");
            expected = new BigInt("-10000000000");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // different lengths (short + long)
            num1 = new BigInt("-75");
            num2 = new BigInt("-500");
            expected = new BigInt("-575");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // different lengths (long + short)
            num1 = new BigInt("-500");
            num2 = new BigInt("-75");
            expected = new BigInt("-575");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddPozNeg()
        {
            // |a| > |b| (positive result)
            BigInt num1 = new BigInt("1000");
            BigInt num2 = new BigInt("-250");
            BigInt expected = new BigInt("750");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // |a| < |b| (negative result - tests SubtractOperation with negative b)
            num1 = new BigInt("250");
            num2 = new BigInt("-1000");
            expected = new BigInt("-750");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // |a| == |b| (must be "0", never "-0")
            num1 = new BigInt("1234567890");
            num2 = new BigInt("-1234567890");
            expected = new BigInt("0");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow chain across zeros (positive result)
            num1 = new BigInt("100000");
            num2 = new BigInt("-1");
            expected = new BigInt("99999");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow chain across zeros (negative result)
            num1 = new BigInt("1");
            num2 = new BigInt("-100000");
            expected = new BigInt("-99999");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // leading zero stripping
            num1 = new BigInt("10000");
            num2 = new BigInt("-9999");
            expected = new BigInt("1");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddNegPoz()
        {
            // |a| > |b| (negative result - tests b.SubtractOperation with negative this)
            BigInt num1 = new BigInt("-1000");
            BigInt num2 = new BigInt("250");
            BigInt expected = new BigInt("-750");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // |a| < |b| (positive result)
            num1 = new BigInt("-250");
            num2 = new BigInt("1000");
            expected = new BigInt("750");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // |a| == |b| (must be "0", never "-0")
            num1 = new BigInt("-1234567890");
            num2 = new BigInt("1234567890");
            expected = new BigInt("0");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow chain across zeros (positive result)
            num1 = new BigInt("-1");
            num2 = new BigInt("100000");
            expected = new BigInt("99999");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow chain across zeros (negative result)
            num1 = new BigInt("-100000");
            num2 = new BigInt("1");
            expected = new BigInt("-99999");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // leading zero stripping
            num1 = new BigInt("-9999");
            num2 = new BigInt("10000");
            expected = new BigInt("1");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void AddZeroEdgeCases()
        {
            // 0 + 0
            BigInt num1 = new BigInt("0");
            BigInt num2 = new BigInt("0");
            BigInt expected = new BigInt("0");
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // positive + 0
            num1 = new BigInt("12345");
            num2 = new BigInt("0");
            expected = new BigInt("12345");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 0 + positive
            num1 = new BigInt("0");
            num2 = new BigInt("12345");
            expected = new BigInt("12345");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // negative + 0
            num1 = new BigInt("-12345");
            num2 = new BigInt("0");
            expected = new BigInt("-12345");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 0 + negative
            num1 = new BigInt("0");
            num2 = new BigInt("-12345");
            expected = new BigInt("-12345");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // verify operands were not mutated
            Assert.AreEqual("0", num1.ToString());
            Assert.AreEqual("-12345", num2.ToString());
        }

        [TestMethod]
        public void AddLargeNumbers()
        {
            // (100 nines) + 1 = 10^100 (full 100-digit carry cascade)
            BigInt num1 = new BigInt(new string('9', 100));
            BigInt num2 = new BigInt("1");
            BigInt expected = new BigInt("1" + new string('0', 100));
            BigInt result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // -(100 nines) + (-1) = -10^100
            num1 = new BigInt("-" + new string('9', 100));
            num2 = new BigInt("-1");
            expected = new BigInt("-1" + new string('0', 100));
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // (100 nines) + (100 nines) = 1 followed by 99 nines and an 8
            num1 = new BigInt(new string('9', 100));
            num2 = new BigInt(new string('9', 100));
            expected = new BigInt("1" + new string('9', 99) + "8");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 10^100 + (-1) = 100 nines
            num1 = new BigInt("1" + new string('0', 100));
            num2 = new BigInt("-1");
            expected = new BigInt(new string('9', 100));
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // -10^100 + 1 = -(100 nines)
            num1 = new BigInt("-1" + new string('0', 100));
            num2 = new BigInt("1");
            expected = new BigInt("-" + new string('9', 100));
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());

            // (100 nines) + (-(100 nines)) = 0
            num1 = new BigInt(new string('9', 100));
            num2 = new BigInt("-" + new string('9', 100));
            expected = new BigInt("0");
            result = num1 + num2;
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void TestAddOperation()
        {
            // short + long (tests digitA defaulting to 0)
            BigIntTest num1 = new BigIntTest("123");
            BigIntTest num2 = new BigIntTest("1934");
            BigInt expected = new BigInt("2057");
            BigInt result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // verify operands were not mutated
            Assert.AreEqual("123", num1.ToString());
            Assert.AreEqual("1934", num2.ToString());

            // long + short (tests digitB defaulting to 0)
            num1 = new BigIntTest("1934");
            num2 = new BigIntTest("123");
            expected = new BigInt("2057");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // exact carry boundary: sum == 9 (no carry)
            num1 = new BigIntTest("5");
            num2 = new BigIntTest("4");
            expected = new BigInt("9");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // exact carry boundary: sum == 10 (carry = 1, triggers final if (carry > 0))
            num1 = new BigIntTest("5");
            num2 = new BigIntTest("5");
            expected = new BigInt("10");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // max possible digit sum: 9 + 9 + carry(1) == 19
            num1 = new BigIntTest("99");
            num2 = new BigIntTest("99");
            expected = new BigInt("198");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // carry resets from 1 back to 0 mid-number (else branch)
            num1 = new BigIntTest("109");
            num2 = new BigIntTest("1");
            expected = new BigInt("110");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // full carry cascade expanding digit count (both length orders)
            num1 = new BigIntTest("99999");
            num2 = new BigIntTest("1");
            expected = new BigInt("100000");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("1");
            num2 = new BigIntTest("99999");
            expected = new BigInt("100000");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // zero edge cases
            num1 = new BigIntTest("0");
            num2 = new BigIntTest("0");
            expected = new BigInt("0");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("12345");
            num2 = new BigIntTest("0");
            expected = new BigInt("12345");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("0");
            num2 = new BigIntTest("12345");
            expected = new BigInt("12345");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // ignores signs (pure magnitude addition: |-123| + |-1934| = 2057)
            num1 = new BigIntTest("-123");
            num2 = new BigIntTest("-1934");
            expected = new BigInt("2057");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("-123");
            num2 = new BigIntTest("1934");
            expected = new BigInt("2057");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 100+ digit full carry cascade
            num1 = new BigIntTest(new string('9', 100));
            num2 = new BigIntTest("1");
            expected = new BigInt("1" + new string('0', 100));
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 100-digit + 100-digit (hits sum == 19 on 99 consecutive iterations)
            num1 = new BigIntTest(new string('9', 100));
            num2 = new BigIntTest(new string('9', 100));
            expected = new BigInt("1" + new string('9', 99) + "8");
            result = num1.AddOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void TestSubtractOperation()
        {
            // |a| < |b| (triggers recursive b.SubtractOperation(a) + sign flip)
            BigIntTest num1 = new BigIntTest("235");
            BigIntTest num2 = new BigIntTest("1234");
            BigInt expected = new BigInt("-999");
            BigInt result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // verify operands were not mutated
            Assert.AreEqual("235", num1.ToString());
            Assert.AreEqual("1234", num2.ToString());

            // |a| > |b| (main loop, different lengths)
            num1 = new BigIntTest("1234");
            num2 = new BigIntTest("235");
            expected = new BigInt("999");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow resets from 1 back to 0 mid-number (else branch)
            num1 = new BigIntTest("540");
            num2 = new BigIntTest("125");
            expected = new BigInt("415");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // incoming borrow makes equal digits go negative (5 - 5 - 1 = -1 -> 9)
            num1 = new BigIntTest("255");
            num2 = new BigIntTest("156");
            expected = new BigInt("99");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // worst-case borrow boundary: 0 - 9 - carry(1) == -10 -> 0 with carry = 1
            num1 = new BigIntTest("200");
            num2 = new BigIntTest("91");
            expected = new BigInt("109");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // borrow chain across zeros (both directions)
            num1 = new BigIntTest("100000");
            num2 = new BigIntTest("1");
            expected = new BigInt("99999");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("1");
            num2 = new BigIntTest("100000");
            expected = new BigInt("-99999");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // FixFormat() strips multiple leading zeros down to 1 digit
            num1 = new BigIntTest("10000");
            num2 = new BigIntTest("9999");
            expected = new BigInt("1");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("9999");
            num2 = new BigIntTest("10000");
            expected = new BigInt("-1");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // equal magnitudes (must be "0", never "-0" or "00000")
            num1 = new BigIntTest("12345");
            num2 = new BigIntTest("12345");
            expected = new BigInt("0");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // zero edge cases
            num1 = new BigIntTest("0");
            num2 = new BigIntTest("0");
            expected = new BigInt("0");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("12345");
            num2 = new BigIntTest("0");
            expected = new BigInt("12345");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("0");
            num2 = new BigIntTest("12345");
            expected = new BigInt("-12345");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // ignores input signs (computes |a| - |b|, relied on by BigNumber<T>.Add)
            num1 = new BigIntTest("250");
            num2 = new BigIntTest("-1000");
            expected = new BigInt("-750");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("1000");
            num2 = new BigIntTest("-250");
            expected = new BigInt("750");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("-250");
            num2 = new BigIntTest("-1000");
            expected = new BigInt("-750");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("-1000");
            num2 = new BigIntTest("-1000");
            expected = new BigInt("0");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            // 100+ digit borrow cascades and FixFormat() collapse
            num1 = new BigIntTest("1" + new string('0', 100));
            num2 = new BigIntTest("1");
            expected = new BigInt(new string('9', 100));
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("1");
            num2 = new BigIntTest("1" + new string('0', 100));
            expected = new BigInt("-" + new string('9', 100));
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest("1" + new string('0', 100));
            num2 = new BigIntTest(new string('9', 100));
            expected = new BigInt("1");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest(new string('9', 100));
            num2 = new BigIntTest("1" + new string('0', 100));
            expected = new BigInt("-1");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());

            num1 = new BigIntTest(new string('9', 100));
            num2 = new BigIntTest(new string('9', 100));
            expected = new BigInt("0");
            result = num1.SubtractOperation(num2);
            Assert.AreEqual(expected.ToString(), result.ToString());
        }

        [TestMethod]
        public void TestCompareOperation()
        {
            // --- Positive comparisons ---

            // Equal positive numbers
            BigIntTest num1 = new BigIntTest("1235");
            BigIntTest num2 = new BigIntTest("1235");
            int expected = 0;
            int result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Same length, num1 > num2 (last digit differs)
            num1 = new BigIntTest("1236");
            num2 = new BigIntTest("1235");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Same length, num1 < num2 (first digit differs)
            num1 = new BigIntTest("1235");
            num2 = new BigIntTest("2235");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Different lengths, num1 > num2
            num1 = new BigIntTest("1000");
            num2 = new BigIntTest("999");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Different lengths, num1 < num2
            num1 = new BigIntTest("999");
            num2 = new BigIntTest("1000");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // --- Negative comparisons ---

            // Equal negative numbers
            num1 = new BigIntTest("-1235");
            num2 = new BigIntTest("-1235");
            expected = 0;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Same length, smaller magnitude is greater (-1234 > -1235)
            num1 = new BigIntTest("-1234");
            num2 = new BigIntTest("-1235");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Same length, larger magnitude is smaller (-1235 < -1234)
            num1 = new BigIntTest("-1235");
            num2 = new BigIntTest("-1234");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Different lengths (-999 > -1000)
            num1 = new BigIntTest("-999");
            num2 = new BigIntTest("-1000");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Different lengths (-1000 < -999)
            num1 = new BigIntTest("-1000");
            num2 = new BigIntTest("-999");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // --- Mixed sign comparisons ---

            // Positive vs negative (same magnitude)
            num1 = new BigIntTest("1235");
            num2 = new BigIntTest("-1235");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Negative vs positive (same magnitude)
            num1 = new BigIntTest("-1235");
            num2 = new BigIntTest("1235");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Small positive vs large negative
            num1 = new BigIntTest("1");
            num2 = new BigIntTest("-999999");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Small negative vs large positive
            num1 = new BigIntTest("-1");
            num2 = new BigIntTest("999999");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // --- Zero and leading-zero edge cases ---

            // Zero vs zero
            num1 = new BigIntTest("0");
            num2 = new BigIntTest("0");
            expected = 0;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Zero vs negative zero
            num1 = new BigIntTest("0");
            num2 = new BigIntTest("-0");
            expected = 0;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Positive vs zero
            num1 = new BigIntTest("1");
            num2 = new BigIntTest("0");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Zero vs positive
            num1 = new BigIntTest("0");
            num2 = new BigIntTest("1");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Negative vs zero
            num1 = new BigIntTest("-1");
            num2 = new BigIntTest("0");
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Zero vs negative
            num1 = new BigIntTest("0");
            num2 = new BigIntTest("-1");
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Leading zeros on positive
            num1 = new BigIntTest("0001235");
            num2 = new BigIntTest("1235");
            expected = 0;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // Leading zeros on negative
            num1 = new BigIntTest("-0001235");
            num2 = new BigIntTest("-1235");
            expected = 0;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // --- 100+ digit comparisons ---

            // Equal 100-digit numbers
            num1 = new BigIntTest(new string('9', 100));
            num2 = new BigIntTest(new string('9', 100));
            expected = 0;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // 100-digit numbers differing only in the last digit
            num1 = new BigIntTest(new string('9', 99) + "8");
            num2 = new BigIntTest(new string('9', 100));
            expected = -1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // 101-digit number vs 100-digit number
            num1 = new BigIntTest("1" + new string('0', 100));
            num2 = new BigIntTest(new string('9', 100));
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);

            // 100-digit negative numbers differing only in the last digit
            num1 = new BigIntTest("-" + new string('9', 99) + "8");
            num2 = new BigIntTest("-" + new string('9', 100));
            expected = 1;
            result = num1.CompareTo(num2);
            Assert.AreEqual(expected, result);
        }
    }
}
