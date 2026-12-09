using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 5f, -8f);

    [SerializeField] private Vector3 driverOffset = new Vector3(0f, 2.65f, 0.9f);
    [SerializeField, Range(1f, 179f)] private float driverFieldOfView = 70f;
    [SerializeField, Min(0f)] private float lookAhead;
    [SerializeField, Min(0f)] private float smoothing;
    [SerializeField] private Transform overview;
    [SerializeField] private Vector2 overviewExtents;

    private Camera followCamera;
    private float rearFieldOfView;
    private bool driverView;
    private bool aerialView;
    private bool snap = true;
    private Vector3 cameraVelocity;

    private void Awake()
    {
        followCamera = GetComponent<Camera>();
        rearFieldOfView = followCamera.fieldOfView;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
            ToggleView();
        if (overview && Input.GetKeyDown(KeyCode.V))
            ToggleOverview();
    }

    private void ToggleView()
    {
        aerialView = false;
        driverView = !driverView;
        snap = true;
    }

    private void ToggleOverview()
    {
        aerialView = !aerialView;
        snap = true;
    }

    private void LateUpdate()
    {
        if (!player)
            return;

        followCamera.orthographic = aerialView;
        if (aerialView)
        {
            followCamera.orthographicSize = Mathf.Max(overviewExtents.y, overviewExtents.x / followCamera.aspect);
            transform.SetPositionAndRotation(overview.position, Quaternion.Euler(90f, 0f, 0f));
            return;
        }

        followCamera.fieldOfView = driverView ? driverFieldOfView : rearFieldOfView;
        if (driverView)
        {
            transform.SetPositionAndRotation(
                player.TransformPoint(driverOffset),
                player.rotation * Quaternion.Euler(4f, 0f, 0f));
            return;
        }

        Vector3 desired = player.position + player.rotation * offset;
        if (snap || smoothing == 0f)
        {
            transform.position = desired;
            cameraVelocity = Vector3.zero;
            snap = false;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref cameraVelocity, smoothing);
        }
        transform.LookAt(player.position + player.forward * lookAhead + Vector3.up * 1.5f);
    }
}
