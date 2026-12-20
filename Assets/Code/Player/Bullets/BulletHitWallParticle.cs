using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Code.Player.Bullets
{
    public class BulletHitWallParticle : MonoBehaviour
    {
        bool alreadyParticled = false;
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.transform.CompareTag("Tilemap") && !alreadyParticled)
            {
                alreadyParticled = true;
                GetComponent<ParticleHolder>().useParticle(transform,0);
            }
        }
    }
}
