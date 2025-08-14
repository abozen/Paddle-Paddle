using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace PaddleGame
{
    public class GameManager : MonoBehaviour
    {
        [Header("Game Settings")]
        [SerializeField] private float gameTime = 300f; // 5 minutes
        [SerializeField] private float respawnDelay = 2f;

        [Header("Level References")]
        [SerializeField] private Transform[] checkpoints; // Index 0 = start position, Index 1+ = actual checkpoints
        [SerializeField] private Transform finishPoint;
        [SerializeField] private Transform startPoint; // Legacy - now use checkpoints[0]
        [SerializeField] BoatController boatController;
        [SerializeField] SoundController soundController;


        [Header("Effects")]
        [SerializeField] private TransitionEffect transitionEffect;

        [Header("Statistics")]
        [SerializeField] private GameStats gameStats;

        [Header("UI References")]
        [SerializeField] private GameObject gameUI;
        [SerializeField] private GameObject pauseUI;
        [SerializeField] private GameObject gameOverUI;
        [SerializeField] private GameObject victoryUI;

        [Header("Game State")]
        [SerializeField] private bool isGameActive = false;
        [SerializeField] private bool isPaused = false;



        public int currentCheckpoint = 0;
        private float currentGameTime;
        private bool gameWon = false;
        private bool gameLost = false;

        // Respawn control to prevent multiple death registrations
        private bool isRespawning = false;

        // Events
        public System.Action<float> OnTimeChanged;
        public System.Action<int> OnCheckpointReached;
        public System.Action OnGameWon;
        public System.Action OnGameLost;
        public System.Action OnGamePaused;
        public System.Action OnGameResumed;

        private void Start()
        {
            InitializeGame();
            RespawnBoat();
        }

        private void Update()
        {
            if (isGameActive && !isPaused)
            {
                UpdateGameTime();
                CheckGameConditions();
            }

            HandleInput();
        }

        private void InitializeGame()
        {
            // Setup game state
            currentGameTime = gameTime;
            isGameActive = true;

            // Load last checkpoint from PlayerPrefs
            currentCheckpoint = PlayerPrefs.GetInt("LastCheckpoint", 0);

            // Setup UI
            if (gameUI != null) gameUI.SetActive(true);
            if (pauseUI != null) pauseUI.SetActive(false);
            if (gameOverUI != null) gameOverUI.SetActive(false);
            if (victoryUI != null) victoryUI.SetActive(false);

            // Position boat at checkpoint (index 0 = start position, index 1+ = actual checkpoints)
            if (boatController != null && checkpoints != null && currentCheckpoint < checkpoints.Length)
            {
                Transform spawnPoint = checkpoints[currentCheckpoint];
                if (spawnPoint != null)
                {
                    boatController.transform.position = spawnPoint.position;
                    boatController.transform.rotation = Quaternion.identity;
                }
            }

            // Initialize game stats - this will automatically handle continue vs new game
            if (gameStats != null)
            {
                gameStats.StartTimer();
            }
            else if (GameStats.Instance != null)
            {
                GameStats.Instance.StartTimer();
            }

            // Trigger initial events
            OnTimeChanged?.Invoke(currentGameTime);
        }

        private void UpdateGameTime()
        {
            currentGameTime -= Time.deltaTime;
            OnTimeChanged?.Invoke(currentGameTime);

            if (currentGameTime <= 0)
            {
                GameLost("Time's up!");
            }
        }

        private void CheckGameConditions()
        {
            // Check if boat reached finish
            if (finishPoint != null && boatController != null)
            {
                float distanceToFinish = Vector3.Distance(boatController.transform.position, finishPoint.position);
                if (distanceToFinish < 2f)
                {
                    GameWon();
                }
            }

            // Check if boat fell off the map
            if (boatController != null && boatController.transform.position.y < -10f)
            {
                OnBoatCapsized();
            }
        }

        private void HandleInput()
        {
            // Pause input
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
            {
                TogglePause();
            }

            // Restart input
            if (Input.GetKeyDown(KeyCode.R))
            {
                //RespawnBoat();
            }
            if (Input.GetKeyDown(KeyCode.T))
            {
                RespawnBoat();
            }
        }

        private void OnBoatCapsized()
        {
            // Prevent multiple death registrations during respawn
            if (isRespawning) return;

            // Register death in stats
            RegisterDeath();

            // Player has infinite lives, respawn at current checkpoint (not next one)
            RespawnBoat();
        }

        public void OnBoatDied(bool isCollision)
        {
            // Prevent multiple death registrations during respawn
            if (isRespawning) return;

            // Register death in stats
            RegisterDeath();
            if (isCollision)
            {
                soundController.PlaySound(0);
            }
            else
            {
                soundController.PlaySound(1);
            }
            // Handle collision damage if needed
            // Could reduce lives or apply other penalties
            Debug.Log("Boat collision - respawning at current checkpoint");
            RespawnBoat();
        }

        private void RegisterDeath()
        {
            if (gameStats != null)
            {
                gameStats.RegisterDeath();
            }
            else if (GameStats.Instance != null)
            {
                GameStats.Instance.RegisterDeath();
            }
        }

        private void RespawnBoat()
        {
            // Set respawn flag to prevent multiple death registrations
            isRespawning = true;
            //soundController.PlaySound(0); 
            if (transitionEffect != null)
            {
                // Use transition effect
                transitionEffect.DoTransition(
                    onMiddleCallback: () => StartCoroutine(RespawnBoatCoroutine()),
                    onCompleteCallback: () =>
                    {
                        Debug.Log("Respawn transition complete");
                        isRespawning = false; // Reset flag when respawn is complete
                    }
                );
            }
            else
            {
                // Fallback to direct respawn
                StartCoroutine(RespawnBoatCoroutine());
            }
        }

        private System.Collections.IEnumerator RespawnBoatCoroutine()
        {
            // Disable boat temporarily
            if (boatController != null)
            {
                boatController.enabled = false;
            }

            // Only add delay if no transition effect (transition handles timing)
            if (transitionEffect == null)
            {
                yield return new WaitForSeconds(respawnDelay);
            }

            // Respawn at current checkpoint (index 0 = start, index 1+ = checkpoints)
            Transform respawnPoint = checkpoints[currentCheckpoint];
            if (boatController != null && respawnPoint != null)
            {
                Debug.Log($"Respawning at checkpoint {currentCheckpoint}: {respawnPoint.position}");
                Rigidbody rb = boatController.GetComponent<Rigidbody>();
                rb.isKinematic = false;
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                boatController.ResetAll();
                boatController.enabled = false;
                boatController.transform.position = respawnPoint.position;
                boatController.transform.rotation = Quaternion.identity;
                rb.isKinematic = true;

                // Small delay before re-enabling boat to ensure physics reset
                yield return new WaitForFixedUpdate();

                boatController.enabled = true;
            }

            // Reset respawn flag if no transition effect (transition effect resets it in callback)
            if (transitionEffect == null)
            {
                isRespawning = false;
            }
        }

        public void CheckpointReached(int checkpointIndex)
        {
            // Only update if this is a new checkpoint (checkpointIndex starts from 1)
            if (checkpointIndex > currentCheckpoint)
            {
                currentCheckpoint = checkpointIndex;
                OnCheckpointReached?.Invoke(currentCheckpoint);

                // Save checkpoint to PlayerPrefs
                PlayerPrefs.SetInt("LastCheckpoint", currentCheckpoint);
                PlayerPrefs.Save();

                // Also save current session stats when reaching checkpoint
                if (gameStats != null)
                {
                    gameStats.SaveCurrentSessionStats();
                }
                else if (GameStats.Instance != null)
                {
                    GameStats.Instance.SaveCurrentSessionStats();
                }

                Debug.Log($"New checkpoint reached: {checkpointIndex} - Session stats saved");
            }
        }

        private void GameWon()
        {
            if (gameWon) return;

            gameWon = true;
            isGameActive = false;

            // Stop timer and save stats
            if (gameStats != null)
            {
                gameStats.StopTimer();
                gameStats.SaveStats();
            }
            else if (GameStats.Instance != null)
            {
                GameStats.Instance.StopTimer();
                GameStats.Instance.SaveStats();
            }

            OnGameWon?.Invoke();

            if (victoryUI != null)
            {
                victoryUI.SetActive(true);
            }

            Debug.Log("Victory! Level completed!");
        }

        private void GameLost(string reason)
        {
            if (gameLost) return;

            gameLost = true;
            isGameActive = false;

            OnGameLost?.Invoke();

            if (gameOverUI != null)
            {
                gameOverUI.SetActive(true);
            }

            Debug.Log($"Game Over: {reason}");
        }

        public void TogglePause()
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                Time.timeScale = 0f;
                OnGamePaused?.Invoke();

                // Pause game stats timer
                if (gameStats != null)
                {
                    gameStats.SetTimerActive(false);
                }
                else if (GameStats.Instance != null)
                {
                    GameStats.Instance.SetTimerActive(false);
                }

                if (pauseUI != null)
                {
                    pauseUI.SetActive(true);
                }
            }
            else
            {
                Time.timeScale = 1f;
                OnGameResumed?.Invoke();

                // Resume game stats timer
                if (gameStats != null)
                {
                    gameStats.SetTimerActive(true);
                }
                else if (GameStats.Instance != null)
                {
                    GameStats.Instance.SetTimerActive(true);
                }

                if (pauseUI != null)
                {
                    pauseUI.SetActive(false);
                }
            }
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            currentCheckpoint = 0;
            PlayerPrefs.SetInt("LastCheckpoint", 0);

            // Clear current session stats for restart
            if (gameStats != null)
            {
                gameStats.ClearCurrentSessionStats();
            }
            else if (GameStats.Instance != null)
            {
                GameStats.Instance.ClearCurrentSessionStats();
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }



        public void LoadNextLevel()
        {
            Time.timeScale = 1f;
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                // Load main menu or first level
                SceneManager.LoadScene(0);
            }
        }

        public void QuitToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }

        // Public getters
        public bool IsGameActive() => isGameActive;
        public bool IsPaused() => isPaused;
        public float GetCurrentTime() => currentGameTime;
        public int GetCurrentCheckpoint() => currentCheckpoint;
        public bool IsGameWon() => gameWon;
        public bool IsGameLost() => gameLost;
    }
}