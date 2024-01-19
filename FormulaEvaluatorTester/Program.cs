// See https://aka.ms/new-console-template for more information
using FormulaEvaluator;
using System.Diagnostics;

void testComplexExpression1()
{
    string formula = "((3+5)*7)";
    int expectedResult = 56;
    if (Evaluator.Evaluate(formula, null) == expectedResult)
    {
        Console.WriteLine("Passed");
    }
    else
    {
        Console.WriteLine("Failed");
    }
}

testComplexExpression1();
