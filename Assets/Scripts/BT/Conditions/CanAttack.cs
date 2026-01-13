using UnityEngine;

public class CanAttack : Node
{
    public Enemy enemy;

    public CanAttack(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public override NodeState Tick()
    {
        return enemy.DistanceToPlayer() <= enemy.attackRange && enemy.IsAttackReady() ? NodeState.Success : NodeState.Failure;
    }
}
