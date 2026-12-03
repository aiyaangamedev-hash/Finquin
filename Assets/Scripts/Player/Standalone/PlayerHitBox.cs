using UnityEngine;
using Unity.Cinemachine;

public class PlayerHitBox : MonoBehaviour
{
    [SerializeField] private int Damage = 10;
    [SerializeField] private CinemachineImpulseSource impulse;

    private void Awake()
    {   
        impulse = GetComponent<CinemachineImpulseSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.isTrigger)
            return;

        if (other.gameObject.layer == LayerMask.NameToLayer("player"))
        return;    

        Health health = other.GetComponent<Health>();
        if(health != null)
        {
            health.TakeDamage(Damage);

            if (Player.Instance.ShouldKnockback)
            {
                Enemy enemy = other.GetComponent<Enemy>();

                if (enemy != null)
                {
                    
                    enemy.knockback(12f, Player.Instance.transform);
                }
            }
            impulse.GenerateImpulse();
        }
    }

}
