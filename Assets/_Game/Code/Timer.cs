using UnityEngine;
using TMPro;
using Cainos.PixelArtTopDown_Basic;

public class CountdownTimer : MonoBehaviour
{
    public float timeRemaining =300f; // 5 minutes in seconds
    public TMP_Text timerText;
    public float timer = 0f;
    public UIManager uiManager;
    public TopDownCharacterController playerMovement;
    

    void Update()
    {
        // Only run timers when Level UI is active
        if (uiManager.LevelUICanvas.enabled)
        {
            // Countdown timer
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
            }
            else
            {
                timeRemaining = 0;
                playerMovement.ResetPlayerPosition(); // Reset player position when timer reaches 0
               // Go back to main menu
          uiManager.ReturnToMenu();
            }

            // Secondary timer
            timer += Time.deltaTime;
        }

        // Update UI text every frame
        float minutes = Mathf.FloorToInt(timeRemaining / 60);
        float seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    
}
