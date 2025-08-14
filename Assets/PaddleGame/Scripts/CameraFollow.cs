using UnityEngine;

namespace PaddleGame
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target Settings")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0, 8, -10);
        [SerializeField] private bool lookAtTarget = true;
        
        [Header("Follow Settings")]
        [SerializeField] private float followSpeed = 5f;
        [SerializeField] private float rotationSpeed = 3f;
        [SerializeField] private bool useSmoothFollow = true;
        
        [Header("Look Ahead")]
        [SerializeField] private bool useLookAhead = true;
        [SerializeField] private float lookAheadDistance = 3f;
        [SerializeField] private float lookAheadSpeed = 2f;
        
        [Header("Boundaries")]
        [SerializeField] private bool useBoundaries = false;
        [SerializeField] private float minX = -50f;
        [SerializeField] private float maxX = 50f;
        [SerializeField] private float minZ = -50f;
        [SerializeField] private float maxZ = 50f;
        
        [Header("Height Settings")]
        [SerializeField] private bool adjustHeightBySpeed = true;
        [SerializeField] private float minHeight = 5f;
        [SerializeField] private float maxHeight = 15f;
        [SerializeField] private float speedForMaxHeight = 10f;
        
        private Vector3 currentVelocity;
        private Vector3 lookAheadPosition;
        private BoatController boatController;
        
        private void Start()
        {
            // Find target if not assigned
            if (target == null)
            {
                boatController = FindObjectOfType<BoatController>();
                if (boatController != null)
                {
                    target = boatController.transform;
                }
            }
            
            // Set initial position
            if (target != null)
            {
                transform.position = CalculateTargetPosition();
                if (lookAtTarget)
                {
                    transform.LookAt(target);
                }
            }
        }
        
        private void LateUpdate()
        {
            if (target == null) return;
            
            // Calculate target position
            Vector3 targetPosition = CalculateTargetPosition();
            
            // Apply boundaries if enabled
            if (useBoundaries)
            {
                targetPosition = ClampToBoundaries(targetPosition);
            }
            
            // Move camera
            if (useSmoothFollow)
            {
                transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, 1f / followSpeed);
            }
            else
            {
                transform.position = targetPosition;
            }
            
            // Rotate camera to look at target
            if (lookAtTarget)
            {
                Vector3 lookTarget = target.position;
                
                // Apply look ahead if enabled
                if (useLookAhead && boatController != null)
                {
                    Vector3 boatVelocity = boatController.GetVelocity();
                    if (boatVelocity.magnitude > 0.1f)
                    {
                        lookAheadPosition = Vector3.Lerp(lookAheadPosition, 
                            target.position + boatVelocity.normalized * lookAheadDistance, 
                            lookAheadSpeed * Time.deltaTime);
                        lookTarget = lookAheadPosition;
                    }
                }
                
                Quaternion targetRotation = Quaternion.LookRotation(lookTarget - transform.position);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        
        private Vector3 CalculateTargetPosition()
        {
            Vector3 basePosition = target.position + offset;
            
            // Adjust height based on boat speed if enabled
            if (adjustHeightBySpeed && boatController != null)
            {
                float speed = boatController.GetSpeed();
                float speedRatio = Mathf.Clamp01(speed / speedForMaxHeight);
                float targetHeight = Mathf.Lerp(minHeight, maxHeight, speedRatio);
                
                basePosition.y = target.position.y + targetHeight;
            }
            
            return basePosition;
        }
        
        private Vector3 ClampToBoundaries(Vector3 position)
        {
            return new Vector3(
                Mathf.Clamp(position.x, minX, maxX),
                position.y,
                Mathf.Clamp(position.z, minZ, maxZ)
            );
        }
        
        // Public methods for runtime adjustments
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
        
        public void SetOffset(Vector3 newOffset)
        {
            offset = newOffset;
        }
        
        public void SetFollowSpeed(float newSpeed)
        {
            followSpeed = newSpeed;
        }
        
        public void SetLookAhead(bool enabled)
        {
            useLookAhead = enabled;
        }
        
        public void SetBoundaries(bool enabled, float minX, float maxX, float minZ, float maxZ)
        {
            useBoundaries = enabled;
            this.minX = minX;
            this.maxX = maxX;
            this.minZ = minZ;
            this.maxZ = maxZ;
        }
        
        // Gizmos for debugging
        private void OnDrawGizmosSelected()
        {
            if (target != null)
            {
                // Draw target position
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(target.position, 1f);
                
                // Draw camera target position
                Gizmos.color = Color.blue;
                Vector3 targetPos = CalculateTargetPosition();
                Gizmos.DrawWireSphere(targetPos, 0.5f);
                
                // Draw look ahead position
                if (useLookAhead && boatController != null)
                {
                    Gizmos.color = Color.red;
                    Vector3 lookAhead = target.position + boatController.GetVelocity().normalized * lookAheadDistance;
                    Gizmos.DrawWireSphere(lookAhead, 0.3f);
                }
                
                // Draw boundaries
                if (useBoundaries)
                {
                    Gizmos.color = Color.green;
                    Vector3 center = new Vector3((minX + maxX) * 0.5f, target.position.y, (minZ + maxZ) * 0.5f);
                    Vector3 size = new Vector3(maxX - minX, 1f, maxZ - minZ);
                    Gizmos.DrawWireCube(center, size);
                }
            }
        }
    }
} 