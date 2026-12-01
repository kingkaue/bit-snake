using UnityEngine;
using UnityEngine.Pool;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;

// Turret attached to the player snake that automatically targets and shoots the nearest enemy
public class Turret : MonoBehaviour
{
    [SerializeField] private Transform muzzleTransform;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float bulletDamage = 10f;
    [SerializeField] private float bulletSpeed = 500f;
    [SerializeField] private float fireRate = 4f;    // Seconds between shots
    [SerializeField] private float range = 10f;
    [SerializeField] private LayerMask enemyLayer;
    private Transform currentTarget;

    private float shootTimer = 0.0f;
    private Stats playerStats;
    
    private IObjectPool<Projectile> projectilePool;
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;

    void Awake()
    {
        projectilePool = new ObjectPool<Projectile>(CreateProjectile, OnGetFromPool, OnReleaseToPool,
            OnDestroyPooledObject, true, defaultCapacity, maxSize);
    }

    void Update()
    {
        HandleShoot();
    }

    // Subscribe to player movement so target search runs once per snake step, not every frame
    void OnEnable()
    {
        InitializeStats();
        
        PlayerSnakeMovement.Instance.OnMove += FindClosestEnemy;
        PlayerStatManager.Instance.OnBulletDamageUpgrade += ApplyBulletDamageUpgrade;
        PlayerStatManager.Instance.OnBulletSpeedUpgrade += ApplyBulletSpeedUpgrade;
        PlayerStatManager.Instance.OnFireRateUpgrade += ApplyFireRateUpgrade;
        PlayerStatManager.Instance.OnRangeUpgrade += ApplyRangeUpgrade;
    }

    void OnDisable()
    {
        PlayerSnakeMovement.Instance.OnMove -= FindClosestEnemy;
        
        PlayerStatManager.Instance.OnBulletDamageUpgrade -= ApplyBulletDamageUpgrade;
        PlayerStatManager.Instance.OnBulletSpeedUpgrade -= ApplyBulletSpeedUpgrade;
        PlayerStatManager.Instance.OnFireRateUpgrade -= ApplyFireRateUpgrade;
        PlayerStatManager.Instance.OnRangeUpgrade -= ApplyRangeUpgrade;
    }

    private void InitializeStats()
    {
        playerStats = PlayerStatManager.Instance.GetPlayerStats();
        bulletDamage = playerStats.GetStat(Stat.bulletDamage);
        bulletSpeed = playerStats.GetStat(Stat.bulletSpeed);
        fireRate = playerStats.GetStat(Stat.fireRate);
        range = playerStats.GetStat(Stat.range);
    }

    // Finds the nearest enemy within range
    // Skips the search if the current target is still valid
    private void FindClosestEnemy()
    {
        // Checks if the current target is still within range and still active
        if (currentTarget != null && currentTarget.gameObject.activeInHierarchy &&
            (transform.position - currentTarget.position).sqrMagnitude < range * range)
            return;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);

        // If no enemies in range, clear target
        if (enemies.Length == 0)
        {
            currentTarget = null;
            return;
        }

        Transform closest = null;
        float closestDistSqr = Mathf.Infinity;
        foreach (var enemy in enemies)
        {
            float distSqr = (transform.position - enemy.transform.position).sqrMagnitude;
            if (distSqr < closestDistSqr)
            {
                closestDistSqr = distSqr;
                closest = enemy.transform;
            }
        }

        currentTarget = closest;
    }

    // Counts down the fire timer and shoots when ready
    private void HandleShoot()
    {
        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0 && projectilePool != null)
        {
            if (currentTarget == null || !currentTarget.gameObject.activeInHierarchy) return;
            Shoot();
            shootTimer = 1 / fireRate;
        }
    }

    // Gets a projectile from the pool, aims at the calculated intercept point, and fires
    private void Shoot()
    {
        Projectile projectile = projectilePool.Get();
        if (projectile == null) return;

        projectile.Damage = bulletDamage;

        // Get the target's velocity for lead calculation
        // Defaults to zero if not an enemy snake
        Vector2 targetVelocity = Vector2.zero;
        if (currentTarget != null)
        {
            EnemySnakeMovement enemyMovement = currentTarget.GetComponent<EnemySnakeMovement>();
            if (enemyMovement != null)
            {
                targetVelocity = enemyMovement.Velocity;
            }
        }

        Vector2 aimPoint = CalculateAimToTarget(currentTarget.position, targetVelocity);

        Vector2 direction = aimPoint - (Vector2)muzzleTransform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        muzzleTransform.rotation = Quaternion.Euler(0, 0, angle);

        projectile.transform.SetPositionAndRotation(muzzleTransform.position, muzzleTransform.rotation);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = muzzleTransform.right * bulletSpeed;
        projectile.Deactivate();
    }
    
    // Solves equation to predict where the target will be when the bullet arrives
    // Equation: (targetVelocity^2 - bulletVelocity^2)t^2 + 2 * dot(relativePos, targetVelocity) * t + |relativePos|^2 = 0
    private Vector2 CalculateAimToTarget(Vector2 targetPos, Vector2 targetVelocity)
    {
        Vector2 relativePos = targetPos - (Vector2)muzzleTransform.position;

        float a = targetVelocity.sqrMagnitude - (bulletSpeed * bulletSpeed);
        float b = 2 * Vector2.Dot(relativePos, targetVelocity);
        float c = relativePos.sqrMagnitude;

        float discriminant = b * b - 4 * a * c;

        // No real solution
        if (discriminant < 0)
        {
            return targetPos;
        }

        float sqrtDiscriminant = Mathf.Sqrt(discriminant);
        float t1 = (-b + sqrtDiscriminant) / (2 * a);
        float t2 = (-b - sqrtDiscriminant) / (2 * a);

        // Pick the smallest positive time
        float timeToIntercept = -1;
        if (t1 > 0.0f && t2 > 0.0f)
        {
            timeToIntercept = Mathf.Min(t1, t2);
        }
        else if (t1 > 0)
        {
            timeToIntercept = t1;
        }
        else if (t2 > 0)
        {
            timeToIntercept = t2;
        }

        // Fall back to current position if no positive intercept
        if (timeToIntercept <= 0f)
        {
            return targetPos;
        }

        return targetPos + targetVelocity * timeToIntercept;
    }

    // --- Object pool callbacks ---

    private Projectile CreateProjectile()
    {
        Projectile projectileInstance = Instantiate(projectilePrefab);
        projectileInstance.ProjectilePool = projectilePool;
        return projectileInstance;
    }

    private void OnGetFromPool(Projectile pooledObject)
    {
        pooledObject.SetIsReleased(false);
        pooledObject.gameObject.SetActive(true);
    }

    private void OnReleaseToPool(Projectile pooledObject)
    {
        pooledObject.gameObject.SetActive(false);
    }

    private void OnDestroyPooledObject(Projectile pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }

    private void ApplyBulletDamageUpgrade()
    {
        bulletDamage = playerStats.GetStat(Stat.bulletDamage);
        Debug.Log("Bullet Damage: " + playerStats.GetStat(Stat.bulletDamage));
}

    private void ApplyBulletSpeedUpgrade()
    {
        bulletSpeed = playerStats.GetStat(Stat.bulletSpeed);
        Debug.Log("Bullet Speed: " + playerStats.GetStat(Stat.bulletSpeed));
    }

    private void ApplyFireRateUpgrade()
    {
        fireRate = playerStats.GetStat(Stat.fireRate);
        Debug.Log("Fire Rate: " + playerStats.GetStat(Stat.fireRate));
    }

    private void ApplyRangeUpgrade()
    {
        range = playerStats.GetStat(Stat.range);
        Debug.Log("Range: " + playerStats.GetStat(Stat.range));
    }
}