// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 3/5/2026 </date>
namespace GUI;

using Components.Pages;
using System.Collections.Generic;
using Spreadsheets;

/// <summary>
/// Represents a series of cell states that can be moved through. Linked to a specific spreadsheet and gui.
/// </summary>
/// <param name="spreadsheet"></param>
/// <param name="gui"></param>
public class History(Spreadsheet spreadsheet, SpreadsheetPage gui)
{
    /// <summary>
    /// The actions that are possible to undo.
    /// </summary>
    private readonly Stack<HistoryStep> _undo = new();
    
    /// <summary>
    /// The actions that are possible to redo.
    /// </summary>
    private readonly Stack<HistoryStep> _redo = new();

    /// <summary>
    /// Records the state of a given cell from the state of the spreadsheet as accessed from the GUI.
    /// Clears any possible redo steps.
    /// </summary>
    /// <param name="row">The row of the cell.</param>
    /// <param name="col">The column of the cell.</param>
    public void RecordCell(int row, int col)
    {
        _undo.Push(GetCurrentState(row, col));
        _redo.Clear();
    }

    /// <summary>
    /// Goes back to the last recorded history state.
    /// </summary>
    public void Undo()
    {
        // Don't undo if there's nothing to go back to
        if (_undo.Count == 0)
        {
            return;
        }
        
        // Get the last history step and push the current state onto the redo stack
        HistoryStep historyStep = _undo.Pop();
        _redo.Push(GetCurrentState(historyStep.Row, historyStep.Col));
        
        // Update the spreadsheet to have the last state and refresh the GUI
        spreadsheet.SetContentsOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Contents);
        spreadsheet.SetColorOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Color);
        gui.ReloadCellBacking(historyStep.Row, historyStep.Col);
    }

    /// <summary>
    /// Goes forward to the last undone history step.
    /// </summary>
    public void Redo()
    {
        // Don't redo if there's nothing to go back to
        if (_redo.Count == 0)
        {
            return;
        }
        
        // Get the last history step undone and push the current state onto the undo stack
        HistoryStep historyStep = _redo.Pop();
        _undo.Push(GetCurrentState(historyStep.Row, historyStep.Col));
        
        // Update the spreadsheet to have the redone state and refresh the GUI
        spreadsheet.SetContentsOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Contents);
        spreadsheet.SetColorOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Color);
        gui.ReloadCellBacking(historyStep.Row, historyStep.Col);
    }

    /// <summary>
    /// Gets a history step that represents the current state of a given cell in the GUI.
    /// </summary>
    /// <param name="row">The row of the cell.</param>
    /// <param name="col">The column of the cell.</param>
    /// <returns>A history step storing the cell's state.</returns>
    private HistoryStep GetCurrentState(int row, int col)
    {
        return new HistoryStep(row, col, gui.GetCellContents(row, col), gui.GetCellColor(row, col));
    }
}