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

public abstract class ActorStateObj : IComparable<ActorStateObj>
{
  public int Index { get; }
  public virtual IndexMod Modifier { get; }
  public abstract int Length { get; }
  public int CompareTo (ActorStateObj? other)
  {
    int result = Index.CompareTo(other?.Index);

    if (result != 0)
      return result;

    bool otherBefore = other?.Modifier.HasFlag(IndexMod.Before) ?? false;
    bool otherAfter = other?.Modifier.HasFlag(IndexMod.After) ?? false;
    bool thisBefore = Modifier.HasFlag(IndexMod.Before);
    bool thisAfter = Modifier.HasFlag(IndexMod.After);

    if (result == 0)
    {
      if (otherBefore && !thisBefore)
        return 1;

      if (otherAfter && !thisAfter)
        return -1;
    }

    return result;
  }
}

public class StateCommand : ActorStateObj
{
  public override IndexMod Modifier => IndexMod.After | IndexMod.NoIncrement;
  public override int Length => 0;
}

public class StateLabel : ActorStateObj
{
  public override IndexMod Modifier => IndexMod.Before | IndexMod.NoIncrement;
  public override int Length => 0;
  public required string Name { get; set; }
  public string? FallThroughTo { get; set; }
}

public abstract class FrameDef : ActorStateObj
{
  public override IndexMod Modifier => IndexMod.AtIndex;
  public required string Sprite { get; set; }
  public int Duration { get; set; }
  public bool Bright { get; set; }
  public int OffsetX { get; set; }
  public int OffsetY { get; set; }
  public string? Function { get; set; }
  public IEnumerable<string>? FunctionParameters { get; set; }
}

public class Frame : FrameDef
{
  public override int Length => 1;
  public char FrameLetter { get; set; }
}

public class FrameSet : FrameDef
{
  public override int Length => FrameLetters.Length;
  public required string FrameLetters { get; set; }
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
