namespace Specification.ZDoom.Lang.Decorate;

public class Actor
{
  public string ClassName { get; set; } = SE;
  public string? ParentName { get; set; }
  public string? ReplacesName { get; set; }
  public int? DoomEdNum { get; set; }

  public Collection<ActorProperty> Properties { get; } = [];
  public Collection<ActorFlag> Flags { get; } = [];
  public Collection<ActorStateObj> StateObjects { get; } = [];
}
