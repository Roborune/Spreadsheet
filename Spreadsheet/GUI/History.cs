namespace GUI;

using Components.Pages;
using System.Collections.Generic;
 
using Spreadsheets;

public class History(Spreadsheet spreadsheet, SpreadsheetPage gui)
{
    private readonly Stack<HistoryStep> _undo = new();
    private readonly Stack<HistoryStep> _redo = new();

    public void RecordCell(int row, int col)
    {
        _undo.Push(GetCurrentState(row, col));
        _redo.Clear();
    }

    public void Undo()
    {
        if (_undo.Count == 0)
        {
            return;
        }
        
        HistoryStep historyStep = _undo.Pop();
        _redo.Push(GetCurrentState(historyStep.Row, historyStep.Col));
        
        spreadsheet.SetContentsOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Contents);
        spreadsheet.SetColorOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Color);
        gui.ReloadCellBacking(historyStep.Row, historyStep.Col);
    }

    public void Redo()
    {
        if (_redo.Count == 0)
        {
            return;
        }
        
        HistoryStep historyStep = _redo.Pop();
        _undo.Push(GetCurrentState(historyStep.Row, historyStep.Col));
        
        spreadsheet.SetContentsOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Contents);
        spreadsheet.SetColorOfCell(SpreadsheetPage.GetCellName(historyStep.Row, historyStep.Col), historyStep.Color);
        gui.ReloadCellBacking(historyStep.Row, historyStep.Col);
    }

    private HistoryStep GetCurrentState(int row, int col)
    {
        return new HistoryStep(row, col, gui.GetCellContents(row, col), gui.GetCellColor(row, col));
    }
}