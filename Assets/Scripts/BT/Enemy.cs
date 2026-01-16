using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public Transform player;

    public float chaseRange = 20f;
    public float attackRange = 2f;

    public NavMeshAgent agent;
    public Animator anim;

    [HideInInspector] public bool isAttacking;

    private Node root;

    void Awake()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        anim = GetComponent<Animator>();

        root = new Selector(new()
        {
            new Sequence(new()
            {
                new CanAttack(this),
                new Attack(this),
            }),
            new Sequence(new()
            {
                new CanChase(this),
                new Chase(this),
            })
        });
    }

    void Update()
    {
        root?.Tick();
    }

    public float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }


    public void EndAttack()
    {
        isAttacking = false;
        anim.SetBool("IsAttack", false);
    }
}
