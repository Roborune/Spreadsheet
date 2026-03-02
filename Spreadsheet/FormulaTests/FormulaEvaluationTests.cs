// <authors> Josh Verhaaren u1050949 </authors>
// <date> 2/2/2026 </date>

namespace FormulaTests;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Formula;

/// <summary>
/// Contains tests for formula evaluation.
/// </summary>
[TestClass]
public class FormulaEvaluationTests
{
    // --- Basic Numerical ---
    
    [TestMethod]
    public void Evaluate_SingleNumber_Correct()
    {
        Assert.AreEqual(2.0, new Formula("2").Evaluate(_ => 0));
    }
    
    [TestMethod]
    public void Evaluate_SimpleAddition_Correct()
    {
        Assert.AreEqual(2.0, new Formula("1+1").Evaluate(_ => 0));
    }
    
    [TestMethod]
    public void Evaluate_SimpleSubtraction_Correct()
    {
        Assert.AreEqual(8.0, new Formula("9-1").Evaluate(_ => 0));
    }
    
    [TestMethod]
    public void Evaluate_SimpleDivision_Correct()
    {
        Assert.AreEqual(8.0/5.0, new Formula("8/5").Evaluate(_ => 0));
    }
    
    [TestMethod]
    public void Evaluate_SimpleMultiplication_Correct()
    {
        Assert.AreEqual(60.0, new Formula("6*10").Evaluate(_ => 0));
    }
    
    [TestMethod]
    public void Evaluate_OrderOfOperationsNoParentheses_Correct()
    {
        Assert.AreEqual(20.5, new Formula("9+6*2-1/2").Evaluate(_ => 0));
    }
    
    [TestMethod]
    public void Evaluate_OrderOfOperationsParentheses_Correct()
    {
        Assert.AreEqual(45.0, new Formula("9*(2+3)").Evaluate(_ => 0));
    }
    
    // --- With variables ---
    
    [TestMethod]
    public void Evaluate_SingleVariable_Correct()
    {
        Assert.AreEqual(78.0, new Formula("F8").Evaluate(TestLookup));
    }
    
    [TestMethod]
    public void Evaluate_SimpleAdditionWithVariable_Correct()
    {
        Assert.AreEqual(67.0, new Formula("1+A1").Evaluate(TestLookup));
    }
    
    [TestMethod]
    public void Evaluate_SimpleSubtractionWithVariable_Correct()
    {
        Assert.AreEqual(79.0, new Formula("G9-1").Evaluate(TestLookup));
    }
    
    [TestMethod]
    public void Evaluate_SimpleDivisionWithVariable_Correct()
    {
        Assert.AreEqual(8.0/9.4, new Formula("80/Y5").Evaluate(TestLookup));
    }
    
    [TestMethod]
    public void Evaluate_SimpleMultiplicationWithVariable_Correct()
    {
        Assert.AreEqual(750.0, new Formula("E6*10").Evaluate(TestLookup));
    }
    
    // --- Lookup fails ---

    [TestMethod]
    public void Evaluate_LookupFails_ReturnsFormulaError()
    {
        Assert.IsTrue(new Formula("79/Z7").Evaluate(_ => throw new ArgumentException()) is FormulaError);
    }
    
    // --- Divide by zero ---
    
    [TestMethod]
    public void Evaluate_DivideByZeroSimple_ReturnsError()
    {
        Assert.IsTrue(new Formula("9/0").Evaluate(_ => 0) is FormulaError);
    }
    
    [TestMethod]
    public void Evaluate_DivideByZeroComplex_ReturnsError()
    {
        Assert.IsTrue(new Formula("10/(900 + (1-901))").Evaluate(_ => 0) is FormulaError);
    }
    
    [TestMethod]
    public void Evaluate_DivideZeroByNumber_Okay()
    {
        Assert.AreEqual(0.0, new Formula("0/10").Evaluate(_ => 0));
    }
    
    [TestMethod]
    public void Evaluate_DivideByZeroVariable_ReturnsError()
    {
        Assert.IsTrue(new Formula("79/Z7").Evaluate(TestLookup) is FormulaError);
    }
    
    [TestMethod]
    public void Evaluate_DivideByZero_HasInformativeErrorMessage()
    {
        Assert.Contains("zero", ((FormulaError)new Formula("7/0").Evaluate(_ => 0)).Reason.ToLower());
    }

    /// <summary>
    /// Test lookup function, reads letters as their ascii code and numbers individually. Any Z's turn out as 0s.
    /// </summary>
    /// <param name="variable">Variable to lookup.</param>
    /// <returns>Letters as their ascii code plus numbers individually. Any Z's turn out as 0s.</returns>
    private static double TestLookup(string variable)
    {
        double result = 0;
        foreach (char c in variable)
        {
            if (c == 'Z')
            {
                return 0;
            }
            result += char.IsDigit(c) ? double.Parse(c.ToString()) : c;
        }
        return result;
    }
}