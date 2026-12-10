namespace Specification.ZDoom.Lang.Decorate;

public struct ActorProperty
{
  public string Name { get; }
  public string Value { get; set; }
}

public struct ActorFlag
{
  public string Name { get; }
  public bool Value { get; set; }
}

public class Actor
{
  public Collection<ActorProperty> Properties { get; } = [];
}
