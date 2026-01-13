using System.Collections.Generic;

public class Sequence : Node
{
    private List<Node> children;

    public Sequence(List<Node> children)
    {
        this.children = children;
    }

    public override NodeState Tick()
    {
        foreach (var child in children)
        {
            NodeState result = child.Tick();

            if (result == NodeState.Failure)
                return NodeState.Failure;

            if (result == NodeState.Running)
                return NodeState.Running;
        }

        return NodeState.Success;
    }
}
