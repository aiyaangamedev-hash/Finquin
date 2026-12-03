using UnityEngine;
using Unity.Cinemachine;

public class Hitbox : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] private int Damage = 10;
    [SerializeField] private CinemachineImpulseSource impulse;
    [SerializeField] private Flash flash;

    private void Awake()
    {
        impulse = GetComponent<CinemachineImpulseSource>();
        flash = GetComponent<Flash>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        if(other.gameObject.layer == LayerMask.NameToLayer("G_Enemy") || other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        return;

        Health health = other.GetComponent<Health>();
        if(health != null && other.gameObject.layer == LayerMask.NameToLayer("player"))
        {
            health.TakeDamage(Damage);
            player.flash.StartFlash();
            impulse.GenerateImpulse();
            

        }
    }
}
