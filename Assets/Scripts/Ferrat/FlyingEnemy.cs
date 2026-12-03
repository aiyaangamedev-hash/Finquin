using UnityEngine;

public class FlyingEnemy : MonoBehaviour
{
    [SerializeField] public Transform pointA;
    [SerializeField] public Transform pointB;


    public Transform playerTarget;
    public Flash flash;
    
    [SerializeField]private CircleCollider2D collider2D;
    public Vector2 Target { get; set; }

    public int FacingDirection {get; private set;} = 1;
    public Health health;
    public FlyingEnemyStateMachine stateMachine;

    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer srer;

    public Animator Anim => anim;
    public Rigidbody2D Rb => rb;
    public SpriteRenderer Sprite => srer;

    public FlyEnemyRoam FlyEnemyRoamState { get; private set; }   
    public FlyEnemyChase FlyEnemyChaseState { get; private set; }
    public FlyEnemyDeath FlyEnemyDeathState { get; private set; }
    public FlyEnemyDamage FlyEnemyDamageState { get; private set; }
    public FlyEnemyIdle FlyEnemyIdleState { get; private set; }
    public FlyEnemyAttack FlyEnemyAttackState { get; private set; }



    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        srer = GetComponent<SpriteRenderer>();
        collider2D = GetComponent<CircleCollider2D>();
        stateMachine = new FlyingEnemyStateMachine();
        flash = GetComponent<Flash>();
        

        health = GetComponent<Health>();
        health.OnDamage+= HandleDamage;
        health.OnDeath += HandleDeath;

        FlyEnemyChaseState = new FlyEnemyChase(this , stateMachine , "Chase");
        FlyEnemyRoamState = new FlyEnemyRoam(this, stateMachine , "Roam");
        FlyEnemyDeathState = new FlyEnemyDeath(this, stateMachine ,"Death");
        FlyEnemyDamageState = new FlyEnemyDamage(this, stateMachine , "Damage");
        FlyEnemyIdleState = new FlyEnemyIdle(this, stateMachine , "Idle");
        FlyEnemyAttackState = new FlyEnemyAttack(this, stateMachine, "Attack");
    }

    private void Start()
    {
        playerTarget = null;
        Target = pointA.position;
        stateMachine.Initialize(FlyEnemyRoamState);
    }

    public void Update()
    {
        stateMachine.CurrentState.LogicUpdate();
    }

    public void FixedUpdate()
    {
        stateMachine.CurrentState.PhysicsUpdate();
    }

    public void MOVE(Vector2 direction , float speed)
    {
        CheckFacingDirection(direction.x);
        rb.linearVelocity = direction.normalized * speed;
    }

    public void CheckFacingDirection(float moveX)
    {
        if(moveX > 0)
        {
            FacingDirection = -1;
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if(moveX <= 0)
        {
            FacingDirection = 1;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    private void HandleDamage()
    {
        stateMachine.ChangeState(FlyEnemyDamageState);
    }

    private void HandleDeath()
    {
        stateMachine.ChangeState(FlyEnemyDeathState);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
     if (other.CompareTag("Player"))
        {
          playerTarget = other.transform;
        
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
     
      if (other.CompareTag("Player"))
       {
          playerTarget = null;
         
       }
    }

      public void GetKnockBack(Transform damagesource, float knockbackthrust)
    {
        float directionX = Mathf.Sign(transform.position.x - damagesource.position.x);
        Vector2 knockback = new Vector2(directionX, 0f) * knockbackthrust;
        rb.AddForce(knockback, ForceMode2D.Impulse);
        CheckFacingDirection(-directionX);
    }
}
