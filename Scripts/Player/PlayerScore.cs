/*
 * PlayerScore
 * Keeps the current score and animates the score text with a "flip clock" rotation when it changes.
 * Usage: add it to any object in the scene and assign the score TMP_Text. Call PlayerScore.Instance.AddScore(points).
 */
using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerScore : MonoBehaviour
{
    public static PlayerScore Instance { get; private set; }
    public TMP_Text scoreText;
    public float animationDuration = 0.5f;

    private int score = 0;
    private Coroutine animCoroutine;

    public int CurrentScore => score;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (animCoroutine != null) StopCoroutine(animCoroutine);
        animCoroutine = StartCoroutine(ClockScoreAnimation());
    }

    public void ResetScore()
    {
        score = 0;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = score.ToString();
    }

    private IEnumerator ClockScoreAnimation()
    {
        float duration = animationDuration;
        float elapsed = 0f;
        Quaternion originalRot = scoreText.transform.localRotation;
        Quaternion midRot = Quaternion.Euler(-90, 0, 0);
        Quaternion endRot = Quaternion.Euler(0, 0, 0);

        // Rotate to 90° (edge-on, invisible)
        while (elapsed < duration / 2f)
        {
            scoreText.transform.localRotation = Quaternion.Slerp(originalRot, midRot, elapsed / (duration / 2f));
            elapsed += Time.deltaTime;
            yield return null;
        }
        scoreText.transform.localRotation = midRot;

        // Swap the number while it can't be seen
        UpdateScoreText();

        // Rotate back to 0° to reveal the new number
        elapsed = 0f;
        while (elapsed < duration / 2f)
        {
            scoreText.transform.localRotation = Quaternion.Slerp(midRot, endRot, elapsed / (duration / 2f));
            elapsed += Time.deltaTime;
            yield return null;
        }
        scoreText.transform.localRotation = endRot;
    }
}
