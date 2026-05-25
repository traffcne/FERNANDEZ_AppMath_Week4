using System.Collections;
using UnityEngine;

public class SpawnCubic : MonoBehaviour
{
    [SerializeField] bool isSpawning;
    [SerializeField] IEnumerator coroutine;
    public CubicLerp cubicEnemy;
    void Start()
    {
        isSpawning = true;
        StartCoroutine(SpawnEnemyRoutine());
    }

    private IEnumerator SpawnEnemyRoutine()
    {
        yield return new WaitForSeconds(2f);

        while (isSpawning)
        {
            spawnEnemy();
            yield return new WaitForSeconds(2f);
        }
    }

    void spawnEnemy()
    {
        if (cubicEnemy != null)
        {
            CubicLerp Enemy1 = Instantiate(cubicEnemy);

            Enemy1.transform.position = this.transform.position;    
        }
        else
        {
            Debug.LogError("Please assign your CubicLerp prefab to the SpawnCubic script in the Inspector!");
        }
    }
}
