namespace Parser.Exceptions;

/// <summary>Represents an exception that is thrown when there is an error parsing a Spec.</summary>
public class InvalidDefinitionException : OperationException
{
  /// <summary>Creates a generic error message.</summary>
  public InvalidDefinitionException () : base("Error in Spec Definition.") { }
  public InvalidDefinitionException (string? message) : base(message) { }
  /// <summary>Creates a specific error message and references another <see cref="Exception"/>.</summary>
  /// <param name="message">The message to display.</param>
  /// <param name="innerException">The inner <see cref="Exception"/>.</param>
  public InvalidDefinitionException (string? message, Exception? innerException) : base(message, innerException) { }
}
