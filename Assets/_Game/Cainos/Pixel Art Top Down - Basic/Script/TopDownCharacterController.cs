using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{
    public class TopDownCharacterController : MonoBehaviour
    {
        private Vector3 startPosition;

        public float speed;

        private Animator animator;

        public UIManager uiManager;

        private void Start()
        {
           
            animator = GetComponent<Animator>();
             // Save the starting position when the scene loads
            startPosition = transform.position;
        }

        public void ResetPlayerPosition()
        {
            // Reset the player's position to the starting position
            transform.position = startPosition;
        }

        private void Update()
        {
            // Only allow movement when Level UI is active
            if (!uiManager.LevelUICanvas.enabled)
            return;

            Vector2 dir = Vector2.zero;
            if (Input.GetKey(KeyCode.A))
            {
                dir.x = -1;
                animator.SetInteger("Direction", 3);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                dir.x = 1;
                animator.SetInteger("Direction", 2);
            }

            if (Input.GetKey(KeyCode.W))
            {
                dir.y = 1;
                animator.SetInteger("Direction", 1);
            }
            else if (Input.GetKey(KeyCode.S))
            {
                dir.y = -1;
                animator.SetInteger("Direction", 0);
            }

            dir.Normalize();
            animator.SetBool("IsMoving", dir.magnitude > 0);

            GetComponent<Rigidbody2D>().linearVelocity = speed * dir;
        }
    }
}
