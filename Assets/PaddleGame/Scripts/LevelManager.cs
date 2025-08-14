using UnityEngine;
using System.Collections.Generic;

namespace PaddleGame
{
    public class LevelManager : MonoBehaviour
    {
        [Header("Level Settings")]
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private string levelName = "River Rapids";
        [SerializeField] private float levelDifficulty = 1f;
        
        [Header("Obstacle Spawning")]
        [SerializeField] private ObstacleSpawnPoint[] obstacleSpawnPoints;
        [SerializeField] private GameObject[] rockPrefabs;
        [SerializeField] private GameObject[] currentPrefabs;
        [SerializeField] private GameObject[] logPrefabs;
        
        [Header("Level Environment")]
        [SerializeField] private Material waterMaterial;
        [SerializeField] private GameObject[] decorativeObjects;
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField] private AudioSource backgroundAudioSource;
        
        [Header("Level State")]
        [SerializeField] private bool isLevelLoaded = false;
        [SerializeField] private List<GameObject> spawnedObstacles = new List<GameObject>();
        
        private GameManager gameManager;
        
        [System.Serializable]
        public class ObstacleSpawnPoint
        {
            public Vector3 position;
            public ObstacleType obstacleType;
            public float spawnChance = 1f;
            public bool isActive = true;
        }
        
        public enum ObstacleType
        {
            Rock,
            Current,
            Log,
            Random
        }
        
        private void Start()
        {
            gameManager = FindObjectOfType<GameManager>();
            LoadLevel();
        }
        
        private void LoadLevel()
        {
            if (isLevelLoaded) return;
            
            // Setup environment
            SetupEnvironment();
            
            // Spawn obstacles
            SpawnObstacles();
            
            // Setup audio
            SetupAudio();
            
            isLevelLoaded = true;
            
            Debug.Log($"Level {levelNumber}: {levelName} loaded successfully!");
        }
        
        private void SetupEnvironment()
        {
            // Setup water material
            if (waterMaterial != null)
            {
                // Apply water material to water objects
                GameObject[] waterObjects = GameObject.FindGameObjectsWithTag("Water");
                foreach (GameObject water in waterObjects)
                {
                    Renderer renderer = water.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        renderer.material = waterMaterial;
                    }
                }
            }
            
            // Spawn decorative objects
            if (decorativeObjects != null && decorativeObjects.Length > 0)
            {
                foreach (GameObject decor in decorativeObjects)
                {
                    if (decor != null)
                    {
                        Instantiate(decor, decor.transform.position, decor.transform.rotation);
                    }
                }
            }
        }
        
        private void SpawnObstacles()
        {
            if (obstacleSpawnPoints == null) return;
            
            foreach (ObstacleSpawnPoint spawnPoint in obstacleSpawnPoints)
            {
                if (!spawnPoint.isActive) continue;
                
                // Check spawn chance
                if (Random.Range(0f, 1f) > spawnPoint.spawnChance) continue;
                
                GameObject obstaclePrefab = GetObstaclePrefab(spawnPoint.obstacleType);
                if (obstaclePrefab != null)
                {
                    GameObject obstacle = Instantiate(obstaclePrefab, spawnPoint.position, Quaternion.identity);
                    spawnedObstacles.Add(obstacle);
                    
                    // Apply difficulty scaling
                    ApplyDifficultyScaling(obstacle);
                }
            }
        }
        
        private GameObject GetObstaclePrefab(ObstacleType obstacleType)
        {
            switch (obstacleType)
            {
                case ObstacleType.Rock:
                    return rockPrefabs != null && rockPrefabs.Length > 0 ? 
                        rockPrefabs[Random.Range(0, rockPrefabs.Length)] : null;
                        
                case ObstacleType.Current:
                    return currentPrefabs != null && currentPrefabs.Length > 0 ? 
                        currentPrefabs[Random.Range(0, currentPrefabs.Length)] : null;
                        
                case ObstacleType.Log:
                    return logPrefabs != null && logPrefabs.Length > 0 ? 
                        logPrefabs[Random.Range(0, logPrefabs.Length)] : null;
                        
                case ObstacleType.Random:
                    // Randomly choose between available obstacle types
                    ObstacleType[] types = { ObstacleType.Rock, ObstacleType.Current, ObstacleType.Log };
                    ObstacleType randomType = types[Random.Range(0, types.Length)];
                    return GetObstaclePrefab(randomType);
                    
                default:
                    return null;
            }
        }
        
        private void ApplyDifficultyScaling(GameObject obstacle)
        {
            // Scale obstacle properties based on difficulty
            ObstacleBase obstacleBase = obstacle.GetComponent<ObstacleBase>();
            if (obstacleBase != null)
            {
                // This would require making some properties public or adding difficulty scaling methods
                // For now, we'll just scale the obstacle size
                float scaleFactor = 1f + (levelDifficulty - 1f) * 0.2f;
                obstacle.transform.localScale *= scaleFactor;
            }
        }
        
        private void SetupAudio()
        {
            if (backgroundAudioSource == null)
            {
                backgroundAudioSource = FindObjectOfType<AudioSource>();
            }
            
            if (backgroundAudioSource != null && backgroundMusic != null)
            {
                backgroundAudioSource.clip = backgroundMusic;
                backgroundAudioSource.loop = true;
                backgroundAudioSource.Play();
            }
        }
        
        public void ResetLevel()
        {
            // Clear spawned obstacles
            foreach (GameObject obstacle in spawnedObstacles)
            {
                if (obstacle != null)
                {
                    Destroy(obstacle);
                }
            }
            spawnedObstacles.Clear();
            
            // Reset level state
            isLevelLoaded = false;
            
            // Reload level
            LoadLevel();
        }
        
        public void ClearObstacles()
        {
            foreach (GameObject obstacle in spawnedObstacles)
            {
                if (obstacle != null)
                {
                    Destroy(obstacle);
                }
            }
            spawnedObstacles.Clear();
        }
        
        public int GetLevelNumber() => levelNumber;
        public string GetLevelName() => levelName;
        public float GetLevelDifficulty() => levelDifficulty;
        public bool IsLevelLoaded() => isLevelLoaded;
        public int GetObstacleCount() => spawnedObstacles.Count;
        
        // Editor helper methods
        [ContextMenu("Reset Level")]
        private void ResetLevelContext()
        {
            ResetLevel();
        }
        
        [ContextMenu("Clear Obstacles")]
        private void ClearObstaclesContext()
        {
            ClearObstacles();
        }
    }
} 