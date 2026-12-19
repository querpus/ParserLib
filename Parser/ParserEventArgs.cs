namespace Parser;

public class ParserEventArgs : EventArgs
{
  public int OpIndex { get; set; }
  public int NextOpIndex { get; set; }
  public IOperation? CurrentOperation { get; set; }
  public OperationStrategy? CurrentStrategy { get; set; }
  public DataStore? CurrentData { get; set; }
  public OpStatus LastStatus { get; set; }
}
