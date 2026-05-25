using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CubicLerp : MonoBehaviour
{
    private Vector3 startPosition;

    [SerializeField] public Transform Control;
    [SerializeField] public Transform Control2;
    [SerializeField] public Transform Target;

    [SerializeField] public int Damage;

    [SerializeField] float timeTotal;
    [SerializeField] public float hitRange;
    [SerializeField] public float Duration = 3f;

    IDamageable damageable;

    void Start()
    {
        startPosition = transform.position;

        GameObject controlObj = GameObject.FindGameObjectWithTag("CubicControl");
        if (controlObj) Control = controlObj.transform;

        GameObject control2Obj = GameObject.FindGameObjectWithTag("CubicControl2");
        if (control2Obj) Control2 = control2Obj.transform;

        GameObject targetObj = GameObject.FindGameObjectWithTag("Target");
        if (targetObj) Target = targetObj.transform;

        damageable = Target.GetComponent<IDamageable>();

        Damage = 1;

        hitRange = 0.5f;

        timeTotal = 0;
    }

    void Update()
    {
        if (Target == null || Control == null || Control2 == null) return;

        var t = timeTotal / Duration;
        if (t > 1)
        {
            HitTarget();
            Destroy(gameObject);
            return;
        }

        transform.position = CubicFast(startPosition, Control.position, Control2.position, Target.position, t);

        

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

    public static Vector3 CubicFast(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        return u * u * u * p0 + 3 * u * u * t * p1 + 3 * u * t * t * p2 + t * t * t * p3;
    }
}