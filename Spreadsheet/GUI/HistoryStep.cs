using GUI.Components.Pages;

namespace GUI;

public class HistoryStep
{
    public int Row { get; private set; }
    public int Col { get; private set; }
    public string Contents { get; private set; }
    
    public HistoryStep(int row, int col, string contents)
    {
        Row = row; 
        Col = col;
        Contents = contents;
    }
}