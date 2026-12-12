using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("🚪 Door Setup")]
    public Transform leftDoor, rightDoor;
    public float doorOpenAngle = 90f;
    public float doorSpeed = 2f;
   
    private bool doorsOpen = false;
    private float targetDoorAngle = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleDoors();
        }
       
        AnimateDoors();
    }

    void ToggleDoors()
    {
        doorsOpen = !doorsOpen;
        targetDoorAngle = doorsOpen ? doorOpenAngle : 0f;
    }

    void AnimateDoors()
    {
        if (leftDoor != null)
        {
            float currentAngle = leftDoor.localEulerAngles.y;
            if (currentAngle > 180) currentAngle -= 360;
            float newAngle = Mathf.Lerp(currentAngle, targetDoorAngle, doorSpeed * Time.deltaTime);
            leftDoor.localEulerAngles = new Vector3(0, newAngle, 0);
        }

        if (rightDoor != null)
        {
            float currentAngle = rightDoor.localEulerAngles.y;
            if (currentAngle > 180) currentAngle -= 360;
            float newAngle = Mathf.Lerp(currentAngle, -targetDoorAngle, doorSpeed * Time.deltaTime);
            rightDoor.localEulerAngles = new Vector3(0, newAngle, 0);
        }
    }

    public bool AreDoorsOpen() => doorsOpen;
} 
