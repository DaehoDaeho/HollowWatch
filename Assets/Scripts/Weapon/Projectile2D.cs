using System;
using UnityEngine;

public class Projectile2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6.0f;
    [SerializeField] private float lifetime = 2.0f;

    private Rigidbody2D rb;
    private int damage;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, int attackDamage)
    {
        damage = attackDamage;
        rb.linearVelocity = direction.normalized * moveSpeed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(hasHit == true)
        {
            return;
        }

        if(collision.gameObject.layer == LayerMask.NameToLayer("Wall") == true)
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        EnemyFollow2D enemy = collision.GetComponent<EnemyFollow2D>();
        if(enemy == null)
        {
            return;
        }

        hasHit = true;
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
