namespace Parser.Ops;

/// <include file="operation.xml" path="/doc/members/member[@name=&quot;T:Parser.Ops.Operation&quot;]"></include>
/// <summary>Constructs an operation that waits for a specific key press or the enter key.</summary>
[OperationElementName("DebugWaitForInput")]
public class DebugWaitForInputOperation : Operation
{
  [OperationProperty("key", "Keyboard Key")]
  public string? Key { get; set; }

  private ConsoleKey CKey => Enum.Parse<ConsoleKey>(Key ?? "Enter");

  protected override void Execute ()
  {
    ConsoleKeyInfo keyInfo;
    Log(MsgClass.Prompt, $"Press the {Key} key to continue.", this);
    do keyInfo = Console.ReadKey(true);
    while (keyInfo.Key != CKey);
    Status = OpStatus.Pass;
  }
}
