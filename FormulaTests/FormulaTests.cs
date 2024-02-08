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
            CollectionAssert.AreEqual(expected, f.GetValidFormula);
        }
        [TestMethod()]
        public void TestValidFormulaCreatingConstructorTwo()
        {
            List<string> expected = new List<string>();
            expected.Add("a2");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A2 + 3", s => s.ToLower(), s => (s == "a2" || s == "+" || s == "3") ? true : false);
            CollectionAssert.AreEqual(expected, f.GetValidFormula);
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
            CollectionAssert.AreEqual(expected, f.GetValidFormula);
        }
        [TestMethod()]
        public void TestMoreThanOneNumberVariableWhenCreatingConstructor()
        {
            List<string> expected = new List<string>();
            expected.Add("a222");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A222 + 3", s => s.ToLower(), s => true);
            CollectionAssert.AreEqual(expected, f.GetValidFormula);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestMismatchingParenthesesInFormula()
        {
            new Formula("((a)", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestMismatchingParenthesesInFormulaCaseTwo()
        {
            new Formula("(a))", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesesAfterOpenParentheses()
        {
            new Formula("()", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalOperatorAfterOpenParentheses()
        {
            new Formula("(+)", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalCloseParenthesesAfterOperator()
        {
            new Formula("+)", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalOpenParenthesesAfterOperator()
        {
            new Formula("+(", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesesAfterNumber()
        {
            new Formula("1(", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalVariableAfterNumber()
        {
            new Formula("1A", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalNumberAfterNumber()
        {
            new Formula("1 1", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalNumberAfterVariable()
        {
            new Formula("A 1", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesesAfterVariable()
        {
            new Formula("A(", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalVariableAfterVariable()
        {
            new Formula("A A", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalVariableAfterParenthesis()
        {
            new Formula("()A", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalNumberAfterParenthesis()
        {
            new Formula("()2", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesisAfterParenthesis()
        {
            new Formula("()(", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalFirstToken()
        {
            new Formula("+", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalLastToken()
        {
            new Formula("A+", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        public void TestOperatorAfterVar()
        {
            new Formula("A*1", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        public void TestOperatorAfterNumber()
        {
            new Formula("1+1", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        public void TestValidSyntaxCreatingFormula()
        {
            new Formula("(((1+(2)+a+4)))", s => s.ToLower(), s => true);
        }
        [TestMethod()]
        public void TestValidSyntaxCreatingFormulaCaseTwo()
        {
            new Formula("A   * A  ", s => s.ToLower(), s => true);
        }
        [TestMethod(), Timeout(2000)]
        public void TestDivideByZero()
        {
            Formula f = new Formula("1/0");
            Assert.IsInstanceOfType(f.Evaluate(s => 0), typeof(FormulaError));
        }
        [TestMethod()]
        public void TestDivideByZeroVars()
        {
            Formula f = new Formula("(10 + X1) / (X1 - 2)");
            Assert.IsInstanceOfType(f.Evaluate(s => 2), typeof(FormulaError));
        }
        [TestMethod()]
        public void TestEqualsComplex()
        {
            Formula f1 = new Formula("1e-2 + X5 + 17.00 * 19 ");
        }
    }
}