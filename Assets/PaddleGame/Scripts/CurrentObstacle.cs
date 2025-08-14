using UnityEngine;

namespace PaddleGame
{
    public class CurrentObstacle : ObstacleBase
    {
        [Header("Current Settings")]
        [SerializeField] private Vector3 currentDirection = Vector3.forward;
        [SerializeField] private float currentStrength = 5f;
        [SerializeField] private float currentRadius = 3f;
        [SerializeField] private bool isCircular = false;
        [SerializeField] private float circularSpeed = 2f;
        
        [Header("Current Effects")]
        [SerializeField] private GameObject waterRippleEffect;
        [SerializeField] private AudioClip currentSound;
        [SerializeField] private ParticleSystem waterFlowEffect;
        
        private float currentAngle = 0f;
        private Vector3 originalCurrentDirection;
        
        protected override void Start()
        {
            base.Start();
            
            // Currents don't damage, they push
            damageForce = 0f;
            pushForce = currentStrength;
            
            originalCurrentDirection = currentDirection.normalized;
            
            // Setup effects
            if (hitSound == null)
                hitSound = currentSound;
        }
        
        private void Update()
        {
            if (isCircular)
            {
                UpdateCircularCurrent();
            }
            
            UpdateWaterEffects();
        }
        
        private void UpdateCircularCurrent()
        {
            currentAngle += circularSpeed * Time.deltaTime;
            currentDirection = new Vector3(
                Mathf.Cos(currentAngle),
                0f,
                Mathf.Sin(currentAngle)
            ).normalized;
        }
        
        private void UpdateWaterEffects()
        {
            if (waterFlowEffect != null)
            {
                // Update particle system direction
                var main = waterFlowEffect.main;
                main.startRotation = Mathf.Atan2(currentDirection.z, currentDirection.x) * Mathf.Rad2Deg;
            }
        }
        
        // protected override void OnBoatCollision(BoatController boat)
        // {
        //     // Currents don't cause damage, just push
        //     ApplyCurrentForce(boat);
            
        //     // Play current effects
        //     PlayCurrentEffects();
        // }
        
        private void ApplyCurrentForce(BoatController boat)
        {
            Rigidbody boatRb = boat.GetComponent<Rigidbody>();
            if (boatRb != null)
            {
                // Apply continuous force while in current
                Vector3 forceDirection = currentDirection;
                boatRb.AddForce(forceDirection * currentStrength, ForceMode.Force);
                
                // Apply slight rotation to align with current
                Vector3 boatForward = boat.transform.forward;
                float angle = Vector3.SignedAngle(boatForward, currentDirection, Vector3.up);
                Vector3 rotationForce = Vector3.up * angle * 0.1f;
                boatRb.AddTorque(rotationForce, ForceMode.Force);
            }
        }
        
        private void PlayCurrentEffects()
        {
            // Play water flow sound
            if (audioSource != null && currentSound != null)
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.PlayOneShot(currentSound);
                }
            }
            
            // Create water ripple effect
            if (waterRippleEffect != null)
            {
                Instantiate(waterRippleEffect, transform.position, Quaternion.identity);
            }
        }
        
        private void OnTriggerStay(Collider other)
        {
            if (!isActive) return;
            
            BoatController boat = other.GetComponent<BoatController>();
            if (boat != null)
            {
                // Apply continuous current force
                ApplyCurrentForce(boat);
            }
        }
        
        public Vector3 GetCurrentDirection() => currentDirection;
        public float GetCurrentStrength() => currentStrength;
        public float GetCurrentRadius() => currentRadius;
        public bool IsCircular() => isCircular;
    }
} 