
using UnityEngine;

public class OnCollision_OpenChest : MonoBehaviour
{
    public int chestScore = 1; 
    private bool isOpened = false;
    public AudioSource audioSource;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isOpened) return; // Prevent opening twice

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player collided with " + gameObject.name);

            Transform child = transform.Find("PF Props - Chest 01");
            Transform childOpen = transform.Find("PF Props - Chest 01 Open");

            if (child != null && childOpen != null)
            {
                child.GetComponent<SpriteRenderer>().enabled = false;
                childOpen.GetComponent<SpriteRenderer>().enabled = true;

                Debug.Log("Chest opened!");

                // Play sound effect
                if (audioSource != null)
                    audioSource.Play();
            
                // Add score
                ScoreManager.Instance.AddScore(chestScore);

                isOpened = true;
            }
            else
            {
                Debug.LogWarning("Chest child objects not found!");
            }
        }
    }
}