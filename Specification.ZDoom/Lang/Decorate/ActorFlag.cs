using System;

namespace Specification.ZDoom.Lang.Decorate;

public enum IndexMod
{
  AtIndex,
  Before,
  After
}

public abstract class ActorStateObj
{
  public virtual int Index { get; set; }
  public virtual IndexMod Mod { get; set; }
}

public class Frame : ActorStateObj
{
  public char Letter { get; set; }
  public int Duration { get; set; }
  public bool Bright { get; set; }
  public int OffsetX { get; set; }
  public int OffsetY { get; set; }
  public string? Function { get; set; }
  public IEnumerable<string>? FunctionParameters { get; set; }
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
