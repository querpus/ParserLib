using Parser.Condition;

namespace Parser.Ops;

public class IfOperation : Operation
{
  public Collection<IfBlockConditional> Options { get; init; } = [];

  protected override void Execute ()
  {
    OperationStrategy? choice = null;
    foreach (var option in Options)
    {
      if (option.Condition is not null)
      {
        ParsedExpression expr = new(option.Condition);
        object? result = expr.Evaluate(Data);

        if (result is true)
        {
          choice = [.. option.Operations];
          break;
        }
      }
      else
      {
        choice = [.. option.Operations];
        break;
      }
    }

    if (choice is not null)
      Status = Parser.EnterStrategy(choice);
  }
}
