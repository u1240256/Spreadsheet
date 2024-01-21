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
/// Contains code for evaluator class.  
/// </summary>
using System.Collections;
using System.Text.RegularExpressions;
namespace FormulaEvaluator
{
    /// <summary>
    /// This class uses the infix notation to solve an expression when a variable is encountered the method uses the delegate to search for its value 
    /// if it exists. The infix notation follows PEMDAS and computes the expression correctly. There are also helper functions to improve the readability 
    /// of the code, cut down on repetition, and help the overall flow of the code. 
    /// 
    /// </summary>
    public static class Evaluator
    {
        /// <summary> This function uses the variable name and checks if a value is being stored under the same name. </summary>
        /// <param name="variable_name"> variable_name is the name of the variable we are looking for </param>
        /// <returns> An integer if the variable name matches a variable stored in the function. </returns>
        public delegate int Lookup(String variable_name);

        /// <summary>
        /// This function uses infix notation to solve an expression and uses a delegate to find the value of a variable, if the variable has been defined. 
        /// Some edge cases to be aware of are invalid tokens, variables that don't match the format letter(s) then followed by a number(s), 
        /// division by zero error, parentheses don't match, and too many values in operator/value stack at the end. 
        /// </summary>
        /// <param name="expression"> The string representing an expression to be solved </param>
        /// <param name="variableEvaluator"> a Delegate that you can use to look up the value of a variable </param> 
        /// <returns> an integer representing the final value after the expression is done computing. </returns>
        /// <exception cref="ArgumentException"> when an illegal token is found in the expression or parentheses don't match </exception>
        public static int Evaluate(String expression,
                                   Lookup variableEvaluator)
        {
            Stack<string> operators = new Stack<string>();
            Stack<int> values = new Stack<int>();
            string[] tokens = Regex.Split(expression, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");
            for (int i = 0; i < tokens.Length; i++)
            {
                tokens[i] = tokens[i].Trim();

                // Discards white space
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
                    // Checks if the token is a variable and the second parameter isn't null. 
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
        /// <summary>
        /// This is a helper method that handles the case when "*" or "/" is at the top of the operator stack. It performs "*"/"/" operation 
        /// on the current token and the value currently at the top of the value stack. The edge cases to consider is when dividing by zero or 
        /// operator/value stack is empty. 
        /// </summary>
        /// <example> 
        /// 2 * 3 = 6 in the event "*" is at the top of the operator stack and three is the current token we are on.
        /// Two is the value currently on the top of the value stack 
        /// </example>
        /// <param name="value"> An integer representing the current token being processed</param>
        /// <param name="operators"> A stack holding strings that match "*,/,+, -, (, ) </param>
        /// <param name="values"> A stack holding integers </param>
        /// <exception cref="ArgumentException"> when a number is being divided by zero </exception>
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
        /// <summary>
        /// This is a helper method that handles the case when "+" or "-" is at the top of the operator stack. It performs "+"/"-" operation 
        /// on the top two elements of the value stack. Some edge cases to consider are if the operator stack is empty or value stack has less than two values.
        /// </summary>
        /// <param name="operators"> A stack holding strings that match "*,/,+, -, (, ). </param>
        /// <param name="values"> A stack holding integers </param>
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
        /// <summary>
        /// This helper method follows the steps in order when a ")" token is encountered. First it makes sure the stacks have values before checking
        /// the top of the stacks to perform the correct operation. Afterward it cleans up the operator stack by removing the "(" element. Edge cases to beware
        /// are the division by zero error, empty stacks, or parentheses don't match. 
        /// </summary>
        /// <param name="operators"> A stack holding strings that match "*,/,+, -, (, ). </param>
        /// <param name="values">  A stack holding integers. </param>
        /// <exception cref="ArgumentException"> if a number is being divided by zero or parentheses don't match </exception>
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
            else
            {
                throw new ArgumentException("'(' isn't found where expected");
            }
        }
    }
}
