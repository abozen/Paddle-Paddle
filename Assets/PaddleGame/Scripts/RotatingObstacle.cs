using UnityEngine;

namespace PaddleGame
{
    public class RotatingObstacle : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [SerializeField] private float rotationSpeed = 90f; // degrees per second
        [SerializeField] private bool rotateClockwise = true;
        [SerializeField] private Vector3 rotationAxis = Vector3.up;


        private float time = 0f;
        
        private void Update()
        {
            UpdateRotation();
            //UpdateMovement();
        }
        
        private void UpdateRotation()
        {
            // X ekseni etrafında dönme
            float rotationDirection = rotateClockwise ? 1f : -1f;
            transform.Rotate(rotationAxis * rotationSpeed * rotationDirection * Time.deltaTime);
        }
    }
}