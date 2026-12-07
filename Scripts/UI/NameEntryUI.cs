/*
 * NameEntryUI
 * Panel where the player types their name after a game over with a score that makes the leaderboard.
 * Frees the cursor, keeps the input focused and submits with Enter or a button.
 * Usage: add it to the panel that contains the TMP_InputField. PlayerHealth opens it with Show(score, callback).
 * Optionally link SubmitFromButton() to a confirm button's OnClick.
 */
using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class NameEntryUI : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_Text scoreText; // Optional: shows the final score
    public int maxNameLength = 8;

    private Action<string> onSubmit;
    private bool submitted;

    /// <summary>Shows the panel and calls onSubmit with the typed name when the player confirms.</summary>
    public void Show(int score, Action<string> onSubmit)
    {
        this.onSubmit = onSubmit;
        submitted = false;

        gameObject.SetActive(true);

        // The game hides/confines the cursor: free it so the player can click the field and the button
        ShowCursor();

        if (scoreText != null) scoreText.text = score.ToString();

        nameInput.text = "";
        nameInput.characterLimit = maxNameLength;
        nameInput.onSubmit.RemoveAllListeners();
        nameInput.onSubmit.AddListener(Submit); // Enter key

        StartCoroutine(FocusNextFrame());
    }

    void LateUpdate()
    {
        // Another script may lock the cursor again. LateUpdate runs after every Update,
        // so while this panel is open the cursor always ends the frame free and visible.
        if (Cursor.lockState != CursorLockMode.None || !Cursor.visible)
        {
            ShowCursor();
        }

        // A click outside the field deselects it: give the focus back so the player can keep typing
        if (!submitted && Input.GetMouseButtonUp(0))
        {
            StartCoroutine(FocusNextFrame());
        }
    }

    private void ShowCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void SubmitFromButton()
    {
        Submit(nameInput.text);
    }

    private void Submit(string typedName)
    {
        if (submitted) return; // Avoid double submission (Enter + button)
        submitted = true;

        gameObject.SetActive(false);
        onSubmit?.Invoke(typedName);
    }

    private IEnumerator FocusNextFrame()
    {
        yield return null; // Wait one frame so the input field can take focus reliably
        nameInput.Select();
        nameInput.ActivateInputField();
    }
}
