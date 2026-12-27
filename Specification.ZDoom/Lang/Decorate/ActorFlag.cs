using System;

namespace Specification.ZDoom.Lang.Decorate;

[Flags]
public enum IndexMod
{
  AtIndex = 0,
  Before = 1,
  After = 2,
  NoIncrement = 4
}

public abstract class ActorStateObj
{
  public virtual int Index { get; set; }
  public virtual IndexMod Mod { get; set; }
}

public class Frame : ActorStateObj
{
  public override IndexMod Mod { get; set => object.DoNothing(); } = IndexMod.AtIndex;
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
