

public class CanAttack : Node
{
    public Enemy enemy;


    public CanAttack(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public override NodeState Tick()
    {
        return enemy.DistanceToPlayer() <= enemy.attackRange ? NodeState.Success : NodeState.Failure;
    }
}