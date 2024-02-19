// Skeleton written by Joe Zachary for CS 3500, September 2013
// Read the entire skeleton carefully and completely before you
// do anything else!

// Version 1.1 (9/22/13 11:45 a.m.)

// Change log:
//  (Version 1.1) Repaired mistake in GetTokens
//  (Version 1.1) Changed specification of second constructor to
//                clarify description of how validation works

// (Daniel Kopta) 
// Version 1.2 (9/10/17) 

// Change log:
//  (Version 1.2) Changed the definition of equality with regards
//                to numeric tokens
/// <summary>
/// Author:    Ethan D Nguyen
/// Partner:   None
/// Date:      02/06/2024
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
/// Contains code for formula class.  
/// </summary>

using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace SpreadsheetUtilities
{
    /// <summary>
    /// Represents formulas written in standard infix notation using standard precedence
    /// rules.  The allowed symbols are non-negative numbers written using double-precision 
    /// floating-point syntax (without unary preceding '-' or '+'); 
    /// variables that consist of a letter or underscore followed by 
    /// zero or more letters, underscores, or digits; parentheses; and the four operator 
    /// symbols +, -, *, and /.  
    /// 
    /// Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
    /// a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable; 
    /// and "x 23" consists of a variable "x" and a number "23".
    /// 
    /// Associated with every formula are two delegates:  a normalizer and a validator.  The
    /// normalizer is used to convert variables into a canonical form, and the validator is used
    /// to add extra restrictions on the validity of a variable (beyond the standard requirement 
    /// that it consist of a letter or underscore followed by zero or more letters, underscores,
    /// or digits.)  Their use is described in detail in the constructor and method comments.
    /// </summary>
    public class Formula
    {
        private readonly List<string> validFormula;
        /// <summary>
        /// Creates a Formula from a string that consists of an infix expression written as
        /// described in the class comment.  If the expression is syntactically invalid,
        /// throws a FormulaFormatException with an explanatory Message.
        /// 
        /// The associated normalizer is the identity function, and the associated validator
        /// maps every string to true.  
        /// </summary>
        public Formula(String formula) :
            this(formula, s => s, s => true)
        {
            validFormula = ValidityCheck(formula, s => s, s => true);
        }

        /// <summary>
        /// Creates a Formula from a string that consists of an infix expression written as
        /// described in the class comment.  If the expression is syntactically incorrect,
        /// throws a FormulaFormatException with an explanatory Message.
        /// 
        /// The associated normalizer and validator are the second and third parameters,
        /// respectively.  
        /// 
        /// If the formula contains a variable v such that normalize(v) is not a legal variable, 
        /// throws a FormulaFormatException with an explanatory message. 
        /// 
        /// If the formula contains a variable v such that isValid(normalize(v)) is false,
        /// throws a FormulaFormatException with an explanatory message.
        /// 
        /// Suppose that N is a method that converts all the letters in a string to upper case, and
        /// that V is a method that returns true only if a string consists of one letter followed
        /// by one digit.  Then:
        /// 
        /// new Formula("x2+y3", N, V) should succeed
        /// new Formula("x+y3", N, V) should throw an exception, since V(N("x")) is false
        /// new Formula("2x+y3", N, V) should throw an exception, since "2x+y3" is syntactically incorrect.
        /// </summary>
        public Formula(String formula, Func<string, string> normalize, Func<string, bool> isValid)
        {
            validFormula = ValidityCheck(formula, normalize, isValid);
        }

        /// <summary>
        /// Evaluates this Formula, using the lookup delegate to determine the values of
        /// variables.  When a variable symbol v needs to be determined, it should be looked up
        /// via lookup(normalize(v)). (Here, normalize is the normalizer that was passed to 
        /// the constructor.)
        /// 
        /// For example, if L("x") is 2, L("X") is 4, and N is a method that converts all the letters 
        /// in a string to upper case:
        /// 
        /// new Formula("x+7", N, s => true).Evaluate(L) is 11
        /// new Formula("x+7").Evaluate(L) is 9
        /// 
        /// Given a variable symbol as its parameter, lookup returns the variable's value 
        /// (if it has one) or throws an ArgumentException (otherwise).
        /// 
        /// If no undefined variables or divisions by zero are encountered when evaluating 
        /// this Formula, the value is returned.  Otherwise, a FormulaError is returned.  
        /// The Reason property of the FormulaError should have a meaningful explanation.
        ///
        /// This method should never throw an exception.
        /// </summary>
        public object Evaluate(Func<string, double> lookup )
        {

            Stack<string> operators = new Stack<string>();
            Stack<double> values = new Stack<double>();
            List<string> tokens = this.validFormula;

            foreach (string token in tokens)
            {
                try
                {
                    // Checks for scientific notation or double. 
                    if (double.TryParse(token, out double doubleValue))
                    {
                        MultiplicationOrDivision(doubleValue, operators, values);
                        continue;
                    }
                    // Checks if the token is a variable.
                   else if (char.IsLetter(token[0]) && lookup != null)
                    {
                        double varValue = (double)lookup(token);
                        MultiplicationOrDivision(varValue, operators, values);
                        continue;
                    }
                }
                catch (ArgumentException)
                {return new FormulaError("Division by zero error. Check formula.");}
                if (token == "+" || token == "-" || token == "*" || token == "/" || token == "(")
                {
                    if(token == "+" || token == "-")
                    { AdditionOrSubtraction(operators, values); }
                    operators.Push(token);
                    continue;
                }
                if (token == ")")
                {
                    OperationsAlgorithim(operators, values);
                }
            }
            while (operators.Count > 0)
            {
                try
                {OperationsAlgorithim(operators, values);}
                catch (ArgumentException)
                { return new FormulaError("Division by zero error. Check formula."); }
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
        /// <param name="value"> A double representing the current token being processed</param>
        /// <param name="operators"> A stack holding strings that match "*,/,+, -, (, ) </param>
        /// <param name="values"> A stack holding doubles </param>
        /// <exception cref="ArgumentException"> when a number is being divided by zero </exception>
        private static void MultiplicationOrDivision(double value, Stack<string> operators, Stack<double> values)
        {
            if (operators.OnTop("*") || operators.OnTop("/"))
            {
                if (values.Count > 0)
                {
                    double valueTwo = values.Pop();
                    if (operators.OnTop("/") && value == 0)
                    {throw new ArgumentException("Division by zero error");}
                    double answer = (operators.Pop() == "*") ? valueTwo * value : valueTwo / value;
                    values.Push(answer);
                }
            }
            else
            {values.Push(value);}
        }
        /// <summary>
        /// This is a helper method that handles the case when "+" or "-" is at the top of the operator stack. It performs "+"/"-" operation 
        /// on the top two elements of the value stack. Some edge cases to consider are if the operator stack is empty or value stack has less than two values.
        /// </summary>
        /// <param name="operators"> A stack holding strings that match "*,/,+, -, (, ). </param>
        /// <param name="values"> A stack holding doubles. </param>
        private static void AdditionOrSubtraction(Stack<string> operators, Stack<double> values)
        {
            if (operators.OnTop("+") || operators.OnTop("-"))
            {
                if (values.Count >= 2)
                {
                    double rightValue = values.Pop();
                    double leftValue = values.Pop();
                    double answer = (operators.Pop() == "+") ? leftValue + rightValue : leftValue - rightValue;
                    values.Push(answer);
                }
            }
        }
        /// <summary>
        /// This helper method follows the steps in order when a ")" token is encountered. First it makes sure the stacks have values before checking
        /// the top of the stacks to perform the correct operation. Afterward it cleans up the operator stack by removing the "(" element. Edge cases to beware
        /// are the division by zero error or values stack is missing elements or empty. 
        /// </summary>
        /// <param name="operators"> A stack holding strings that match "*,/,+, -, (, ). </param>
        /// <param name="values">  A stack holding doubles. </param>
        /// <exception cref="ArgumentException"> if a number is being divided by zero. </exception>
        private static void OperationsAlgorithim(Stack<string> operators, Stack<double> values)
        {
            while (operators.Count > 0 && !operators.OnTop("("))
            {
                if (values.Count < 2)
                { return; }
                double rightValue = values.Pop();
                double leftValue = values.Pop();
                double result = 0;

                switch (operators.Pop())
                {
                    case "+":
                        result = leftValue + rightValue;
                        break;
                    case "-":
                        result = leftValue - rightValue;
                        break;
                    case "*":
                        result = leftValue * rightValue;
                        break;
                    case "/":
                        try
                        {
                            if (rightValue == 0)
                            { throw new ArgumentException("Division by zero."); }
                        }
                        catch (ArgumentException)
                        { throw new ArgumentException("Division by zero."); }
                        result = leftValue / rightValue;
                        break;
                }
                values.Push(result);
            }
            if (operators.OnTop("("))
            {
                operators.Pop();
            }
        }
        /// <summary>
        /// Enumerates the normalized versions of all of the variables that occur in this 
        /// formula.  No normalization may appear more than once in the enumeration, even 
        /// if it appears more than once in this Formula.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        /// 
        /// new Formula("x+y*z", N, s => true).GetVariables() should enumerate "X", "Y", and "Z"
        /// new Formula("x+X*z", N, s => true).GetVariables() should enumerate "X" and "Z".
        /// new Formula("x+X*z").GetVariables() should enumerate "x", "X", and "z".
        /// </summary>
        public IEnumerable<String> GetVariables()
        {
            List<string> tokens = this.validFormula;
            HashSet<string> variables = new HashSet<string>();
            foreach (string token in tokens) 
            {
                if (Regex.IsMatch(token, @"[a-zA-Z_](?: [a-zA-Z_]|\d)*"))
                {variables.Add(token);}
            }
            return variables;
        }

        /// <summary>
        /// Returns a string containing no spaces which, if passed to the Formula
        /// constructor, will produce a Formula f such that this.Equals(f).  All of the
        /// variables in the string should be normalized.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        /// 
        /// new Formula("x + y", N, s => true).ToString() should return "X+Y"
        /// new Formula("x + Y").ToString() should return "x+Y"
        /// </summary>
        public override string ToString()
        {
            List<string> tokens = this.validFormula;
            StringBuilder sb = new StringBuilder();
            foreach (string token in tokens)
            {sb.Append(token);}
            return sb.ToString();
        }

        /// <summary>
        ///  <change> make object nullable </change>
        ///
        /// If obj is null or obj is not a Formula, returns false.  Otherwise, reports
        /// whether or not this Formula and obj are equal.
        /// 
        /// Two Formulae are considered equal if they consist of the same tokens in the
        /// same order.  To determine token equality, all tokens are compared as strings 
        /// except for numeric tokens and variable tokens.
        /// Numeric tokens are considered equal if they are equal after being "normalized" 
        /// by C#'s standard conversion from string to double, then back to string. This 
        /// eliminates any inconsistencies due to limited floating point precision.
        /// Variable tokens are considered equal if their normalized forms are equal, as 
        /// defined by the provided normalizer.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        ///  
        /// new Formula("x1+y2", N, s => true).Equals(new Formula("X1  +  Y2")) is true
        /// new Formula("x1+y2").Equals(new Formula("X1+Y2")) is false
        /// new Formula("x1+y2").Equals(new Formula("y2+x1")) is false
        /// new Formula("2.0 + x7").Equals(new Formula("2.000 + x7")) is true
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is Formula))
            { return false; }

            Formula objectFormula = (Formula)obj;
            List<string> formula = objectFormula.GetValidFormula;

            if (formula.Count != this.validFormula.Count)
            {
                return false;
            }

            for (int i = 0; i < formula.Count; i++)
            {

                if (double.TryParse(formula[i], out double doubleValue) && double.TryParse(this.validFormula[i], out double doubleValueTwo))
                {
                    if (doubleValue != doubleValueTwo)
                    { return false; }
                }
                else 
                { 
                if (formula[i] != this.validFormula[i])
                { return false; }
            }
            }

            return true;
        }

        /// <summary>
        ///   <change> We are now using Non-Nullable objects.  Thus neither f1 nor f2 can be null!</change>
        /// Reports whether f1 == f2, using the notion of equality from the Equals method.
        /// 
        /// </summary>
        public static bool operator ==(Formula f1, Formula f2)
        { return f1.Equals(f2); }
    
        /// <summary>
        ///   <change> We are now using Non-Nullable objects.  Thus neither f1 nor f2 can be null!</change>
        ///   <change> Note: != should almost always be not ==, if you get my meaning </change>
        ///   Reports whether f1 != f2, using the notion of equality from the Equals method.
        /// </summary>
        public static bool operator !=(Formula f1, Formula f2)
        { return !(f1.Equals(f2)); }

        /// <summary>
        /// Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
        /// case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two 
        /// randomly-generated unequal Formulae have the same hash code should be extremely small.
        /// </summary>
        public override int GetHashCode()
        {
            StringBuilder sb = new StringBuilder();
            List<string> tokens = this.validFormula;
            for (int i = 0; i < tokens.Count; i++)
            {
                if (double.TryParse(tokens[i], out double doubleValue))
                {tokens[i] = doubleValue.ToString();}
                sb.Append(tokens[i]);
            }
            return sb.ToString().GetHashCode();
        }

        /// <summary>
        /// Given an expression, enumerates the tokens that compose it.  Tokens are left paren;
        /// right paren; one of the four operator symbols; a string consisting of a letter or underscore
        /// followed by zero or more letters, digits, or underscores; a double literal; and anything that doesn't
        /// match one of those patterns.  There are no empty tokens, and no token contains white space.
        /// </summary>
        private static IEnumerable<string> GetTokens(String formula)
        {
            // Patterns for individual tokens
            String lpPattern = @"\(";
            String rpPattern = @"\)";
            String opPattern = @"[\+\-*/]";
            String varPattern = @"[a-zA-Z_](?: [a-zA-Z_]|\d)*";
            String doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
            String spacePattern = @"\s+";

            // Overall pattern
            String pattern = String.Format("({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
                                            lpPattern, rpPattern, opPattern, varPattern, doublePattern, spacePattern);

            // Enumerate matching tokens that don't consist solely of white space.
            foreach (String s in Regex.Split(formula, pattern, RegexOptions.IgnorePatternWhitespace))
            {
                if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
                {
                    yield return s;
                }
            }
        }
        /// <summary>
        /// This private helper methods checks for all the syntax rules before creating a valid immutable formula. The cases it checks for are equal parentheses,
        /// at least one token, only accepts: operators, parentheses. variables, doubles, and scientific notation. When legal tokens are processed they are also
        /// normalized and validated. This method also checks for parenthesis/operator following rule, variable/number following rule, the first token has to be 
        /// (, variable, or number, and ), variable, or number for last token. Some edge cases to consider are when these rules are broken illegal token, mismatching
        /// parentheses, incorrect first/last token, and empty formulas. 
        /// </summary>
        /// <param name="formula"> The string to check if it follows the syntax rules.</param>
        /// <param name="normalize"> The function delegate that is applied to each token in order to get its canonical form. </param>
        /// <param name="isValid"> The function delegate that specifies certain specifications outside already defined syntax rules. </param>
        /// <returns> A list of strings containing the legal tokens. </returns>
        /// <exception cref="FormulaFormatException"> When any of the edge cases stated above are met. </exception>
        private static List<string> ValidityCheck(string formula, Func<string, string> normalize, Func<string, bool> isValid)
        {
            // Empty tokens case
            if (string.IsNullOrEmpty(formula))
            {throw new FormulaFormatException("The formula cannot be empty. Add at least one valid token while following formula syntax.");}

            List<string> tokens = GetTokens(formula).ToList<string>();
            int openParentheses = 0;
            int closeParentheses = 0;
            
            try
            {
                for (int i = 0; i < tokens.Count; i++)
                {
                    string currentToken = tokens[i];
                    // Checks if tokens are variable, double, operator, or parentheses. 
                    if (Regex.IsMatch(currentToken, @"\(|\)|[\+\-*/]|\d+(\.\d+)?([eE][\+-]?\d+)?|[a-zA-Z_](?: [a-zA-Z_]|\d)*|(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?"))
                    {
                        tokens[i] = normalize(currentToken);
                        //Checks if token is valid 
                        if (Regex.IsMatch(tokens[i], @"[a-zA-Z_](?: [a-zA-Z_]|\d)*") && !isValid(tokens[i]))
                        { throw new FormulaFormatException(currentToken + " is not a valid token defined by the IsValid delegate."); }
                    }
                    // Illegal token case
                    else if (!Regex.IsMatch(currentToken, @"\(|\)|[\+\-*/]|\d+(\.\d+)?([eE][\+-]?\d+)?|[a-zA-Z_](?: [a-zA-Z_]|\d)*|(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?"))
                    {    throw new FormulaFormatException(currentToken + " is illegal. Replace the token with an allowed token."); }
                }
            }
            catch (FormulaFormatException) 
            { throw new FormulaFormatException("This token is illegal. Enter an accepted value or update the IsValid delegate."); }

            for (int i = 0; i < tokens.Count; i++)
            {
                string current = tokens[i];
                string next = (i < tokens.Count - 1) ? tokens[i + 1] : "";
                
                if (current == "(" || Regex.IsMatch(current, @"^[\+\-\*/]$"))
                {
                    if (current == "(")
                    {openParentheses++;}

                    // Checks parenthesis/operator following rule
                    if (next != "" && !Regex.IsMatch(next, @"\(|[a-zA-Z_](?: [a-zA-Z_]|\d)*|(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?"))
                    {throw new FormulaFormatException("Invalid token following '(' or operator: " + next);}
                }
                else if (Regex.IsMatch(current, @"\)|[a-zA-Z_](?: [a-zA-Z_]|\d)*|(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?")){
                    if (current == ")")
                    { closeParentheses++; }

                    // Checks additional following rule.
                    if (next != "" && !Regex.IsMatch(next, @"\)|[\+\-*/]"))
                    { throw new FormulaFormatException("Invalid token following ')', number or variable: " + next); }
                }
                // Checks if there are too many ) relative to (. 
                if(closeParentheses > openParentheses)
                { throw new FormulaFormatException("Too many close parentheses check expression."); }
            }
            // Checks if ( and ) match
            if(closeParentheses != openParentheses)
            { throw new FormulaFormatException("Parentheses don't match check expression."); }

            // Checks if the first token is a (, variable, or number. 
            if (!Regex.IsMatch(tokens[0], @"\(|[a-zA-Z_](?: [a-zA-Z_]|\d)*|(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?"))
            { throw new FormulaFormatException("The first token in the expression must be a number, variable or open parentheses" + tokens[0]); }

            // Checks if the last token is a ), variable, or number. 
            if (!Regex.IsMatch(tokens[tokens.Count - 1], @"\)|[a-zA-Z_](?: [a-zA-Z_]|\d)*|(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?"))
            { throw new FormulaFormatException("The last token in the expression must be a number, variable or close parentheses" + tokens[tokens.Count - 1]); }
            return tokens;
        }/// <summary> A getter method that allows access to validFormula variable in formula class.</summary>
         /// <returns> the validFormula variable as a list of strings.  </returns>
        public List<string> GetValidFormula
        {
            get { return validFormula; }
        }
    }

    /// <summary>
    /// Used to report syntactic errors in the argument to the Formula constructor.
    /// </summary>
    public class FormulaFormatException : Exception
  {
    /// <summary>
    /// Constructs a FormulaFormatException containing the explanatory message.
    /// </summary>
    public FormulaFormatException(String message)
        : base(message)
    {
    }
  }

  /// <summary>
  /// Used as a possible return value of the Formula.Evaluate method.
  /// </summary>
  public struct FormulaError
  {
    /// <summary>
    /// Constructs a FormulaError containing the explanatory reason.
    /// </summary>
    /// <param name="reason"></param>
    public FormulaError(String reason)
        : this()
    {
      Reason = reason;
    }

    /// <summary>
    ///  The reason why this FormulaError was created.
    /// </summary>
    public string Reason { get; private set; }
  }
    /// <summary>
    /// A class containing extensions for the stack class. 
    /// </summary>
    public static class StackExtensions
    {    /// <summary>
        /// This extension returns true if the stack is not empty and the top of the stack matches the value parameter; false otherwise.
        /// </summary>
        /// <param name="stack"> The stack to check for non-empty and if it contains the targeted value at the top. </param>
        /// <param name="value"> The string we are trying to find. </param>
        /// <returns> true if the string is found; false otherwise </returns>
        public static bool OnTop<T>(this Stack<T> stack, T value) where T : notnull
        {
            return stack.TryPeek(out T top) && top.Equals(value);
        }
    }
}


// <change>
//   If you are using Extension methods to deal with common stack operations (e.g., checking for
//   an empty stack before peeking) you will find that the Non-Nullable checking is "biting" you.
//
//   To fix this, you have to use a little special syntax like the following:
//
//       public static bool OnTop<T>(this Stack<T> stack, T element1, T element2) where T : notnull
//
//   Notice that the "where T : notnull" tells the compiler that the Stack can contain any object
//   as long as it doesn't allow nulls!
// </change>
