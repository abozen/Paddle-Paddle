using UnityEngine;
using TMPro;
using System;

namespace PaddleGame
{
    public class GameStats : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI elapsedTimeText;
        [SerializeField] private TextMeshProUGUI deathCountText;
        
        [Header("Display Settings")]
        [SerializeField] private string timeFormat = "Time: {0:mm\\:ss}";
        [SerializeField] private string deathFormat = "Deaths: {0}";
        [SerializeField] private bool showMilliseconds = false;
        [SerializeField] private string timeFormatWithMs = "Time: {0:mm\\:ss\\.ff}";
        
        // Public stats accessible by other scripts
        public float ElapsedTime { get; private set; }
        public int DeathCount { get; private set; }
        
        // Events for other scripts to listen to
        public System.Action<float> OnTimeUpdated;
        public System.Action<int> OnDeathCountUpdated;
        
        private bool isGameActive = false;
        private float gameStartTime;
        
        // Death registration cooldown to prevent multiple counts during respawn
        private float lastDeathTime = -1f;
        private float deathCooldown = 1f; // 1 second cooldown between death registrations
        
        // Periodic save system for elapsed time
        private float lastSaveTime = 0f;
        private float saveInterval = 5f; // Save every 5 seconds
        
        // Singleton pattern for easy access from other scripts
        public static GameStats Instance { get; private set; }
        
        private void Awake()
        {
            // Singleton setup
            if (Instance == null)
            {
                Instance = this;
                //DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            InitializeStats();
            UpdateUI();
        }
        
        private void Update()
        {
            if (isGameActive)
            {
                UpdateElapsedTime();
                UpdateTimeUI();
                
                // Periodically save elapsed time
                if (Time.time - lastSaveTime >= saveInterval)
                {
                    SaveCurrentSessionStats();
                    lastSaveTime = Time.time;
                }
            }
        }
        
        private void InitializeStats()
        {
            // Check if this is a continue game or new game
            int lastCheckpoint = PlayerPrefs.GetInt("LastCheckpoint", 0);
            
            if (lastCheckpoint > 0)
            {
                // Continue game - load saved stats
                LoadCurrentSessionStats();
                Debug.Log($"Continue game - loaded stats: Time={ElapsedTime:F2}s, Deaths={DeathCount}");
            }
            else
            {
                // New game - reset stats
                StartNewGameStats();
                Debug.Log("New game - reset all stats");
            }
            
            isGameActive = true;
        }
        
        private void StartNewGameStats()
        {
            ElapsedTime = 0f;
            DeathCount = 0;
            gameStartTime = Time.time;
            lastDeathTime = -1f;
            
            // Clear current session data from PlayerPrefs
            PlayerPrefs.DeleteKey("CurrentSessionTime");
            PlayerPrefs.DeleteKey("CurrentSessionDeaths");
            PlayerPrefs.Save();
        }
        
        private void LoadCurrentSessionStats()
        {
            // Load saved current session stats
            ElapsedTime = PlayerPrefs.GetFloat("CurrentSessionTime", 0f);
            DeathCount = PlayerPrefs.GetInt("CurrentSessionDeaths", 0);
            lastDeathTime = -1f; // Reset death cooldown
            
            // Adjust game start time to account for loaded elapsed time
            gameStartTime = Time.time - ElapsedTime;
        }
        
        private void UpdateElapsedTime()
        {
            ElapsedTime = Time.time - gameStartTime;
            OnTimeUpdated?.Invoke(ElapsedTime);
        }
        
        private void UpdateTimeUI()
        {
            if (elapsedTimeText != null)
            {
                TimeSpan timeSpan = TimeSpan.FromSeconds(ElapsedTime);
                
                if (showMilliseconds)
                {
                    elapsedTimeText.text = string.Format(timeFormatWithMs, timeSpan);
                }
                else
                {
                    elapsedTimeText.text = string.Format(timeFormat, timeSpan);
                }
            }
        }
        
        private void UpdateDeathUI()
        {
            if (deathCountText != null)
            {
                deathCountText.text = string.Format(deathFormat, DeathCount);
            }
        }
        
        private void UpdateUI()
        {
            UpdateTimeUI();
            UpdateDeathUI();
        }
        
        /// <summary>
        /// Call this when player dies/respawns - with cooldown to prevent multiple registrations
        /// </summary>
        public void RegisterDeath()
        {
            // Check if enough time has passed since last death registration
            float currentTime = Time.time;
            if (lastDeathTime >= 0 && (currentTime - lastDeathTime) < deathCooldown)
            {
                Debug.Log($"Death registration blocked - cooldown active. Time since last death: {currentTime - lastDeathTime:F2}s");
                return;
            }
            
            lastDeathTime = currentTime;
            DeathCount++;
            OnDeathCountUpdated?.Invoke(DeathCount);
            UpdateDeathUI();
            
            // Save current session stats whenever death count changes
            SaveCurrentSessionStats();
            
            // AdMob reklam sistemi için death kaydı
            if (AdMobManager.Instance != null)
            {
                AdMobManager.Instance.RegisterDeath();
            }
            
            Debug.Log($"Death registered. Total deaths: {DeathCount}");
        }
        
        /// <summary>
        /// Force register death - bypasses cooldown (use sparingly)
        /// </summary>
        public void ForceRegisterDeath()
        {
            lastDeathTime = Time.time;
            DeathCount++;
            OnDeathCountUpdated?.Invoke(DeathCount);
            UpdateDeathUI();
            
            Debug.Log($"Death force registered. Total deaths: {DeathCount}");
        }
        
        /// <summary>
        /// Start tracking time
        /// </summary>
        public void StartTimer()
        {
            if (!isGameActive)
            {
                gameStartTime = Time.time - ElapsedTime; // Account for any existing elapsed time
                isGameActive = true;
                Debug.Log($"Timer started - continuing from {ElapsedTime:F2}s");
            }
        }
        
        /// <summary>
        /// Stop tracking time
        /// </summary>
        public void StopTimer()
        {
            isGameActive = false;
            Debug.Log($"Timer stopped. Final time: {ElapsedTime:F2} seconds");
        }
        
        /// <summary>
        /// Pause/Resume timer
        /// </summary>
        public void SetTimerActive(bool active)
        {
            if (active && !isGameActive)
            {
                // Resume: adjust start time to account for paused duration
                gameStartTime = Time.time - ElapsedTime;
            }
            
            isGameActive = active;
        }
        
        /// <summary>
        /// Reset all stats
        /// </summary>
        public void ResetStats()
        {
            StartNewGameStats(); // Use the new method that also clears PlayerPrefs
            
            UpdateUI();
            
            OnTimeUpdated?.Invoke(ElapsedTime);
            OnDeathCountUpdated?.Invoke(DeathCount);
            
            // AdMob death count'unu da sıfırla
            if (AdMobManager.Instance != null)
            {
                AdMobManager.Instance.ResetDeathCount();
            }
            
            Debug.Log("Stats reset");
        }
        
        /// <summary>
        /// Get formatted time string
        /// </summary>
        public string GetFormattedTime()
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(ElapsedTime);
            
            if (showMilliseconds)
            {
                return string.Format(timeFormatWithMs, timeSpan);
            }
            else
            {
                return string.Format(timeFormat, timeSpan);
            }
        }
        
        /// <summary>
        /// Get formatted death count string
        /// </summary>
        public string GetFormattedDeathCount()
        {
            return string.Format(deathFormat, DeathCount);
        }
        
        /// <summary>
        /// Set custom time format
        /// </summary>
        public void SetTimeFormat(string format)
        {
            timeFormat = format;
            UpdateTimeUI();
        }
        
        /// <summary>
        /// Set custom death format
        /// </summary>
        public void SetDeathFormat(string format)
        {
            deathFormat = format;
            UpdateDeathUI();
        }
        
        /// <summary>
        /// Save stats to PlayerPrefs
        /// </summary>
        public void SaveStats()
        {
            PlayerPrefs.SetFloat("BestTime", ElapsedTime);
            PlayerPrefs.SetInt("TotalDeaths", PlayerPrefs.GetInt("TotalDeaths", 0) + DeathCount);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Load best time from PlayerPrefs
        /// </summary>
        public float GetBestTime()
        {
            return PlayerPrefs.GetFloat("BestTime", float.MaxValue);
        }
        
        /// <summary>
        /// Get total deaths from all sessions
        /// </summary>
        public int GetTotalDeaths()
        {
            return PlayerPrefs.GetInt("TotalDeaths", 0);
        }
        
        // Public properties for easy access
        public bool IsTimerActive => isGameActive;
        public string FormattedTime => GetFormattedTime();
        public string FormattedDeathCount => GetFormattedDeathCount();
        
        /// <summary>
        /// Set custom death registration cooldown
        /// </summary>
        public void SetDeathCooldown(float cooldown)
        {
            deathCooldown = Mathf.Max(0f, cooldown);
        }
        
        /// <summary>
        /// Get current death cooldown value
        /// </summary>
        public float GetDeathCooldown()
        {
            return deathCooldown;
        }
        
        /// <summary>
        /// Check if death registration is currently in cooldown
        /// </summary>
        public bool IsDeathCooldownActive()
        {
            if (lastDeathTime < 0) return false;
            return (Time.time - lastDeathTime) < deathCooldown;
        }
        
        /// <summary>
        /// Save current session stats to PlayerPrefs (for continue functionality)
        /// </summary>
        public void SaveCurrentSessionStats()
        {
            PlayerPrefs.SetFloat("CurrentSessionTime", ElapsedTime);
            PlayerPrefs.SetInt("CurrentSessionDeaths", DeathCount);
            PlayerPrefs.Save();
        }
        

        /// <summary>
        /// Clear current session data (for new game)
        /// </summary>
        public void ClearCurrentSessionStats()
        {
            PlayerPrefs.DeleteKey("CurrentSessionTime");
            PlayerPrefs.DeleteKey("CurrentSessionDeaths");
            PlayerPrefs.Save();
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
} 