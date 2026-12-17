namespace Specification.ZDoom.Lang.UDMF;

public class MapThing
{
  public decimal X { get; set; }
  public decimal Y { get; set; }
  public int Angle { get; set; }
  public int Type { get; set; }
  public bool[] Skill { get; set; } = [false, false, false, false, false, false, false, false];
  public bool[] Class { get; set; } = [false, false, false, false, false, false, false, false];
}
