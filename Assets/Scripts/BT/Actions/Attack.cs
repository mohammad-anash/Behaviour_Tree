public class Attack : Node
{
    public Enemy enemy;

    public Attack(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public override NodeState Tick()
    {
        // If attack just started
        if (!enemy.isAttacking)
        {
            enemy.isAttacking = true;
            enemy.anim.SetBool("IsRun", false);
            enemy.anim.SetBool("IsAttack", true);
        }

        // While animation is playing
        if (enemy.isAttacking)
            return NodeState.Running;

        // Animation finished → BT can move on
        return NodeState.Success;
    }
}
