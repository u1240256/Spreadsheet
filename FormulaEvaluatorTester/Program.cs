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

//testBasicOperations();
//testPrecedence();
//testZeroCase();
//testDivisionByZero();
//testInvalidExpressionOne();
//testMultiplicationWithParenthesisOne();
//testMultiplicationWithParenthesisTwo();
//testOddNumberOfParenthesis();
//testDelegateOne();
