/// <summary>
/// Author:    Ethan D Nguyen
/// Partner:   None
/// Date:      01/15/2024
/// Course:    CS 3500, University of Utah, School of Computing
/// Copyright: CS 3500 and Ethan Nguyen - This work may not 
///            be copied for use in Academic Coursework.
///
/// I, Ethan Nguyen, certify that I wrote this code from scratch and
/// did not copy it in part or whole from another source.  All 
/// references used in the completion of the assignments are cited 
/// in my README file.
///
/// File Contents
/// Contains code for evaluator test class.  
/// </summary>
// See https://aka.ms/new-console-template for more information
using FormulaEvaluator;
using System.Diagnostics;

void testBasicOperations()
{
    if (Evaluator.Evaluate("6+5", null) == 11) Console.WriteLine("Passed");
    if (Evaluator.Evaluate("5-6", null) == -1) Console.WriteLine("Passed");
    if (Evaluator.Evaluate("6*5", null) == 30) Console.WriteLine("Passed");
    if (Evaluator.Evaluate("6/5", null) == 1) Console.WriteLine("Passed");
    if (Evaluator.Evaluate("((6/5))", null) == 1) Console.WriteLine("Passed");
}
void testPrecedence()
{
    if (Evaluator.Evaluate("(3+5*7)", null) == 38)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }

    if (Evaluator.Evaluate("3+25/5", null) == 8)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }

    if (Evaluator.Evaluate("(1*5/2)", null) == 2)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }

    if (Evaluator.Evaluate("(8+4)*7", null) == 84)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }

    if (Evaluator.Evaluate("(3+5) + (2*7)", null) == 22)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}
void testZeroCase()
{
    if (Evaluator.Evaluate("0*7", null) == 0)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }

    if (Evaluator.Evaluate("(1+2)*0", null) == 0)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }

    if (Evaluator.Evaluate("0/7", null) == 0)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

void testDivisionByZero()
{
    try
    {
        Evaluator.Evaluate("5/0", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}
void testInvalidExpressionOne()
{
    try
    {
        Evaluator.Evaluate(" -A- ", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}

void testInvalidExpressionTwo()
{
    try
    {
        Evaluator.Evaluate(" (A+ ", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}

void testInvalidExpressionThree()
{
    try
    {
        Evaluator.Evaluate(" 2a- ", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}

void testMultiplicationWithParenthesisOne()
{
    try
    {
        Evaluator.Evaluate("(2+2)4", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}
void testMultiplicationWithParenthesisTwo()
{
    try
    {
        Evaluator.Evaluate("4(2+2)", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}

void testOddNumberOfParenthesis()
{
    try
    {
        Evaluator.Evaluate("((2+2)", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }

    try
    {
        Evaluator.Evaluate("(2+2))", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}
void testDelegateOne()
{
    Evaluator.Lookup A1 = (string variable) => 5;
    int expectedResult = 2;
    if (Evaluator.Evaluate("A-1-2", A1) == expectedResult)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

void testSimpleMultipleVariableExpression()
{
    if (Evaluator.Evaluate("K4*Z2", (v) => {
        if (v == "K4")
        {
            return 6;
        }
        else if (v == "Z2")
        {
            return 3;
        }
        else
        {
            throw new ArgumentException();
        }
    }) == 18)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

void testSimpleMultipleVariableExpressionNotFound()
{
    try
    {
        Evaluator.Evaluate("K4*Z2", (v) =>
        {
            if (v == "K4")
            {
                return 6;
            }
            else if (v == "Z3")
            {
                return 3;
            }
            else
            {
                throw new ArgumentException();
            }
        });
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException) {
        Console.WriteLine("Passed - got exception");
    }
}

void testStringVariables()
{
    if (Evaluator.Evaluate("water2 + bottle2", (v) => {
        if (v == "water2")
        {
            return 56;
        }
        else if (v == "bottle2")
        {
            return 6;
        }
        else
        {
            throw new ArgumentException();
        }
    }) == 62)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

void testComplexExpression()
{
    if (Evaluator.Evaluate("(2+K4) * Z3 - (3*6) -K4", (v) => {
        if (v == "K4")
        {
            return 6;
        }
        else if (v == "Z3")
        {
            return 3;
        }
        else
        {
            throw new ArgumentException();
        }
    }) == 0)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

void testEmptyString()
{
    try
    {
        Evaluator.Evaluate(" ", null);
        Console.WriteLine("Failed - last line should have thrown an exception, so this line should not have been able to execute.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Passed - got exception");
    }
}
void testOneValue()
{
    if (Evaluator.Evaluate("3", null) == 3)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

void testNestedExpression()
{
    if (Evaluator.Evaluate("(2*(2+(3+7)))", null) == 24)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

testBasicOperations();
testPrecedence();
testZeroCase();
testDivisionByZero();
testInvalidExpressionOne();
testInvalidExpressionTwo();
testInvalidExpressionThree();
testMultiplicationWithParenthesisOne();
testMultiplicationWithParenthesisTwo();
testOddNumberOfParenthesis();
testDelegateOne();
testSimpleMultipleVariableExpression();
testSimpleMultipleVariableExpressionNotFound();
testStringVariables();
testComplexExpression();
testEmptyString();
testOneValue();
testNestedExpression();
