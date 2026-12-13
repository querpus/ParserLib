namespace Parser.Ops;

/// <summary>The interface for having an operation validate itself when the strategy is loaded.</summary>
public interface IValidateOperation
{
  /// <summary>This does not return if validation fails.</summary>
  void Validate ();
}
