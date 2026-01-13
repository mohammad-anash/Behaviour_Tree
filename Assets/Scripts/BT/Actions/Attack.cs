using UnityEngine;

public class Attack : Node
{
    public Enemy enemy;

    public Attack(Enemy enemy)
    {
        this.enemy = enemy;
    }


    public override NodeState Tick()
    {
        enemy.anim.SetBool("IsRun", false);
        enemy.anim.SetBool("IsAttack", true);
        return NodeState.Running;
    }
}
