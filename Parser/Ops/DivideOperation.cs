#pragma warning disable IDE0060 // Remove unused parameter

using static Parser.OpStatus;

namespace Parser.Ops;

/// <summary>Divides 2 integers to find the quotient.</summary>
[OperationElementName("Divide")]
public class DivideOperation : Operation
{
  [OperationAttributeName("divisor_var")]
  public string? DivisorKey { get; set; }
  [OperationAttributeName("dividend_var")]
  public string? DividendKey { get; set; }
  [OperationAttributeName("output_var")]
  public string? OutputKey { get; set; }
  [OperationAttributeName("divisor")]
  public int Divisor { get; set; }
  [OperationAttributeName("dividend")]
  public int Dividend { get; set; }

  protected override void Execute ()
  {
    if (DivisorKey is not null)
    {
      Divisor = Data[DivisorKey] is int dvs ? dvs : throw Err.ThrowBadInput("int", $"{Data[DivisorKey].GetType()}");
    }

    Dividend = Data[DividendKey] is int dvd ? dvd : throw Err.ThrowBadInput("int", $"{Data[DividendKey].GetType()}");

    if (Divisor == 0)
      throw Err.ThrowBadResult("Cannot divide by zero.");

    int quotient = Dividend / Divisor;
    Data[OutputKey] = quotient;
    Log(MsgClass.Debug, $"{Dividend} / {Divisor} = {quotient}", this);
    Status = Pass;
  }
}
