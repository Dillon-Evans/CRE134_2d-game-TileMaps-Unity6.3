using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TeleportManager;

//when something get into the alta, make the runes glow
namespace Cainos.PixelArtTopDown_Basic
{
    public class PropsAltar : MonoBehaviour
    {
        public List<SpriteRenderer> runes;
        public float lerpSpeed;

        public TeleportType teleportType;
        public TeleportManager teleportManager;

        private Transform player;
        private bool playerInside = false;

        private Color curColor;
        private Color targetColor;

        public AudioSource AltarAudioSource;

        private void Awake()
        {
            targetColor = runes[0].color;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))

            {
                playerInside = true;
                player = other.transform;
                targetColor.a = 1.0f;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInside = false;
                player = null;
                targetColor.a = 0.0f;
            }
        }

        private void Update()
        {
            curColor = Color.Lerp(curColor, targetColor, lerpSpeed * Time.deltaTime);

            foreach (var r in runes)
            {
                r.color = curColor;
            }
            if (playerInside && Input.GetKeyDown(KeyCode.E))
            {
                if (AltarAudioSource != null)
                    AltarAudioSource.Play();
                Transform dest = teleportManager.GetDestination(teleportType);

                if (dest != null)
                {
                    player.position = dest.position;
                }
            }
        }

       
    }
}
