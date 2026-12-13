using System;

namespace Specification.ZDoom.Lang.Decorate;

public struct ActorProperty
{
  public string Name { get; }
  public string Value { get; set; }
}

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

public class Actor
{
  public string ClassName { get; set; } = SE;
  public string? ParentName { get; set; }
  public string? ReplacesName { get; set; }
  public int? DoomEdNum { get; set; }

  public Collection<ActorProperty> Properties { get; } = [];
  public Collection<ActorFlag> Flags { get; } = [];
}
