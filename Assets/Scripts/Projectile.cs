using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float killRange = 0.5f;
    public Vector3 direction = Vector3.zero;
    public float speed = 5;

    void Update()
    {
        if (direction == Vector3.zero) return;

        transform.position += direction * speed * Time.deltaTime;

        killEnemy();

        if (gameObject != null)
        {
            Destroy(gameObject, 5f);
        }
    }

    void killEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= killRange)
                {
                    Destroy(enemy);
                    Destroy(gameObject);
                    break;
                }
            }
        }
    }
}