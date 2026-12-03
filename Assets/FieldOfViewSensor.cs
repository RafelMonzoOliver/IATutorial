using System.Collections;
using System.Numerics;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

public class FieldOfViewSensor : MonoBehaviour
{
    [Header("Parametre de visio")] 
    public float viewRadius = 12f;
    [Range(0, 360)] public float viewAngle = 900f;

    [Header("Mascaras de capas")] 
    public LayerMask targetMask;
    public LayerMask obstacleMask;

    public Transform VisibleTarget { get; private set; }
    public Vector3 LastKnownPosition {get; private set;}

    [SerializeField] private GameObject icon;

    public SteeringAgent steeringAgent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        steeringAgent = GetComponent<SteeringAgent>();
        icon.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        DetectTargets();
    }

    private void DetectTargets()
    {
        VisibleTarget = null;
        Collider[] targetsInRadius = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

        foreach (Collider targetCol in targetsInRadius)
        {
            Transform target = targetCol.transform;
            Vector3 dirToTarget = (target.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2f)
            {
                float distToTarget = Vector3.Distance(transform.position, target.position);

                if (!Physics.Raycast(transform.position, dirToTarget, distToTarget, obstacleMask))
                {
                    VisibleTarget = target;
                    LastKnownPosition = target.position;
                    break;
                }
            }
        }
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = VisibleTarget != null ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward * viewRadius;
        Vector3 rightBoundary = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward * viewRadius;

        Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary);

        if (VisibleTarget != null)
            Gizmos.DrawLine(transform.position, VisibleTarget.position);
    }

    public void GetSound(Transform sound)
    {
        Debug.Log("Detected sound on: " + sound.position);
        StartCoroutine(SeeAction());
        //Vector3 steeringForce = steeringAgent.Arrive(sound.position);
        steeringAgent.ApplySteering(steeringAgent.Wander());
    }

    IEnumerator SeeAction()
    {
        icon.SetActive(true);
        yield return new WaitForSeconds(1f);
        icon.SetActive(false);
    }
}
