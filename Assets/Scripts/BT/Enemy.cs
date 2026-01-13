using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 20f;
    public float attackRange = 2f;

    private float attackCooldown = 0.5f;
    private float timer = 0f;

    [HideInInspector] public NavMeshAgent agent;
    [HideInInspector] public Animator anim;

    private Node root;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        root = new Selector(new()
        {
            new Sequence(new()
            {
                new CanAttack(this),
                new Attack(this)
            }),
            new Sequence(new()
            {
                new CanChase(this),
                new Chase(this)
            })
        });
    }

    void Update()
    {
        timer += Time.deltaTime;
        root.Tick();
    }

    public bool IsAttackReady()
    {
        return timer >= attackCooldown;
    }

    public void ConsumeAttackCooldown()
    {
        timer = 0f;
    }


    public float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }
}
