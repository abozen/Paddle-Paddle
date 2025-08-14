using UnityEngine;

namespace PaddleGame
{
    public class CheckpointTrigger : MonoBehaviour
    {
        [Header("Checkpoint Settings")]
        [SerializeField] private int checkpointIndex = 1; // Checkpoints start from index 1
        [SerializeField] private bool isFinishPoint = false;
        [SerializeField] private float triggerRadius = 3f;
        
        [Header("Visual Effects")]
        [SerializeField] private GameObject checkpointEffect;
        [SerializeField] private AudioClip checkpointSound;
        [SerializeField] private AudioSource audioSource;
        
        [Header("UI")]
        [SerializeField] private GameObject checkpointUI;
        [SerializeField] private float uiDisplayTime = 2f;
        
        private bool isTriggered = false;
        private GameManager gameManager;
        
        private void Start()
        {
            gameManager = FindObjectOfType<GameManager>();
            
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
                
            // Setup trigger collider
            SetupTriggerCollider();
        }
        
        private void SetupTriggerCollider()
        {
            Collider triggerCollider = GetComponent<Collider>();
            if (triggerCollider == null)
            {
                // Add sphere collider as trigger
                SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
                sphereCollider.radius = triggerRadius;
                sphereCollider.isTrigger = true;
            }
            else
            {
                triggerCollider.isTrigger = true;
            }
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (isTriggered) return;
            
            BoatController boat = other.GetComponent<BoatController>();
            if (boat != null)
            {
                TriggerCheckpoint();
            }
        }
        
        private void TriggerCheckpoint()
        {
            isTriggered = true;
            
            // Notify game manager
            if (gameManager != null)
            {
                gameManager.CheckpointReached(checkpointIndex);
            }
            
            // Play effects
            PlayCheckpointEffects();
            
            // Show UI
            ShowCheckpointUI();
            
            Debug.Log($"Checkpoint {checkpointIndex} reached!");
        }
        
        private void PlayCheckpointEffects()
        {
            // Play sound
            if (audioSource != null && checkpointSound != null)
            {
                audioSource.PlayOneShot(checkpointSound);
            }
            
            // Spawn effect
            if (checkpointEffect != null)
            {
                Instantiate(checkpointEffect, transform.position, Quaternion.identity);
            }
        }
        
        private void ShowCheckpointUI()
        {
            if (checkpointUI != null)
            {
                checkpointUI.SetActive(true);
                StartCoroutine(HideCheckpointUI());
            }
        }
        
        private System.Collections.IEnumerator HideCheckpointUI()
        {
            yield return new WaitForSeconds(uiDisplayTime);
            
            if (checkpointUI != null)
            {
                checkpointUI.SetActive(false);
            }
        }
        
        public void ResetCheckpoint()
        {
            isTriggered = false;
        }
        
        public int GetCheckpointIndex() => checkpointIndex;
        public bool IsFinishPoint() => isFinishPoint;
        public bool IsTriggered() => isTriggered;
        
        // Visual debugging
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = isFinishPoint ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
            
            // Draw checkpoint number
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, 
                isFinishPoint ? "FINISH" : $"CP {checkpointIndex}");
            #endif
        }
    }
} 