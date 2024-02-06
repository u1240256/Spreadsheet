using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using SpreadsheetUtilities;
using System;
using System.Runtime.InteropServices;
namespace FormulaTests
{
    [TestClass()]
    public class FormulaTests
    {
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestEmptyFormulaCreatingConstructor()
        {
            new Formula("");
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestEmptyFormulaCreatingConstructorTwo()
        {
            new Formula("", s => s.ToLower(), s => (s == "x7") ? false : true);
        }
        [TestMethod()]
        public void TestValidFormulaCreatingConstructor()
        {
            List<string> expected = new List<string>();
            expected.Add("A2");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A2 + 3");
            CollectionAssert.AreEqual(expected, f.ValidFormula);
        }
        [TestMethod()]
        public void TestValidFormulaCreatingConstructorTwo()
        {
            List<string> expected = new List<string>();
            expected.Add("a2");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A2 + 3", s => s.ToLower(), s => (s == "a2" || s == "+" || s == "3") ? true : false);
            CollectionAssert.AreEqual(expected, f.ValidFormula);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIsValidFalseFormulaConstructor()
        {
            new Formula("A2 + 3", s => s.ToLower(), s => (s == "A2") ? true : false);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestInvalidExpressionInFormulaWhenCreatingConstructor()
        {
             new Formula("A2 @ + 3", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestInvalidExpressionInFormulaWhenCreatingConstructorNoSpace()
        {
            new Formula("A2@ + 3", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        public void TestMoreThanOneLetterVariableWhenCreatingConstructor()
        {
            List<string> expected = new List<string>();
            expected.Add("aaa2");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("AAA2 + 3", s => s.ToLower(), s => true);
            CollectionAssert.AreEqual(expected, f.ValidFormula);
        }
        [TestMethod()]
        public void TestMoreThanOneNumberVariableWhenCreatingConstructor()
        {
            List<string> expected = new List<string>();
            expected.Add("a222");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A222 + 3", s => s.ToLower(), s => true);
            CollectionAssert.AreEqual(expected, f.ValidFormula);
        }
    }
}