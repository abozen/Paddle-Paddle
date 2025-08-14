using UnityEngine;


namespace PaddleGame
{

    public class DikenObstacle : MonoBehaviour
    {
        [Header("Obstacle Settings")]
        [SerializeField] private float downTime = 3f;
        [SerializeField] private float upTime = 1f;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float moveDistance = 5f;

        [Header("Optional")]
        [SerializeField] private AudioSource audioSource; // Ses efekti varsa atayabilirsin.

        private Vector3 downPos;
        private Vector3 upPos;
        private float timer = 0f;
        private bool isMovingUp = true;

        private void Start()
        {
            downPos = transform.position;
            upPos = downPos + Vector3.up * moveDistance;
        }

        private void Update()
        {
            timer += Time.deltaTime;

            // Hareketi uygula
            Vector3 targetPos = isMovingUp ? upPos : downPos;
            transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);

            // Yön değiştirme zamanı geldi mi?
            if (isMovingUp && timer >= upTime)
            {
                SwitchDirection();
            }
            else if (!isMovingUp && timer >= downTime)
            {
                SwitchDirection();
            }
        }

        private void SwitchDirection()
        {
            isMovingUp = !isMovingUp;
            timer = 0f;

            if (audioSource != null)
                audioSource.Play();
        }
    }
}