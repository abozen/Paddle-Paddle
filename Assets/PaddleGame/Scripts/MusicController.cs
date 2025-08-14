using UnityEngine;

namespace PaddleGame
{
    public class MusicController : MonoBehaviour
    {
        [Header("Music Settings")]
        [SerializeField] private AudioClip[] musicTracks;
        [SerializeField] private AudioSource audioSource;
        
        [Header("Playback Settings")]
        [SerializeField] private float volume = 0.5f;
        [SerializeField] private bool loop = true;
        [SerializeField] private bool playOnStart = true;
        
        private int currentTrackIndex = 0;
        private static MusicController instance;
        
        // Singleton pattern
        public static MusicController Instance { get { return instance; } }
        
        private void Awake()
        {
            // Singleton setup - sadece bir tane MusicController olsun
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("MusicController initialized - DontDestroyOnLoad set");
            }
            else
            {
                // Başka bir MusicController varsa bu gameObject'i yok et
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            // AudioSource yoksa component'i al
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
                
            // AudioSource ayarlarını yap
            if (audioSource != null)
            {
                audioSource.volume = volume;
                audioSource.loop = false; // Manuel loop yapacağız
            }
            
            // Başlangıçta müzik çalmaya başla
            if (playOnStart)
            {
                PlayCurrentTrack();
            }
        }
        
        private void Update()
        {
            // Müzik bittiyse ve loop aktifse sıradaki parçayı çal
            if (audioSource != null && !audioSource.isPlaying && loop && musicTracks.Length > 0)
            {
                NextTrack();
            }
        }
        
        /// <summary>
        /// Mevcut track'i çal
        /// </summary>
        public void PlayCurrentTrack()
        {
            if (audioSource == null || musicTracks == null || musicTracks.Length == 0)
            {
                Debug.LogWarning("AudioSource or music tracks not set!");
                return;
            }
            
            if (currentTrackIndex >= 0 && currentTrackIndex < musicTracks.Length && musicTracks[currentTrackIndex] != null)
            {
                audioSource.clip = musicTracks[currentTrackIndex];
                audioSource.Play();
                Debug.Log($"Playing track {currentTrackIndex}: {musicTracks[currentTrackIndex].name}");
            }
        }
        
        /// <summary>
        /// Sıradaki müziğe geç
        /// </summary>
        public void NextTrack()
        {
            if (musicTracks == null || musicTracks.Length == 0) return;
            
            currentTrackIndex = (currentTrackIndex + 1) % musicTracks.Length;
            PlayCurrentTrack();
        }
        
        /// <summary>
        /// Önceki müziğe geç
        /// </summary>
        public void PreviousTrack()
        {
            if (musicTracks == null || musicTracks.Length == 0) return;
            
            currentTrackIndex = (currentTrackIndex - 1 + musicTracks.Length) % musicTracks.Length;
            PlayCurrentTrack();
        }
        
        /// <summary>
        /// Müziği duraklat/devam ettir
        /// </summary>
        public void TogglePause()
        {
            if (audioSource == null) return;
            
            if (audioSource.isPlaying)
            {
                audioSource.Pause();
                Debug.Log("Music paused");
            }
            else
            {
                audioSource.UnPause();
                Debug.Log("Music resumed");
            }
        }
        
        /// <summary>
        /// Müziği durdur
        /// </summary>
        public void StopMusic()
        {
            if (audioSource != null)
            {
                audioSource.Stop();
                Debug.Log("Music stopped");
            }
        }
        
        /// <summary>
        /// Müzik seviyesini ayarla
        /// </summary>
        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
            if (audioSource != null)
            {
                audioSource.volume = volume;
            }
        }
        
        /// <summary>
        /// Loop ayarını değiştir
        /// </summary>
        public void SetLoop(bool loopEnabled)
        {
            loop = loopEnabled;
        }
        
        /// <summary>
        /// Belirli bir track'i çal
        /// </summary>
        public void PlayTrack(int trackIndex)
        {
            if (musicTracks == null || trackIndex < 0 || trackIndex >= musicTracks.Length)
            {
                Debug.LogWarning($"Invalid track index: {trackIndex}");
                return;
            }
            
            currentTrackIndex = trackIndex;
            PlayCurrentTrack();
        }
        
        // Public getters
        public int GetCurrentTrackIndex() => currentTrackIndex;
        public int GetTotalTracks() => musicTracks?.Length ?? 0;
        public bool IsPlaying() => audioSource != null && audioSource.isPlaying;
        public bool IsPaused() => audioSource != null && !audioSource.isPlaying && audioSource.time > 0;
        public float GetVolume() => volume;
        public bool IsLoopEnabled() => loop;
        public string GetCurrentTrackName() 
        {
            if (musicTracks != null && currentTrackIndex >= 0 && currentTrackIndex < musicTracks.Length && musicTracks[currentTrackIndex] != null)
                return musicTracks[currentTrackIndex].name;
            return "No Track";
        }
        
        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }
} 