using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Code.Obstacles.ObstacleScripts
{
    public class WaterScript : MonoBehaviour
    {
        private void OnTriggerStay2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                var shoot = collision.transform.parent.GetComponent<PlayerShoot>();
                shoot.linearDamping = 4;
            }
        }

    }
}
