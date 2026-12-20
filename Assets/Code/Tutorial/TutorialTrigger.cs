using System;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Code.Tutorial
{
    public class TutorialTrigger : MonoBehaviour
    {
        public string tutorialTextDisplay;
        public bool PlayerInside;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                Debug.Log("Player is touching the tutorial trigger");
                PlayerInside = true;
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                Debug.Log("Player left tutorial trigger");

                PlayerInside = false;
            }
        }
    }
}
