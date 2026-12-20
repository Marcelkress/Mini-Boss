using System;
using UnityEngine;

public class BossAnimEvents : MonoBehaviour
{
    public Transform attackOriginPoint;
    public float attackRadius;
    public LayerMask playerLayer;
    public AudioClip attackClip, missClip;

    private AudioSource source;

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    public void Attack(int damage)
    {
        Collider2D col = Physics2D.OverlapCircle(attackOriginPoint.position, attackRadius, playerLayer);
        
        if (col != null)
        {
            if(col.TryGetComponent(out PlayerHealth pl))
            {
                pl.TakeDamage(damage);
                source.PlayOneShot(attackClip);
            }
        }
        else
        {
            source.PlayOneShot(missClip);
        }
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackOriginPoint.position, attackRadius);
    }
}
