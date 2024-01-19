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
                    if (operators.Count > 0 && (operators.Peek() == "*" || operators.Peek() == "/"))
                    {
                        if (values.Count > 0)
                        {
                            int intValueTwo = values.Pop();
                            int answer;

                            if (operators.Pop() == "*")
                            {
                                answer = intValueTwo * intValue;
                            }
                            else
                            {
                                answer = intValueTwo / intValue;
                            }
                            values.Push(answer);
                        }
                    }
                    else
                    {
                        values.Push(intValue);
                    }
                }
                catch (FormatException)
                {
                    if (tokens[i].Length > 0 && char.IsLetter(tokens[i][0]))
                    {
                        int varValue = variableEvaluator(tokens[i]);
                        if (operators.Count > 0 && (operators.Peek() == "*" || operators.Peek() == "/"))
                        {
                            if (values.Count > 0)
                            {
                                int intValueTwo = values.Pop();
                                int answer;

                                if (operators.Pop() == "*")
                                {
                                    answer = intValueTwo * varValue;
                                }
                                else
                                {
                                    answer = intValueTwo / varValue;
                                }
                                values.Push(answer);
                            }
                        }
                        else
                        {
                            values.Push(varValue);
                        }
                    }
                    else
                    {
                        throw new ArgumentException("Not a positive interger or invalid variable");
                    }
                }
                }
            }
        }
    }
