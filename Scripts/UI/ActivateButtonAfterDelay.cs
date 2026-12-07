/*
 * ActivateButtonAfterDelay
 * Hides a button when the scene starts and shows it after a delay
 * (e.g. so the player doesn't skip a screen by accident).
 * Usage: add it to any object, assign the button and the delay in seconds.
 */
using UnityEngine;
using UnityEngine.UI;

public class ActivateButtonAfterDelay : MonoBehaviour
{
    public Button targetButton;
    public float delay = 5f;

    void Start()
    {
        if (targetButton != null)
        {
            targetButton.gameObject.SetActive(false);
            Invoke(nameof(ActivateButton), delay);
        }
    }

    void ActivateButton()
    {
        if (targetButton != null)
        {
            targetButton.gameObject.SetActive(true);
        }
    }
}
