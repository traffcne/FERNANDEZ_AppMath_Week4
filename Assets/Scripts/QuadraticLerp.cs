using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class QuadraticLerp : MonoBehaviour
{
    private Vector3 startPosition;

    [SerializeField] public Transform Control;
    [SerializeField] public Transform Target;

    [SerializeField] public int Damage;

    [SerializeField] float timeTotal;
    [SerializeField] public float hitRange;
    [SerializeField] public float Duration = 3f;

    IDamageable damageable;
    void Start()
    {
        startPosition = transform.position;

        GameObject controlObj = GameObject.FindGameObjectWithTag("QuadraticControl");
        if (controlObj) Control = controlObj.transform;

        GameObject targetObj = GameObject.FindGameObjectWithTag("Target");
        if (targetObj) Target = targetObj.transform;

        Damage = 1;
        hitRange = 0.5f;

        timeTotal = 0;
    }


    void Update()
    {
        if (Target == null || Control == null) return;

        var t = timeTotal / Duration;
        if (t > 1)
        {
            HitTarget();
            Destroy(gameObject);
            return;
        }

        transform.position = QuadraticBezier(startPosition, Control.position, Target.position, t);

        timeTotal += Time.deltaTime;
    }

    void HitTarget()
    {
        var dir = Target.transform.position - transform.position;
        if (dir.magnitude <= hitRange)
        {
            damageable.TakeDamage(Damage);
        }
    }
    private Vector3 QuadraticBezier(Vector3 P1, Vector3 P2, Vector3 P3, float t)
    {
        float u = 1f - t;
        return u * u * P1 + 2f * u * t * P2 + t * t * P3;
    }
}
