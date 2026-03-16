// <copyright file="SpreadsheetPage.razor.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 3/5/2026 </date>

using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Formula;
using Spreadsheets;
using Microsoft.AspNetCore.Components;

namespace GUI.Components.Pages;

/// <summary>
/// TODO: Fill in 
/// </summary>
public partial class SpreadsheetPage
{
    /// <summary>
    /// Based on your computer, you could shrink/grow this value based on performance.
    /// </summary>
    private const int Rows = 50;

    /// <summary>
    /// Number of columns, which will be labeled A-Z.
    /// </summary>
    private const int Cols = 26;

    /// <summary>
    /// Provides an easy way to convert from an index to a letter (0 -> A)
    /// </summary>
    private static char[] Alphabet { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();


    /// <summary>
    ///   Gets or sets the name of the file to be saved
    /// </summary>
    private string FileSaveName { get; set; } = "Spreadsheet.sprd";


    /// <summary>
    ///   <para> Gets the data for all the cells in the spreadsheet GUI. </para>
    ///   <remarks>Backing Store for HTML</remarks>
    /// </summary>
    private string[,] CellsBackingStore { get; } = new string[Rows, Cols];
    
    /// <summary>
    /// Gets the colors of all the cells in the spreadsheet GUI.
    /// </summary>
    private string[,] CellsBackingColors { get; } = new string[Rows, Cols];


    /// <summary>
    /// The spreadsheet currently being edited.
    /// </summary>
    private Spreadsheet _spreadsheet = new();
    
    /// <summary>
    /// The history (if any) of the current spreadsheet editing session.
    /// </summary>
    private History? _history;

    /// <summary>
    /// The coordinates of the selected cell within the GUI.
    /// </summary>
    private int _selectedRow, _selectedCol;
    
    /// <summary>
    /// The input box that holds the currently selected cell's contents.
    /// </summary>
    private ElementReference _contentBox;

    /// <summary>
    /// Gets or sets the selected cell's display text (for realtime display).
    /// </summary>
    private string SelectedCellDisplayText { get; set; } = "";
    
    /// <summary>
    /// Gets or sets the selected cell's display color (for realtime display).
    /// </summary>
    private string SelectedCellDisplayColor { get; set; } = "";
    
    /// <summary>
    /// Whether an error message is showing.
    /// </summary>
    private bool ShowError { get; set; }
    
    /// <summary>
    /// The current text of any shown error message.
    /// </summary>
    private string ErrorMessage { get; set; } = "";

    /// <summary>
    /// Gets of sets the selected cell's stored contents.
    /// </summary>
    private string SelectedCellContents
    {
        get => GetCellContents(_selectedRow, _selectedCol);
        set
        {
            SetCellContents(_selectedRow, _selectedCol, value);
            SelectedCellDisplayText = CellsBackingStore[_selectedRow, _selectedCol];
        }
    }

    /// <summary>
    /// Gets or sets the selected cell's stored color.
    /// </summary>
    private string SelectedCellColor
    {
        get => GetCellColor(_selectedRow, _selectedCol);
        set
        {
            SetCellColor(_selectedRow, _selectedCol, value);
            SelectedCellDisplayColor = CellsBackingColors[_selectedRow, _selectedCol];
        }
    }
    
    /// <summary>
    /// Adds a listener for keypresses on blazor page.
    /// </summary>
    /// <param name="firstRender">Whether this is the first time the page is loaded.</param>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await JsRuntime.InvokeVoidAsync("addKeyPressListener", DotNetObjectReference.Create(this));
        }
    }

    /// <summary>
    /// The handler for all key presses on the page.
    /// </summary>
    /// <param name="key">The key press that occured.</param>
    /// <returns>The handling of the key press.</returns>
    [JSInvokable]
    public Task HandleKeyPress(string key)
    {
        if (key == "Ctrl+Z")
        {
            _history?.Undo();
            StateHasChanged();
        }

        if (key == "Ctrl+Shift+Z")
        {
            _history?.Redo();
            StateHasChanged();
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Handler for when a cell is clicked
    /// </summary>
    /// <param name="row">The row component of the cell's coordinates</param>
    /// <param name="col">The column component of the cell's coordinates</param>
    private void CellClicked(int row, int col)
    {
        _selectedRow = row;
        _selectedCol = col;

        SelectedCellDisplayText = SelectedCellContents;
        SelectedCellDisplayColor = SelectedCellColor;
        _contentBox.FocusAsync();
    }

    /// <summary>
    /// Gets the contents of the cell at a given row and column.
    /// </summary>
    /// <param name="row">The row of the cell.</param>
    /// <param name="col">The column of the cell</param>
    /// <returns>The contents of the cell in string form.</returns>
    public string GetCellContents(int row, int col)
    {
        // Ensure in bounds
        if (row < 0 || col < 0)
        {
            return "";
        }

        return CellContentsToString(_spreadsheet.GetCellContents(GetCellName(row, col)));
    }

    /// <summary>
    /// Sets the contents of the cell at a given row and column.
    /// </summary>
    /// <param name="row">The row of the cell.</param>
    /// <param name="col">The column of the cell.</param>
    /// <param name="value">The contents to set the cell to.</param>
    private void SetCellContents(int row, int col, string value)
    {
        // Ensure in bounds
        if (row < 0 || col < 0)
        {
            return;
        }

        // Attempt to set the cell contents. If invalid, show the error window.
        try
        {
            // Record the state for undo/redo
            if (value != GetCellContents(row, col))
            {
                RecordCellState(row, col);
            }
            
            // Set the contents and update backing
            string cell = GetCellName(row, col);
            object previousContents = _spreadsheet.GetCellContents(cell);
            IList<string> updateCells = _spreadsheet.SetContentsOfCell(cell, value);

            // Check for out of bounds variables
            if (_spreadsheet.GetCellContents(cell) is Formula.Formula f)
            {
                foreach (string v in f.GetVariables())
                {
                    (int r, int c) = GetCellLocation(v);
                    // If any variable is out of bounds throw, and set contents to previous contents.
                    if (r >= Rows || c >= Cols)
                    {
                        _spreadsheet.SetContentsOfCell(cell, CellContentsToString(previousContents));
                        throw new IndexOutOfRangeException($"Variable {v} is out of range.");
                    }
                }
            }
            
            // Update cells
            foreach (string update in updateCells)
            {
                (int r, int c) = GetCellLocation(update);
                ReloadCellBacking(r, c);
            }
        }
        catch (Exception e)
        {
            ShowErrorMessage(e.Message);
        }
    }

    /// <summary>
    /// Gets whether a cell contains a formula error.
    /// </summary>
    /// <param name="row">Row of the cell.</param>
    /// <param name="col">Column of the cell.</param>
    /// <returns>Whether the cell contains a formula error.</returns>
    private bool IsCellError(int row, int col)
    {
        return _spreadsheet.GetCellValue(GetCellName(row, col)) is FormulaError;
    }
    
    /// <summary>
    /// Gets the color of the cell at the given location.
    /// </summary>
    /// <param name="row">Row of the cell.</param>
    /// <param name="col">Column of the cell.</param>
    /// <returns>The hexadecimal color of the cell.</returns>
    public string GetCellColor(int row, int col)
    {
        if (row < 0 || col < 0)
        {
            return Cell.DefaultColor;
        }

        return CellContentsToString(_spreadsheet.GetCellColor(GetCellName(row, col)));
    }
    
    /// <summary>
    /// Sets the color of a cell at the given location.
    /// </summary>
    /// <param name="row">The row of the cell.</param>
    /// <param name="col">The column of the cell.</param>
    /// <param name="value">The hexadecimal color to set the cell to.</param>
    private void SetCellColor(int row, int col, string value)
    {
        // Ensure in bounds
        if (row < 0 || col < 0)
        {
            return;
        }

        // Attempt to set the cell color. If invalid, show the error window.
        try
        {
            if (value != GetCellColor(row, col))
            {
                RecordCellState(row, col);
            }
            
            _spreadsheet.SetColorOfCell(GetCellName(row, col), value);
            ReloadCellBacking(row, col);
        }
        catch (Exception e)
        {
            ShowErrorMessage(e.Message);
        }
    }

    /// <summary>
    /// Converts cell contents to a string form as it does in the spreadsheet.
    /// </summary>
    /// <param name="contents">The contents of the cell.</param>
    /// <returns>The string value of the contents.</returns>
    private static string CellContentsToString(object contents)
    {
        if (contents is Formula.Formula f) return $"={f}";
        return contents.ToString() ?? "";
    }

    /// <summary>
    /// Records the state of a cell directly before a change to its contents.
    /// </summary>
    /// <param name="row">The row of the cell.</param>
    /// <param name="col">The col of the cell.</param>
    private void RecordCellState(int row, int col)
    {
        _history ??= new History(_spreadsheet, this);
        _history.RecordCell(row, col);
    }

    /// <summary>
    /// Gets the name of the cell at a given row and column.
    /// </summary>
    /// <param name="row">The row of the cell.</param>
    /// <param name="col">The column of the cell.</param>
    /// <returns>The name of the cell.</returns>
    public static string GetCellName(int row, int col)
    {
        return $"{Alphabet[col]}{row + 1}";
    }

    /// <summary>
    /// Returns the cell GUI coordinates (row, col) from cellName.
    /// </summary>
    /// <param name="cellName">Cells variable name</param>
    /// <returns>Two integers, the first the row, and the second the column of the cell.</returns>
    private static (int row, int col) GetCellLocation(string cellName)
    {
        // Letters
        int c = 0;
        int i;
        for (i = 0; !char.IsDigit(cellName[i]); i++)
        {
            c *= 26;
            c += cellName[i] - 'A' + 1;
        }

        // Numbers
        int r = int.Parse(cellName.Substring(i));
        return (r - 1, c - 1);
    }

    /// <summary>
    /// Saves the current spreadsheet, by providing a download of a file
    /// containing the json representation of the spreadsheet.
    /// </summary>
    private async void SaveFile()
    {
        await JsRuntime.InvokeVoidAsync("downloadFile", FileSaveName, _spreadsheet.GetJson());
    }

    /// <summary>
    /// This method will run when the file chooser is used, for loading a file.
    /// Uploads a file containing a json representation of a spreadsheet, and 
    /// replaces the current sheet with the loaded one.
    /// </summary>
    /// <param name="args">The event arguments, which contains the selected file name</param>
    private async void HandleFileChooser(EventArgs args)
    {
        try
        {
            string fileContent = string.Empty;

            InputFileChangeEventArgs eventArgs =
                args as InputFileChangeEventArgs ?? throw new Exception("unable to get file name");
            if (eventArgs.FileCount == 1)
            {
                var file = eventArgs.File;
                if (file is null)
                {
                    return;
                }

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);

                // fileContent will contain the contents of the loaded file
                fileContent = await reader.ReadToEndAsync();

                // Load speadsheet into backing
                _spreadsheet = Spreadsheet.CreateFromJson(fileContent);
                for(int r = 0; r < Rows; r++)
                {
                    for(int c = 0; c < Cols; c++)
                    {
                        ReloadCellBacking(r, c);
                    }
                }
                
                // Set any relevant local data
                _history = null;
                FileSaveName = file.Name;
                CellClicked(0,0);

                StateHasChanged();
            }
        }
        catch (Exception e)
        {
            ShowErrorMessage("An error occurred while loading the file..." + e);
        }
    }

    /// <summary>
    /// Shows an error message with the given content.
    /// </summary>
    /// <param name="message">The message to show the user.</param>
    private void ShowErrorMessage(string message)
    {
        ShowError = true;
        ErrorMessage = message;
    }
    
    /// <summary>
    /// Hides any visible error message.
    /// </summary>
    private void HideErrorMessage()
    {
        ShowError = false;
        ErrorMessage = "";
    }

    /// <summary>
    /// Reloads a cell's visual representation in the GUI.
    /// </summary>
    /// <param name="row">Column of the cell.</param>
    /// <param name="col">Row of the cell.</param>
    public void ReloadCellBacking(int row, int col)
    {
        CellsBackingStore[row, col] = _spreadsheet.GetCellValue(GetCellName(row, col)).ToString() ?? "";
        CellsBackingColors[row, col] = _spreadsheet.GetCellColor(GetCellName(row, col));
    }
}