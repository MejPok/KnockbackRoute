using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Code.Obstacles.ObstacleScripts
{
    public class SpeedBoost : MonoBehaviour
    {
        public float speedBoostScale;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.CompareTag("Player"))
            {
                var rb = collision.transform.GetComponent<Rigidbody2D>();
                rb.linearVelocity = rb.linearVelocity * speedBoostScale;
            }
        }
    }
}
