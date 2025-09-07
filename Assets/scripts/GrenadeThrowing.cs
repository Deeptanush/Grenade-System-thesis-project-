using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GrenadeThrower : MonoBehaviour
{
    [Header("Grenade Settings")]
    public GameObject grenadePrefab;
    public Transform throwPoint;
    public float minThrowForce = 10f;   // minimum throw
    public float maxThrowForce = 30f;   // maximum throw
    public float chargeSpeed = 10f;     // how fast force increases

    [Header("Trajectory Settings")]
    public int linePoints = 30;         // max points in arc
    public float timeStep = 0.1f;

    private LineRenderer lineRenderer;
    private float currentForce;
    private bool isCharging;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0; // start hidden
    }

    void Update()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            isCharging = true;
            currentForce = minThrowForce;
        }

        
        if (Input.GetMouseButton(0) && isCharging)
        {
            currentForce += chargeSpeed * Time.deltaTime;
            currentForce = Mathf.Clamp(currentForce, minThrowForce, maxThrowForce);

            ShowTrajectory();
        }

        
        if (Input.GetMouseButtonUp(0) && isCharging)
        {
            ThrowGrenade();
            isCharging = false;
            lineRenderer.positionCount = 0; 
        }
    }

    void ShowTrajectory()
    {
        Vector3 startPos = throwPoint.position;
        Vector3 startVelocity = throwPoint.forward * currentForce;

        Vector3[] points = new Vector3[linePoints];

        for (int i = 0; i < linePoints; i++)
        {
            float t = i * timeStep;
            points[i] = startPos + startVelocity * t + 0.5f * Physics.gravity * t * t;
        }

        lineRenderer.positionCount = linePoints;
        lineRenderer.SetPositions(points);
    }

    void ThrowGrenade()
    {
        GameObject grenade = Instantiate(grenadePrefab, throwPoint.position, throwPoint.rotation);
        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        rb.AddForce(throwPoint.forward * currentForce, ForceMode.Impulse);
    }
}
