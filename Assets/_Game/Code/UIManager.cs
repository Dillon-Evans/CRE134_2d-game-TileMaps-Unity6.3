using UnityEngine;
using Cainos.PixelArtTopDown_Basic;

public class UIManager : MonoBehaviour
{
    public Canvas MainMenuCanvas;
    public Canvas LevelUICanvas;
    public TopDownCharacterController playerMovement;
    public CountdownTimer countdownTimer;

    public void ReturnToMenu()
{
    MainMenuCanvas.enabled = true;
    LevelUICanvas.enabled = false;
}



    void Start()
    {
        MainMenuCanvas.enabled = true;
        LevelUICanvas.enabled = false;
    }

    public void StartGame()
    {
        MainMenuCanvas.enabled = false;
        LevelUICanvas.enabled = true;
        countdownTimer.timeRemaining = 300f; // reset countdown
        countdownTimer.timer = 0f;             // reset secondary timer
        playerMovement.ResetPlayerPosition(); // reset player position
    }
}
