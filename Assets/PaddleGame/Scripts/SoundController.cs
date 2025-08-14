using UnityEngine;

namespace PaddleGame
{
    public class SoundController : MonoBehaviour
    {
        [Header("Audio Settings")]
        [SerializeField] private AudioClip[] soundClips;
        [SerializeField] private AudioSource audioSource;
        
        [Header("Volume Settings")]
        [SerializeField] private float volume = 1f;
        
        private void Start()
        {
            // AudioSource yoksa component'i al
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
        }
        
        
        /// <summary>
        /// Belirtilen index'teki sesi çal
        /// </summary>
        public void PlaySound(int index)
        {
            if (audioSource == null)
            {
                Debug.LogWarning("AudioSource is null!");
                return;
            }
            
            if (soundClips == null || soundClips.Length == 0)
            {
                Debug.LogWarning("Sound clips array is empty!");
                return;
            }
            
            if (index < 0 || index >= soundClips.Length)
            {
                Debug.LogWarning($"Sound index {index} is out of range!");
                return;
            }
            
            if (soundClips[index] == null)
            {
                Debug.LogWarning($"Sound clip at index {index} is null!");
                return;
            }
            
            audioSource.PlayOneShot(soundClips[index], volume);
        }
        
        /// <summary>
        /// Ses seviyesini ayarla
        /// </summary>
        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
        }
        
        /// <summary>
        /// Mevcut ses seviyesini al
        /// </summary>
        public float GetVolume()
        {
            return volume;
        }
    }
} 