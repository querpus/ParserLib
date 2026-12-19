namespace Specification.ZDoom.Lang.UDMF;

public class MapThing
{
  public int ID { get; set; }
  public decimal X { get; set; }
  public decimal Y { get; set; }
  public int Angle { get; set; }
  public int Type { get; set; }
  public bool[] Skill { get; set; } = [false, false, false, false, false, false, false, false];
  public bool[] Class { get; set; } = [false, false, false, false, false, false, false, false];
}

public class MapVertex
{
  public int ID { get; set; }
  public decimal X { get; set; }
  public decimal Y { get; set; }
}

public class MapLineDef
{
  public int ID { get; set; }
  public int V1 { get; set; }
  public int V2 { get; set; }
  public int SideFront { get; set; }
  public int SideBack { get; set; }
  public bool Blocking { get; set; }
  public bool TwoSided { get; set; }
  public int Special { get; set; }
  public bool PlayerUse { get; set; }
  public int[] Arg { get; set; } = [0, 0, 0, 0, 0];
  public string[] ArgStr { get; set; } = [SE, SE, SE, SE, SE];
}
