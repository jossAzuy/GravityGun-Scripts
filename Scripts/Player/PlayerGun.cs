/*
 * PlayerGun
 * Core player controller. The gun aims at the mouse, fires a piercing shot and is launched
 * backwards by the recoil. Also handles ammo, auto-reload and the reload bar.
 * Usage: add it to the player (requires a Rigidbody2D), then assign the fire point and the UI references.
 */
using UnityEngine;
using System.Collections;
using TMPro;

public class PlayerGun : MonoBehaviour
{
    [Header("Shooting & Reload")]
    [SerializeField] private float fireRate = 0.3f;
    [SerializeField] private int maxAmmo = 4;
    [SerializeField] private int currentAmmo;
    [SerializeField] private float reloadCooldown = 2f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private float recoilForce = 5f;

    [Header("Gravity")]
    [SerializeField] private float gravityFalling = 2f;
    [SerializeField] private float gravityNormal = 1f;

    [Header("Trail Renderer")]
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private bool enableTrail = true;

    [Header("Shot Line")]
    [SerializeField] private float startWidth = 0.1f;
    [SerializeField] private float endWidth = 0.1f;
    [SerializeField] private float timeToDestroyLine = 0.2f;

    [Header("UI")]
    [SerializeField] private TMP_Text ammoText;                   // Remaining ammo (e.g. "X4")
    [SerializeField] private UnityEngine.UI.Image reloadBarFill;  // Filled image that fills up while reloading
    [SerializeField] private GameObject reloadBarRoot;            // Optional: container (frame + fill) shown during reload

    void OnEnable() => PlayerHealth.OnPlayerDied += HideOnDeath;
    void OnDisable() => PlayerHealth.OnPlayerDied -= HideOnDeath;

    private float nextFireTime = 0f;
    private Rigidbody2D rb;
    private bool isReloading = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentAmmo = maxAmmo;
        UpdateAmmoText();
        SetReloadBarVisible(false);
    }

    void Update()
    {
        if (GamePauseManager.IsPaused) return;

        // Aim at the mouse
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Stronger gravity while falling for a snappier arc
        if (rb != null)
        {
            rb.gravityScale = rb.linearVelocity.y < 0 ? gravityFalling : gravityNormal;
        }

        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime && currentAmmo > 0 && !isReloading)
        {
            CameraShake.Instance.Shake();

            Shoot(direction.normalized);
            nextFireTime = Time.time + fireRate;
            currentAmmo--;
            UpdateAmmoText();

            if (currentAmmo == 0)
            {
                StartCoroutine(AutoReload());
            }
        }

        // Only emit the trail while moving
        if (trailRenderer != null)
        {
            trailRenderer.emitting = enableTrail && rb != null && rb.linearVelocity.magnitude > 0.1f;
        }
    }

    void HideOnDeath()
    {
        SetReloadBarVisible(false); // The bar lives on the Canvas, so it is not hidden with the player
        gameObject.SetActive(false);
    }

    private void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            ammoText.text = $"X{currentAmmo}";
        }
    }

    private void SetReloadBarVisible(bool visible)
    {
        GameObject target = reloadBarRoot != null
            ? reloadBarRoot
            : (reloadBarFill != null ? reloadBarFill.gameObject : null);

        if (target != null)
        {
            target.SetActive(visible);
        }

        if (visible && reloadBarFill != null)
        {
            reloadBarFill.fillAmount = 0f;
        }
    }

    public void Shoot(Vector2 direction)
    {
        // Piercing shot: step along the line and destroy every enemy it touches
        float radius = Mathf.Max(startWidth, endWidth) * 0.5f;
        Vector2 start = firePoint.position;
        Vector2 lastPoint = start;
        float remainingDistance = maxDistance;
        float step = 0.05f;

        while (remainingDistance > 0f)
        {
            Vector2 nextPoint = lastPoint + direction * Mathf.Min(step, remainingDistance);

            Collider2D hit = Physics2D.OverlapCircle(nextPoint, radius);
            if (hit != null && hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                    enemy.DestroyEnemy();
                else
                    Destroy(hit.gameObject);
            }

            lastPoint = nextPoint;
            remainingDistance -= step;
        }

        // The shot line is always drawn to the maximum range
        Debug.DrawLine(start, lastPoint, Color.red, 0.5f);
        ShowPenetratingLine(start, lastPoint);

        AudioManager.Instance.PlayShootSound();

        // Recoil: push the gun opposite to the shot. The faster it moves, the stronger the push
        if (rb != null)
        {
            float playerSpeed = rb.linearVelocity.magnitude / 8.5f;
            float dynamicRecoil = recoilForce + playerSpeed;
            rb.AddForce(-direction * dynamicRecoil, ForceMode2D.Impulse);
        }
    }

    private void ShowPenetratingLine(Vector3 start, Vector3 end)
    {
        GameObject lineObj = new GameObject("ShotLine");
        LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = endWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.yellow;
        lineRenderer.endColor = Color.white;
        lineRenderer.sortingLayerName = "Default";
        lineRenderer.sortingOrder = 10;

        Destroy(lineObj, timeToDestroyLine);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (PlayerHealth.Instance.IsDead) return;

        // Touching an object tagged "Auto" with an empty magazine reloads instantly
        if (collision.gameObject.CompareTag("Auto") && currentAmmo == 0)
        {
            Reload();
        }
        else
        {
            AudioManager.Instance.PlayPlayerBounce();
        }
    }

    private IEnumerator AutoReload()
    {
        isReloading = true;
        SetReloadBarVisible(true);

        float elapsed = 0f;
        while (elapsed < reloadCooldown)
        {
            elapsed += Time.deltaTime;
            if (reloadBarFill != null)
            {
                reloadBarFill.fillAmount = Mathf.Clamp01(elapsed / reloadCooldown);
            }
            yield return null;
        }

        currentAmmo = maxAmmo;
        UpdateAmmoText();
        isReloading = false;
        SetReloadBarVisible(false);

        AudioManager.Instance.PlayReloadAmmoSound();
    }

    public void Reload()
    {
        StopAllCoroutines(); // Instant reload: cancels the auto-reload in progress
        currentAmmo = maxAmmo;
        UpdateAmmoText();
        isReloading = false;
        SetReloadBarVisible(false);

        AudioManager.Instance.PlayReloadAmmoSound();
    }

    public bool IsReloading => isReloading;
    public float ReloadCooldown => reloadCooldown;
    public int CurrentAmmo => currentAmmo;
}
