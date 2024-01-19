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
                if (tokens[i] == "+" | tokens[i] == "-")
                {
                    stackCheck(operators, values);
                }
            }
        }
        public static void stackCheck(Stack<string> operators, Stack<int> values)
        {
            if ()
        }
}
