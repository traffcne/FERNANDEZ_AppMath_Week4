using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [SerializeField] float killRange = 0.5f;
    public Vector3 direction = Vector3.zero;
    public Vector3 faceDirection;
    public float speed = 3.5f;

    void Update()
    {
        if (direction == Vector3.zero) return;
        seekPrey();
        killEnemy();

        if (gameObject != null)
        {
            Destroy(gameObject, 4f);
        }
    }

    void seekPrey()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
            if (enemy != null)
            {
                faceDirection = (enemy.transform.position - transform.position).normalized;
                Quaternion target = Quaternion.LookRotation(faceDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 5f * Time.deltaTime);
                transform.Translate(Vector3.forward * speed * Time.deltaTime);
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