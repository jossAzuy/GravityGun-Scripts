/*
 * WarningSignalColorLerp
 * Smoothly pulses a sprite between two colors. Used on the warning sign shown before an enemy spawns.
 * Usage: add it to an object with a SpriteRenderer (e.g. the warning prefab) and set the colors and duration.
 */
using UnityEngine;

public class WarningSignalColorLerp : MonoBehaviour
{
    public Color startColor = Color.white;
    public Color endColor = Color.red;
    public float duration = 1f; // Seconds for one color transition

    private float timer = 0f;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = startColor;
        }
    }

    void Update()
    {
        if (spriteRenderer == null) return;
        timer += Time.deltaTime;

        // Ping-pong between 0 and 1, smoothed for a softer pulse
        float t = Mathf.PingPong(timer / duration, 1f);
        t = Mathf.SmoothStep(0, 1, t);
        spriteRenderer.color = Color.Lerp(startColor, endColor, t);
    }
}
