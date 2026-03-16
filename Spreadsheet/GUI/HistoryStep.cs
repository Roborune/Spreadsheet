// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 3/5/2026 </date>
namespace GUI;

/// <summary>
/// A step in a history chain of cell states.
/// </summary>
public class HistoryStep
{
    /// <summary>
    /// The row of the cell.
    /// </summary>
    public int Row { get; private set; }
    
    /// <summary>
    /// The column of the cell.
    /// </summary>
    public int Col { get; private set; }
    
    /// <summary>
    /// The contents of the cell.
    /// </summary>
    public string Contents { get; private set; }
    
    /// <summary>
    /// The color of the cell.
    /// </summary>
    public string Color { get; private set; }
    
    /// <summary>
    /// Creates a new history step holder.
    /// </summary>
    /// <param name="row">Row of the cell.</param>
    /// <param name="col">Column of the cell.</param>
    /// <param name="contents">Contents of the cell.</param>
    /// <param name="color">Color of the cell.</param>
   
    public HistoryStep(int row, int col, string contents, string color)
    {
        Row = row; 
        Col = col;
        Contents = contents;
        Color = color;
    }
}