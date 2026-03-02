// <authors> Josh Verhaaren u1050949 </authors>
// <date> 1/19/2026 </date>
namespace FormulaTests;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Formula;

/// <summary>
/// Contains unit tests for the Formula ToString() method. These tests make sure:
/// <list type="bullet">
///     <item>There is no whitespace in the formatted formula</item>
///     <item>All variables are capitalized</item>
///     <item>All numbers are correctly formatted</item>
/// </list>
/// </summary>
[TestClass]
public sealed class FormulaToStringTests
{
    // --- White Space Removal ---
    
    [TestMethod]
    public void FormulaToString_WhiteSpaceRemovedSimple_True()
    {
        Assert.AreEqual("1+1", new Formula("1 + 1").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_WhiteSpaceRemovedComplex_True()
    {
        Assert.AreEqual("10-92/8", new Formula(" 10 -92/ 8").ToString());
    }
    
    // --- Variable Formatting ---
    
    [TestMethod]
    public void FormulaToString_LowercaseVariablesCapitalized_True()
    {
        Assert.AreEqual("ABXY123", new Formula("abxy123").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_UppercaseVariablesConsistent_True()
    {
        Assert.AreEqual("UIO123", new Formula("UIO123").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_UppercaseAndLowercaseVariablesCapitalized_True()
    {
        Assert.AreEqual("QI192", new Formula("Qi192").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_MultipleVariablesCapitalized_True()
    {
        Assert.AreEqual("UP12+A9/BA90", new Formula("up12+A9/bA90").ToString());
    }
    
    // --- Number Formatting ---
    
    [TestMethod]
    public void FormulaToString_ExponentialCorrectlyFormatted_True()
    {
        Assert.AreEqual((1E-6).ToString("G"), new Formula("1e-6").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_LeadingZeroesCorrectlyFormatted_True()
    {
        Assert.AreEqual((0001060).ToString("G"), new Formula("0001060").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_TrailingZeroesCorrectlyFormatted_True()
    {
        Assert.AreEqual((789.001000).ToString("G"), new Formula("789.001000").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_NormalDecimalCorrectlyFormatted_True()
    {
        Assert.AreEqual((3.14).ToString("G"), new Formula("3.14").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_NormalIntegerCorrectlyFormatted_True()
    {
        Assert.AreEqual((109).ToString("G"), new Formula("109").ToString());
    }
    
    // --- Parenthesis Tests ---
    
    [TestMethod]
    public void FormulaToString_ParenthesesPreservedSimple_True()
    {
        Assert.AreEqual("(1)", new Formula("( 1 )").ToString());
    }
    
    [TestMethod]
    public void FormulaToString_ParenthesesPreservedComplex_True()
    {
        Assert.AreEqual("(10)*109+(1+(3*(902)))", new Formula("( 10) * 109 + (1 + (3 * (902)))").ToString());
    }
}