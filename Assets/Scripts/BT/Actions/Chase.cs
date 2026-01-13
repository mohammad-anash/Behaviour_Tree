using UnityEngine;

public class Chase : Node
{
    public Enemy enemy;

    public Chase(Enemy enemy)
    {
        this.enemy = enemy;
    }


    public override NodeState Tick()
    {
        enemy.anim.SetBool("IsRun", true);
        enemy.agent.SetDestination(enemy.player.position);
        return NodeState.Running;
    }
}
