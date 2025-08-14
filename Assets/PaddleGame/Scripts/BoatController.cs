using UnityEngine;

namespace PaddleGame
{
    public class BoatController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;


        [Header("Boat Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 90f; // degrees per second

        [Header("Paddle Settings")]
        [SerializeField] private Transform leftPaddle;
        [SerializeField] private Transform rightPaddle;
        [SerializeField] private float paddleRotationAngle = 5f; // degrees per paddle
        [SerializeField] private float paddleForce = 3f; // Kürek kuvveti
        [SerializeField] private Animator L_PaddleAnimator;
        [SerializeField] private Animator R_PaddleAnimator;

        [Header("Friction System")]
        [SerializeField] private float friction = 2f; // Sürtünme kuvveti
        [SerializeField] private float minSpeed = 0.1f; // Minimum hız (durma noktası)
        [SerializeField] private float maxSpeed = 10f; // Maksimum hız

        [Header("Gravity System")]
        [SerializeField] private float gravityStrength = 9.81f; // Gravity ağırlığı
        [SerializeField] private float groundLevel = 0f; // Yer seviyesi

        [Header("Water Detection")]
        [SerializeField] private bool isOnWater = true;
        [SerializeField] private int waterContactCount = 0;
        [SerializeField] private float outOfWaterTimeLimit = 3f; // Time in seconds before respawn

        [Header("Effects")]
        [SerializeField] private GameObject splashEffect;
        [SerializeField] private AudioSource paddleAudio;
        [SerializeField] private AudioClip leftPaddleSound;
        [SerializeField] private AudioClip rightPaddleSound;

        private bool leftPaddleActive = false;
        private bool rightPaddleActive = false;
        private bool wasOnWater = true;

        // Out of water timer
        private float outOfWaterTimer = 0f;
        private bool isTimerActive = false;

        // Target rotation system
        private Quaternion targetRotation;

        // Velocity system (gerçekçi fizik)
        private Vector3 currentVelocity = Vector3.zero;
        private Vector3 targetVelocity = Vector3.zero;

        // Gravity system
        private Vector3 gravityVelocity = Vector3.zero;
        private bool isFalling = false;

        // Events for character animations
        public System.Action<bool> OnLeftPaddleActivated;
        public System.Action<bool> OnRightPaddleActivated;

        public System.Action<bool> OnWaterStateChanged;
        private Rigidbody rb;

        private void Awake()
        {
            // Rigidbody'yi devre dışı bırak
            rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                //rb.isKinematic = true;
            }

            // İlk target rotation'ı ayarla
            targetRotation = transform.rotation;
        }

        private void FixedUpdate()
        {
            CheckWaterState();
            UpdateOutOfWaterTimer();
            UpdateRotation();
            UpdateMovement();
            ApplyFriction();
            //ApplyGravity();
        }

        private void UpdateRotation()
        {
            // Smooth rotation to target
            if (transform.rotation != targetRotation)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            }
        }

        private void UpdateMovement()
        {
            // Smooth velocity change
            currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, moveSpeed * Time.fixedDeltaTime);

            // Clamp velocity magnitude to max speed
            if (targetVelocity.magnitude > maxSpeed)
            {
                targetVelocity = targetVelocity.normalized * maxSpeed;
            }

            // Move with current velocity
            if (currentVelocity.magnitude > minSpeed)
            {
                transform.position += currentVelocity * Time.deltaTime;
            }
        }

        private void ApplyFriction()
        {
            // Sürekli sürtünme uygula (velocity magnitude'ına)
            if (targetVelocity.magnitude > minSpeed)
            {
                // Vector3 frictionForce = -currentVelocity.normalized * friction * Time.deltaTime;
                // targetVelocity += frictionForce;
                //currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero , friction * Time.deltaTime);
                targetVelocity = Vector3.Lerp(targetVelocity, Vector3.zero, friction * Time.fixedDeltaTime);
                // Minimum hızın altına düşerse durdur
                if (currentVelocity.magnitude <= minSpeed)
                {
                    currentVelocity = Vector3.zero;
                    targetVelocity = Vector3.zero;
                }
            }
        }

        private void ApplyGravity()
        {
            // Su üzerinde değilse gravity uygula
            if (!isOnWater)
            {
                isFalling = true;

                // Gravity velocity'yi güncelle
                gravityVelocity.y -= gravityStrength * Time.fixedDeltaTime;

                // Gravity ile hareket et
                transform.position += gravityVelocity * Time.fixedDeltaTime;

                // Yer seviyesine ulaştıysa durdur
                if (transform.position.y <= groundLevel)
                {
                    transform.position = new Vector3(transform.position.x, groundLevel, transform.position.z);
                    gravityVelocity = Vector3.zero;
                    isFalling = false;
                }
            }
            else
            {
                // Su üzerindeyse gravity'i sıfırla
                if (isFalling)
                {
                    gravityVelocity = Vector3.zero;
                    isFalling = false;
                    Debug.Log("Boat landed on water - gravity stopped");
                }
            }
        }

        private void CheckWaterState()
        {
            // Check if boat is on water using collider contact
            bool currentlyOnWater = waterContactCount > 0;

            // If water state changed, trigger event
            if (currentlyOnWater != wasOnWater)
            {
                isOnWater = currentlyOnWater;
                OnWaterStateChanged?.Invoke(isOnWater);

                if (isOnWater)
                {
                    Debug.Log("Boat landed on water");
                    // Reset timer when back on water
                    ResetOutOfWaterTimer();
                }
                else
                {
                    Debug.Log("Boat is out of water!");
                    // Start timer when leaving water
                    StartOutOfWaterTimer();
                }
            }

            wasOnWater = currentlyOnWater;
        }

        private void UpdateOutOfWaterTimer()
        {
            if (isTimerActive && !isOnWater)
            {
                outOfWaterTimer += Time.fixedDeltaTime;

                if (outOfWaterTimer >= outOfWaterTimeLimit)
                {
                    Debug.Log($"Boat has been out of water for {outOfWaterTimeLimit} seconds - triggering respawn");
                    TriggerRespawn();
                }
            }
        }

        private void StartOutOfWaterTimer()
        {
            outOfWaterTimer = 0f;
            isTimerActive = true;
            Debug.Log($"Started out of water timer - will respawn in {outOfWaterTimeLimit} seconds");
        }

        private void ResetOutOfWaterTimer()
        {
            outOfWaterTimer = 0f;
            isTimerActive = false;
            Debug.Log("Reset out of water timer - boat is back on water");
        }

        private void TriggerRespawn()
        {
            // Reset timer
            ResetOutOfWaterTimer();

            // Trigger respawn through game manager
            if (gameManager != null)
            {
                Debug.Log("Boat burned - calling game manager for respawn");
                gameManager.OnBoatDied(false); // Reuse existing collision method for respawn
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // Check if the collider has "Water" tag
            if (other.CompareTag("Water"))
            {
                waterContactCount++;
                Debug.Log($"Entered water. Contact count: {waterContactCount}");
            }
        }

        private void OnTriggerExit(Collider other)
        {
            // Check if the collider has "Water" tag
            if (other.CompareTag("Water"))
            {
                waterContactCount--;
                Debug.Log($"Exited water. Contact count: {waterContactCount}");
            }
        }

        public void ActivateLeftPaddle()
        {
            // Only allow paddling when on water
            if (!isOnWater)
            {
                Debug.Log("Cannot paddle - boat is not on water!");
                return;
            }

            leftPaddleActive = true;
            L_PaddleAnimator.Play("Paddle", 0, 0f); // Animasyonu baştan oynat
            // Add right rotation to target
            targetRotation *= Quaternion.Euler(0, paddleRotationAngle, 0);

            // Add velocity in new direction (mevcut hızla birleştir)
            Vector3 newDirection = Quaternion.Euler(0, paddleRotationAngle, 0) * transform.forward;
            Vector3 paddleVelocity = newDirection * paddleForce;

            // Mevcut hızla yeni hızı birleştir
            targetVelocity += paddleVelocity;

            // Play effects
            PlayPaddleEffect(leftPaddle, leftPaddleSound);

            // Trigger animation event
            OnLeftPaddleActivated?.Invoke(true);
        }

        public void ActivateRightPaddle()
        {
            // Only allow paddling when on water
            if (!isOnWater)
            {
                Debug.Log("Cannot paddle - boat is not on water!");
                return;
            }

            rightPaddleActive = true;
            R_PaddleAnimator.Play("Paddle", 0, 0f); // Animasyonu baştan oynat


            // Add left rotation to target
            targetRotation *= Quaternion.Euler(0, -paddleRotationAngle, 0);

            // Add velocity in new direction (mevcut hızla birleştir)
            Vector3 newDirection = Quaternion.Euler(0, -paddleRotationAngle, 0) * transform.forward;
            Vector3 paddleVelocity = newDirection * paddleForce;


            // Mevcut hızla yeni hızı birleştir
            targetVelocity += paddleVelocity;

            // Play effects
            PlayPaddleEffect(rightPaddle, rightPaddleSound);

            // Trigger animation event
            OnRightPaddleActivated?.Invoke(true);
        }

        public void DeactivateLeftPaddle()
        {
            leftPaddleActive = false;
            OnLeftPaddleActivated?.Invoke(false);
        }

        public void DeactivateRightPaddle()
        {
            rightPaddleActive = false;
            OnRightPaddleActivated?.Invoke(false);
        }

        private void PlayPaddleEffect(Transform paddle, AudioClip sound)
        {
            // Play sound
            if (paddleAudio != null && sound != null)
            {
                paddleAudio.PlayOneShot(sound);
            }

            // Create splash effect
            if (splashEffect != null && paddle != null)
            {
                Instantiate(splashEffect, paddle.position, Quaternion.identity);
            }
        }



        // Public methods for external control
        public void ResetRotation()
        {
            targetRotation = Quaternion.identity;
        }

        public void SetTargetRotation(Quaternion rotation)
        {
            targetRotation = rotation;
        }

        public Quaternion GetTargetRotation()
        {
            return targetRotation;
        }

        public void StopMovement()
        {
            targetVelocity = Vector3.zero;
        }

        public void SetFriction(float newFriction)
        {
            friction = newFriction;
        }

        public void SetGravityStrength(float gravity)
        {
            gravityStrength = gravity;
        }

        public void ResetAll()
        {
            currentVelocity = Vector3.zero;
            targetVelocity = Vector3.zero;
            targetRotation = Quaternion.identity;

            // Reset out of water timer when respawning
            ResetOutOfWaterTimer();
        }

        public bool IsLeftPaddleActive() => leftPaddleActive;
        public bool IsRightPaddleActive() => rightPaddleActive;
        public bool IsOnWater() => isOnWater;
        public bool IsFalling() => isFalling;
        public float GetSpeed() => currentVelocity.magnitude;
        public Vector3 GetVelocity() => currentVelocity;
        public int GetWaterContactCount() => waterContactCount;
        public void OnBoatCollision() => gameManager.OnBoatDied(true);
    }
}