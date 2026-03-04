namespace SpreadsheetTests;
// Written by Roanan Hammons, January 2026
// <authors> Roanan Hammons u1563524 </authors>
// <date> 2/26/2026 </date>
using Spreadsheets;
using Formula;

[TestClass]
public sealed class RoananSpreadsheetTests
{
    /* -------------------------
     * Construction
     * -------------------------
     */

    [TestMethod]
    public void Spreadsheet_EmptySpreadsheet_IsEmpty()
    {
        Spreadsheet ss = new();
        Assert.IsEmpty(ss.GetNamesOfAllNonemptyCells());
    }

    /* -------------------------
     * Name Validation
     * -------------------------
     */

    [TestMethod]
    public void SetCell_InvalidName_Throws()
    {
        Spreadsheet ss = new();
        Assert.Throws<InvalidNameException>(() => ss.SetContentsOfCell("A_1", "5"));
    }

    [TestMethod]
    public void SetCell_ValidLowercaseName_Normalized()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("a1", "5");

        Assert.AreEqual(5.0, ss.GetCellContents("A1"));
        Assert.AreEqual(5.0, ss.GetCellContents("a1"));
    }

    [TestMethod]
    public void GetCellContents_InvalidName_Throws()
    {
        Spreadsheet ss = new();
        Assert.Throws<InvalidNameException>(() => ss.GetCellContents("1A"));
    }

    /* -------------------------
     * Numbers
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_SetNumber_Equals()
    {
        Spreadsheet ss = new();
        ss.SetContentsOfCell("A1", "2.5");

        Assert.AreEqual(2.5, ss.GetCellContents("A1"));
    }

    [TestMethod]
    public void SetContentsOfCell_OverwriteNumber_Equals()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "2");
        ss.SetContentsOfCell("A1", "5");

        Assert.AreEqual(5.0, ss.GetCellContents("A1"));
    }

    /* -------------------------
     * Strings
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_SetString_Equals()
    {
        Spreadsheet ss = new();
        ss.SetContentsOfCell("A1", "hello");

        Assert.AreEqual("hello", ss.GetCellContents("A1"));
    }

    [TestMethod]
    public void SetContentsOfCell_EmptyString_IsEmpty()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "test");
        ss.SetContentsOfCell("A1", "");

        Assert.IsEmpty(ss.GetNamesOfAllNonemptyCells());
    }

    /* -------------------------
     * Formulas
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_SetFormula_Equals()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("B1", "=A1+2");

        Assert.IsInstanceOfType(ss.GetCellContents("B1"), typeof(Formula));
    }

    [TestMethod]
    public void SetContentsOfCell_NormalizesVariable_Contains()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("a1", "3");
        ss.SetContentsOfCell("b1", "=a1+1");

        Formula f = (Formula)ss.GetCellContents("B1");

        Assert.Contains("A1", f.GetVariables());
    }
    
    [TestMethod]
    public void Formula_WithUndefinedVariable_ReturnsFormulaError()
    {
        Spreadsheet s = new Spreadsheet();

        s.SetContentsOfCell("A1", "=B1");

        Assert.IsInstanceOfType(s["A1"], typeof(FormulaError));
    }

    /* -------------------------
     * Dependencies
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_SimpleDependency_InOrder()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");
        ss.SetContentsOfCell("B1", "=A1");

        IList<string> list = ss.SetContentsOfCell("A1", "5");

        Assert.AreEqual("A1", list[0]);
        Assert.AreEqual("B1", list[1]);
    }

    [TestMethod]
    public void SetContentsOfCell_MultipleDependents_InOrder()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");
        ss.SetContentsOfCell("B1", "=A1");
        ss.SetContentsOfCell("C1", "=A1");
        ss.SetContentsOfCell("D1", "=B1+C1");

        IList<string> list = ss.SetContentsOfCell("A1", "5");

        CollectionAssert.AreEquivalent(
            new List<string> { "A1", "B1", "C1", "D1" },
            list.ToList());

        Assert.AreEqual("A1", list[0]);
        Assert.AreEqual("D1", list[^1]);
    }

    /* -------------------------
     * Changing Dependencies
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_RemovesOldDependency_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");
        ss.SetContentsOfCell("B1", "=A1");

        ss.SetContentsOfCell("B1", "5");

        IList<string> list = ss.SetContentsOfCell("A1", "3");

        Assert.HasCount(1, list);
        Assert.AreEqual("A1", list[0]);
    }

    [TestMethod]
    public void SetContentsOfCell_DependencyChain_Valid()
    {
        Spreadsheet s = new Spreadsheet();

        s.SetContentsOfCell("A1", "0");
        s.SetContentsOfCell("B1", "=A1*5");
        s.SetContentsOfCell("C1", "=B1*5");


        Assert.AreEqual(0.0, s.GetCellValue("B1"));
        Assert.AreEqual(0.0, s.GetCellValue("C1"));

        s.SetContentsOfCell("A1", "5");

        Assert.AreEqual(25.0, s.GetCellValue("B1"));
        Assert.AreEqual(125.0, s.GetCellValue("C1"));
    }

    [TestMethod]
    public void SetContentsOfCell_SetDependentToString_FormulaError()
    {
        Spreadsheet s = new Spreadsheet();

        s.SetContentsOfCell("A1", "5");
        s.SetContentsOfCell("B1", "=A1");
        s.SetContentsOfCell("C1", "=B1");

        s.SetContentsOfCell("A1", "hello");

        Assert.IsInstanceOfType(s["B1"], typeof(FormulaError));
        Assert.IsInstanceOfType(s["C1"], typeof(FormulaError));
    }


    /* -------------------------
     * Circular Dependencies
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_DirectCircularDependency_Throws()
    {
        Spreadsheet ss = new();
        Assert.Throws<CircularException>(() => ss.SetContentsOfCell("A1", "=A1"));
    }

    [TestMethod]
    public void SetContentsOfCell_IndirectCircularDependency_Throws()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "=B1");
        ss.SetContentsOfCell("B1", "=C1");

        Assert.Throws<CircularException>(() =>
            ss.SetContentsOfCell("C1", "=A1"));
    }

    [TestMethod]
    public void SetContentsOfCell_CircularDependency_Unchanged()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");
        ss.SetContentsOfCell("B1", "=A1");

        try
        {
            ss.SetContentsOfCell("A1", "=B1");
        }
        catch (CircularException)
        {
        }

        Assert.AreEqual(1.0, ss.GetCellContents("A1"));
        Assert.IsInstanceOfType(ss.GetCellContents("B1"), typeof(Formula));
    }

    /* -------------------------
     * Nonempty Cells
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_GetNamesOfAllNonemptyCells_Equals()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");
        ss.SetContentsOfCell("B1", "hi");
        ss.SetContentsOfCell("C1", "=A1");

        var names = ss.GetNamesOfAllNonemptyCells().ToList();

        CollectionAssert.AreEquivalent(new List<string> { "A1", "B1", "C1" }, names);
    }

    /* -------------------------
     * Indexer Test
     * -------------------------
     */

    [TestMethod]
    public void Indexer_EmptyCell_ReturnsEmptyString_Equals()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.AreEqual("", s["A1"]);
    }

    [TestMethod]
    public void Indexer_ReturnsDoubleValue_Equals()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "5");

        Assert.AreEqual(5.0, s["A1"]);
    }

    [TestMethod]
    public void Indexer_ReturnsFormulaValue_Equals()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "5");
        s.SetContentsOfCell("B1", "=A1*2");

        Assert.AreEqual(10.0, s["B1"]);
    }

    /* -------------------------
     * Saving Tests
     * -------------------------
     */

    [TestMethod]
    public void Save_Loading_Valid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");
        ss.SetContentsOfCell("B1", "hi");
        ss.SetContentsOfCell("C1", "=A1+4");

        string filename = "test_save.json";
        ss.Save(filename);

        Spreadsheet loaded = new Spreadsheet(filename);

        Assert.AreEqual(1.0, loaded.GetCellContents("A1"));
        Assert.AreEqual("hi", loaded.GetCellContents("B1"));
        Assert.AreEqual(new Formula("A1+4"),loaded.GetCellContents("C1"));


        Assert.AreEqual(1.0, loaded.GetCellValue("A1"));
        Assert.AreEqual("hi", loaded.GetCellValue("B1"));
        Assert.AreEqual(5.0, loaded.GetCellValue("C1"));

        // Cleanup test file
        if (File.Exists(filename))
        {
            File.Delete(filename);
        }
    }

    [TestMethod]
    public void Save_SavingInvalidLocation_Invalid()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");
        ss.SetContentsOfCell("B1", "hi");
        ss.SetContentsOfCell("C1", "=A1+4");

        string filename = "/some/nonsense/path.txt";
        Assert.Throws<SpreadsheetReadWriteException>(() => ss.Save(filename));
        
        // Cleanup test file
        if (File.Exists(filename))
        {
            File.Delete(filename);
        }
    }
    
    [TestMethod]
    public void Changed_AfterSet_IsTrue()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.IsFalse(s.Changed);

        s.SetContentsOfCell("A1", "5");

        Assert.IsTrue(s.Changed);
    }
    
    [TestMethod]
    public void Changed_AfterSave_IsFalse()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "5");

        string filename = "changed_test.json";
        s.Save(filename);

        Assert.IsFalse(s.Changed);

        if (File.Exists(filename))
            File.Delete(filename);
    }
    
    [TestMethod]
    public void Load_Changed_IsFalse()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "5");

        string filename = "load_changed.json";
        s.Save(filename);

        Spreadsheet loaded = new Spreadsheet(filename);

        Assert.IsFalse(loaded.Changed);

        if (File.Exists(filename))
            File.Delete(filename);
    }
    
    [TestMethod]
    public void Save_Loading_Invalid()
    {
        string filename = "/some/nonsense/path.txt";
        Assert.Throws<SpreadsheetReadWriteException>(() =>  new Spreadsheet(filename));
    }
    
    [TestMethod]
    public void Save_Load_EmptySpreadsheet()
    {
        Spreadsheet s = new Spreadsheet();
        string filename = "empty.json";

        s.Save(filename);

        Spreadsheet loaded = new Spreadsheet(filename);

        Assert.IsFalse(loaded.GetNamesOfAllNonemptyCells().Any());

        if (File.Exists(filename))
            File.Delete(filename);
    }

    /* -------------------------
     * Stress Test
     * -------------------------
     */

    [TestMethod]
    public void SetContentsOfCell_LongDependencyChain_InOrder()
    {
        Spreadsheet ss = new();

        ss.SetContentsOfCell("A1", "1");

        for (int i = 2; i <= 50; i++)
        {
            ss.SetContentsOfCell($"A{i}", $"=A{i - 1}");
        }

        IList<string> list = ss.SetContentsOfCell("A1", "10");

        Assert.HasCount(50, list);
        Assert.AreEqual("A1", list[0]);
        Assert.AreEqual("A50", list[^1]);
    }
    
    [TestMethod]
    public void Save_Load_StressTest_LargeDependencyChain()
    {
        Spreadsheet s = new Spreadsheet();

        // Base numeric cells
        for (int i = 1; i <= 20; i++)
        {
            s.SetContentsOfCell($"A{i}", i.ToString());
        }

        // Chain formulas: B1 = A1*2, B2 = A2*2, etc.
        for (int i = 1; i <= 20; i++)
        {
            s.SetContentsOfCell($"B{i}", $"=A{i}*2");
        }

        // Second-level chain: C1 = B1+1, etc.
        for (int i = 1; i <= 20; i++)
        {
            s.SetContentsOfCell($"C{i}", $"=B{i}+1");
        }

        // Add some strings to ensure mixed types survive
        s.SetContentsOfCell("D1", "hello");
        s.SetContentsOfCell("D2", "world");

        string filename = "stress_test.json";
        s.Save(filename);

        // Load into new spreadsheet
        Spreadsheet loaded = new Spreadsheet(filename);

        // Verify numeric propagation
        for (double i = 1.0; i <= 20; i++)
        {
            Assert.AreEqual(i, loaded.GetCellValue($"A{i}"));
            Assert.AreEqual(i * 2, loaded.GetCellValue($"B{i}"));
            Assert.AreEqual(i * 2 + 1, loaded.GetCellValue($"C{i}"));
        }

        // Verify string survival
        Assert.AreEqual("hello", loaded.GetCellValue("D1"));
        Assert.AreEqual("world", loaded.GetCellValue("D2"));

        // Now mutate after load to ensure dependencies still work
        loaded.SetContentsOfCell("A10", "100");

        Assert.AreEqual(200.0, loaded.GetCellValue("B10"));
        Assert.AreEqual(201.0, loaded.GetCellValue("C10"));

        if (File.Exists(filename))
            File.Delete(filename);
    }
}