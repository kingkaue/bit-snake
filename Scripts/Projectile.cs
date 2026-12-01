using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float deactivateDelay = 3f;    // Seconds before the projectile auto-returns to pool
    public float Damage { get; set; }
    private IObjectPool<Projectile> projectilePool;
    public IObjectPool<Projectile> ProjectilePool { set => projectilePool = value; }

    // Flag to prevent double release when multiple colliders detect the same hit
    private bool bIsReleased = false;
    public void SetIsReleased(bool value) => bIsReleased = value;

    // Called when the projectile hits an enemy
    // Stops movement and returns it to the pool
    public void OnHit()
    {
        if (bIsReleased) return;
        bIsReleased = true;
        StopAllCoroutines();
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;
        projectilePool.Release(this);
    }

    // Starts the auto-deactivate timer after the projectile is fired
    public void Deactivate()
    {
        StartCoroutine(DeactivateCoroutine(deactivateDelay));
    }

    // Returns the projectile to the pool after a delay
    IEnumerator DeactivateCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        OnHit();
    }
}