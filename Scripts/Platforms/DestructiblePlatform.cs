/*
 * DestructiblePlatform
 * When the player touches it, the platform blinks and shakes for a few seconds and then disappears.
 * It can optionally respawn after a delay.
 * Usage: add it to a platform with a Collider2D and a SpriteRenderer (on the object or a child).
 * Put the sprite on a child if you want it to shake without moving the collider.
 */
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Collider2D))]
public class DestructiblePlatform : MonoBehaviour
{
    [Header("Timing")]
    [Tooltip("Seconds from contact until the platform breaks.")]
    [FormerlySerializedAs("tiempoAntesDeDestruir")]
    public float timeBeforeBreak = 1.5f;

    [Tooltip("Seconds until it respawns. 0 = destroyed forever.")]
    [FormerlySerializedAs("tiempoReaparicion")]
    public float respawnTime = 0f;

    [Header("Options")]
    [FormerlySerializedAs("tagJugador")]
    public string playerTag = "Player";

    [Tooltip("Only triggers when the player lands on it from above.")]
    [FormerlySerializedAs("soloDesdeArriba")]
    public bool onlyFromAbove = true;

    [Header("Visual Warning")]
    [FormerlySerializedAs("parpadear")]
    public bool blink = true;

    [FormerlySerializedAs("velocidadParpadeo")]
    public float blinkSpeed = 12f;

    [Tooltip("Sprite shake intensity (0 = no shake).")]
    [FormerlySerializedAs("intensidadTemblor")]
    public float shakeIntensity = 0.05f;

    private Collider2D col;
    private SpriteRenderer sr;
    private bool triggered;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (triggered || !other.gameObject.CompareTag(playerTag)) return;

        if (onlyFromAbove)
        {
            bool fromAbove = false;
            foreach (ContactPoint2D c in other.contacts)
            {
                if (c.normal.y < -0.5f) { fromAbove = true; break; }
            }
            if (!fromAbove) return;
        }

        StartCoroutine(Break());
    }

    private IEnumerator Break()
    {
        triggered = true;

        // Warning: blink + shake only the sprite (the collider stays still, so the player doesn't jitter)
        Transform visual = sr != null ? sr.transform : null;
        Vector3 originalVisualPos = visual != null ? visual.localPosition : Vector3.zero;
        Color originalColor = sr != null ? sr.color : Color.white;

        float t = 0f;
        while (t < timeBeforeBreak)
        {
            t += Time.deltaTime;
            if (sr != null)
            {
                if (blink)
                {
                    float a = Mathf.Lerp(1f, 0.3f, Mathf.PingPong(t * blinkSpeed, 1f));
                    sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, a);
                }
                if (shakeIntensity > 0f && visual != transform)
                {
                    visual.localPosition = originalVisualPos + (Vector3)(Random.insideUnitCircle * shakeIntensity);
                }
            }
            yield return null;
        }

        if (visual != null) visual.localPosition = originalVisualPos;
        if (sr != null) sr.color = originalColor;

        if (respawnTime <= 0f)
        {
            Destroy(gameObject);
            yield break;
        }

        // Hide and disable collision, then respawn
        col.enabled = false;
        if (sr != null) sr.enabled = false;

        yield return new WaitForSeconds(respawnTime);

        col.enabled = true;
        if (sr != null) sr.enabled = true;
        triggered = false;
    }
}
