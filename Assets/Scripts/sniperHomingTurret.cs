using UnityEngine;

public class sniperHomingTurret : MonoBehaviour
{
    [SerializeField] Transform enemyLoc;
    [SerializeField] Transform turretLoc;
    [SerializeField] Vector2 dir;
    [SerializeField] float angle;
    [SerializeField] float range;
    [SerializeField] bool isFiring = false;

    public HomingProjectile homingProjectilePrefab;

    void Start()
    {
        turretLoc = this.transform;
    }

    void Update()
    {
        findEnemy();

        if (enemyLoc != null)
        {
            faceEnemy();

            bool playerInSight = isInCone(turretLoc, enemyLoc, 15f, 90f);

            if (playerInSight && !isFiring)
            {
                InvokeRepeating("fireProjectile", 0.5f, 2f);
                isFiring = true;
            }
            else if (!playerInSight && isFiring)
            {
                StopFiring();
            }
        }
        else
        {
            if (isFiring)
            {
                StopFiring();
            }
        }
    }

    void findEnemy()
    {
        GameObject targetEnemy = GameObject.FindGameObjectWithTag("Enemy");

        if (targetEnemy != null)
        {
            enemyLoc = targetEnemy.transform;
        }
        else
        {
            enemyLoc = null;
        }
    }

    void faceEnemy()
    {
        if (enemyLoc == null) return;

        dir = enemyLoc.position - transform.position;
        angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void fireProjectile()
    {
        if (enemyLoc == null) return;

        Vector2 baseDir = (enemyLoc.position - transform.position).normalized;
        HomingProjectile turretRound = Instantiate(homingProjectilePrefab);
        turretRound.transform.position = this.transform.position;
        turretRound.direction = baseDir;
    }

    void StopFiring()
    {
        CancelInvoke("fireProjectile");
        isFiring = false;
    }

    bool isInCone(Transform turret, Transform player, float range, float coneAngle)
    {
        if (turret == null || player == null) return false;

        Vector2 dir = player.position - turret.position;
        if (dir.magnitude > range) return false;

        float pAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float tAngle = turret.eulerAngles.z;
        float delta = Mathf.Abs(Mathf.DeltaAngle(tAngle, pAngle));

        return delta <= coneAngle / 2f;
    }
}