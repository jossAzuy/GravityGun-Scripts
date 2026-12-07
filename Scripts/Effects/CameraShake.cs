/*
 * CameraShake
 * Simple camera shake that fades out over time. Used on every shot.
 * Usage: add it to the camera (ideally a child of a camera holder, since it moves the local position)
 * and call CameraShake.Instance.Shake(), optionally with a custom duration and magnitude.
 */
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake Settings")]
    public float shakeDuration = 0.2f;
    public float shakeMagnitude = 0.2f;
    public float dampingSpeed = 1.0f;

    private Vector3 initialPosition;
    private float currentDuration = 0f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void OnEnable()
    {
        initialPosition = transform.localPosition;
    }

    void Update()
    {
        if (currentDuration > 0)
        {
            transform.localPosition = initialPosition + Random.insideUnitSphere * shakeMagnitude;
            currentDuration -= Time.deltaTime * dampingSpeed;
        }
        else
        {
            currentDuration = 0f;
            transform.localPosition = initialPosition;
        }
    }

    /// <summary>Shakes the camera.</summary>
    /// <param name="duration">Shake duration (optional, uses shakeDuration by default)</param>
    /// <param name="magnitude">Shake strength (optional, uses shakeMagnitude by default)</param>
    public void Shake(float? duration = null, float? magnitude = null)
    {
        currentDuration = duration ?? shakeDuration;
        shakeMagnitude = magnitude ?? shakeMagnitude;
    }
}
