using UnityEngine;

namespace PaddleGame
{
    public class MovingObstacle : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float horizontalSpeed = 2f;
        [SerializeField] private float verticalSpeed = 1f;
        [SerializeField] private float horizontalDistance = 5f;
        [SerializeField] private float verticalDistance = 3f;
        
        [Header("Movement Type")]
        [SerializeField] private bool moveHorizontal = true;
        [SerializeField] private bool moveVertical = true;
        [SerializeField] private bool useSineWave = true; // Smooth sine wave movement
        
        [Header("Start Position")]
        [SerializeField] private Vector3 startPosition;
        
        private Vector3 originalPosition;
        private float time = 0f;
        
        private void Start()
        {
            // Başlangıç pozisyonunu kaydet
            originalPosition = transform.position;
            startPosition = originalPosition;
        }
        
        private void Update()
        {
            UpdateMovement();
        }
        
        private void UpdateMovement()
        {
            time += Time.deltaTime;
            
            Vector3 newPosition = startPosition;
            
            if (moveHorizontal)
            {
                if (useSineWave)
                {
                    // Smooth sine wave horizontal movement
                    float horizontalOffset = Mathf.Sin(time * horizontalSpeed) * horizontalDistance;
                    newPosition.x = startPosition.x + horizontalOffset;
                }
                else
                {
                    // Linear horizontal movement
                    float horizontalOffset = Mathf.PingPong(time * horizontalSpeed, horizontalDistance * 2) - horizontalDistance;
                    newPosition.x = startPosition.x + horizontalOffset;
                }
            }
            
            if (moveVertical)
            {
                if (useSineWave)
                {
                    // Smooth sine wave vertical movement
                    float verticalOffset = Mathf.Sin(time * verticalSpeed) * verticalDistance;
                    newPosition.y = startPosition.y + verticalOffset;
                }
                else
                {
                    // Linear vertical movement
                    float verticalOffset = Mathf.PingPong(time * verticalSpeed, verticalDistance * 2) - verticalDistance;
                    newPosition.y = startPosition.y + verticalOffset;
                }
            }
            
            // Pozisyonu güncelle
            transform.position = newPosition;
        }
        
        // Public methods for runtime control
        public void SetHorizontalSpeed(float speed)
        {
            horizontalSpeed = speed;
        }
        
        public void SetVerticalSpeed(float speed)
        {
            verticalSpeed = speed;
        }
        
        public void SetHorizontalDistance(float distance)
        {
            horizontalDistance = distance;
        }
        
        public void SetVerticalDistance(float distance)
        {
            verticalDistance = distance;
        }
        
        public void SetMovementType(bool horizontal, bool vertical)
        {
            moveHorizontal = horizontal;
            moveVertical = vertical;
        }
        
        public void SetUseSineWave(bool useSine)
        {
            useSineWave = useSine;
        }
        
        public void ResetToStartPosition()
        {
            transform.position = startPosition;
            time = 0f;
        }
        
        public void PauseMovement()
        {
            enabled = false;
        }
        
        public void ResumeMovement()
        {
            enabled = true;
        }
        
        // Gizmos for debugging
        private void OnDrawGizmosSelected()
        {
            if (Application.isPlaying)
            {
                // Draw movement area
                Gizmos.color = Color.yellow;
                Vector3 center = startPosition;
                Vector3 size = new Vector3(horizontalDistance * 2, verticalDistance * 2, 1f);
                Gizmos.DrawWireCube(center, size);
                
                // Draw start position
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(startPosition, 0.5f);
                
                // Draw current position
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, 0.3f);
            }
        }
        
        // Editor helper methods
        [ContextMenu("Reset Position")]
        private void ResetPositionContext()
        {
            if (Application.isPlaying)
            {
                ResetToStartPosition();
            }
        }
        
        [ContextMenu("Pause Movement")]
        private void PauseMovementContext()
        {
            if (Application.isPlaying)
            {
                PauseMovement();
            }
        }
        
        [ContextMenu("Resume Movement")]
        private void ResumeMovementContext()
        {
            if (Application.isPlaying)
            {
                ResumeMovement();
            }
        }
    }
} 