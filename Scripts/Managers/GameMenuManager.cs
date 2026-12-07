/*
 * GameMenuManager
 * Pauses the game on start and shows the main menu until the player presses Play.
 * Usage: add it to any object in the scene, assign the menu panel and link OnPlayButton() to the Play button's OnClick.
 */
using UnityEngine;

public class GameMenuManager : MonoBehaviour
{
    public GameObject menuPanel;

    void Start()
    {
        Time.timeScale = 0f;
        menuPanel.SetActive(true);
    }

    public void OnPlayButton()
    {
        Time.timeScale = 1f;
        menuPanel.SetActive(false);
    }
}
