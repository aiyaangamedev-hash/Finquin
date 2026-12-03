using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] public Transform Weaponcollider;
    [SerializeField] public CapsuleCollider2D ccdd;
    [SerializeField] public Flash flash;
    public Transform playerTarget;
    public Transform target;
    private static Enemy Instance;


    public int FacingDirection { get; private set; } = -1;
    public int normalsortingorder;

    private Health health;

    public EnemyStateMachine stateMachine;

    private Rigidbody2D rbe;
    private Animator anime;
    private SpriteRenderer semy;

    public Rigidbody2D Rb => rbe;
    public Animator Anim => anime;
    public SpriteRenderer Sprite => semy;
    

    public EnemyRoam EnemyRoamState { get; private set; }
    public EnemyChase ChaseState {get; private set;}
    public EnemyAttack AttackState { get; private set;}
    public EnemyIdle IdleState { get; private set;}
    public EnemyHurt EnemyHurtState { get; private set;}
    public EnemyDeath EnemyDeathState { get; private set;} 

    public Transform PointA => pointA;
    public Transform PointB => pointB;

    private void Awake()
    {
        health = GetComponent<Health>();
        health.OnDamage+= HandleDamaged;
        health.OnDeath += HandleDeath;

        
       
        rbe = GetComponent<Rigidbody2D>();
        anime = GetComponent<Animator>();
        semy = GetComponent<SpriteRenderer>();
        ccdd =GetComponent<CapsuleCollider2D>();
        flash = GetComponent<Flash>();

        stateMachine = new EnemyStateMachine();
        EnemyRoamState = new EnemyRoam(this, stateMachine, enemyData, "Roam");
        ChaseState = new EnemyChase( this, stateMachine, enemyData, "Chase" );
        AttackState = new EnemyAttack( this, stateMachine, enemyData, "Attack");
        IdleState = new EnemyIdle( this, stateMachine, enemyData, "Idle");
        EnemyHurtState = new EnemyHurt(this, stateMachine, enemyData, "Hurt");
        EnemyDeathState = new EnemyDeath(this, stateMachine, enemyData, "Death");

    }

    private void Start()
    {
        playerTarget = null;
        target = pointA;
        normalsortingorder = semy.sortingOrder;
        stateMachine.Initialize(EnemyRoamState);
    }

    private void Update()
    {
        stateMachine.CurrentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        stateMachine.CurrentState.PhysicsUpdate();
    }

    public void Move(float velocity)
    {
        rbe.linearVelocity = new Vector2(velocity, rbe.linearVelocity.y);
    }

    public void CheckFacingDirection(float moveX)
    {
        if (moveX > 0)
        {
            semy.flipX = true;
            FacingDirection = -1;
            Weaponcollider.transform.rotation = Quaternion.Euler(0,-180, 0);

        }
        else if (moveX < 0)
        {
            semy.flipX = false;
            FacingDirection = 1;
            Weaponcollider.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            playerTarget = other.transform;
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        return;
       
        if (!ccdd.IsTouching(other))
            playerTarget = null;
    }
    public void SetSorting()
    {
        semy.sortingOrder = normalsortingorder + 10;
    }
    public void ResetSort()
    {
        semy.sortingOrder = normalsortingorder;
    }
    private void HandleDamaged()
    {
        flash.StartFlash();
        stateMachine.ChangeState(EnemyHurtState);
    }
    private void HandleDeath()
    { 
        stateMachine.ChangeState(EnemyDeathState);
    }
    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    public void ColliderActiveEvent()
    {
        Weaponcollider.gameObject.SetActive(true);
    }

    public void ColliderDeactiveEvent()
    {
        Weaponcollider.gameObject.SetActive(false);
    }

    public void knockback(float thrust, Transform damagesource)
    {
        float dir = Mathf.Sign(transform.position.x - damagesource.position.x);
        rbe.linearVelocity = new Vector2(dir * thrust, rbe.linearVelocity.y);
    }

    

    
}