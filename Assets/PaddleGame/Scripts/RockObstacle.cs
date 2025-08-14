using UnityEngine;

namespace PaddleGame
{
    public class RockObstacle : ObstacleBase
    {
        [Header("Rock Settings")]
        [SerializeField] private float rockDamage = 15f;
        [SerializeField] private float rockPushForce = 8f;
        [SerializeField] private bool isSubmerged = false;
        [SerializeField] private float submergedDepth = 0.5f;
        
        [Header("Rock Effects")]
        [SerializeField] private GameObject waterSplashEffect;
        [SerializeField] private AudioClip rockHitSound;
        [SerializeField] private ParticleSystem rockDustEffect;
        
        protected override void Start()
        {
            base.Start();
            
            // Set rock-specific values
            damageForce = rockDamage;
            pushForce = rockPushForce;
            
            // Setup submerged rock
            if (isSubmerged)
            {
                SetupSubmergedRock();
            }
            
            // Setup effects
            if (hitSound == null)
                hitSound = rockHitSound;
        }
        
        private void SetupSubmergedRock()
        {
            // Position rock partially underwater
            Vector3 position = transform.position;
            position.y -= submergedDepth;
            transform.position = position;
            
            // Add water splash effect
            if (waterSplashEffect != null)
            {
                Instantiate(waterSplashEffect, transform.position + Vector3.up * 0.1f, Quaternion.identity);
            }
        }
        
        // protected override void OnBoatCollision(BoatController boat)
        // {
        //     base.OnBoatCollision(boat);
            
        //     // Rock-specific collision effects
        //     PlayRockHitEffects();
            
        //     // Apply additional damage for submerged rocks
        //     if (isSubmerged)
        //     {
        //         ApplySubmergedDamage(boat);
        //     }
        // }
        
        private void PlayRockHitEffects()
        {
            // Play rock dust effect
            if (rockDustEffect != null)
            {
                rockDustEffect.Play();
            }
            
            // Create water splash
            if (waterSplashEffect != null)
            {
                Instantiate(waterSplashEffect, transform.position + Vector3.up * 0.1f, Quaternion.identity);
            }
        }
        
        private void ApplySubmergedDamage(BoatController boat)
        {
            // Submerged rocks cause more damage and can capsize the boat
            Rigidbody boatRb = boat.GetComponent<Rigidbody>();
            if (boatRb != null)
            {
                // Apply upward force that can capsize
                Vector3 upwardForce = Vector3.up * (pushForce * 0.5f);
                boatRb.AddForce(upwardForce, ForceMode.Impulse);
                
                // Add rotation force
                Vector3 rotationForce = Vector3.forward * (pushForce * 0.3f);
                boatRb.AddTorque(rotationForce, ForceMode.Impulse);
            }
        }
        
        public bool IsSubmerged() => isSubmerged;
        public float GetSubmergedDepth() => submergedDepth;
    }
} 