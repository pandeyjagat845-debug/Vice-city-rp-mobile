using UnityEngine;

/// <summary>
/// Controls vehicle movement, physics, and interactions
/// </summary>
public class VehicleController : MonoBehaviour
{
    private VehicleData vehicleData;
    private Rigidbody rb;
    private float engineForce = 100f;
    private float maxSpeed = 100f;
    private float currentSpeed = 0f;
    private float steeringAngle = 0f;
    private bool isEngineRunning = false;

    public void Initialize(VehicleData data)
    {
        vehicleData = data;
        rb = GetComponent<Rigidbody>();
        maxSpeed = data.health > 50 ? 100f : 80f;
        Debug.Log($"[VehicleController] {data.modelName} initialized");
    }

    private void Update()
    {
        HandleInput();
        UpdateFuel();
    }

    private void FixedUpdate()
    {
        if (isEngineRunning)
        {
            ApplyEngineForce();
            ApplySteering();
            UpdateDrag();
        }
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            isEngineRunning = !isEngineRunning;
            Debug.Log($"[VehicleController] Engine {(isEngineRunning ? "started" : "stopped")}");
        }

        if (isEngineRunning)
        {
            float acceleration = Input.GetAxis("Vertical");
            float steering = Input.GetAxis("Horizontal");
            steeringAngle = steering * 30f;

            if (acceleration > 0)
                currentSpeed = Mathf.Min(currentSpeed + engineForce * acceleration * Time.deltaTime, maxSpeed);
            else if (acceleration < 0)
                currentSpeed = Mathf.Max(currentSpeed + engineForce * acceleration * Time.deltaTime, -maxSpeed / 2);
            else
                currentSpeed *= 0.95f; // Friction
        }
    }

    private void ApplyEngineForce()
    {
        Vector3 moveDirection = transform.forward * currentSpeed;
        rb.velocity = new Vector3(moveDirection.x, rb.velocity.y, moveDirection.z);
    }

    private void ApplySteering()
    {
        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            Quaternion rotationAdjustment = Quaternion.AngleAxis(steeringAngle * Time.deltaTime * currentSpeed / maxSpeed, Vector3.up);
            rb.rotation = rb.rotation * rotationAdjustment;
        }
    }

    private void UpdateDrag()
    {
        rb.drag = 0.5f;
        rb.angularDrag = 5f;
    }

    private void UpdateFuel()
    {
        if (isEngineRunning && Mathf.Abs(currentSpeed) > 0.1f)
        {
            vehicleData.fuelLevel = Mathf.Max(0, vehicleData.fuelLevel - Time.deltaTime * 0.5f);
            vehicleData.mileage += (int)(currentSpeed * Time.deltaTime);

            if (vehicleData.fuelLevel <= 0)
            {
                isEngineRunning = false;
                currentSpeed = 0;
                Debug.Log("[VehicleController] Out of fuel!");
            }
        }
    }

    public void Refuel(int amount)
    {
        vehicleData.fuelLevel = Mathf.Min(100, vehicleData.fuelLevel + amount);
    }

    public void TakeDamage(int damage)
    {
        vehicleData.health -= damage;
        maxSpeed *= 0.9f; // Reduce max speed when damaged
    }
}
