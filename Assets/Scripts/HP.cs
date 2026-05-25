using UnityEngine;
using UnityEngine.UI;

public class HP : MonoBehaviour, IDamageable
{
    public float maxHP = 100f;
    public float currentHP;

    [SerializeField] bool easeNow;

    [SerializeField] private Slider hpBar;
    [SerializeField] private Slider ghostBar;


    [SerializeField] float timeTotal;
    [SerializeField] float t;
    [SerializeField] public float ghostBarDuration = 1f;

    void Start()
    {
        timeTotal = 0;

        currentHP = maxHP;
        hpBar.maxValue = maxHP;
        ghostBar.maxValue = maxHP;

        hpBar.value = maxHP;
        ghostBar.value = maxHP;
    }

    void Update()
    {
        if (currentHP <= 0)
        {
            currentHP = 0;
        }

        hpBar.value = currentHP;


        EaseHP();
    }


    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        easeNow = true;
        timeTotal = 0;
    }

    void EaseHP()
    {

        if (easeNow)
        {
            t = timeTotal / ghostBarDuration;

            if (t > 1)
            {
                easeNow = false;
                return;
            }

            ghostBar.value = Mathf.Lerp(ghostBar.value, currentHP, easeOutCircle(t));

            timeTotal += Time.deltaTime;

        }

    }

    float easeOutCircle(float t)
    {
        return Mathf.Sqrt(1 - Mathf.Pow(t - 1, 2));
    }

}

public interface IDamageable
{
    void TakeDamage(int damage);
}