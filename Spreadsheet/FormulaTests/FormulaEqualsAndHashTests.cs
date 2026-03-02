// <authors> Josh Verhaaren u1050949 </authors>
// <date> 2/2/2026 </date>

namespace FormulaTests;

using Formula;

/// <summary>
/// Contains tests for Formula .Equals(), .GetHashCode(), ==, and !=.
/// </summary>
[TestClass]
public class FormulaEqualsAndHashTests
{
    // --- Equals ---
    
    [TestMethod]
    public void Equals_Equivalent_True()
    {
        Assert.AreEqual(new Formula("AB7+10"), new Formula("AB7+10"));
    }
    
    [TestMethod]
    public void Equals_EquivalentLowerCase_True()
    {
        Assert.AreEqual(new Formula("8*il9"), new Formula("8*IL9"));
    }
    
    [TestMethod]
    public void Equals_NotEquivalent_False()
    {
        Assert.AreNotEqual(new Formula("S8+90"), new Formula("S8+10"));
    }
    
    [TestMethod]
    public void Equals_NotSameType_False()
    {
        // ReSharper disable once SuspiciousTypeConversion.Global
        Assert.IsFalse(new Formula("10-10").Equals(0.0));
    }
    
    [TestMethod]
    public void Equals_Null_NotEqual()
    {
        Assert.IsFalse(new Formula("AL10/900").Equals(null));
    }
    
    // --- GetHashCode ---
    
    [TestMethod]
    public void GetHashCode_Equivalent_Equal()
    {
        Assert.AreEqual(new Formula("AB7+10").GetHashCode(), new Formula("AB7+10").GetHashCode());
    }
    
    [TestMethod]
    public void GetHashCode_EquivalentLowerCase_Equal()
    {
        Assert.AreEqual(new Formula("8*il9").GetHashCode(), new Formula("8*IL9").GetHashCode());
    }
    
    [TestMethod]
    public void GetHashCode_NotEquivalent_NotEqual()
    {
        Assert.AreNotEqual(new Formula("S8+90").GetHashCode(), new Formula("S8+10").GetHashCode());
    }
    
    // --- == --- 
    
    [TestMethod]
    public void EqualsOperator_Equivalent_True()
    {
        // This HAS to be suppressed for it to accept the test.
        // ReSharper disable once EqualExpressionComparison
        Assert.IsTrue(new Formula("AB7+10") == new Formula("AB7+10"));
    }
    
    [TestMethod]
    public void EqualsOperator_EquivalentLowerCase_True()
    {
        Assert.IsTrue(new Formula("8*il9") == new Formula("8*IL9"));
    }
    
    [TestMethod]
    public void EqualsOperator_NotEquivalent_False()
    {
        Assert.IsFalse(new Formula("S8+90") == new Formula("S8+10"));
    }
    
    // --- != --- 
    
    [TestMethod]
    public void NotEqualsOperator_Equivalent_False()
    {
        // This HAS to be suppressed for it to accept the test.
        // ReSharper disable once EqualExpressionComparison
        Assert.IsFalse(new Formula("AB7+10") != new Formula("AB7+10"));
    }
    
    [TestMethod]
    public void NotEqualsOperator_EquivalentLowerCase_False()
    {
        Assert.IsFalse(new Formula("8*il9") != new Formula("8*IL9"));
    }
    
    [TestMethod]
    public void NotEqualsOperator_NotEquivalent_True()
    {
        Assert.IsTrue(new Formula("S8+90") != new Formula("S8+10"));
    }
}