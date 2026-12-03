using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;
    [SerializeField] public Enemy enemy;
    [SerializeField] public Flash flash;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private GameObject slash1Prefab;
    [SerializeField] private GameObject slash2Prefab;
    [SerializeField] private GameObject slash3Prefab;   
    [SerializeField] private float invulnerableTime = 0.04f;
    public bool ShouldKnockback { get; set; }

    public static Player Instance;
    public Transform damageSource;
    
    private float lastHitTime = -100f;

    public PlayerStateMachine StateMachine { get; private set; }
    

    public Animator Anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public SpriteRenderer srer { get; private set; }
    public CapsuleCollider2D ccd { get; private set; }

    public PlayerIdle IdleState { get; private set; }
    public PlayerMove MoveState { get; private set; }
    public PlayerJump JumpState { get; private set; }
    public PlayerDash DashState { get; private set; }
    public AttackCombo AttackState { get; private set; }
    public Attack1 Attack1State { get; private set; }
    public Attack2 Attack2State { get; private set; }
    public Attack3 Attack3State { get; private set; }

    public PlayerDamage DamageState { get; private set; }
    public PlayerDeath DeathState {get; private set; }
    public Vector2 MoveInput { get; private set; }

    public bool JumpPressed { get; private set; }
    public bool DashPressed { get; private set; }
    public bool AttackPressed { get; private set; }

    public int FacingDirection = 1;
    public Health health;

    [Header("Dash")]
    public float dashCooldown = 3.5f;
    public float lastDashTime = -100f;
    private float groundCheckDistance = 1.5f;

    private bool airDashUsed = false;



    private void Awake()
    {
        Instance = this;
        Anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        srer = GetComponent<SpriteRenderer>();
        ccd = GetComponent<CapsuleCollider2D>();
        health = GetComponent<Health>();
        flash = GetComponent<Flash>();

        health.OnDamage+= HandleDamage;
        health.OnDeath += HandleDeath;

        Instance = this;


        StateMachine = new PlayerStateMachine();
        IdleState = new PlayerIdle(this, StateMachine, playerData, "Idle");
        MoveState = new PlayerMove(this, StateMachine, playerData, "Move");
        JumpState = new PlayerJump(this, StateMachine, playerData, "Jump");
        DashState = new PlayerDash(this, StateMachine, playerData, "Dash");
        AttackState = new AttackCombo(this, StateMachine, playerData, "Attack");
        Attack1State = new Attack1(this, StateMachine, playerData, "Attack1");
        Attack2State = new Attack2(this, StateMachine, playerData, "Attack2");
        Attack3State = new Attack3(this, StateMachine, playerData, "Attack3");
        DeathState = new PlayerDeath(this, StateMachine, playerData, "Death");
        DamageState = new PlayerDamage(this, StateMachine, playerData, "Damage");
        
    }

    private void Start()
    {
        StateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        
        if (GroundCheck())
        {
            airDashUsed = false;
        }

        StateMachine.CurrentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }

    private void OnMove(InputValue value)
    {
        MoveInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed && GroundCheck())
        {
            JumpPressed = true;
        }
    }

    private void OnAttack(InputValue value)
    {
        if(value.isPressed){
            AttackPressed = true;
        }
    }
    public void ResetAttackInput()
    {
      AttackPressed = false;
    }

   private void OnDash(InputValue value)
    {
     if (value.isPressed && CanDash())
      {
         DashPressed = true;
      }
    }

    public bool CanDash()
    {
        bool cooldownDone = Time.time >= lastDashTime + dashCooldown;
        bool airDashAvailable = GroundCheck() || !airDashUsed;

        return cooldownDone && airDashAvailable;
    }

    public void DashStarted()
    {
    
        if (!GroundCheck())
        {
            airDashUsed = true;
        }

        DashPressed = false;
    }

    public void DashFinished()
    {
        lastDashTime = Time.time;
    }

    public bool GroundCheck()
{
    RaycastHit2D ray = Physics2D.Raycast(transform.position , Vector2.down , groundCheckDistance , LayerMask.GetMask("Ground"));
    return ray.collider != null;
}

    public void SetVelocity(float velocity)
    {
        rb.linearVelocity = new Vector2(velocity, rb.linearVelocity.y);
    }

    public void SetVelocityY(float velocity)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, velocity);
    }

    public void SetDashVelocity(float velocity)
    {
        rb.linearVelocity = new Vector2(velocity, 0f);
    }

    public void CheckFacingDirection(float moveX)
    {
        if (moveX < 0)
        {
            srer.flipX = true;
            FacingDirection = -1;
        }
        else if (moveX > 0)
        {
            srer.flipX = false;
            FacingDirection = 1;
        }
    }

    public void ResetJumpInput()
    {
        JumpPressed = false;
    }

    public void ResetDashInput()
    {
        DashPressed = false;
    }

    public void SpawnSlash1()
    {
        GameObject slash = Instantiate(slash1Prefab, attackPoint.position, attackPoint.rotation);
        if(FacingDirection == -1)
        {
            slash.transform.localScale = new Vector3(-1,1,1);
        }
    }

    public void SpawnSlash2()
    {
        GameObject slash2 = Instantiate(slash2Prefab, attackPoint.position, attackPoint.rotation);
        if(FacingDirection == -1)
        {
            slash2.transform.localScale = new Vector3(-1,1,1);
        }
    }

    public void SpawnSlash3()
    {
         GameObject slash3 = Instantiate(slash3Prefab, attackPoint.position, attackPoint.rotation);
        if(FacingDirection == -1)
        {
            slash3.transform.localScale = new Vector3(-1,1,1);
        }
    }

    private void HandleDamage()
    {
        StateMachine.ChangeState(DamageState);
    }

    private void HandleDeath()
    {
        StateMachine.ChangeState(DeathState);
    }

     public void GetKnockBack(Transform source, float thrust)
    {
        float dir = Mathf.Sign(transform.position.x - source.position.x);
        rb.linearVelocity = new Vector2(dir * thrust, rb.linearVelocity.y);
    }

    public void GetSpikeKnockBack(float knockbackthrust)
    {
        Vector2 knockback = new Vector2(0, 2f) * knockbackthrust;
        rb.AddForce(knockback , ForceMode2D.Impulse);

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (Time.time < lastHitTime + invulnerableTime) return;

        int layer = collision.gameObject.layer;

        if (layer == LayerMask.NameToLayer("Enemy") || layer == LayerMask.NameToLayer("Hazard") || layer == LayerMask.NameToLayer("G_Enemy"))
        {
            lastHitTime = Time.time;
            damageSource = collision.transform; 
            flash.StartFlash();
            health.TakeDamage(5);
        }
    }

}