// See https://aka.ms/new-console-template for more information
using FormulaEvaluator;
using System.Diagnostics;

void testBasicOperations()
{
    if (Evaluator.Evaluate("6+5", null) == 11) Console.WriteLine("Passed");
    if (Evaluator.Evaluate("5-6", null) == -1) Console.WriteLine("Passed");
    if (Evaluator.Evaluate("6*5", null) == 30) Console.WriteLine("Passed");
    if (Evaluator.Evaluate("6/5", null) == 1) Console.WriteLine("Passed");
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

testBasicOperations();
testPrecedence();
testDelegateOne();
