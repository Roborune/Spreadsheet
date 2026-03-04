// <copyright file="Spreadsheet.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>

// Written by Joe Zachary for CS 3500, September 2013
// Update by Profs Kopta, de St. Germain, Martin, Fall 2021, Fall 2024, Fall 2025
//     - Updated return types
//     - Updated documentation

// <authors> Josh Verhaaren u1050949 </authors>
// <date> 2/24/2026 </date>


namespace Spreadsheets;

using System.Text.RegularExpressions;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Collections.Generic;
using System;
using System.Linq;
using Formula;
using DependencyGraph;

/// <summary>
///   <para>
///     Thrown to indicate that a change to a cell will cause a circular dependency.
///   </para>
/// </summary>
public class CircularException : Exception
{
}

/// <summary>
///   <para>
///     Thrown to indicate that a name parameter was invalid.
///   </para>
/// </summary>
public class InvalidNameException : Exception
{
}

/// <summary>
/// <para>
///   Thrown to indicate that a read or write attempt has failed with
///   an expected error message informing the user of what went wrong.
/// </para>
/// </summary>
public class SpreadsheetReadWriteException : Exception
{
    /// <summary>
    ///   <para>
    ///     Creates the exception with a message defining what went wrong.
    ///   </para>
    /// </summary>
    /// <param name="msg"> An informative message to the user. </param>
    public SpreadsheetReadWriteException(string msg)
        : base(msg)
    {
    }
}

/// <summary>
///   <para>
///     A Spreadsheet object represents the state of a simple spreadsheet.  A
///     spreadsheet represents an infinite number of named cells.
///   </para>
/// <para>
///     Valid Cell Names: A string is a valid cell name if and only if it is one or
///     more letters followed by one or more numbers, e.g., A5, BC27.
/// </para>
/// <para>
///    Cell names are case-insensitive, so "x1" and "X1" are the same cell name.
///    Your code should normalize (uppercased) any stored name but accept either.
/// </para>
/// <para>
///     A spreadsheet represents a cell corresponding to every possible cell name.  (This
///     means that a spreadsheet contains an infinite number of cells.)  In addition to
///     a name, each cell has a contents and a value.  The distinction is important.
/// </para>
/// <para>
///     The <b>contents</b> of a cell can be (1) a string, (2) a double, or (3) a Formula.
///     If the contents of a cell is set to the empty string, the cell is considered empty.
/// </para>
/// <para>
///     By analogy, the contents of a cell in Excel is what is displayed on
///     the editing line when the cell is selected.
/// </para>
/// <para>
///     In a new spreadsheet, the contents of every cell is the empty string. Note:
///     this is by definition (it is IMPLIED, not stored).
/// </para>
/// <para>
///     The <b>value</b> of a cell can be (1) a string, (2) a double, or (3) a FormulaError.
///     (By analogy, the value of an Excel cell is what is displayed in that cell's position
///     in the grid.) We are not concerned with cell values yet, only with their contents,
///     but for context:
/// </para>
/// <list type="number">
///   <item>If a cell's contents is a string, its value is that string.</item>
///   <item>If a cell's contents is a double, its value is that double.</item>
///   <item>
///     <para>
///       If a cell's contents is a Formula, its value is either a double or a FormulaError,
///       as reported by the Evaluate method of the Formula class.  For this assignment,
///       you are not dealing with values yet.
///     </para>
///   </item>
/// </list>
/// <para>
///     Spreadsheets are never allowed to contain a combination of Formulas that establish
///     a circular dependency.  A circular dependency exists when a cell depends on itself,
///     either directly or indirectly.
///     For example, suppose that A1 contains B1*2, B1 contains C1*2, and C1 contains A1*2.
///     A1 depends on B1, which depends on C1, which depends on A1.  That's a circular
///     dependency.
/// </para>
/// </summary>
public class Spreadsheet
{
    /// <summary>
    /// The dictionary that contains a lookup to all filled cells in the spreadsheet.
    /// </summary>
    private Dictionary<string, Cell> _cells = new();

    /// <summary>
    /// This is a setter for the _cells dictionary for JSON use only.
    /// For whatever reason, it can't deserialize a dictionary field using <see cref="JsonPropertyNameAttribute"/>.
    /// </summary>
    [JsonInclude]
    private Dictionary<string, Cell> Cells
    {
        get => _cells;
        set => _cells = value;
    }

    /// <summary>
    /// The graph of dependencies between cells in the spreadsheet.
    /// </summary>
    private readonly DependencyGraph _dependencies = new();

    /// <summary>
    ///   All variables are letters followed by numbers. This pattern
    ///   represents valid variable name strings as applied to an entire string.
    /// </summary>
    private const string VariableRegExPattern = @"^[A-Z]+\d+$";

    /// <summary>
    /// True if this spreadsheet has been changed since it was
    /// created or saved (whichever happened most recently),
    /// False otherwise.
    /// </summary>
    [JsonIgnore]
    public bool Changed { get; private set; }

    /// <summary>
    ///   <para>
    ///     Return the value of the named cell, as defined by
    ///     <see cref="GetCellValue(string)"/>.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   <see cref="GetCellValue(string)"/>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object this[string name] => GetCellValue(name);

    /// <summary>
    /// Constructs a spreadsheet using the saved data in the file referred to by
    /// the given filename.
    /// <see cref="Save(string)"/>
    /// </summary>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   Thrown if the file can not be loaded into a spreadsheet for any reason
    /// </exception>
    /// <param name="filename">The path to the file containing the spreadsheet to load</param>
    public Spreadsheet(string filename)
    {
        try
        {
            // Read file JSON
            Spreadsheet? deserialized = JsonSerializer.Deserialize<Spreadsheet>(File.ReadAllText(filename));
            if (deserialized == null)
            {
                throw new FileLoadException($"Failed to load file \"{filename}.\"");
            }

            // Read from deserialized spreadsheet
            foreach (KeyValuePair<string, Cell> c in deserialized._cells)
            {
                SetContentsOfCell(c.Key, c.Value.StringValue);
            }

            // Make sure the new spreadsheet isn't considered "changed"
            Changed = false;
        }
        catch (Exception e)
        {
            throw new SpreadsheetReadWriteException(e.Message);
        }
    }

    /// <summary>
    /// Constructs an empty spreadsheet.
    /// </summary>
    public Spreadsheet() { }

    /// <summary>
    /// Saves this spreadsheet to a file
    /// </summary>
    /// <param name="filename"> The name (with path) of the file to save to.</param>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   If there are any problems opening, writing, or closing the file,
    ///   the method should throw a SpreadsheetReadWriteException with an
    ///   explanatory message.
    /// </exception>
    public void Save(string filename)
    {
        try
        {
            File.WriteAllText(filename, JsonSerializer.Serialize(this,
                new JsonSerializerOptions { WriteIndented = true }));
            Changed = false;
        }
        catch (Exception e)
        {
            throw new SpreadsheetReadWriteException(e.Message);
        }
    }
    
    /// <summary>
    /// Gets the JSON representation of the Spreadsheet.
    /// </summary>
    public string GetJson()
    {
        return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>
    /// Constructs a spreadsheet using the saved data in a JSON string.
    /// <see cref="Save(string)"/>
    /// </summary>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   Thrown if the JSON can not be converted into a spreadsheet for any reason
    /// </exception>
    /// <param name="json">JSON representation of spreadsheet.</param>
    public static Spreadsheet CreateFromJson(string json)
    {
        Spreadsheet? deserialized = JsonSerializer.Deserialize<Spreadsheet>(json);
        if (deserialized == null)
        {
            throw new FileLoadException("Failed to load file.");
        }

        // Read from deserialized spreadsheet
        foreach (KeyValuePair<string, Cell> c in deserialized._cells)
        {
            deserialized.SetContentsOfCell(c.Key, c.Value.StringValue);
        }

        // Make sure the new spreadsheet isn't considered "changed"
        deserialized.Changed = false;
        return deserialized;
    }

    /// <summary>
    ///   <para>
    ///     Return the value of the named cell.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   Returns the value (as opposed to the contents) of the named cell.  The return
    ///   value should be either a string, a double, or a CS3500.Formula.FormulaError.
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object GetCellValue(string name)
    {
        // Normalize and check cell name
        name = name.ToUpper();
        CheckNameValidity(name);

        return _cells.TryGetValue(name, out Cell? cell) ? cell.Value : Cell.DefaultValue;
    }

    /// <summary>
    ///   <para>
    ///     Set the contents of the named cell to be the provided string
    ///     which will either represent (1) a string, (2) a number, or
    ///     (3) a formula (based on the prepended '=' character).
    ///   </para>
    ///   <para>
    ///     Rules of parsing the input string:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///       <para>
    ///         If 'content' parses as a double, the contents of the named
    ///         cell becomes that double.
    ///       </para>
    ///     </item>
    ///     <item>
    ///         If the string does not begin with an '=', the contents of the
    ///         named cell becomes 'content'.
    ///     </item>
    ///     <item>
    ///       <para>
    ///         If 'content' begins with the character '=', an attempt is made
    ///         to parse the remainder of content into a Formula f using the Formula
    ///         constructor.  There are then three possibilities:
    ///       </para>
    ///       <list type="number">
    ///         <item>
    ///           If the remainder of content cannot be parsed into a Formula, a
    ///           CS3500.Formula.FormulaFormatException is thrown.
    ///         </item>
    ///         <item>
    ///           Otherwise, if changing the contents of the named cell to be f
    ///           would cause a circular dependency, a CircularException is thrown,
    ///           and no change is made to the spreadsheet.
    ///         </item>
    ///         <item>
    ///           Otherwise, the contents of the named cell becomes f.
    ///         </item>
    ///       </list>
    ///     </item>
    ///   </list>
    /// </summary>
    /// <returns>
    ///   <para>
    ///     The method returns a list consisting of the name plus the names
    ///     of all other cells whose value depends, directly or indirectly,
    ///     on the named cell. The order of the list should be any order
    ///     such that if cells are re-evaluated in that order, their dependencies
    ///     are satisfied by the time they are evaluated.
    ///   </para>
    ///   <example>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list {A1, B1, C1} is returned.
    ///   </example>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///     If name is invalid, throws an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///     If a formula would result in a circular dependency, throws CircularException.
    /// </exception>
    public IList<string> SetContentsOfCell(string name, string content)
    {
        // Normalize and check cell name
        name = name.ToUpper();
        CheckNameValidity(name);

        // Formulas
        if (content.StartsWith("="))
        {
            IList<string> update = SetCellContents(name, new Formula(content.Substring(1)));
            foreach (string cell in update)
            {
                _cells[cell].Value = (_cells[cell].Contents as Formula)?.Evaluate(LookupCell) ?? _cells[cell].Contents;
            }
            Changed = true;
            return update;
        }

        // Mark as changed -- numbers and formulas guaranteed to work from this point forward
        Changed = true;

        // Numbers
        if (double.TryParse(content, out double number))
        {
            IList<string> update = SetCellContents(name, number);
            foreach (string cell in update)
            {
                _cells[cell].Value = (_cells[cell].Contents as Formula)?.Evaluate(LookupCell) ?? _cells[cell].Contents;
            }
            return update;
        }

        // Strings (everything else), also accounts for empties
        IList<string> updateCells = SetCellContents(name, content);
        foreach (string cell in updateCells)
        {
            _cells.TryGetValue(cell, out Cell? gotCell);
            gotCell?.Value = (gotCell.Contents as Formula)?.Evaluate(LookupCell) ?? gotCell.Contents;
        }
        return updateCells;
    }

    /// <summary>
    /// Returns the color of the cell of the given name.
    /// </summary>
    /// <param name="name">Name of cell.</param>
    /// <returns>String hexadecimal color of the cell.</returns>
    public string GetCellColor(string name)
    {
        // Normalize and check cell name
        name = name.ToUpper();
        CheckNameValidity(name);

        return _cells.TryGetValue(name, out Cell? cell) ? cell.Color : Cell.DefaultColor;
    }
    
    /// <summary>
    /// Sets the color of the given cell.
    /// </summary>
    /// <param name="name">Name of the cell.</param>
    /// <param name="color">Color to set (hexadecimal).</param>
    public void SetColorOfCell(string name, string color)
    {
        // Normalize and check cell name
        name = name.ToUpper();
        CheckNameValidity(name); 
        
        Console.WriteLine(color);
        
        _cells.GetOrAdd(name, new Cell()).Color = color;
    }

    /// <summary>
    ///   Provides a copy of the normalized names of all the cells in the spreadsheet
    ///   that contain information (i.e., non-empty cells).
    /// </summary>
    /// <returns>
    ///   A set of the names of all the non-empty cells in the spreadsheet.
    /// </returns>
    public ISet<string> GetNamesOfAllNonemptyCells()
    {
        return new HashSet<string>(_cells.Keys);
    }

    /// <summary>
    ///   Returns the contents (as opposed to the value) of the named cell.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   Thrown if the name is invalid.
    /// </exception>
    ///
    /// <param name="name">The name of the spreadsheet cell to query. </param>
    /// <returns>
    ///   The contents as either a string, a double, or a Formula.
    ///   See the class header summary.
    /// </returns>
    public object GetCellContents(string name)
    {
        // Normalize and check cell name
        name = name.ToUpper();
        CheckNameValidity(name);

        // Get value of existing cell, or return the default value ""
        if (_cells.TryGetValue(name, out Cell? cell))
        {
            return cell.Contents;
        }

        return Cell.DefaultValue;
    }

    /// <summary>
    ///  Set the contents of the named cell to the given number.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    ///
    /// <param name="name"> The name of the cell. </param>
    /// <param name="number"> The new contents of the cell. </param>
    /// <returns>
    ///   <para>
    ///     This method returns an ordered list consisting of the passed in name
    ///     followed by the names of all other cells whose value depends, directly
    ///     or indirectly, on the named cell.
    ///   </para>
    ///   <para>
    ///     The order must correspond to a valid dependency ordering for recomputing
    ///     all the cells, i.e., if you re-evaluate each cell in the order of the list,
    ///     the overall spreadsheet will be correctly updated.
    ///   </para>
    ///   <para>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list [A1, B1, C1] is returned, i.e., A1 was changed, so then A1 must be
    ///     evaluated, followed by B1, followed by C1.
    ///   </para>
    /// </returns>
    private IList<string> SetCellContents(string name, double number)
    {
        // Get cells to recalculate before setting new dependents
        IList<string> recalculate = GetCellsToRecalculate(name).ToList();

        // Remove all dependees. This is now dependent on nothing
        _dependencies.ReplaceDependees(name, []);

        // Set cell contents
        _cells.GetOrAdd(name, new Cell()).Contents = number;

        return recalculate;
    }

    /// <summary>
    ///   The contents of the named cell becomes the given text.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="text"> The new contents of the cell. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, string text)
    {
        // Get cells to recalculate before setting new dependents
        IList<string> recalculate = GetCellsToRecalculate(name).ToList();

        // Remove all dependees. This is now dependent on nothing
        _dependencies.ReplaceDependees(name, []);

        // Set cell contents
        Cell cell = _cells.GetOrAdd(name, new Cell());
        cell.Contents = text;

        // If empty, remove the cell data
        if (cell.IsEmpty)
        {
            _cells.Remove(name);
        }

        return recalculate;
    }

    /// <summary>
    ///   Set the contents of the named cell to the given formula.
    /// </summary>
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///   <para>
    ///     If changing the contents of the named cell to be the formula would
    ///     cause a circular dependency, throw a CircularException, and no
    ///     change is made to the spreadsheet.
    ///   </para>
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="formula"> The new contents of the cell. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, Formula formula)
    {
        // Replace dependees for topological sort
        IEnumerable<string> oldDependees = _dependencies.GetDependees(name);
        _dependencies.ReplaceDependees(name, formula.GetVariables());

        try
        {
            // Get cells to recalculate first so an exception can be thrown before modification
            IList<string> recalculate = GetCellsToRecalculate(name).ToList();
            _cells.GetOrAdd(name, new Cell()).Contents = formula;
            return recalculate;
        }
        catch (CircularException) // Reset dependencies if a circular exception is thrown
        {
            _dependencies.ReplaceDependees(name, oldDependees);
            throw;
        }
    }

    /// <summary>
    ///   Returns an enumeration, without duplicates, of the names of all cells whose
    ///   values depend directly on the value of the named cell.
    /// </summary>
    /// <param name="name"> This <b>MUST</b> be a valid name.  </param>
    /// <returns>
    ///   <para>
    ///     Returns an enumeration, without duplicates, of the names of all cells
    ///     that contain formulas containing name.
    ///   </para>
    ///   <para>For example, suppose that: </para>
    ///   <list type="bullet">
    ///      <item>A1 contains 3</item>
    ///      <item>B1 contains the formula A1 * A1</item>
    ///      <item>C1 contains the formula B1 + A1</item>
    ///      <item>D1 contains the formula B1 - C1</item>
    ///   </list>
    ///   <para> The direct dependents of A1 are B1 and C1. </para>
    /// </returns>
    private IEnumerable<string> GetDirectDependents(string name)
    {
        return _dependencies.GetDependents(name);
    }

    /// <summary>
    ///   <para>
    ///     This method is implemented for you, but makes use of your GetDirectDependents.
    ///   </para>
    ///   <para>
    ///     Returns an enumeration of the names of all cells whose values must
    ///     be recalculated, assuming that the contents of the cell referred
    ///     to by name has changed.  The cell names are enumerated in an order
    ///     in which the calculations should be done.
    ///   </para>
    ///   <exception cref="CircularException">
    ///     If the cell referred to by name is involved in a circular dependency,
    ///     throws a CircularException.
    ///   </exception>
    ///   <para>
    ///     For example, suppose that:
    ///   </para>
    ///   <list type="number">
    ///     <item>
    ///       A1 contains 5
    ///     </item>
    ///     <item>
    ///       B1 contains the formula A1 + 2.
    ///     </item>
    ///     <item>
    ///       C1 contains the formula A1 + B1.
    ///     </item>
    ///     <item>
    ///       D1 contains the formula A1 * 7.
    ///     </item>
    ///     <item>
    ///       E1 contains 15
    ///     </item>
    ///   </list>
    ///   <para>
    ///     If A1 has changed, then A1, B1, C1, and D1 must be recalculated,
    ///     and they must be recalculated in an order which has A1 first, and B1 before C1
    ///     (there are multiple such valid orders).
    ///     The method will produce one of those enumerations.
    ///   </para>
    ///   <para>
    ///      PLEASE NOTE THAT THIS METHOD DEPENDS ON THE METHOD GetDirectDependents.
    ///      IT WON'T WORK UNTIL GetDirectDependents IS IMPLEMENTED CORRECTLY.
    ///   </para>
    /// </summary>
    /// <param name="name"> The name of the cell.  Requires that name be a valid cell name.</param>
    /// <returns>
    ///    Returns an enumeration of the names of all cells whose values must
    ///    be recalculated.
    /// </returns>
    private IEnumerable<string> GetCellsToRecalculate(string name)
    {
        LinkedList<string> changed = new();
        HashSet<string> visited = [];
        Visit(name, name, visited, changed);
        return changed;
    }

    /// <summary>
    /// Recursively visits cells until all dependents are reached. These dependents are stored in topological order.
    /// </summary>
    /// <param name="start">The starting cell.</param>
    /// <param name="name">The name of the cell currently being visited.</param>
    /// <param name="visited">The set of the cells already visited.</param>
    /// <param name="changed">The cells that have been changed in topological order. This is the output of the topological sort.</param>
    /// <exception cref="CircularException">If the cell referred to by name is involved in a circular dependency.</exception>
    private void Visit(string start, string name, ISet<string> visited, LinkedList<string> changed)
    {
        // Mark as visited
        visited.Add(name);

        // Visit dependents
        foreach (string n in GetDirectDependents(name))
        {
            if (n.Equals(start))
            {
                throw new CircularException();
            }
            else if (!visited.Contains(n))
            {
                Visit(start, n, visited, changed);
            }
        }

        // Add this cell to topologically sorted list in front of its dependents
        changed.AddFirst(name);
    }

    /// <summary>
    /// Checks if a cell name is valid and throws an exception if the given name is invalid.
    /// </summary>
    /// <note>
    /// The passed in name must be normalized to be considered valid.
    /// </note>
    /// 
    /// <param name="name">Name to check.</param>
    /// <exception cref="InvalidNameException">
    /// Throws InvalidNameException if name is invalid.
    /// </exception>
    private void CheckNameValidity(string name)
    {
        if (!Regex.IsMatch(name, VariableRegExPattern))
        {
            throw new InvalidNameException();
        }
    }

    /// <summary>
    /// Looks up a given cell and returns its double value.
    /// </summary>
    /// <param name="name">The name of the cell to look up.</param>
    /// <returns>The value of the cell.</returns>
    /// <exception cref="ArgumentException">If the cell's value is not a double.</exception>
    private double LookupCell(string name)
    {
        if (_cells[name].Value is double value)
        {
            return value;
        }

        throw new ArgumentException($"Cell {name} does not contain a valid value!");
    }
}