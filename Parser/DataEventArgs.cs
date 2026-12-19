namespace Parser;

public class DataEventArgs : EventArgs
{
  public string? Key { get; set; }
  public object? Data { get; set; }
  public bool IsCursorUpdate { get; set; }
}
