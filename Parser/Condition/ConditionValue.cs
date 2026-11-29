namespace Parser.Condition;

public class ConditionValue (KeyOption type, string? data) : IValueNode, IEquatable<IValueNode>, IEquatable<ConditionValue>
{
  public string? Data { get; set; } = data;
  public KeyOption Type { get; } = type;
  public bool IsOperator => Type > KeyOption.OpStart;
  public int? IntValue => int.TryParse(Data, out int val) ? val : null;
  public decimal? DecValue => decimal.TryParse(Data, out decimal val) ? val : null;
  public string? StrValue => Type is KeyOption.Literal ? Data : null;
  public dynamic? Value => Data;
  public override string ToString () => $"{Type}: {Data ?? "<null>"}";

  public override bool Equals (object? obj) => obj is IValueNode cv && Equals(cv);
  public override int GetHashCode () => HashCode.Combine(Type, Data);
  public bool Equals (IValueNode? other) => Type == other?.Type && Value == other?.Value;
  bool IEquatable<ConditionValue>.Equals (ConditionValue? other) => Equals(other);

  public static bool operator == (ConditionValue left, IValueNode right) => left.Equals(right);
  public static bool operator != (ConditionValue left, IValueNode right) => !(left == right);
}
