// <authors> Josh Verhaaren u1050949 </authors>
// <date> 1/20/2026 </date>

using System.Collections.Generic;

namespace FormulaTests;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Formula;

/// <summary>
/// Contains unit tests for the Formula GetVariables() method.
/// </summary>
[TestClass]
public sealed class FormulaVariablesTests
{
    [TestMethod]
    public void FormulaGetVariables_SingleVariable_Correct()
    {
        ISet<string> expectedVars = new HashSet<string>();
        expectedVars.Add("A1");
        Assert.IsTrue(new Formula("A1").GetVariables().SetEquals(expectedVars));
    }
    
    [TestMethod]
    public void FormulaGetVariables_SingleVariableReformatted_Correct()
    {
        ISet<string> expectedVars = new HashSet<string>();
        expectedVars.Add("ABXY123");
        Assert.IsTrue(new Formula("abXy123").GetVariables().SetEquals(expectedVars));
    }
    
    [TestMethod]
    public void FormulaGetVariables_MultipleDifferentVariables_Correct()
    {
        ISet<string> expectedVars = new HashSet<string>();
        expectedVars.Add("H82");
        expectedVars.Add("P3");
        expectedVars.Add("AX7");
        Assert.IsTrue(new Formula("(H82+P3)/AX7").GetVariables().SetEquals(expectedVars));
    }
    
    [TestMethod]
    public void FormulaGetVariables_DuplicateVariables_Correct()
    {
        ISet<string> expectedVars = new HashSet<string>();
        expectedVars.Add("H82");
        expectedVars.Add("P3");
        Assert.IsTrue(new Formula("(H82+P3)/H82").GetVariables().SetEquals(expectedVars));
    }
    
    [TestMethod]
    public void FormulaGetVariables_NoVariables_Correct()
    {
        Assert.IsTrue(new Formula("12 + 90 * (10 + 11)").GetVariables().SetEquals([]));
    }
}