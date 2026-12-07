/*
 * TeleportPlatform
 * Linked teleport platforms (horizontal or vertical). The player appears NEXT to the destination platform,
 * never inside it, on the side set by the destination's exitDirection, keeping the velocity it had before the hit.
 * Usage: add it to two platforms with a Collider2D and point each one's "destination" to the other.
 * Use a trigger collider so the player keeps all of its speed. Disable onlyFromAbove on vertical walls.
 */
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Collider2D))]
public class TeleportPlatform : MonoBehaviour
{
    public enum VelocityMode
    {
        Keep,           // Leaves with the same velocity it arrived with
        InvertVertical, // If it was falling, it is launched upwards
        Zero            // Arrives standing still
    }

    [Header("Destination")]
    [Tooltip("The other teleport platform the player is sent to.")]
    [FormerlySerializedAs("destino")]
    public TeleportPlatform destination;

    [Header("Exit (used when THIS platform is the destination)")]
    [Tooltip("Direction the player exits when arriving here. Left wall: (1,0). Right wall: (-1,0). Floor platform: (0,1).")]
    [FormerlySerializedAs("direccionSalida")]
    public Vector2 exitDirection = Vector2.up;

    [Tooltip("Extra space between the player and the platform when appearing.")]
    [FormerlySerializedAs("margenSalida")]
    public float exitMargin = 0.05f;

    [Tooltip("Keeps the player's position along the platform (on walls: the height).")]
    [FormerlySerializedAs("conservarPosicionRelativa")]
    public bool keepRelativePosition = true;

    [Header("Velocity")]
    [FormerlySerializedAs("modoVelocidad")]
    public VelocityMode velocityMode = VelocityMode.Keep;

    [Tooltip("Multiplies the exit velocity (1 = unchanged).")]
    [FormerlySerializedAs("multiplicadorVelocidad")]
    public float velocityMultiplier = 1f;

    [Header("Options")]
    [FormerlySerializedAs("tagJugador")]
    public string playerTag = "Player";

    [Tooltip("Only teleports when the player lands on it from above. DISABLE it on vertical walls.")]
    [FormerlySerializedAs("soloDesdeArriba")]
    public bool onlyFromAbove = false;

    [Tooltip("Minimum time between two teleports of the same player (prevents bouncing back and forth).")]
    [FormerlySerializedAs("enfriamiento")]
    public float cooldown = 0.2f;

    // Shared by every platform: last teleport time of each player
    private static readonly Dictionary<GameObject, float> lastTeleport = new Dictionary<GameObject, float>();

    private Collider2D col;

    private void Awake() => col = GetComponent<Collider2D>();

    private void Start()
    {
        // Automatically add the velocity tracker to the player
        foreach (GameObject p in GameObject.FindGameObjectsWithTag(playerTag))
        {
            if (p.GetComponent<VelocityTracker2D>() == null)
                p.AddComponent<VelocityTracker2D>();
        }
    }

    // Solid collider
    private void OnCollisionEnter2D(Collision2D c)
    {
        if (onlyFromAbove)
        {
            bool fromAbove = false;
            foreach (ContactPoint2D p in c.contacts)
                if (p.normal.y < -0.5f) { fromAbove = true; break; }
            if (!fromAbove) return;
        }
        TryTeleport(c.gameObject);
    }

    // Trigger collider: the player doesn't collide, so it loses no speed
    private void OnTriggerEnter2D(Collider2D other) => TryTeleport(other.gameObject);

    private void TryTeleport(GameObject player)
    {
        if (destination == null || !player.CompareTag(playerTag)) return;

        if (lastTeleport.TryGetValue(player, out float t) && Time.time - t < cooldown) return;
        lastTeleport[player] = Time.time;

        Teleport(player);
    }

    private void Teleport(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Collider2D playerCol = player.GetComponent<Collider2D>();

        Vector2 targetPos = GetExitPosition(player, playerCol);

        if (rb == null)
        {
            player.transform.position = targetPos;
            return;
        }

        // Use the velocity from before the collision, not the one after the physics response
        VelocityTracker2D tracker = player.GetComponent<VelocityTracker2D>();
        Vector2 prevVelocity = tracker != null ? tracker.PreviousVelocity : rb.linearVelocity;
        float prevAngular = tracker != null ? tracker.PreviousAngularVelocity : rb.angularVelocity;

        Vector2 exitVelocity;
        switch (velocityMode)
        {
            case VelocityMode.InvertVertical: exitVelocity = new Vector2(prevVelocity.x, Mathf.Abs(prevVelocity.y)); break;
            case VelocityMode.Zero:           exitVelocity = Vector2.zero; prevAngular = 0f; break;
            default:                          exitVelocity = prevVelocity; break;
        }

        rb.position = targetPos;
        player.transform.position = targetPos;
        rb.linearVelocity = exitVelocity * velocityMultiplier;
        rb.angularVelocity = prevAngular;

        if (tracker != null) tracker.Override(rb.linearVelocity, rb.angularVelocity);
    }

    private Vector2 GetExitPosition(GameObject player, Collider2D playerCol)
    {
        Bounds bd = destination.col.bounds;
        Vector2 dir = destination.exitDirection.sqrMagnitude > 0.0001f ? destination.exitDirection.normalized : Vector2.up;

        // Player size and offset between its pivot and its collider center
        Vector2 playerExtents = playerCol != null ? (Vector2)playerCol.bounds.extents : Vector2.zero;
        Vector2 pivotToCenter = playerCol != null
            ? (Vector2)playerCol.bounds.center - (Vector2)player.transform.position
            : Vector2.zero;

        // Distance from the destination's center to sit right next to it without touching
        float distance =
            Mathf.Abs(dir.x) * (bd.extents.x + playerExtents.x) +
            Mathf.Abs(dir.y) * (bd.extents.y + playerExtents.y) +
            exitMargin;

        Vector2 exitCenter = (Vector2)bd.center + dir * distance;

        // Keep the position along the platform (the height, on a wall)
        if (destination.keepRelativePosition && playerCol != null)
        {
            Vector2 perp = Vector2.Perpendicular(dir);
            float rel = Vector2.Dot((Vector2)playerCol.bounds.center - (Vector2)col.bounds.center, perp);
            float limit = Mathf.Abs(perp.x) * bd.extents.x + Mathf.Abs(perp.y) * bd.extents.y;
            exitCenter += perp * Mathf.Clamp(rel, -limit, limit);
        }

        return exitCenter - pivotToCenter;
    }

    private void OnDrawGizmos()
    {
        Collider2D c = GetComponent<Collider2D>();
        Vector3 center = c != null ? c.bounds.center : transform.position;

        // Green arrow: side the player exits from when arriving here
        Gizmos.color = Color.green;
        Gizmos.DrawLine(center, center + (Vector3)exitDirection.normalized);

        if (destination == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, destination.transform.position);
    }
}

/// <summary>
/// Stores the Rigidbody2D velocity right before physics resolves collisions,
/// so teleports can keep the speed the player had before hitting the platform.
/// Added to the player automatically by TeleportPlatform.
/// </summary>
[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(Rigidbody2D))]
public class VelocityTracker2D : MonoBehaviour
{
    public Vector2 PreviousVelocity { get; private set; }
    public float PreviousAngularVelocity { get; private set; }

    private Rigidbody2D rb;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void FixedUpdate()
    {
        PreviousVelocity = rb.linearVelocity;
        PreviousAngularVelocity = rb.angularVelocity;
    }

    public void Override(Vector2 velocity, float angularVelocity)
    {
        PreviousVelocity = velocity;
        PreviousAngularVelocity = angularVelocity;
    }
}
