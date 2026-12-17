using System;

namespace Specification.ZDoom.Lang.Decorate;

public struct ActorFlag : IEquatable<ActorFlag>
{
  public string Name { get; }
  public bool Value { get; set; }

  public readonly bool Equals (ActorFlag other) => Name.Like(other.Name) && Value == other.Value;

  public override readonly bool Equals (object? obj) => obj is ActorFlag actorFlag && Equals(actorFlag);
  public override readonly int GetHashCode () => HashCode.Combine(Name, Value);

  public static bool operator == (ActorFlag left, ActorFlag right) => left.Equals(right);
  public static bool operator != (ActorFlag left, ActorFlag right) => !(left == right);
}
