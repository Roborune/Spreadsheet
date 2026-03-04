// <summary>
//   <para>
//     This code is provided to start your assignment.  It was written
//     by Profs Joe, Danny, Jim, and Travis.  You should keep this attribution
//     at the top of your code where you have your header comment, along
//     with any other required information.
//   </para>
//   <para>
//     You should remove/add/adjust comments in your file as appropriate
//     to represent your work and any changes you make.
//   </para>
// </summary>
// <authors> Josh Verhaaren u1050949 </authors>
// <date> 2/24/2026 </date>

namespace Formula;

using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System;

/// <summary>
///   <para>
///     This class represents formulas written in standard infix notation using standard precedence
///     rules.  The allowed symbols are non-negative numbers written using double-precision
///     floating-point syntax; variables that consist of one or more letters followed by
///     one or more numbers; parentheses; and the four operator symbols +, -, *, and /.
///   </para>
///   <para>
///     Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
///     a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable;
///     and "x 23" consists of a variable "x" and a number "23".  Otherwise, spaces are to be removed.
///   </para>
/// </summary>
public class Formula
{
    /// <summary>
    ///   All variables are letters followed by numbers.  This pattern
    ///   represents valid variable name strings.
    /// </summary>
    private const string VariableRegExPattern = @"[a-zA-Z]+\d+";

    /// <summary>
    /// The formatted expression contained in this formula.
    /// </summary>
    private readonly string _formula;
    
    private HashSet<string> _variables;

    /// <summary>
    ///   Initializes a new instance of the <see cref="Formula"/> class.
    ///   <para>
    ///     Creates a Formula from a string that consists of an infix expression written as
    ///     described in the class comment.  If the expression is syntactically incorrect,
    ///     throws a FormulaFormatException with an explanatory Message.
    ///   </para>
    ///   <para>
    ///     Non-Exhaustive Example Errors:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///        Invalid variable name, e.g., x, x1x  (Note: x1 is valid, but would be normalized to X1)
    ///     </item>
    ///     <item>
    ///        Empty formula, e.g., string.Empty
    ///     </item>
    ///     <item>
    ///        Mismatched Parentheses, e.g., "(("
    ///     </item>
    ///     <item>
    ///        Invalid Following Rule, e.g., "2x+5"
    ///     </item>
    ///   </list>
    /// </summary>
    /// <param name="formula"> The string representation of the formula to be created.</param>
    public Formula(string formula)
    {
        List<string> tokens = GetTokens(formula);
        StringBuilder formattedFormula = new StringBuilder();
        _variables = new HashSet<string>();
        
        // One token rule
        if(tokens.Count == 0) throw new FormulaFormatException("There are no tokens in the formula.");
        
        // Keep track of parenthesis balance, if it goes below zero, it violates the Closing Parentheses Rule
        int parenBalance = 0;
        
        // First Token Rule: first token of an expression must be a number, a variable, or an opening parenthesis
        if (IsVar(tokens[0])) // Variables
        {
            string varToken = tokens[0].ToUpper();
            formattedFormula.Append(varToken);
            _variables.Add(varToken);
        }
        else if(tokens[0] == "(") // Opening parenthesis
        {
            formattedFormula.Append(tokens[0]);
            parenBalance++;
        }
        else if (double.TryParse(tokens[0], out double value)) // Numbers
        {
            formattedFormula.Append(value);
        }
        else // No other tokens are valid starting tokens
        {
            throw new FormulaFormatException($"Invalid starting token: {tokens[0]}");
        }
        
        // Start at index 1 because the first token is already processed
        for (int i = 1; i < tokens.Count; i++)
        {
            // Check following rules and for token validity
            CheckTokenOrderAndValidity(tokens[i-1], tokens[i]);
            
            // Numbers: format according to double.ToString()
            if (double.TryParse(tokens[i], out double value))
            {
                formattedFormula.Append(value);
                continue;
            }
            
            // Variables: all letters must be uppercase
            if (IsVar(tokens[i]))
            {
                string varToken = tokens[i].ToUpper();
                formattedFormula.Append(varToken);
                _variables.Add(varToken);
                continue;
            }
            
            // No modification needed for any other valid tokens. They can simply be appended.
            formattedFormula.Append(tokens[i]);
            
            // Operators accepted
            if (IsOperator(tokens[i]))
            {
                continue;
            }
            
            // Parenthesis: check for Closing Parentheses Rule
            if (tokens[i] == "(")
            {
                parenBalance++;
                continue;
            }
            if (tokens[i] == ")")
            {
                parenBalance--;
                if(parenBalance < 0) throw new FormulaFormatException("Parenthesis mismatch.");
            }
        }
        
        // Last Token Rule
        if (!IsVar(tokens[^1]) && !IsNumber(tokens[^1]) && tokens[^1] != ")")
        {
            throw new FormulaFormatException($"Invalid final token: {tokens[^1]}");
        }
        
        // Balanced Parentheses Rule
        if (parenBalance != 0) throw new FormulaFormatException("Parenthesis mismatch.");
        
        // Finalize formula
        _formula = formattedFormula.ToString();
    }

    /// <summary>
    ///   <para>
    ///     Returns a set of all the variables in the formula.
    ///   </para>
    ///   <remarks>
    ///     Important: no variable may appear more than once in the returned set, even
    ///     if it is used more than once in the Formula.
	///     Variables are returned in canonical form, having all letters converted
	///     to uppercase.
    ///   </remarks>
    ///   <list type="bullet">
    ///     <item>new("x1+y1*z1").GetVariables() returns a set containing "X1", "Y1", and "Z1".</item>
    ///     <item>new("x1+X1"   ).GetVariables() returns a set containing "X1".</item>
    ///   </list>
    /// </summary>
    /// <returns> the set of variables (string names) representing the variables referenced by the formula. </returns>
    public ISet<string> GetVariables()
    {
        return _variables.AsReadOnly();
    }
    
    /// <summary>
    ///   <para>
    ///     Evaluates this Formula, using the lookup delegate to determine the values of
    ///     variables.
    ///   </para>
    ///   <remarks>
    ///     When the lookup method is called, it will always be passed a normalized (capitalized)
    ///     variable name.  The lookup method will throw an ArgumentException if there is
    ///     not a definition for that variable token.
    ///   </remarks>
    ///   <para>
    ///     If no undefined variables or divisions by zero are encountered when evaluating
    ///     this Formula, the numeric value of the formula is returned.  Otherwise, a
    ///     FormulaError is returned (with a meaningful explanation as the Reason property).
    ///   </para>
    ///   <para>
    ///     This method should never throw an exception.
    ///   </para>
    /// </summary>
    /// <param name="lookup">
    ///   <para>
    ///     Given a variable symbol as its parameter, lookup returns the variable's value
    ///     (if it has one) or throws an ArgumentException (otherwise).  This method will expect
    ///     variable names to be normalized.
    ///   </para>
    /// </param>
    /// <returns> Either a double or a FormulaError, based on evaluating the formula.</returns>
    public object Evaluate(Lookup lookup)
    {
        List<string> tokens = GetTokens(_formula);
        Stack<double> values = new Stack<double>();
        Stack<string> operators = new Stack<string>();
        operators.Push("Base"); // Push an item so we can peek without checking for empty
        
        // Keep track of divide by zero. This is ignored until the end.
        bool divideByZeroError = false;

        // Internal method to apply an operator to the top two values of the stack
        // This isn't external helper method because it would still be just as complex as writing it every time
        void ApplyOperatorToStack() => values.Push(ApplyOperator(values.Pop(), values.Pop(), operators.Pop(), 
                () => divideByZeroError = true));
        
        foreach (string token in tokens)
        {
            // Operators and parenthesis
            switch (token)
            {
                case "+" or "-":
                    if (operators.Peek() is "+" or "-")
                    {
                        ApplyOperatorToStack();
                    }
                    operators.Push(token);
                    continue;
                case "*" or "/" or "(": 
                    operators.Push(token);
                    continue;
                case ")":
                    if (operators.Peek() is "+" or "-")
                    {
                        ApplyOperatorToStack();
                    }
                    operators.Pop();
                    if (operators.Peek() is "*" or "/")
                    {
                        ApplyOperatorToStack();
                    }
                    continue;
            }
            
            // Numbers and variables
            if (!double.TryParse(token, out double value))
            {
                try
                {
                    value = lookup(token);
                }
                catch
                {
                    return new FormulaError($"Variable {token} does not exist.");
                }
            }
            values.Push(value);
            
            if (operators.Peek() is "*" or "/")
            {
                ApplyOperatorToStack();
            }
        }

        // If we have encountered any divide by zero exceptions, return that message here
        if (divideByZeroError)
        {
            return new FormulaError("Divide by zero error.");
        }
        
        // If there are any operators left (should only be + or -), apply them
        if (operators.Count > 1)
        {
            ApplyOperatorToStack();
        }
        
        // Get final value
        return values.Pop();
    }

    /// <summary>
    ///   <para>
    ///     Reports whether f1 == f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are the same.</returns>
    public static bool operator ==(Formula f1, Formula f2)
    {
        return f1.Equals(f2);
    }

    /// <summary>
    ///   <para>
    ///     Reports whether f1 != f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are not equal to each other.</returns>
    public static bool operator !=(Formula f1, Formula f2)
    {
        return !f1.Equals(f2);
    }

    /// <summary>
    ///   <para>
    ///     Determines if two formula objects represent the same formula.
    ///   </para>
    ///   <para>
    ///     By definition, if the parameter is null or does not reference
    ///     a Formula Object then return false.
    ///   </para>
    ///   <para>
    ///     Two Formulas are considered equal if their canonical string representations
    ///     (as defined by ToString) are equal.
    ///   </para>
    /// </summary>
    /// <param name="obj"> The other object.</param>
    /// <returns>
    ///   True if the two objects represent the same formula.
    /// </returns>
    public override bool Equals(object? obj)
    {
        return obj is Formula f && f._formula == _formula;
    }


    /// <summary>
    ///   <para>
    ///     Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
    ///     case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two
    ///     randomly-generated unequal Formulas have the same hash code should be miniscule.
    ///   </para>
    /// </summary>
    /// <returns> The hashcode for the object. </returns>
    public override int GetHashCode()
    {
        return _formula.GetHashCode();
    }

    /// <summary>
    ///   <para>
    ///     Returns a string representation of a canonical form of the formula.
    ///   </para>
    ///   <para>
    ///     The string will contain no spaces.
    ///   </para>
    ///   <para>
    ///     If the string is passed to the Formula constructor, the new Formula f
    ///     will be such that this.ToString() == f.ToString().
    ///   </para>
    ///   <para>
    ///     All the variable and number tokens in the string will be normalized.
    ///     For numbers, this means that the original string token is converted to
    ///     a number using double.Parse or double.TryParse, then converted back to a
    ///     string using double.ToString.
    ///     For variables, this means all letters are uppercased.
    ///   </para>
    ///   <para>
    ///       For example:
    ///   </para>
    ///   <code>
    ///       new("x1 + Y1").ToString() returns "X1+Y1"
    ///       new("x1 + 5.0000").ToString() returns "X1+5".
    ///   </code>
    /// </summary>
    /// <returns>
    ///   A canonical version (string) of the formula. All "equal" formulas
    ///   should have the same value here.
    /// </returns>
    public override string ToString( )
    {
        return _formula;
    }

    /// <summary>
    ///   Reports whether "token" is a variable.  It must be one or more letters
    ///   followed by one or more numbers.
    /// </summary>
    /// <param name="token"> A token that may be a variable. </param>
    /// <returns> true if the string matches the requirements, e.g., A1 or a1. </returns>
    private static bool IsVar( string token )
    {
        // notice the use of ^ and $ to denote that the entire string being matched is just the variable
        string standaloneVarPattern = $"^{VariableRegExPattern}$";
        return Regex.IsMatch( token, standaloneVarPattern );
    }
    
    /// <summary>
    /// Reports whether a token is an operator (i.e. *, /, +, or -)
    /// </summary>
    /// <param name="token">The token to check.</param>
    /// <returns>True if the token is a valid operator.</returns>
    private static bool IsOperator(string token)
    {
        return token is "*" or "/" or "+" or "-";
    }

    /// <summary>
    /// Reports whether a token is a valid double number
    /// </summary>
    /// <param name="token">The token to check.</param>
    /// <returns>True if the token is a valid number.</returns>
    private static bool IsNumber(string token)
    {
        return double.TryParse(token, out _);
    }
    
    /// <summary>
    /// Checks whether one "token" can validly follow another token and if the token
    /// is invalid.
    /// <para>
    ///     If it can't, it throws an exception. Otherwise, nothing happens.
    /// </para>
    /// <para>
    ///     This also covers illegal tokens.
    /// </para>
    /// </summary>
    /// <param name="previousToken">First token (in order).</param>
    /// <param name="token">Second token (in order), the one that is being considered.</param>
    /// <exception cref="FormulaFormatException">If the second token cannot follow the first token, or if either token is invalid.</exception>
    private static void CheckTokenOrderAndValidity(string previousToken, string token)
    {
        // Parenthesis/Operator Following Rule
        if (previousToken == "(" || IsOperator(previousToken))
        {
            if (token != "(" && !IsNumber(token) && !IsVar(token))
            {
                throw new FormulaFormatException($"Invalid token order: {previousToken}, {token}");
            }
        }
        else if (token != ")" && !IsOperator(token)) // Extra Following Rule
        {
            throw new FormulaFormatException($"Invalid token order: {previousToken}, {token}");
        }
    }
    
    /// <summary>
    /// Takes an operator (+,-,*,/) and applies it to two ordered values.
    /// </summary>
    /// <param name="v2">Second value (apply to).</param>
    /// <param name="v1">First value (apply from).</param>
    /// <param name="op">Operator to apply.</param>
    /// <param name="divideByZeroCallback">What to do when dividing by zero.</param>
    /// <returns>The value of the two numbers with the operator applied. Returns 0 when dividing by zero.</returns>
    /// <exception cref="ArgumentException">If an illegal operator is passed in.</exception>
    private static double ApplyOperator(double v2, double v1, string op, Action divideByZeroCallback)
    {
        if (v2 == 0 && op == "/")
        {
            divideByZeroCallback();
            return 0;
        }
        return op switch
        {
            "+" => v1 + v2,
            "-" => v1 - v2,
            "/" => v1 / v2,
            "*" => v1 * v2,
            _ => throw new ArgumentException("Invalid operator: " + op) // This will never happen if implemented correctly
        };
    }

    /// <summary>
    ///   <para>
    ///     Given an expression, enumerates the tokens that compose it.
    ///   </para>
    ///   <para>
    ///     Tokens returned are:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>left paren</item>
    ///     <item>right paren</item>
    ///     <item>one of the four operator symbols</item>
    ///     <item>a string consisting of one or more letters followed by one or more numbers</item>
    ///     <item>a double literal</item>
    ///     <item>and anything that doesn't match one of the above patterns</item>
    ///   </list>
    ///   <para>
    ///     There are no empty tokens; white space is ignored (except to separate other tokens).
    ///   </para>
    /// </summary>
    /// <param name="formula"> A string representing an infix formula such as 1*B1/3.0. </param>
    /// <returns> The ordered list of tokens in the formula. </returns>
    private static List<string> GetTokens(string formula)
    {
        List<string> results = [];

        string lpPattern = @"\(";
        string rpPattern = @"\)";
        string opPattern = @"[\+\-*/]";
        string doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
        string spacePattern = @"\s+";

        // Overall pattern
        string pattern = string.Format(
            "({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
            lpPattern,
            rpPattern,
            opPattern,
            VariableRegExPattern,
            doublePattern,
            spacePattern);

        // Enumerate matching tokens that don't consist solely of white space.
        foreach (string s in Regex.Split(formula, pattern, RegexOptions.IgnorePatternWhitespace))
        {
            if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
            {
                results.Add(s);
            }
        }

        return results;
    }
}


/// <summary>
///   Used to report syntax errors in the argument to the Formula constructor.
/// </summary>
public class FormulaFormatException : Exception
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaFormatException"/> class.
    ///   <para>
    ///      Constructs a FormulaFormatException containing the explanatory message.
    ///   </para>
    /// </summary>
    /// <param name="message"> A developer defined message describing why the exception occured.</param>
    public FormulaFormatException( string message )
        : base( message )
    {
        // All this does is call the base constructor. No extra code needed.
    }
}

/// <summary>
/// Used as a possible return value of the Formula.Evaluate method.
/// </summary>
public class FormulaError
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaError"/> class.
    ///   <para>
    ///     Constructs a FormulaError containing the explanatory reason.
    ///   </para>
    /// </summary>
    /// <param name="message"> Contains a message for why the error occurred.</param>
    public FormulaError( string message )
    {
        Reason = message;
    }

    /// <summary>
    ///  Gets the reason why this FormulaError was created.
    /// </summary>
    public string Reason { get; private set; }

    public override string ToString() => $"Formula Error: {Reason}";
}

/// <summary>
///   Any method meeting this type signature can be used for
///   looking up the value of a variable.
/// </summary>
/// <exception cref="ArgumentException">
///   If a variable name is provided that is not recognized by the implementing method,
///   then the method should throw an ArgumentException.
/// </exception>
/// <param name="variableName">
///   The name of the variable (e.g., "A1") to lookup.
/// </param>
/// <returns> The value of the given variable (if one exists). </returns>
public delegate double Lookup( string variableName );
