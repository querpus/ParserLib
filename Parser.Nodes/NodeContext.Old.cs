using NT = Parser.Nodes.NodeTarget;

namespace Parser.Nodes;

public class OldNodeContext : NodeContext
{
  public void ReplaceParent (INode node, NT target_for_pop = NT.None, NT target_for_push = NT.Parent)
  {
    if (HasParent)
    {
      _ = PopTo(target_for_pop);

      if (IsRoot)
      {
        PushAndAddTo(node, target_for_push);
        Log(MsgClass.GreenInfo, $"Replaced Parent and added to {target_for_push}.", this);
      }
      else
      {
        Log(MsgClass.Warning, "Warning: Context was not at root when pushing a new parent.", this);
        PushAndAddTo(node, target_for_push);
      }
    }
    else
    {
      PushAndAddTo(node, target_for_push);
      Log(MsgClass.GreenInfo, $"Initial Parent set and added to {target_for_push}", this);
    }
  }
}
