using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public float turnSpeed = 60f;
    [SerializeField, Min(0.1f)] private float lateralRoadLimit = 6.8f;
    [SerializeField] private CircuitRoute circuit;

    [SerializeField] private Transform obstacles;

    private Rigidbody body;
    private AudioSource engine;
    private AudioSource impacts;
    private float nextImpact;
    private Vector3 previousPosition;
    private int nextGate;
    private bool completedCheckpoints;
    private double startedAt = -1;
    private bool finished;
    private bool restarting;
    private string finishTime;
    private float forwardInput;
    private float horizontalInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        previousPosition = body.position;
        engine = gameObject.AddComponent<AudioSource>();
        engine.clip = Resources.Load<AudioClip>("RaceAudio/Engine");
        engine.loop = true;
        engine.volume = 0f;

        impacts = gameObject.AddComponent<AudioSource>();
        impacts.clip = Resources.Load<AudioClip>("RaceAudio/ObstacleImpact");
    }

    private void Update()
    {
        if (finished)
        {
            if (!restarting && Input.GetKeyDown(KeyCode.Space))
            {
                restarting = true;
                SceneManager.LoadScene(gameObject.scene.buildIndex);
            }
            return;
        }

        Vector3 planarVelocity = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up);
        float movement = Mathf.InverseLerp(0.2f, speed, planarVelocity.magnitude);
        engine.volume = Mathf.MoveTowards(engine.volume, 0.34f * movement, Time.deltaTime * 2f);
        engine.pitch = Mathf.Lerp(0.8f, 1.45f, movement);
        if (movement > 0f && engine.clip && !engine.isPlaying)
            engine.Play();
        else if (engine.volume == 0f && engine.isPlaying)
            engine.Stop();

        forwardInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }

    private void FixedUpdate()
    {
        if (finished)
            return;

        Vector3 currentPosition = body.position;
        if (circuit && startedAt >= 0 && circuit.CrossedGate(nextGate, previousPosition, currentPosition))
        {
            if (nextGate == 0 && completedCheckpoints)
            {
                CompleteRace();
                return;
            }
            completedCheckpoints = nextGate == 3;
            nextGate = (nextGate + 1) % 4;
        }
        previousPosition = currentPosition;

        float step = Time.fixedDeltaTime;
        Vector3 position = KeepOnRoad(body.position);
        if ((position - body.position).sqrMagnitude > 0.000001f)
            body.position = position;

        Vector3 forward = body.rotation * Vector3.forward;
        Vector3 destination = KeepOnRoad(position + forward * (speed * forwardInput * step));
        Vector3 driveVelocity = (destination - position) / step;
        if (startedAt < 0 && driveVelocity.sqrMagnitude > 0.04f)
            startedAt = Time.fixedTimeAsDouble;

        body.linearVelocity = new Vector3(driveVelocity.x, body.linearVelocity.y, driveVelocity.z);

        float steeringSpeed = circuit ? Mathf.Clamp(forwardInput * 2.6f, -1f, 1f) : forwardInput;
        float turn = turnSpeed * horizontalInput * steeringSpeed * step;
        if (turn != 0f)
            body.MoveRotation(Quaternion.AngleAxis(turn, Vector3.up) * body.rotation);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody other = collision.rigidbody;
        if (finished || !impacts.clip || !other || collision.relativeVelocity.magnitude < 1.5f ||
            Time.time < nextImpact)
            return;

        if ((obstacles && other.transform.IsChildOf(obstacles)) || other.GetComponent<RockfallAudio>())
        {
            impacts.PlayOneShot(impacts.clip, Mathf.Lerp(0.35f, 0.8f, collision.relativeVelocity.magnitude / speed));
            nextImpact = Time.time + 0.14f;
        }
    }

    private void CompleteRace()
    {
        finished = true;
        engine.Stop();
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        TimeSpan elapsed = TimeSpan.FromSeconds(Time.fixedTimeAsDouble - startedAt);
        finishTime = $"Tiempo: {(int)elapsed.TotalMinutes:00}:{elapsed.Seconds:00}.{elapsed.Milliseconds:000}";
    }

    private void OnGUI()
    {
        if (!finished)
            return;

        float scale = Mathf.Min(Screen.width / 560f, Screen.height / 250f);
        scale = Mathf.Min(1.5f, scale);
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(
            new Vector3((Screen.width - 520f * scale) / 2f, (Screen.height - 178f * scale) / 2f),
            Quaternion.identity, Vector3.one * scale);
        GUI.Box(new Rect(0, 0, 520, 178), GUIContent.none);
        var label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 24 };
        label.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(12, 17, 496, 44), "¡Felicidades, recorrido completado!", label);
        label.fontStyle = FontStyle.Normal;
        GUI.Label(new Rect(12, 65, 496, 38), finishTime, label);
        label.fontSize = 18;
        GUI.Label(new Rect(12, 114, 496, 36), "Presiona Espacio para volver a empezar", label);
        GUI.matrix = previousMatrix;
    }

    private Vector3 KeepOnRoad(Vector3 position)
    {
        if (circuit)
            return circuit.Constrain(position, lateralRoadLimit);

        position.x = Mathf.Clamp(position.x, -lateralRoadLimit, lateralRoadLimit);
        return position;
    }
}
