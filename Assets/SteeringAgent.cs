using System;
using System.Numerics;
using UnityEngine;
using Random = UnityEngine.Random;
using Vector3 = UnityEngine.Vector3;

public class SteeringAgent : MonoBehaviour
{
    [Header("Parametres de moviment")]
    public float maxSpeed = 6f;
    public float maxForce = 12f;

    [Header("Arrive")] 
    public float slowingRadius = 3f;

    [Header("Arrive")] 
    public float wanderCircleDistance = 2.5f;
    public float wanderCicrcleRadius = 1.5f;
    public float wanderJitter = 40f;

    private Vector3 _velocity;
    private float _wanderAngle;
    
    public Vector3 Velocity => _velocity;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _wanderAngle = Random.Range(0f, 360f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector3 Seek(Vector3 targetPos)
    {
        Vector3 desiredVelocity = (transform.position - transform.position).normalized * maxSpeed;
        return Vector3.ClampMagnitude(desiredVelocity - _velocity, maxForce);
    }

    public Vector3 Flee(Vector3 threatPos)
    {
        Vector3 desiredVelocity = (transform.position - threatPos).normalized * maxSpeed;
        return Vector3.ClampMagnitude(desiredVelocity - _velocity, maxForce);
    }

    public Vector3 Arrive(Vector3 targetPos)
    {
        Vector3 toTarget = targetPos - transform.position;
        float distance = toTarget.magnitude;
        if(distance < 0.05f) return Vector3.zero;

        float rampedSpeed = maxSpeed * (distance / slowingRadius);
        float clippedSpeed = Mathf.Min(rampedSpeed, maxSpeed);

        Vector3 desiredVelocity = (toTarget / distance);
        return Vector3.ClampMagnitude(desiredVelocity - _velocity, maxForce);
    }

    public Vector3 Pursuit(Transform target, Vector3 targetVelocity)
    {
        Vector3 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude;

        float predictionTime = distance / maxSpeed;
        Vector3 futurePosition = target.position + targetVelocity * predictionTime;
        
        return Seek(futurePosition);
    }

    public Vector3 Evade(Transform pursuer, Vector3 pursuerVelocity)
    {
        Vector3 toPursuer = pursuer.position - transform.position;
        float distance = toPursuer.magnitude;

        float predictionTime = distance / maxSpeed;
        Vector3 futurePosition = pursuer.position + pursuerVelocity * predictionTime;

        return Flee(futurePosition);
    }

    public Vector3 Wander()
    {
        _wanderAngle += Random.Range(-1f, 1f) * wanderJitter * Time.deltaTime;

        Vector3 forward = _velocity.sqrMagnitude > 0.01f ? _velocity.normalized : transform.forward;
        Vector3 circleCenter = transform.position + forward * wanderCircleDistance;

        Vector3 displacement = new Vector3(
            Mathf.Cos(_wanderAngle * Mathf.Deg2Rad),
            0f,
            Mathf.Sin(_wanderAngle * Mathf.Deg2Rad)
            ) * wanderCicrcleRadius;
        
        Vector3 wanderTarget = circleCenter + displacement;
        return Seek(wanderTarget);
    }

    public void ApplySteering(Vector3 totalForce, bool lockYAxis = true)
    {
        if(lockYAxis) totalForce.y = 0f;
        
        _velocity = Vector3.ClampMagnitude(_velocity + totalForce * Time.deltaTime, maxSpeed);
        transform.position += _velocity * Time.deltaTime;
        
        if(_velocity.sqrMagnitude > 0.01f)
            transform.forward = Vector3.Slerp(transform.forward, _velocity.normalized, Time.deltaTime * 10f);
    }
}
