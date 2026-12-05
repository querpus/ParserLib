using Parser;
using Parser.Ops;
using Parser.Tokens;

namespace Specification.XML;

public class EnumerateFactoryOperation<TOut> (SimpleFactory<TOut> factory) : Operation where TOut : notnull
{
  protected SimpleFactory<TOut> Factory { get; } = factory;
  public required string InputKey { get; init; }
  public required string OutputKey { get; init; }
  protected override void Execute ()
  {
    if (Data[InputKey] is IEnumerable<IExtToken> tc)
    {
      Collection<TOut> output = [];
      foreach (IExtToken tok in tc)
      {
        TOut item = Factory.Produce(tok);
        output.Add(item);
      }
      Data[OutputKey] = output;
      Status = OpStatus.Pass;
    }
    else
    {
      throw Err.ThrowBadInput("IEnumerable<IExtToken>", Data[InputKey].TypeName);
    }
  }
}
