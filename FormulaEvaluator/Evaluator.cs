using System.Collections;
using System.Text.RegularExpressions;

namespace FormulaEvaluator
{
    public static class Evaluator
    {
        public delegate int Lookup(String variable_name);
        
        public static int Evaluate(String expression,
                                   Lookup variableEvaluator)
        {
            Stack<string> operators = new Stack<string>();
            Stack<int> values = new Stack<int>();
            string[] tokens = Regex.Split(expression, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");
            for (int i = 0; i < tokens.Length; i++)
            {
                tokens[i] = tokens[i].Trim();
                if (tokens[i] == "")
                {
                    continue;
                }
                try
                {
                    int intValue = int.Parse(tokens[i]);
                    MultiplicationOrDivision(intValue, operators, values);
                    continue;
                }
                catch (FormatException)
                {
                    if (char.IsLetter(tokens[i][0]) && variableEvaluator != null)
                    {
                        int varValue = variableEvaluator(tokens[i]);
                        MultiplicationOrDivision(varValue, operators, values);
                        continue;
                    }
                }
                if (tokens[i] == "+" || tokens[i] == "-")
                {
                    AdditionOrSubtraction(operators, values);
                    operators.Push(tokens[i]);
                    continue;
                }
                else if (tokens[i] == "*" || tokens[i] == "/")
                {
                    operators.Push(tokens[i]);
                    continue;
                }
                else if (tokens[i] == "(")
                {
                    operators.Push(tokens[i]);
                    continue;
                }
                else if (tokens[i] == ")")
                {
                    RightParenthesis(operators, values);
                    continue;
                }
                else
                {
                    throw new ArgumentException("Illegal token.");
                }
            }
                while (operators.Count > 0)
                {
                    if (operators.Peek() == "(")
                    {
                        throw new ArgumentException("Check the expression, do your parentheses match?");
                    }
                    AdditionOrSubtraction(operators, values);
                }
                if (values.Count != 1)
                {
                    throw new ArgumentException("More than one value is in the stack.");
                }
                return values.Pop();
 
        }
        private static void MultiplicationOrDivision(int value, Stack<string> operators, Stack<int> values)
        {
            if (operators.Count > 0 && (operators.Peek() == "*" || operators.Peek() == "/"))
            {
                if (values.Count > 0)
                {
                    int valueTwo = values.Pop();
                    if (operators.Peek() == "/" && value == 0)
                    {
                        throw new ArgumentException("Division by zero error");
                    }
                    int answer;
                    if (operators.Pop() == "*")
                    {
                        answer = valueTwo * value;
                    }
                    else
                    {
                        answer = valueTwo / value;
                    }
                    values.Push(answer);
                }
            }
            else
            {
                values.Push(value);
            }
        }
        private static void AdditionOrSubtraction(Stack<string> operators, Stack<int> values)
        {
            if (operators.Count > 0 && (operators.Peek() == "+" || operators.Peek() == "-"))
            {
                if (values.Count >= 2)
                {
                    int rightValue = values.Pop();
                    int leftValue = values.Pop();
                    int answer;
                    if (operators.Pop() == "+")
                    {
                        answer = leftValue + rightValue;
                    }
                    else
                    {
                        answer = leftValue - rightValue;
                    }
                    values.Push(answer);
                }
            }
        }
        private static void RightParenthesis(Stack<string> operators, Stack<int> values)
        {
            while (operators.Count > 0 && operators.Peek() != "(")
            {
                if (operators.Peek() == "+" || operators.Peek() == "-")
                {
                    AdditionOrSubtraction(operators, values);
                }
                else if (operators.Peek() == "*" || operators.Peek() == "/")
                {
                    if (values.Count >= 2)
                    {
                        int rightValue = values.Pop();
                        int leftValue = values.Pop();

                        if (operators.Peek() == "/" && rightValue == 0)
                        {
                            throw new ArgumentException("Division by zero error");
                        }
                        int answer;
                        if (operators.Pop() == "*")
                        {
                            answer = leftValue * rightValue;
                        }
                        else
                        {
                            answer = leftValue / rightValue;
                        }
                        values.Push(answer);
                    }
                }
            }
            if (operators.Count > 0 && operators.Peek() == "(")
            {
                operators.Pop();
            }
            else {
                throw new ArgumentException("'(' isn't found where expected");
                    }
        }
    }
}
