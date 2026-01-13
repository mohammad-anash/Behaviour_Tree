using System.Collections.Generic;

public class Selector : Node
{
    private List<Node> children;

    public Selector(List<Node> children)
    {
        this.children = children;
    }

    public override NodeState Tick()
    {
        foreach (Node child in children)
        {
            NodeState result = child.Tick();

            if (result == NodeState.Running)
                return NodeState.Running;

            if (result == NodeState.Success)
                return NodeState.Success;
        }

        return NodeState.Failure;
    }
}
