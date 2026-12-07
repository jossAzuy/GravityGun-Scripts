/*
 * PlayerHealth
 * Lives, damage, invulnerability frames and the whole game-over flow
 * (game over menu, name entry if the score makes the leaderboard, then the leaderboard).
 * Usage: add it to the player. Enemies and hazards must use the "Enemy" or "Hazard" tag with a trigger collider.
 * Other systems can react to death by subscribing to PlayerHealth.OnPlayerDied.
 */
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    // Raised once when the player runs out of lives
    public static event System.Action OnPlayerDied;

    public int lives = 3;
    public TextMeshProUGUI livesText;
    private bool isDead = false;
    public bool IsDead => isDead;

    [Header("Debug/Invulnerability")]
    public bool godMode = false;

    public float invulnerabilityDuration = 2f;
    private bool isInvulnerable = false;

    public SpriteRenderer playerSprite;
    public GameObject gameOverMenu;

    [FormerlySerializedAs("gameObjectToDisable1")]
    public GameObject scenery; // Hidden on death so it does not show behind the leaderboard

    [Header("Leaderboard")]
    public NameEntryUI nameEntry;        // Panel where the player types their name
    public GameObject leaderboardPanel;  // Must start disabled in the scene

    private int finalScore; // Score captured at the moment of death

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (gameOverMenu != null) gameOverMenu.SetActive(false);
        if (nameEntry != null) nameEntry.gameObject.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);

        UpdateLivesText();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsDead || godMode) return;

        if (other.CompareTag("Enemy") || other.CompareTag("Hazard"))
        {
            LoseLife();
        }
    }

    public void LoseLife()
    {
        if (isDead || isInvulnerable) return;

        lives--;

        AudioManager.Instance.PlayPlayerTakeDamage();
        UpdateLivesText();

        if (lives <= 0)
        {
            isDead = true;
            HandleDeath();
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        // Blink the sprite while invulnerable
        if (playerSprite != null)
        {
            float elapsedTime = 0f;
            while (elapsedTime < invulnerabilityDuration)
            {
                playerSprite.enabled = !playerSprite.enabled;
                yield return new WaitForSeconds(0.20f);
                elapsedTime += 0.2f;
            }
            playerSprite.enabled = true;
        }

        isInvulnerable = false;
    }

    private void UpdateLivesText()
    {
        if (livesText != null)
        {
            livesText.text = $"LIVES:{lives}";
        }
    }

    private void HandleDeath()
    {
        if (gameOverMenu != null)
        {
            gameOverMenu.SetActive(true);
        }
        else
        {
            Debug.LogError("Game Over menu is not assigned in the inspector.");
        }

        // Capture the score now, so nothing that happens afterwards can change it
        finalScore = PlayerScore.Instance != null ? PlayerScore.Instance.CurrentScore : 0;

        // Let every subscribed system react (hide the player, stop and clear the spawner, etc.)
        OnPlayerDied?.Invoke();

        if (scenery != null)
        {
            scenery.SetActive(false);
        }

        if (LeaderboardManager.Instance == null)
        {
            Debug.LogError("LeaderboardManager is missing in the scene.");
            ShowLeaderboard();
            return;
        }

        bool qualifies = LeaderboardManager.Instance.QualifiesForLeaderboard(finalScore);

        if (!qualifies)
        {
            ShowLeaderboard(); // Not a top score: nothing to save, no name needed
        }
        else if (nameEntry != null)
        {
            nameEntry.Show(finalScore, OnNameSubmitted);
        }
        else
        {
            Debug.LogWarning("Name entry panel is not assigned: saving with the default name.");
            OnNameSubmitted("");
        }
    }

    private void OnNameSubmitted(string typedName)
    {
        // Empty names fall back to LeaderboardManager.defaultName
        LeaderboardManager.Instance.AddEntry(typedName, finalScore);
        ShowLeaderboard();
    }

    private void ShowLeaderboard()
    {
        // LeaderboardUI refreshes itself in OnEnable
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Leaderboard panel is not assigned in the inspector.");
        }

        // Restart is only enabled now, so pressing R while typing the name does not reload the scene
        EnableRestartInput();
    }

    private void EnableRestartInput()
    {
        // This GameObject may already be disabled (Update stops on inactive objects),
        // so the restart key is handled by an object that stays active: the leaderboard panel.
        GameObject host = leaderboardPanel != null ? leaderboardPanel : gameOverMenu;
        if (host == null) return;

        if (host.GetComponent<RestartOnKey>() == null)
        {
            host.AddComponent<RestartOnKey>();
        }
    }
}
