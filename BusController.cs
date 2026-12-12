using UnityEngine;

public class BusController : MonoBehaviour
{
    [Header("⚙️ Performance Settings")]
    public float motorForce = 2500f;
    public float brakeForce = 4000f;
    public float maxSteering = 35f;
    public float maxSpeed = 90f;
    public float reverseForce = 1500f;

    private Rigidbody rb;
    private float currentSpeed;
    private float steeringAngle = 0f;

    public WheelController wheelController;
    public DoorController doorController;
    public AudioController audioController;
    public UIController uiController;
    public LightController lightController;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
       
        rb.centerOfMass = new Vector3(0f, -0.8f, 0f);
        rb.mass = 6000f;
    }

    void FixedUpdate()
    {
        currentSpeed = rb.velocity.magnitude * 3.6f;
       
        HandleSteering();
        HandleMotor();
        HandleBrakes();
       
        if (wheelController != null) wheelController.UpdateWheels();
        if (uiController != null) uiController.UpdateUI(currentSpeed);
        if (audioController != null) audioController.UpdateEngineSound(currentSpeed, maxSpeed);
    }

    void HandleSteering()
    {
        float steerInput = Input.GetAxis("Horizontal");
        float targetAngle = steerInput * maxSteering;
        steeringAngle = Mathf.Lerp(steeringAngle, targetAngle, 0.15f);
       
        if (wheelController != null)
        {
            wheelController.frontLeft.steerAngle = steeringAngle;
            wheelController.frontRight.steerAngle = steeringAngle;
        }
    }

    void HandleMotor()
    {
        float moveInput = Input.GetAxis("Vertical");
        float motor = 0f;

        if (moveInput > 0 && currentSpeed < maxSpeed)
        {
            motor = moveInput * motorForce;
        }
        else if (moveInput < 0)
        {
            motor = moveInput * reverseForce;
        }

        if (wheelController != null)
        {
            wheelController.rearLeft.motorTorque = motor;
            wheelController.rearRight.motorTorque = motor;
        }
    }

    void HandleBrakes()
    {
        float brake = 0f;
        if (Input.GetKey(KeyCode.Space))
        {
            brake = brakeForce;
        }

        if (wheelController != null)
        {
            wheelController.frontLeft.brakeTorque = brake;
            wheelController.frontRight.brakeTorque = brake;
            wheelController.rearLeft.brakeTorque = brake;
            wheelController.rearRight.brakeTorque = brake;
        }
    }

    public float GetCurrentSpeed() => currentSpeed;
} 
