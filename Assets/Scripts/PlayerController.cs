using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public float turnSpeed = 60f;
    [SerializeField, Min(0.1f)] private float lateralRoadLimit = 6.8f;
    [SerializeField] private CircuitRoute circuit;

    private Rigidbody body;
    private float forwardInput;
    private float horizontalInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        forwardInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }

    private void FixedUpdate()
    {
        float step = Time.fixedDeltaTime;
        Vector3 position = KeepOnRoad(body.position);
        if ((position - body.position).sqrMagnitude > 0.000001f)
            body.position = position;

        Vector3 forward = body.rotation * Vector3.forward;
        Vector3 destination = KeepOnRoad(position + forward * (speed * forwardInput * step));
        Vector3 driveVelocity = (destination - position) / step;
        body.linearVelocity = new Vector3(driveVelocity.x, body.linearVelocity.y, driveVelocity.z);

        float steeringSpeed = circuit ? Mathf.Clamp(forwardInput * 2.6f, -1f, 1f) : forwardInput;
        float turn = turnSpeed * horizontalInput * steeringSpeed * step;
        if (turn != 0f)
            body.MoveRotation(Quaternion.AngleAxis(turn, Vector3.up) * body.rotation);
    }

    private Vector3 KeepOnRoad(Vector3 position)
    {
        if (circuit)
            return circuit.Constrain(position, lateralRoadLimit);

        position.x = Mathf.Clamp(position.x, -lateralRoadLimit, lateralRoadLimit);
        return position;
    }
}
