using UnityEngine;

public class ShipRocking : MonoBehaviour
{
    [Header("Pitch (Bow Up / Down)")]
    [SerializeField] private float pitchAngle = 4.0f;
    [SerializeField] private float pitchSpeed = 1.2f;
    [SerializeField] private float pitchOffset = 0.0f;

    [Header("Roll (Left / Right Tilt)")]
    [SerializeField] private float rollAngle = 6.0f;
    [SerializeField] private float rollSpeed = 0.9f;
    [SerializeField] private float rollOffset = 1.1f;

    [Header("Heave (Vertical Bob)")]
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobSpeed = 1.1f;

    [Header("Optional Yaw (Gentle Drift)")]
    [SerializeField] private bool enableYaw = false;
    [SerializeField] private float yawAngle = 2.0f;
    [SerializeField] private float yawSpeed = 0.4f;

    [Header("Variation")]
    [Tooltip("Randomizes phase offsets so multiple ships don't rock in sync.")]
    [SerializeField] private bool randomizePhase = true;

    private Quaternion initialLocalRotation;
    private Vector3 initialLocalPosition;
    private float phaseSeed;

    private void Awake()
    {
        initialLocalRotation = transform.localRotation;
        initialLocalPosition = transform.localPosition;
        phaseSeed = randomizePhase ? Random.Range(0f, 100f) : 0f;
    }

    private void Update()
    {
        float t = Time.time + phaseSeed;

        // Smooth wave motion on each axis
        float pitch = Mathf.Sin(t * pitchSpeed + pitchOffset) * pitchAngle;
        float roll = Mathf.Sin(t * rollSpeed + rollOffset) * rollAngle;
        float yaw = enableYaw ? Mathf.Sin(t * yawSpeed) * yawAngle : 0f;

        // Apply rotation relative to the ship's starting local rotation
        Quaternion waveRotation = Quaternion.Euler(pitch, yaw, roll);
        transform.localRotation = initialLocalRotation * waveRotation;

        // Apply subtle vertical bobbing
        float bob = Mathf.Sin(t * bobSpeed) * bobHeight;
        transform.localPosition = initialLocalPosition + Vector3.up * bob;
    }
}
