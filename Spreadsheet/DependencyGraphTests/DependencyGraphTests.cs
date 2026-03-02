// <authors> Josh Verhaaren u1050949 </authors>
// <date> 1/30/2026 </date>

namespace DependencyGraphTests;

using DependencyGraph;

[TestClass]
public sealed class DependencyGraphTests
{
    /// <summary>
    /// Stress test the dependency graph to make sure it runs efficiently and correctly at a large scale.
    /// </summary>
    [TestMethod]
    [Timeout(2000, CooperativeCancellation = true)] // 2 second run time limit
    public void StressTest()
    {
        DependencyGraph dg = new();

        // A bunch of strings to use
        const int size = 200;
        string[] letters = new string[size];
        for (int i = 0; i < size; i++)
        {
            letters[i] = string.Empty + ((char)('a' + i));
        }

        // The correct answers
        HashSet<string>[] dependents = new HashSet<string>[size];
        HashSet<string>[] dependees = new HashSet<string>[size];
        for (int i = 0; i < size; i++)
        {
            dependents[i] = [];
            dependees[i] = [];
        }

        // Add a bunch of dependencies
        for (int i = 0; i < size; i++)
        {
            for (int j = i + 1; j < size; j++)
            {
                dg.AddDependency(letters[i], letters[j]);
                dependents[i].Add(letters[j]);
                dependees[j].Add(letters[i]);
            }
        }

        // Remove a bunch of dependencies
        for (int i = 0; i < size; i++)
        {
            for (int j = i + 4; j < size; j += 4)
            {
                dg.RemoveDependency(letters[i], letters[j]);
                dependents[i].Remove(letters[j]);
                dependees[j].Remove(letters[i]);
            }
        }

        // Add some back
        for (int i = 0; i < size; i++)
        {
            for (int j = i + 1; j < size; j += 2)
            {
                dg.AddDependency(letters[i], letters[j]);
                dependents[i].Add(letters[j]);
                dependees[j].Add(letters[i]);
            }
        }

        // Remove some more
        for (int i = 0; i < size; i += 2)
        {
            for (int j = i + 3; j < size; j += 3)
            {
                dg.RemoveDependency(letters[i], letters[j]);
                dependents[i].Remove(letters[j]);
                dependees[j].Remove(letters[i]);
            }
        }

        // Make sure everything is right
        for (int i = 0; i < size; i++)
        {
            Assert.IsTrue(dependents[i].SetEquals(new HashSet<string>(dg.GetDependents(letters[i]))));
            Assert.IsTrue(dependees[i].SetEquals(new HashSet<string>(dg.GetDependees(letters[i]))));
        }
    }

    // --- AddDependency tests ---
    [TestMethod]
    public void AddDependency_SingleNew_IncreasesSizeByOne()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A1", "B2");
        Assert.AreEqual(1, dg.Size);
    }

    [TestMethod]
    public void AddDependency_MultipleSameDependee_IncreasesSizeCorrectly()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "B3");
        Assert.AreEqual(2, dg.Size);
    }

    [TestMethod]
    public void AddDependency_MultipleSameDependent_IncreasesSizeCorrectly()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "B2");
        Assert.AreEqual(2, dg.Size);
    }

    [TestMethod]
    public void AddDependency_SingleContained_SizeRemains()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "B2");
        Assert.AreEqual(1, dg.Size);
    }

    [TestMethod]
    public void AddDependency_SingleNew_AddsDependee()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("X1", "Y2");
        Assert.IsTrue(new HashSet<string>(["X1"]).SetEquals(dg.GetDependees("Y2")));
    }

    [TestMethod]
    public void AddDependency_SingleNew_AddsDependent()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("X1", "Y2");
        Assert.IsTrue(new HashSet<string>(["Y2"]).SetEquals(dg.GetDependents("X1")));
    }

    [TestMethod]
    public void AddDependency_SingleContained_DependentNotAdded()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "B2");
        Assert.HasCount(1, dg.GetDependents("A1"));
    }

    [TestMethod]
    public void AddDependency_SingleContained_DependeeNotAdded()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "B2");
        Assert.HasCount(1, dg.GetDependees("B2"));
    }

    [TestMethod]
    public void AddDependency_MultipleSameDependee_AddsDependents()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A1", "B2");
        dg.AddDependency("A1", "B3");
        dg.AddDependency("A1", "X7");
        Assert.IsTrue(new HashSet<string>(["B2", "B3", "X7"]).SetEquals(dg.GetDependents("A1")));
    }

    [TestMethod]
    public void AddDependency_MultipleSameDependent_AddsDependees()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "B2");
        dg.AddDependency("Z4", "B2");
        Assert.IsTrue(new HashSet<string>(["A1", "A2", "Z4"]).SetEquals(dg.GetDependees("B2")));
    }

    // --- RemoveDependency tests ---

    [TestMethod]
    public void RemoveDependency_SingleContained_DecreasesSize()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("A2", "B2");
        Assert.AreEqual(1, dg.Size);
    }

    [TestMethod]
    public void RemoveDependency_SingleNotContained_SizeRemains()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("Z1", "X8");
        Assert.AreEqual(2, dg.Size);
    }

    [TestMethod]
    public void RemoveDependency_DependentOnlyNotContained_SizeRemains()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("A2", "X8");
        Assert.AreEqual(2, dg.Size);
    }

    [TestMethod]
    public void RemoveDependency_DependeeOnlyNotContained_SizeRemains()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("B3", "L10");
        Assert.AreEqual(2, dg.Size);
    }

    [TestMethod]
    public void RemoveDependency_ReversedConnectionNotContained_SizeRemains()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("B2", "A2");
        Assert.AreEqual(2, dg.Size);
    }

    [TestMethod]
    public void RemoveDependency_SingleContained_DependeeRemoved()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("A2", "B2");
        Assert.IsTrue(new HashSet<string>([]).SetEquals(dg.GetDependees("B2")));
    }

    [TestMethod]
    public void RemoveDependency_DependeeOnlyNotContained_DependeeNotRemoved()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("B3", "L10");
        Assert.IsTrue(new HashSet<string>(["A1"]).SetEquals(dg.GetDependees("L10")));
    }

    [TestMethod]
    public void RemoveDependency_ReversedConnectionNotContained_DependeeNotRemoved()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("B2", "A2");
        Assert.IsTrue(new HashSet<string>(["A2"]).SetEquals(dg.GetDependees("B2")));
    }

    [TestMethod]
    public void RemoveDependency_SingleContained_DependentRemoved()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("A2", "B2");
        Assert.IsTrue(new HashSet<string>([]).SetEquals(dg.GetDependents("A2")));
    }

    [TestMethod]
    public void RemoveDependency_DependentOnlyNotContained_DependentNotRemoved()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("A2", "X8");
        Assert.IsTrue(new HashSet<string>(["B2"]).SetEquals(dg.GetDependents("A2")));
    }

    [TestMethod]
    public void RemoveDependency_ReversedConnectionNotContained_DependentNotRemoved()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A1", "L10");

        dg.RemoveDependency("B2", "A2");
        Assert.IsTrue(new HashSet<string>(["B2"]).SetEquals(dg.GetDependents("A2")));
    }

    // --- ReplaceDependents tests ---

    [TestMethod]
    public void ReplaceDependents_Multiple_SizeCorrect()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A2", "L10");

        dg.ReplaceDependents("A2", ["A3", "L9", "M7"]);
        Assert.AreEqual(3, dg.Size);
    }

    [TestMethod]
    public void ReplaceDependents_EmptySet_SizeCorrect()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A2", "L10");

        dg.ReplaceDependents("A2", []);
        Assert.AreEqual(0, dg.Size);
    }

    [TestMethod]
    public void ReplaceDependents_Multiple_ReplacesDependents()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A2", "L10");

        dg.ReplaceDependents("A2", ["A3", "L9", "M7"]);
        Assert.IsTrue(new HashSet<string>(["A3", "L9", "M7"]).SetEquals(dg.GetDependents("A2")));
    }

    [TestMethod]
    public void ReplaceDependents_EmptySet_RemovesDependents()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.AddDependency("A2", "L10");

        dg.ReplaceDependents("A2", []);
        Assert.IsTrue(new HashSet<string>([]).SetEquals(dg.GetDependents("A2")));
    }

    [TestMethod]
    public void ReplaceDependents_OnEmpty_AddsDependee()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.ReplaceDependents("K1", ["R4"]);
        Assert.IsTrue(new HashSet<string>(["K1"]).SetEquals(dg.GetDependees("R4")));
    }

    // --- ReplaceDependees tests ---

    [TestMethod]
    public void ReplaceDependees_Multiple_SizeCorrect()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("B2", "A2");
        dg.AddDependency("L10", "A2");

        dg.ReplaceDependees("A2", ["A3", "L9", "M7"]);
        Assert.AreEqual(3, dg.Size);
    }

    [TestMethod]
    public void ReplaceDependees_EmptySet_SizeCorrect()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("B2", "A2");
        dg.AddDependency("L10", "A2");

        dg.ReplaceDependees("A2", []);
        Assert.AreEqual(0, dg.Size);
    }

    [TestMethod]
    public void ReplaceDependees_Multiple_ReplacesDependees()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("B2", "A2");
        dg.AddDependency("L10", "A2");

        dg.ReplaceDependees("A2", ["A3", "L9", "M7"]);
        Assert.IsTrue(new HashSet<string>(["A3", "L9", "M7"]).SetEquals(dg.GetDependees("A2")));
    }

    [TestMethod]
    public void ReplaceDependees_EmptySet_RemovesDependees()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("B2", "A2");
        dg.AddDependency("L10", "A2");

        dg.ReplaceDependees("A2", []);
        Assert.IsTrue(new HashSet<string>([]).SetEquals(dg.GetDependents("A2")));
    }

    [TestMethod]
    public void ReplaceDependees_OnEmpty_AddsDependent()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.ReplaceDependees("K1", ["R4"]);
        Assert.IsTrue(new HashSet<string>(["K1"]).SetEquals(dg.GetDependents("R4")));
    }

    // --- GetDependees tests --- Mostly tested above

    [TestMethod]
    public void GetDependees_EmptyGraph_ReturnsEmpty()
    {
        Assert.IsTrue(new HashSet<string>([]).SetEquals(new DependencyGraph().GetDependents("R4")));
    }

    // --- GetDependents tests --- Mostly tested above

    [TestMethod]
    public void GetDependents_EmptyGraph_ReturnsEmpty()
    {
        Assert.IsTrue(new HashSet<string>([]).SetEquals(new DependencyGraph().GetDependees("X4")));
    }

    // --- HasDependees tests ---

    [TestMethod]
    public void HasDependees_EmptyGraph_False()
    {
        Assert.IsFalse(new DependencyGraph().HasDependees("X4"));
    }

    [TestMethod]
    public void HasDependees_AfterAdd_True()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("B2", "A2");
        Assert.IsTrue(dg.HasDependees("A2"));
    }

    [TestMethod]
    public void HasDependees_RemoveAll_False()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("B2", "A2");
        dg.RemoveDependency("B2", "A2");
        Assert.IsFalse(dg.HasDependees("A2"));
    }

    [TestMethod]
    public void HasDependees_CheckReverse_False()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("B2", "A2");
        Assert.IsFalse(dg.HasDependees("B2"));
    }

    // --- HasDependents tests ---

    [TestMethod]
    public void HasDependents_EmptyGraph_False()
    {
        Assert.IsFalse(new DependencyGraph().HasDependents("X4"));
    }

    [TestMethod]
    public void HasDependents_AfterAdd_True()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        Assert.IsTrue(dg.HasDependents("A2"));
    }

    [TestMethod]
    public void HasDependents_RemoveAll_False()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        dg.RemoveDependency("A2", "B2");
        Assert.IsFalse(dg.HasDependents("A2"));
    }

    [TestMethod]
    public void HasDependents_CheckReverse_False()
    {
        DependencyGraph dg = new DependencyGraph();
        dg.AddDependency("A2", "B2");
        Assert.IsFalse(dg.HasDependents("B2"));
    }

    // --- Size tests --- Mostly tested above

    [TestMethod]
    public void Size_EmptyGraph_Zero()
    {
        Assert.AreEqual(0, new DependencyGraph().Size);
    }
}