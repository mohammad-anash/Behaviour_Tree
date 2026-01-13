using UnityEngine;

public class CanChase : Node
{
    public Enemy enemy;

    public CanChase(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public override NodeState Tick()
    {
        return enemy.DistanceToPlayer() <= enemy.chaseRange ? NodeState.Success : NodeState.Failure;
    }
}
