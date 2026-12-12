using UnityEngine;

public class WheelController : MonoBehaviour
{
    [Header("🚌 Wheel Colliders")]
    public WheelCollider frontLeft, frontRight, rearLeft, rearRight;
   
    [Header("🎨 Wheel Meshes")]
    public Transform meshFrontLeft, meshFrontRight, meshRearLeft, meshRearRight;

    public void UpdateWheels()
    {
        UpdateWheelMesh(frontLeft, meshFrontLeft);
        UpdateWheelMesh(frontRight, meshFrontRight);
        UpdateWheelMesh(rearLeft, meshRearLeft);
        UpdateWheelMesh(rearRight, meshRearRight);
    }

    void UpdateWheelMesh(WheelCollider col, Transform mesh)
    {
        if (col == null || mesh == null) return;
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
} 
