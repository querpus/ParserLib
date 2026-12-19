using Common.Extensions;

using Parser.Condition;
using Parser.Ops;

namespace ParserInterface;

public static class OperationExt
{
  extension(IOperation operation)
  {
    public TreeNode GetTreeNode ()
    {
      TreeNode node = new(operation.TypeName) { Tag = operation };

      if (operation is IfOperation ifOp)
      {
        node.Name = "If Block";
        foreach (IfBlockConditional option in ifOp.Options)
        {
          string name = option.Condition is null ? "Else" : "If (" + option.Condition + ")";

          TreeNode ifnode = new(name) { Tag = option };

          option.Operations.Foreach(o => _ = ifnode.Nodes.Add(GetTreeNode(o)));

          _ = node.Nodes.Add(ifnode);
        }
      }
      else if (operation is LoopOperation loopOp)
      {
        loopOp.Operations.Foreach(o => _ = node.Nodes.Add(GetTreeNode(o)));
      }
      return node;
    }
  }
}
