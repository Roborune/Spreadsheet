using GUI.Components.Pages;

namespace GUI;

public class HistoryStep
{
    public int Row { get; private set; }
    public int Col { get; private set; }
    public string Contents { get; private set; }
    public string Color { get; private set; }
    
    public HistoryStep(int row, int col, string contents, string  color)
    {
        Row = row; 
        Col = col;
        Contents = contents;
        Color = color;
    }
}