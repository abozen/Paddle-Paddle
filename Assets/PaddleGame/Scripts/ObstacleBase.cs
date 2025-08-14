using UnityEngine;

namespace PaddleGame
{
    public class ObstacleBase : MonoBehaviour
    {
        [Header("Obstacle Settings")]
        [SerializeField] protected float damageForce = 10f;
        [SerializeField] protected float pushForce = 5f;
        [SerializeField] protected bool isDestructible = false;
        [SerializeField] protected float health = 100f;
        
        [Header("Effects")]
        [SerializeField] protected GameObject hitEffect;
        [SerializeField] protected AudioClip hitSound;
        [SerializeField] protected AudioSource audioSource;
        
        [Header("Visual")]
        [SerializeField] protected bool animateOnHit = false;
        [SerializeField] protected float animationDuration = 0.5f;
        
        protected bool isActive = true;
        protected float currentHealth;
        
        protected virtual void Start()
        {
            currentHealth = health;
            
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
        }
        
        protected void OnTriggerEnter(Collider other)
        {
            if (!isActive) return;
            
            BoatController boat = other.GetComponent<BoatController>();
            if (boat != null)
            {
                OnBoatCollision(boat);
            }
        }
        
        // protected virtual void OnCollisionEnter(Collision collision)
        // {
        //     if (!isActive) return;
            
        //     BoatController boat = collision.gameObject.GetComponent<BoatController>();
        //     if (boat != null)
        //     {
        //         OnBoatCollision(boat);
        //     }
        // }
        
        protected void OnBoatCollision(BoatController boat)
        {
            // Apply damage/push force to boat
            //Rigidbody boatRb = boat.GetComponent<Rigidbody>();
            // if (boatRb != null)
            // {
            //     Vector3 pushDirection = (boat.transform.position - transform.position).normalized;
            //     //boatRb.isKinematic = false;
            //     boatRb.AddForce(pushDirection * pushForce, ForceMode.Impulse);
            // }
            
            // Play effects
            PlayHitEffects();
            boat.OnBoatCollision();
            Debug.Log("!!!!! Died!!");
        }
        
        protected virtual void PlayHitEffects()
        {
            // Play sound
            if (audioSource != null && hitSound != null)
            {
                audioSource.PlayOneShot(hitSound);
            }
            
            // Spawn hit effect
            if (hitEffect != null)
            {
                Instantiate(hitEffect, transform.position, Quaternion.identity);
            }
        }
        

        
        public bool IsActive() => isActive;

    }
} 