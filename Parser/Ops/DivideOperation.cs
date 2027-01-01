#pragma warning disable IDE0060 // Remove unused parameter

using static Parser.OpStatus;

namespace Parser.Ops;

/// <summary>Divides 2 integers to find the quotient.</summary>
[OperationElementName("Divide")]
public class DivideOperation : Operation
{
  [OperationProperty("divisor_var", "Divisor Key")]
  public string? DivisorKey { get; set; }
  [OperationProperty("dividend_var", "Dividend Key")]
  public string? DividendKey { get; set; }
  [OperationProperty("output_var", "Output Key")]
  public string? OutputKey { get; set; }
  [OperationProperty("divisor", "Divisor", 0)]
  public int Divisor { get; set; }
  [OperationProperty("dividend", "Dividend", 0)]
  public int Dividend { get; set; }

  protected override void Execute ()
  {
    int divisor = Divisor, dividend = Dividend;

    if (DivisorKey is not null)
    {
      divisor = Data[DivisorKey] is int dvs ? dvs : throw Err.ThrowBadInput("int", $"{Data[DivisorKey].GetType()}");
    }

    if (DividendKey is not null)
    {
      dividend = Data[DividendKey] is int dvd ? dvd : throw Err.ThrowBadInput("int", $"{Data[DividendKey].GetType()}");
    }

    if (divisor == 0)
      throw Err.ThrowBadResult("Cannot divide by zero.");

    int quotient = dividend / divisor;
    Data[OutputKey] = quotient;
    Log(MsgClass.Debug, $"{dividend} / {divisor} = {quotient}", this);
    Status = Pass;
  }
}
