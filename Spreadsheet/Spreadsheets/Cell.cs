// <authors> Josh Verhaaren u1050949 </authors>
// <date> 2/11/2026 </date>


namespace Spreadsheets;

using System.Text.Json.Serialization;
using Formula;

/// <summary>
/// Represents a cell within a spreadsheet.
/// </summary>
public class Cell
{
    /// <summary>
    /// The contents of the cell.
    /// </summary>
    [JsonIgnore]
    public object Contents
    {
        get;
        internal set
        {
            StringValue = value is Formula f ? $"={f}" : value.ToString() ?? "";
            field = value;
        }
    } = DefaultValue;

    /// <summary>
    /// The value of the cell.
    /// </summary>
    [JsonIgnore]
    public object Value { get; internal set; } = DefaultValue;

    /// <summary>
    /// The string value of the cell.
    /// </summary>
    [JsonInclude]
    public string StringValue { get; set; } = "";

    /// <summary>
    /// Whether the cell is considered empty.
    /// </summary>
    [JsonIgnore]
	public bool IsEmpty => Contents == DefaultValue;

    /// <summary>
    /// The default value of an empty cell. This is an empty string.
    /// </summary>
    public static readonly object DefaultValue = "";
}