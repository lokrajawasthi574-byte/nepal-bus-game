using UnityEngine;

public class OffRoadPhysics : MonoBehaviour
{
    [Header("🏔️ Terrain Settings")]
    public float roadGrip = 1.0f;
    public float offRoadGrip = 0.3f;
    public float offRoadMaxSpeed = 40f;
    public float normalMaxSpeed = 90f;

    private WheelCollider[] wheels;
    private BusController bus;
    private bool isOffRoad = false;

    void Start()
    {
        wheels = GetComponentsInChildren<WheelCollider>();
        bus = GetComponent<BusController>();
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f))
        {
            if (hit.collider.CompareTag("OffRoad"))
            {
                if (!isOffRoad) SetOffRoadMode();
            }
            else
            {
                if (isOffRoad) SetRoadMode();
            }
        }
    }

    void SetOffRoadMode()
    {
        isOffRoad = true;
        foreach (WheelCollider w in wheels)
        {
            var fwd = w.forwardFriction; fwd.stiffness = offRoadGrip; w.forwardFriction = fwd;
            var side = w.sidewaysFriction; side.stiffness = offRoadGrip; w.sidewaysFriction = side;
        }
        if (bus != null) bus.maxSpeed = offRoadMaxSpeed;
    }

    void SetRoadMode()
    {
        isOffRoad = false;
        foreach (WheelCollider w in wheels)
        {
            var fwd = w.forwardFriction; fwd.stiffness = roadGrip; w.forwardFriction = fwd;
            var side = w.sidewaysFriction; side.stiffness = roadGrip; w.sidewaysFriction = side;
        }
        if (bus != null) bus.maxSpeed = normalMaxSpeed;
    }
} 
