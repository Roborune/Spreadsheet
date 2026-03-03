// <authors> Josh Verhaaren u1050949 </authors>
// <date> 2/24/2026 </date>

namespace SpreadsheetTests;

using Spreadsheets;
using Formula;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains tests for the Spreadsheet class. This includes:
/// <list type="bullet">
/// <item> Getting cell contents. </item>
/// <item> Setting cell contents. </item>
/// <item> Getting all cells with contents. </item>
/// <item> Possible errors from setting/getting cell contents. </item>
/// </list>
/// </summary>
[TestClass]
public sealed class SpreadsheetTests
{
    // --- GetCellValue ---
    [TestMethod]
    public void GetCellValue_EmptyCell_ReturnsEmpty()
    {
        Assert.AreEqual("", new Spreadsheet().GetCellValue("A1"));
    }

    [TestMethod]
    public void GetCellValue_Double_ReturnsValue()
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        spreadsheet.SetContentsOfCell("A1", "1.02");
        Assert.AreEqual(1.02, spreadsheet.GetCellValue("A1"));
    }
    
    [TestMethod]
    public void GetCellValue_String_ReturnsString()
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        spreadsheet.SetContentsOfCell("B9", "Hello World");
        Assert.AreEqual("Hello World", spreadsheet.GetCellValue("B9"));
    }
    
    [TestMethod]
    public void GetCellValue_SimpleFormulaValidReferences_CalculatesCorrect()
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        spreadsheet.SetContentsOfCell("B2", "10");
        spreadsheet.SetContentsOfCell("A1", "=B2+C7");
        spreadsheet.SetContentsOfCell("C7", "3");
        Assert.AreEqual(13.0, spreadsheet.GetCellValue("A1"));
    }
    
    [TestMethod]
    public void GetCellValue_SimpleFormulaInvalidReferences_ReturnsFormulaError()
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        spreadsheet.SetContentsOfCell("B2", "Str");
        spreadsheet.SetContentsOfCell("A1", "=B2+C7");
        spreadsheet.SetContentsOfCell("C7", "3");
        Assert.IsTrue(spreadsheet.GetCellValue("A1") is FormulaError);
    }

    // --- Indexer ---
    // For PS6, values are not yet set. So, we can only test for defaults
    [TestMethod]
    public void Indexer_EmptyCell_ReturnsEmpty()
    {
        Assert.AreEqual("", new Spreadsheet()["A1"]);
    }

    // --- Constructor (load from file) ---
    [TestMethod]
    public void Constructor_LoadSimpleSpreadsheet_ContentsCorrect()
    {
        string filePath = "L1.txt";

        // Expected
        Dictionary<string, object> expectedCellContents = [];
        expectedCellContents.Add("A1", new Formula("B2+90"));
        expectedCellContents.Add("B2", 10.0);
        expectedCellContents.Add("C4", "Hello");

        // Create file
        Dictionary<string, string> cells = [];
        cells.Add("A1", "=B2+90");
        cells.Add("B2", "10");
        cells.Add("C4", "Hello");
        File.WriteAllText(filePath, CreateSpreadsheetJson(cells));

        // Load from file
        Spreadsheet s = new Spreadsheet(filePath);
        Assert.HasCount(expectedCellContents.Count, s.GetNamesOfAllNonemptyCells());
        foreach (KeyValuePair<string, object> cell in expectedCellContents)
        {
            Assert.AreEqual(cell.Value, s.GetCellContents(cell.Key));
        }

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadSimpleSpreadsheet_MarkedUnchanged()
    {
        string filePath = "L2.txt";

        // Create file
        Dictionary<string, string> cells = [];
        cells.Add("A1", "=B2+90");
        cells.Add("B2", "10");
        cells.Add("C4", "Hello");
        File.WriteAllText(filePath, CreateSpreadsheetJson(cells));

        // Load from file
        Spreadsheet s = new Spreadsheet(filePath);
        Assert.IsFalse(s.Changed);

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadNullJSONFile_ThrowsException()
    {
        string filePath = "LNull.txt";

        // Create file
        File.WriteAllText(filePath, "null");

        Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet(filePath));

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadEmptyFile_ThrowsException()
    {
        string filePath = "L3.txt";

        // Create file
        File.WriteAllText(filePath, "");

        Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet(filePath));

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadIncorrectJSON_ThrowsException()
    {
        string filePath = "L4.txt";

        // Create file
        File.WriteAllText(filePath, "{A1:{\"StringValue\":\"=70\"}}");

        Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet(filePath));

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadInvalidCellData_ThrowsException()
    {
        string filePath = "L5.txt";

        // Create file
        Dictionary<string, string> cells = [];
        cells.Add("A1", "=B2+90");
        cells.Add("B2", "=10B1"); // Invalid formula
        cells.Add("C4", "Hello");
        File.WriteAllText(filePath, CreateSpreadsheetJson(cells));

        Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet(filePath));

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadInvalidPath_ThrowsException()
    {
        Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet("/missing/invalid/LInvalid.txt"));
    }

    [TestMethod]
    public void Constructor_LoadEmptySpreadsheet_ContentsCorrect()
    {
        string filePath = "L6.txt";

        // Create file
        File.WriteAllText(filePath, "{\"Cells\":{}}");

        // Load from file
        Spreadsheet s = new Spreadsheet(filePath);
        Assert.HasCount(0, s.GetNamesOfAllNonemptyCells());

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadSpreadsheetCircularDependencies_ThrowsException()
    {
        string filePath = "L7.txt";

        // Create file
        Dictionary<string, string> cells = [];
        cells.Add("A1", "=B2+90");
        cells.Add("B2", "=C4+10");
        cells.Add("C4", "=A1");
        File.WriteAllText(filePath, CreateSpreadsheetJson(cells));

        // Load from file
        Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet(filePath));

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Constructor_LoadSpreadsheetInvalidVariable_ThrowsException()
    {
        string filePath = "L8.txt";

        // Create file
        Dictionary<string, string> cells = [];
        cells.Add("A1", "=B2+90");
        cells.Add("B2", "Hello");
        cells.Add("BadVar", "123");
        File.WriteAllText(filePath, CreateSpreadsheetJson(cells));

        // Load from file
        Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet(filePath));

        // Cleanup
        File.Delete(filePath);
    }

    // --- Save ---
    [TestMethod]
    public void Save_SimpleSpreadsheet_JSONCorrect()
    {
        string filePath = "S1.txt";

        // Expected
        Dictionary<string, string> expectedCells = [];
        expectedCells.Add("A1", "=B2+90");
        expectedCells.Add("B2", "10");
        expectedCells.Add("C4", "Hello");
        string expectedJson = CreateSpreadsheetJson(expectedCells);

        // Actual
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=B2+90");
        s.SetContentsOfCell("B2", "10");
        s.SetContentsOfCell("C4", "Hello");
        s.Save(filePath);

        AssertFileJsonEquals(expectedJson, filePath);

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Save_EmptySpreadsheet_JSONCorrect()
    {
        string filePath = "S2.txt";

        Spreadsheet s = new Spreadsheet();
        s.Save(filePath);
        AssertFileJsonEquals("{\"Cells\":{}}", filePath);

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Save_SimpleSpreadsheet_MarksUnchanged()
    {
        string filePath = "S3.txt";

        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=B2+90");
        s.SetContentsOfCell("B2", "10");
        s.SetContentsOfCell("C4", "Hello");
        s.Save(filePath);
        Assert.IsFalse(s.Changed);

        // Cleanup
        File.Delete(filePath);
    }

    [TestMethod]
    public void Save_IncorrectPath_ThrowsException()
    {
        // Actual
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=B2+90");
        s.SetContentsOfCell("B2", "10");
        s.SetContentsOfCell("C4", "Hello");

        Assert.Throws<SpreadsheetReadWriteException>(() => s.Save("/missing/invalid/SInvalid.txt"));
    }

    // --- GetCellContents ---

    [TestMethod]
    public void GetCellContents_CellDoesNotExist_Empty()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.AreEqual("", s.GetCellContents("A1"));
    }

    [TestMethod]
    public void GetCellContents_LowercaseVariable_Correct()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("B2", "10.0");
        Assert.AreEqual(10.0, s.GetCellContents("b2"));
    }

    // --- SetContentsOfCell --- (also many GetCellContents tests)

    [TestMethod]
    public void SetContentsOfCell_LowercaseVariable_Correct()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("b2", "10.0");
        s.SetContentsOfCell("c3", "=B2 + 20");
        s.SetContentsOfCell("d5", "words");
        Assert.AreEqual(10.0, s.GetCellContents("B2"));
        Assert.AreEqual(new Formula("B2 + 20"), s.GetCellContents("C3"));
        Assert.AreEqual("words", s.GetCellContents("D5"));
    }

    [TestMethod]
    public void SetContentsOfCell_String_GetCellContentsCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8");
        Assert.AreEqual(new Formula("10 + I8"), s.GetCellContents("U7"));
    }

    [TestMethod]
    public void SetContentsOfCell_Double_GetCellContentsCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("Y9", "19.71");
        Assert.AreEqual(19.71, s.GetCellContents("Y9"));
    }

    [TestMethod]
    public void SetContentsOfCell_Formula_GetCellContentsCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("Y9", "19.71");
        Assert.AreEqual(19.71, s.GetCellContents("Y9"));
    }

    [TestMethod]
    public void SetContentsOfCell_String_DependencyListCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8 + AX7");
        s.SetContentsOfCell("I8", "=AX7 + U8");
        s.SetContentsOfCell("U8", "=AX7");

        string[] expected = ["AX7", "U8", "I8", "U7"];
        Assert.IsTrue(expected.SequenceEqual(s.SetContentsOfCell("AX7", "test")));
    }

    [TestMethod]
    public void SetContentsOfCell_StringAfterReassignments_DependencyListCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8 + AX7");
        s.SetContentsOfCell("I8", "=AX7 + U8");
        s.SetContentsOfCell("U8", "=AX7");

        // Reassignments
        s.SetContentsOfCell("U7", "No more dependees");
        s.SetContentsOfCell("B52", "=U8");

        // There can be two valid possibilities
        string[] expectedPossibility1 = ["AX7", "U8", "I8", "B52"];
        string[] expectedPossibility2 = ["AX7", "U8", "B52", "I8"];

        Assert.IsTrue(expectedPossibility1.SequenceEqual(s.SetContentsOfCell("AX7", "test")) ||
                      expectedPossibility2.SequenceEqual(s.SetContentsOfCell("AX7", "test")));
    }

    [TestMethod]
    public void SetContentsOfCell_EmptyString_DependencyListCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8 + AX7");
        s.SetContentsOfCell("I8", "=AX7 + U8");
        s.SetContentsOfCell("U8", "=AX7");

        string[] expected = ["AX7", "U8", "I8", "U7"];
        Assert.IsTrue(expected.SequenceEqual(s.SetContentsOfCell("AX7", "")));
    }

    [TestMethod]
    public void SetContentsOfCell_Double_DependencyListCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8 + AX7");
        s.SetContentsOfCell("I8", "=AX7 + U8");
        s.SetContentsOfCell("U8", "=AX7");

        string[] expected = ["AX7", "U8", "I8", "U7"];
        Assert.IsTrue(expected.SequenceEqual(s.SetContentsOfCell("AX7", "9.0")));
    }

    [TestMethod]
    public void SetContentsOfCell_DoubleAfterReassignments_DependencyListCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8 + AX7");
        s.SetContentsOfCell("I8", "=AX7 + U8");
        s.SetContentsOfCell("U8", "=AX7");

        // Reassignments
        s.SetContentsOfCell("U7", "8.0");
        s.SetContentsOfCell("B52", "=U8");

        // There can be two valid possibilities
        string[] expectedPossibility1 = ["AX7", "U8", "I8", "B52"];
        string[] expectedPossibility2 = ["AX7", "U8", "B52", "I8"];

        Assert.IsTrue(expectedPossibility1.SequenceEqual(s.SetContentsOfCell("AX7", "10.0")) ||
                      expectedPossibility2.SequenceEqual(s.SetContentsOfCell("AX7", "10.0")));
    }

    [TestMethod]
    public void SetContentsOfCell_Formula_DependencyListCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8 + AX7");
        s.SetContentsOfCell("I8", "=AX7 + U8");
        s.SetContentsOfCell("U8", "=AX7");

        string[] expected = ["AX7", "U8", "I8", "U7"];
        Assert.IsTrue(expected.SequenceEqual(s.SetContentsOfCell("AX7", "=Y1 * 9")));
    }

    [TestMethod]
    public void SetContentsOfCell_FormulaAfterReassignments_DependencyListCorrect()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("U7", "=10 + I8 + AX7");
        s.SetContentsOfCell("I8", "=AX7 + U8");
        s.SetContentsOfCell("U8", "=AX7");

        // Reassignments
        s.SetContentsOfCell("U7", "=H78 * 9");
        s.SetContentsOfCell("B52", "=U8");

        // There can be two valid possibilities
        string[] expectedPossibility1 = ["AX7", "U8", "I8", "B52"];
        string[] expectedPossibility2 = ["AX7", "U8", "B52", "I8"];
        IList<string> update = s.SetContentsOfCell("AX7", "=90 + O9");

        Assert.IsTrue(expectedPossibility1.SequenceEqual(update) ||
                      expectedPossibility2.SequenceEqual(update));
    }

    // --- SetContentsOfCell Errors ---

    [TestMethod]
    public void SetContentsOfCell_CircularReferences_CircularExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=A2");
        s.SetContentsOfCell("A2", "=A3");
        Assert.Throws<CircularException>(() => s.SetContentsOfCell("A3", "=A1"));
    }

    [TestMethod]
    public void SetContentsOfCell_CircularReferences_NotMarkedChanged()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<CircularException>(() => s.SetContentsOfCell("A1", "=A1"));
        Assert.IsFalse(s.Changed);
    }

    [TestMethod]
    public void SetContentsOfCell_SelfReference_CircularExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=A2");
        s.SetContentsOfCell("A2", "=A3");
        Assert.Throws<CircularException>(() => s.SetContentsOfCell("A3", "=10 + A3"));
    }

    [TestMethod]
    public void SetContentsOfCell_CircularReferences_GraphPreserved()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=A2");
        s.SetContentsOfCell("A2", "=A3");
        Assert.Throws<CircularException>(() => s.SetContentsOfCell("A3", "=A1"));
        Assert.DoesNotContain("A3", s.GetNamesOfAllNonemptyCells());
    }

    // --- InvalidNameException Tests ---

    [TestMethod]
    public void SetContentsOfCell_ImproperNameContainsValidName_InvalidNameExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("I0I", "0"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("I0I", "=A1"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("I0I", ""));
    }

    [TestMethod]
    public void SetContentsOfCell_OnlyLetters_InvalidNameExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("AA", "0"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("AA", "=A1"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("AA", ""));
    }

    [TestMethod]
    public void SetContentsOfCell_OnlyNumbers_InvalidNameExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("123", "0"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("123", "=A1"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("123", ""));
    }

    [TestMethod]
    public void SetContentsOfCell_ImproperName_NotMarkedChanged()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("I0I", "0"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("123", "=A1"));
        Assert.Throws<InvalidNameException>(() => s.SetContentsOfCell("A*", "Hello"));
        Assert.IsFalse(s.Changed);
    }

    [TestMethod]
    public void GetCellContents_ImproperNameContainsValidName_InvalidNameExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => s.GetCellContents("I0I"));
    }

    [TestMethod]
    public void GetCellContents_OnlyLetters_InvalidNameExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => s.GetCellContents("AA"));
    }

    [TestMethod]
    public void GetCellContents_OnlyNumbers_InvalidNameExceptionThrown()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => s.GetCellContents("123"));
    }

    // --- GetNamesOfAllNonemptyCells ---

    [TestMethod]
    public void GetNamesOfAllNonemptyCells_EmptySpreadsheet_ReturnsEmpty()
    {
        Spreadsheet s = new Spreadsheet();
        Assert.IsTrue(s.GetNamesOfAllNonemptyCells().SetEquals([]));
    }

    [TestMethod]
    public void GetNamesOfAllNonemptyCells_AfterSetContents_Correct()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=A2");
        s.SetContentsOfCell("X7", "10.0");
        s.SetContentsOfCell("B6", "Hello");

        HashSet<string> expected = ["A1", "X7", "B6"];
        Assert.IsTrue(expected.SetEquals(s.GetNamesOfAllNonemptyCells()));
    }

    [TestMethod]
    public void GetNamesOfAllNonemptyCells_AfterSetContentsEmpty_Correct()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=A2");
        s.SetContentsOfCell("A2", "=A7");
        s.SetContentsOfCell("X7", "10.0");
        s.SetContentsOfCell("Q9", "100.0");
        s.SetContentsOfCell("B6", "Hello");
        s.SetContentsOfCell("B7", "World");

        s.SetContentsOfCell("A1", "");
        s.SetContentsOfCell("Q9", "");
        s.SetContentsOfCell("B6", "");

        HashSet<string> expected = ["A2", "X7", "B7"];
        Assert.IsTrue(expected.SetEquals(s.GetNamesOfAllNonemptyCells()));
    }

    [TestMethod]
    public void GetNamesOfAllNonemptyCells_AfterSetContentsDifferentType_Correct()
    {
        Spreadsheet s = new Spreadsheet();
        s.SetContentsOfCell("A1", "=A2");
        s.SetContentsOfCell("A2", "=A7");
        s.SetContentsOfCell("X7", "10.0");
        s.SetContentsOfCell("Q9", "100.0");
        s.SetContentsOfCell("B6", "Hello");
        s.SetContentsOfCell("B7", "World");

        s.SetContentsOfCell("A1", "Text");
        s.SetContentsOfCell("A2", "0.0");
        s.SetContentsOfCell("X7", "Text");
        s.SetContentsOfCell("Q9", "=80 - L8");
        s.SetContentsOfCell("B6", "87.102");
        s.SetContentsOfCell("B7", "=1e7 + 8 * K7");

        HashSet<string> expected = ["A1", "A2", "X7", "Q9", "B6", "B7"];
        Assert.IsTrue(expected.SetEquals(s.GetNamesOfAllNonemptyCells()));
    }

    /// <summary>
    /// Helper method that tests whether a file's JSON contents equal some unformatted JSON.
    /// </summary>
    /// <param name="expectedUnformatted">The unformatted JSON the file should match.</param>
    /// <param name="path">Path to read file from.</param>
    /// <exception cref="System.Exception">Throws exception if the expected JSON and file JSON are not equivalent.</exception>
    private static void AssertFileJsonEquals(string expectedUnformatted, string path)
    {
        // Convert file text to not have any indents / line endings / escape characters
        string unformatted = File.ReadAllText(path).ReplaceLineEndings("").Replace(" ", "");
        unformatted = System.Text.RegularExpressions.Regex.Unescape(unformatted);

        if (!unformatted.Equals(expectedUnformatted))
        {
            throw new System.Exception(
                $"File does not equal expected format! Expected: {expectedUnformatted}, Got: {unformatted}");
        }
    }

    /// <summary>
    /// Creates a JSON representation of a given dictionary of cells and their string values as if
    /// it were a spreadsheet.
    /// </summary>
    /// <note>
    /// This doesn't escape characters.
    /// </note>
    /// <param name="cells">A dictionary of cell names and cell values (in that order).</param>
    /// <returns>An unindented JSON representation of the cells as if they were contained in a spreadsheet.</returns>
    private static string CreateSpreadsheetJson(IDictionary<string, string> cells)
    {
        string start = "{\"Cells\":{";
        string end = "}}";

        // Construct JSON dictionary
        string contents = "";
        foreach (KeyValuePair<string, string> cell in cells)
        {
            contents += $"\"{cell.Key}\":{{\"StringValue\":\"{cell.Value}\"}},";
        }

        // Remove extra comma (if applicable)
        if (contents.Length > 0)
        {
            contents = contents.Substring(0, contents.Length - 1);
        }

        return $"{start}{contents}{end}";
    }
}