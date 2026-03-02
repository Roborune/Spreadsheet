// <copyright file="FormulaSyntaxTests.cs" company="UofU-CS3500">
//   Copyright 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Josh Verhaaren u1050949 </authors>
// <date> 1/8/2026 </date>


namespace FormulaTests;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Formula;

/// <summary>
/// Contains tests for formula syntax validation.
/// </summary>
[TestClass]
public sealed class FormulaConstructorTests
{
    // --- Tests for One Token Rule ---
    
    [TestMethod]
    public void FormulaConstructor_TestNoTokens_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula(string.Empty));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestNoTokensSpace_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula(" "));
    }
    
    // --- Tests for Valid Token Rule ---
    
    [TestMethod]
    public void FormulaConstructor_TestSingleInteger_Valid()
    {
        _ = new Formula("1");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestSingleDecimal_Valid()
    {
        _ = new Formula("1.92");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestScientificNotationInExpression_Valid()
    {
        _ = new Formula("1.92E-10 + 10");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestSingleScientificNotation_Valid()
    {
        _ = new Formula("1.92E-10");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestSingleScientificNotationLowercase_Valid()
    {
        _ = new Formula("1.92e10");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestSingleVariable_Valid()
    {
        _ = new Formula("a1");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestSingleVariableMultipleLetters_Valid()
    {
        _ = new Formula("abA1");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestVariableMultipleLettersExpression_Valid()
    {
        _ = new Formula("1 + abA1");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestSingleInvalidTokenLetters_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("invalid"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestSingleInvalidTokenSymbols_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("%^&@#$!"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestValidInvalidTokenMix_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("a23*invalid"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestAllOperators_Valid()
    {
        _ = new Formula("1+1-1/1*1");
    }
    
    // --- Tests for Closing Parenthesis Rule
    
    [TestMethod]
    public void FormulaConstructor_TestOnlyClosingParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula(")"));
    }
    
    /// <summary>
    /// Test whether a formula with the same number of opening and closing parentheses but in an incorrect order is invalid.
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingParenthesesWrongOrder_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula(")((1)"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestTooManyClosedParentheses_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("((1)))"));
    }
    
    // --- Tests for Balanced Parentheses Rule
    
    [TestMethod]
    public void FormulaConstructor_TestTooManyOpeningParentheses_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("(((1))"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestBalancedParentheses_Valid()
    {
        _ = new Formula("(((1)))");
    }
    
    // --- Tests for First Token Rule
    
    /// <summary>
    /// Make sure a simple well-formed formula is accepted by the constructor (the constructor
    /// should not throw an exception).
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenNumber_Valid()
    {
        _ = new Formula("1+1");
    }
    
    /// <summary>
    /// Test simple addition with parenthesis around it to see if opening parentheses are accepted as first tokens.
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenOpeningParenthesis_Valid()
    {
        _ = new Formula("(1+1)");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenVariable_Valid()
    {
        _ = new Formula("a1+1");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("/1"));
    }
    
    // --- Tests for  Last Token Rule ---
    
    [TestMethod]
    public void FormulaConstructor_TestLastTokenOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("1*"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestLastTokenOpeningParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("1+("));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestLastTokenClosingParenthesis_Valid()
    {
        _ = new Formula("1 + 3 / (21)");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestLastTokenVariable_Valid()
    {
        _ = new Formula("1 + 10 / cb123");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestLastTokenNumber_Valid()
    {
        _ = new Formula("1 + cb123 * 90");
    }
    
    // --- Tests for Parentheses/Operator Following Rule ---
    
    [TestMethod]
    public void FormulaConstructor_TestOnlyParentheses_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("(())"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestOperatorAfterOpeningParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("(/99)"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestOperatorBeforeClosingParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("(101*)"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestOperatorBeforeOpeningParenthesis_Valid()
    {
        _ = new Formula("101*(0)");
    }
    
    [TestMethod]
    public void FormulaConstructor_TestOperatorAfterOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("99*/100"));
    }
    
    // --- Tests for Extra Following Rule ---
    
    [TestMethod]
    public void FormulaConstructor_TestNumberAfterVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("a9 1"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestNumberAfterNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("1 1"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestNumberAfterClosingParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("(1)123"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestVariableAfterVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("a2b1"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestVariableAfterNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("23 b7"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestVariableAfterClosingParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("(1)p98"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestOpeningParenthesisAfterVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("a2 (10)"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestOpeningParenthesisAfterNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("23(b7)"));
    }
    
    [TestMethod]
    public void FormulaConstructor_TestOpeningParenthesisAfterClosingParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => _ = new Formula("(a1)(10)"));
    }
}