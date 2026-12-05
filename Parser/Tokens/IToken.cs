#pragma warning disable CA1710 // Identifiers should have correct suffix

namespace Parser.Tokens;

public interface IExtToken : IEquatable<IExtToken>, Nodes.IToken
{
  //Spec Spec { get; }
  /// <summary>Assigned at match, cleared if match fails, kept if passes.</summary>
  //TokenRef? AssignTo { get; set; }
  string ToString (int indent);
}
