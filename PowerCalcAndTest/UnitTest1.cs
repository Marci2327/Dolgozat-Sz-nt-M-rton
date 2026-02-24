using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PowerCalc;

namespace PowerCalcAndTest
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestPositiveExponent
()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(8, calc.CalculatePower(2, 3));
        }

        [TestMethod]
        public void TestZeroExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(1, calc.CalculatePower(2, 0));
        }

        [TestMethod]
        public void TestNegativeExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(0.25, calc.CalculatePower(2, -2));
        }

        [TestMethod]
        public void TestZeroBasePositiveExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(0, calc.CalculatePower(0, 5));
        }

        [TestMethod]
        public void TestZeroBaseZeroExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(1, calc.CalculatePower(0, 0));
        }

        [TestMethod]
        public void TestOneBaseAnyExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(1, calc.CalculatePower(1, 5));
        }


        [TestMethod]
        public void TestNegativeBaseEvenExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(81, calc.CalculatePower(-3, 4));
        }

        [TestMethod]
        public void TestNegativeBaseOddExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(-8, calc.CalculatePower(-2, 3));
        }

        [TestMethod]
        public void TestNegativeBaseNegativeExponent

()
        {
            var calc = new PowerCalculator();

            Assert.AreEqual(0.25, calc.CalculatePower(-2, -2));
        }

    }
}
