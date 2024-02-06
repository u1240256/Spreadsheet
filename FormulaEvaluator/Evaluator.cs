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
            foreach (string token in tokens)
            {
                string trimmedToken = token.Trim();

                // Discards white space
                if (trimmedToken == "")
                {
                    continue;
                }


                try
                {
                    if (int.TryParse(trimmedToken, out int intValue))
                    {
                        MultiplicationOrDivision(intValue, operators, values);
                        continue;
                    }

                    if (char.IsLetter(trimmedToken[0]) && variableEvaluator != null)
                    {
                        for(int i  = 1; i < trimmedToken.Length; i++)
                        {
                            if (!char.IsDigit(trimmedToken[trimmedToken.Length-1]))
                            {throw new ArgumentException("Illegal variable.");}
                        }
                        int varValue = variableEvaluator(trimmedToken);
                        MultiplicationOrDivision(varValue, operators, values);
                        continue;
                    }
                }
                catch (FormatException)
                {
                }
                if (trimmedToken == "+" || trimmedToken == "-" || trimmedToken == "*" || trimmedToken == "/" || trimmedToken == "(")
                {
                    if(trimmedToken == "+" || trimmedToken == "-")
                    { AdditionOrSubtraction(operators, values);}
                    operators.Push(trimmedToken);
                }
                //else if (trimmedToken == "*" || trimmedToken == "/" || trimmedToken == "(")
                //{
                //    operators.Push(trimmedToken);
                //    continue;
                //}
                //else if (trimmedToken == "(")
                //{
                //    operators.Push(trimmedToken);
                //    continue;
                //}
                else if (trimmedToken == ")")
                {
                    RightParenthesis(operators, values);
                }
                else
                {
                    throw new ArgumentException("Illegal token.");
                }
            }
            while (operators.Count > 0)
            {
                if (operators.OnTop("("))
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
            if (operators.OnTop("*") || operators.OnTop("/"))
            {
                if (values.Count > 0)
                {
                    int valueTwo = values.Pop();
                    if (operators.OnTop("/") && value == 0)
                    {
                        throw new ArgumentException("Division by zero error");
                    }
                    int answer = (operators.Pop() == "*") ? valueTwo * value : valueTwo / value;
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
            if (operators.OnTop("+") || operators.OnTop("-"))
            {
                if (values.Count >= 2)
                {
                    int rightValue = values.Pop();
                    int leftValue = values.Pop();
                    int answer = (operators.Pop() == "+") ? leftValue + rightValue : leftValue - rightValue;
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
            while (operators.Count > 0 && !operators.OnTop("("))
            {
                if (operators.OnTop("+") || operators.OnTop("-"))
                {
                    AdditionOrSubtraction(operators, values);
                }
                else if (operators.OnTop("*") || operators.OnTop("/"))
                {
                    if (values.Count >= 2)
                    {
                        MultiplicationOrDivision(values.Pop(), operators, values);
                        //int rightValue = values.Pop();
                        //int leftValue = values.Pop();

                        //if (operators.OnTop("/") && rightValue == 0)
                        //{
                        //    throw new ArgumentException("Division by zero error");
                        //}
                        //int answer = (operators.Pop() == "*") ? leftValue * rightValue : leftValue / rightValue;
                        //values.Push(answer);
                    }
                }
            }
            if (operators.OnTop("("))
            {
                operators.Pop();
            }
            else
            {
                throw new ArgumentException("'(' isn't found where expected");
            }
        }
        /// <summary>
        /// This extension returns true if the stack is not empty and the top of the stack matches the value parameter; false otherwise.
        /// </summary>
        /// <param name="stack"> The stack to check for non-empty and if it contains the targeted value at the top. </param>
        /// <param name="value"> The string we are trying to find. </param>
        /// <returns> true if the string is found; false otherwise </returns>
        public static bool OnTop(this Stack<string> stack, string value)
        {
            return stack.TryPeek(out string top) && top == value;
        }
    }
}
