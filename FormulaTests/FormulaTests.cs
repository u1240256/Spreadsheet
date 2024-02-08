/// <summary>
/// Author:    Ethan D Nguyen
/// Partner:   None
/// Date:      06/02/2024
/// Course:    CS 3500, University of Utah, School of Computing
/// Copyright: CS 3500 and Ethan Nguyen - This work may not 
///            be copied for use in Academic Coursework.
///
/// I, Ethan Nguyen, certify that I wrote this code from some basic starter code given and
/// did not copy it in part or whole from another source.  All 
/// references used in the completion of the assignments are cited 
/// in my README file.
///
/// File Contents
/// Contains code for Formula test class.  
/// </summary>
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using SpreadsheetUtilities;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
namespace FormulaTests
{
    /// <summary>
    ///This is a test class for Formula class and is intended
    ///to contain all FormulaTests Unit Tests
    ///</summary>
    [TestClass()]
    public class FormulaTests
    {
        /// <summary>
        /// Empty constructor 
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestEmptyFormulaCreatingConstructor()
        {
            new Formula("");
        }/// <summary>
        /// Empty constructor but pass delegates.
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestEmptyFormulaCreatingConstructorTwo()
        {
            new Formula("", s => s.ToLower(), s => (s == "x7") ? false : true);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        public void TestValidFormulaCreatingConstructor()
        {
            List<string> expected = new List<string>();
            expected.Add("A2");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A2 + 3");
            CollectionAssert.AreEqual(expected, f.GetValidFormula);
        }/// <summary>
        /// Same as last but with delegates.
        /// </summary>
        [TestMethod()]
        public void TestValidFormulaCreatingConstructorTwo()
        {
            List<string> expected = new List<string>();
            expected.Add("a2");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A2 + 3", s => s.ToLower(), s => (s == "a2" || s == "+" || s == "3") ? true : false);
            CollectionAssert.AreEqual(expected, f.GetValidFormula);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIsValidFalseFormulaConstructor()
        {
            new Formula("A2 + 3", s => s.ToLower(), s => (s == "A2") ? true : false);
        }/// <summary>
        /// Illegal token when creating formula.
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestInvalidExpressionInFormulaWhenCreatingConstructor()
        {
            new Formula("A2 @ + 3", s => s.ToLower(), s => true);
        }/// <summary>
        /// Illegal token but no sapce when creating formula.
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestInvalidExpressionInFormulaWhenCreatingConstructorNoSpace()
        {
            new Formula("A2@ + 3", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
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
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        public void TestMoreThanOneNumberVariableWhenCreatingConstructor()
        {
            List<string> expected = new List<string>();
            expected.Add("a222");
            expected.Add("+");
            expected.Add("3");
            Formula f = new Formula("A222 + 3", s => s.ToLower(), s => true);
            CollectionAssert.AreEqual(expected, f.GetValidFormula);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestMismatchingParenthesesInFormula()
        {
            new Formula("((a)", s => s.ToLower(), s => true);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestMismatchingParenthesesInFormulaCaseTwo()
        {
            new Formula("(a))", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesesAfterOpenParentheses()
        {
            new Formula("()", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalOperatorAfterOpenParentheses()
        {
            new Formula("(+)", s => s.ToLower(), s => true);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalCloseParenthesesAfterOperator()
        {
            new Formula("+)", s => s.ToLower(), s => true);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalOpenParenthesesAfterOperator()
        {
            new Formula("+(", s => s.ToLower(), s => true);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesesAfterNumber()
        {
            new Formula("1(", s => s.ToLower(), s => true);
        }/// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalVariableAfterNumber()
        {
            new Formula("1A", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalNumberAfterNumber()
        {
            new Formula("1 1", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalNumberAfterVariable()
        {
            new Formula("A 1", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesesAfterVariable()
        {
            new Formula("A(", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalVariableAfterVariable()
        {
            new Formula("A A", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalVariableAfterParenthesis()
        {
            new Formula("()A", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalNumberAfterParenthesis()
        {
            new Formula("()2", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalParenthesisAfterParenthesis()
        {
            new Formula("()(", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalFirstToken()
        {
            new Formula("+", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestIllegalLastToken()
        {
            new Formula("A+", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        public void TestOperatorAfterVar()
        {
            new Formula("A*1", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        public void TestOperatorAfterNumber()
        {
            new Formula("1+1", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        public void TestValidSyntaxCreatingFormula()
        {
            new Formula("(((1+(2)+a+4)))", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod()]
        public void TestValidSyntaxCreatingFormulaCaseTwo()
        {
            new Formula("A   * A  ", s => s.ToLower(), s => true);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestDivideByZero()
        {
            Formula f = new Formula("1/0");
            Assert.IsInstanceOfType(f.Evaluate(s => 0), typeof(FormulaError));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestGetVariablesNone()
        {
            Formula f = new Formula("2*5");
            Assert.IsFalse(f.GetVariables().GetEnumerator().MoveNext());
        }
        /// <summary>
        /// This tests for a simple valid formula.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestVariableCaseOne()
        {
            Formula f = new Formula("2+YZ3" ,s => s.ToLower(), s => true);
            List<string> actual = new List<string>(f.GetVariables());
            HashSet<string> expected = new HashSet<string>() { "yz3" };
            Assert.IsTrue(expected.SetEquals(actual));
        }
        /// <summary>
        /// This tests for a simple valid formula with three variables.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestGetVariablesMultiple()
        {
            Formula f = new Formula("2+YZ3+Zx3*aA3", s => s.ToLower(), s => true);
            List<string> actual = new List<string>(f.GetVariables());
            HashSet<string> expected = new HashSet<string>() { "yz3", "zx3", "aa3" };
            Assert.IsTrue(expected.SetEquals(actual));
        }
        /// <summary>
        /// This tests for a simple valid formula with three variables with some duplicates.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestGetVariablesDuplicates()
        {
            Formula f = new Formula("2+YZ3+yz3*aA3", s => s.ToLower(), s => true);
            List<string> actual = new List<string>(f.GetVariables());
            HashSet<string> expected = new HashSet<string>() { "yz3", "aa3" };
            Assert.IsTrue(expected.SetEquals(actual));
        }
        /// <summary>
        /// Test to string on a generic formula.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestToStringNormalCase() {
            Formula f = new Formula("2 + YZ3 + yz3 * aA3", s => s.ToLower(), s => true);
            string expected = "2+yz3+yz3*aa3";
            Assert.AreEqual(expected, f.ToString());
        }
        /// <summary>
        /// This tests equals method for a simple formula.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsNormalCase()
        {
            Formula formula1 = new Formula("A1+A2", s => s.ToLower(), s => true);
            Formula formula2 = new Formula("a1+a2");
            Assert.IsTrue(formula1.Equals(formula2));
        }
        /// <summary>
        /// This tests equal method with white space.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsWithSpace()
        {
            Formula formula1 = new Formula("A1+A2", s => s.ToLower(), s => true);
            Formula formula2 = new Formula("            a1    +      a2       ");
            Assert.IsTrue(formula1.Equals(formula2));
        }
        /// <summary>
        /// This tests checks if scientific notation is the same in decimal form and if a number may have more trailing zeros after the decimal.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsDoubleAndNormalizeVariable()
        {
            Formula formula1 = new Formula("1.3 + a21 + 4.600000");
            Formula formula2 = new Formula("1.3000000000000 +A21 + 4.6", s => s.ToLower(), s => true);
            Assert.IsTrue(formula1.Equals(formula2));
        }
        /// <summary>
        /// This test checks for equality with scientific notation and variables after being normalized. 
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsScientificNotationAndNormalizeVariable()
        {
            Formula formula1 = new Formula("5e-5 + a21 + 4.600000");
            Formula formula2 = new Formula("0.00005000000 +   A21 + 4.6", s => s.ToLower(), s => true);
            Assert.IsTrue(formula1.Equals(formula2));
        }
        /// <summary>
        /// This tests equals edge case of null.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsNull()
        {
            Formula formula1 = new Formula("5e-5 + a21 + 4.600000");
            Assert.IsFalse(formula1.Equals(null));
        }
        /// <summary>
        /// This tests for equals edge case of a non-formula object.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsFalseNotAFormula()
        {
            Formula formula1 = new Formula("5e-5 + a21 + 4.600000");
            Assert.IsFalse(formula1.Equals("2")) ;
        }
        /// <summary>
        /// This tests for equals edge case when the formulas have different amount of tokens.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsDifferentCounts()
        {
            Formula formula1 = new Formula("5e-5 + a21 + 4.600000");
            Formula formula2 = new Formula("0.00005000000 +   a21 + 4.6 + 5.2");
            Assert.IsFalse(formula1.Equals(formula2));
        }
        /// <summary>
        /// This tests equals for doubles in different forms but still equivalent, 
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEqualsDifferentDoubles()
        {
            Formula formula1 = new Formula("5e-5 + a21 + 4.600000");
            Formula formula2 = new Formula("0.000005000000 +   a21 + 4.6");
            Assert.IsFalse(formula1.Equals(formula2));
        }
        /// <summary>
        /// Title 
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestDoubleEqualsNormalCase()
        {
            Formula formula1 = new Formula("A1+A2", s => s.ToLower(), s => true);
            Formula formula2 = new Formula("a1+a2");
            Assert.IsTrue(formula1==formula2);
        }
        /// <summary>
        /// This tests checks for case sensitive strings.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestDoubleEqualsNormalFalseCase()
        {
            Formula formula1 = new Formula("A1+A2");
            Formula formula2 = new Formula("a1+a2");
            Assert.IsFalse(formula1 == formula2);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestDoubleEqualsDoubleAndScientificNotation()
        {
            Formula formula1 = new Formula("0.400000000000000");
            Formula formula2 = new Formula("4e-1");
            Assert.IsTrue(formula1 == formula2);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestNotEqualsNormalCase()
        {
            Formula formula1 = new Formula("A1+A2");
            Formula formula2 = new Formula("a1+a2");
            Assert.IsTrue(formula1 != formula2);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestNotEqualsNormalCaseFalse()
        {
            Formula formula1 = new Formula("A1+A2" , s => s.ToLower(), s => true);
            Formula formula2 = new Formula("a1+a2");
            Assert.IsFalse(formula1 != formula2);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestNotEqualsScientificNotationAndDecimal()
        {
            Formula formula1 = new Formula("0.400000000000000");
            Formula formula2 = new Formula("4e-1");
            Assert.IsFalse(formula1 != formula2);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestHashCodeNormalCase()
        {
            Formula formula1 = new Formula("A1+A2", s => s.ToLower(), s => true);
            Formula formula2 = new Formula("a1+a2");
            Assert.IsTrue(formula1.GetHashCode() == formula2.GetHashCode());
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestHashCodeDifferentDecimals()
        {
            Formula formula1 = new Formula("5e-5 + a21 + 4.600000");
            Formula formula2 = new Formula("0.000005000000 +   a21 + 4.6");
            Assert.IsTrue(formula1.GetHashCode() != formula2.GetHashCode());
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestHashCodeDifferentStrings()
        {
            Formula formula1 = new Formula("A1+A2");
            Formula formula2 = new Formula("a1+a2");
            Assert.IsTrue(formula1.GetHashCode() != formula2.GetHashCode());
        }
        /// <summary> 
        /// Test if hash codes are the same even if doubles have same value but are in a different form.
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestHashCodeComplex()
        {
            Formula formula1 = new Formula("5e-5 + a21 + 4.600000");
            Formula formula2 = new Formula("0.00005000000 +   A21 + 4.6", s => s.ToLower(), s => true);
            Assert.IsTrue(formula1.GetHashCode() == formula2.GetHashCode());
        }
        /// <summary>
        /// Title
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        [TestMethod(), Timeout(2000)]
        public void TestEvaluateNoVariableLookup()
        {
            Formula f = new Formula("x4");
            Assert.IsInstanceOfType(f.Evaluate(s => { throw new ArgumentException("Unknown variable"); }), typeof(FormulaError));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEvaluateNormalCase()
        {
            Formula f = new Formula("(1.3*A)+5.2/2+z");
            Assert.AreEqual(7.5, (double)f.Evaluate(s => (s == "A") ? 2 : 2.3), 1e-9);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEvaluateScientificNotation()
        {
            Formula f = new Formula("(((5e-5 + a21 - 4.600000)))+((1.56*2.3)/5)-4");
            double result = (double)f.Evaluate(s => (s == "a21") ? 2 : 2.3);
            Assert.AreEqual(-5.88235, (double)f.Evaluate(s => (s == "a21") ? 2 : 2.3), 1e-9);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(1000000)]
        public void TestEvaluateCloseParentheses()
        {
            Formula f = new Formula("A1*(A+(B-(C/(Y/Z))))", s => s.ToLower(), s => true);
            Assert.AreEqual(2.3, (double)f.Evaluate(s => (s == "a1" || s == "a" || s == "z") ? 2.3 : 1), 1e-9);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestEvaluateSimple()
        {
            Formula f = new Formula("2+(5*8/2)");
            Assert.AreEqual(22, (double)f.Evaluate(s => (s == "a1" || s == "a" || s == "z") ? 2.3 : 1), 1e-9);
        }
        /// <summary>
        /// Tests for division by zero in a parentheses. 
        /// </summary>
        [TestMethod(), Timeout(2000)]
        public void TestDivisionByZeroAtEnd()
        {
            Formula f = new Formula("(7+3)/(4-4)");
            Assert.IsInstanceOfType(f.Evaluate(s => 0), typeof(FormulaError));
        }
    }
}