using UnityEngine;
using System.Collections.Generic;

public class AttackManager : MonoBehaviour
{
    public static AttackManager Instance { get; private set;}
    [SerializeField] private float MaxEnemies;
    private readonly List<Enemy> attackers = new List<Enemy>();

    private void Awake()
    {
        Instance = this;
    }

    public bool RequestSlot(Enemy enemy)
    {
        attackers.RemoveAll(e => e == null);

        attackers.Contains(enemy); return true;

        if(attackers.Count < MaxEnemies)
        {
            attackers.Add(enemy);
        }

        return false;
        
    }
    public void ReleaseSlot(Enemy enemy)
    {
        attackers.Remove(enemy);
    }
}
