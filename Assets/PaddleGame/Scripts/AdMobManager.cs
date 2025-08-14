using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;

namespace PaddleGame
{
    public class AdMobManager : MonoBehaviour
    {
        [Header("AdMob Settings")]
        [SerializeField] private string androidInterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712"; // Test ID
        [SerializeField] private string iosInterstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910"; // Test ID
        
        [Header("Ad Display Settings")]
        [SerializeField] private int deathsBeforeAd = 5;
        [SerializeField] private bool enableAds = true;
        
        private InterstitialAd interstitialAd;
        private int deathCount = 0;
        private bool isAdLoading = false;
        
        // Singleton pattern
        public static AdMobManager Instance { get; private set; }
        
        // Events
        public System.Action OnAdShown;
        public System.Action OnAdClosed;
        public System.Action OnAdFailedToShow;
        
        private void Awake()
        {
            // Singleton setup
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            // AdMob SDK'yı initialize et
            InitializeAdMob();
        }
        
        private void InitializeAdMob()
        {
            // AdMob SDK'yı başlat
            MobileAds.Initialize(initStatus =>
            {
                Debug.Log("AdMob initialized successfully");
                
                // İlk reklamı yükle
                LoadInterstitialAd();
            });
        }
        
        private void LoadInterstitialAd()
        {
            // Eğer zaten reklam yükleniyorsa veya yüklüyse çık
            if (isAdLoading || (interstitialAd != null && interstitialAd.CanShowAd()))
            {
                return;
            }
            
            isAdLoading = true;
            
            // Platform'a göre Ad Unit ID seç
            string adUnitId = GetInterstitialAdUnitId();
            
            // Önceki reklamı temizle
            if (interstitialAd != null)
            {
                interstitialAd.Destroy();
                interstitialAd = null;
            }
            
            Debug.Log("Loading interstitial ad...");
            
            // Ad request oluştur
            AdRequest request = new AdRequest();
            
            // Interstitial reklam yükle
            InterstitialAd.Load(adUnitId, request,
                (InterstitialAd ad, LoadAdError error) =>
                {
                    isAdLoading = false;
                    
                    if (error != null || ad == null)
                    {
                        Debug.LogError("Interstitial ad failed to load: " + error);
                        return;
                    }
                    
                    Debug.Log("Interstitial ad loaded successfully");
                    interstitialAd = ad;
                    RegisterEventHandlers(interstitialAd);
                });
        }
        
        private void RegisterEventHandlers(InterstitialAd ad)
        {
            // Reklam event'lerini kaydet
            ad.OnAdPaid += (AdValue adValue) =>
            {
                Debug.Log($"Interstitial ad paid: {adValue.Value} {adValue.CurrencyCode}");
            };
            
            ad.OnAdImpressionRecorded += () =>
            {
                Debug.Log("Interstitial ad recorded an impression");
            };
            
            ad.OnAdClicked += () =>
            {
                Debug.Log("Interstitial ad was clicked");
            };
            
            ad.OnAdFullScreenContentOpened += () =>
            {
                Debug.Log("Interstitial ad full screen content opened");
                OnAdShown?.Invoke();
                
                // Oyunu duraklat
                Time.timeScale = 0f;
            };
            
            ad.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Interstitial ad full screen content closed");
                OnAdClosed?.Invoke();
                
                // Oyunu devam ettir
                Time.timeScale = 1f;
                
                // Yeni reklam yükle
                LoadInterstitialAd();
            };
            
            ad.OnAdFullScreenContentFailed += (AdError error) =>
            {
                Debug.LogError("Interstitial ad failed to open: " + error);
                OnAdFailedToShow?.Invoke();
                
                // Oyunu devam ettir
                Time.timeScale = 1f;
                
                // Yeni reklam yükle
                LoadInterstitialAd();
            };
        }
        
        private string GetInterstitialAdUnitId()
        {
#if UNITY_ANDROID
            return androidInterstitialAdUnitId;
#elif UNITY_IPHONE
            return iosInterstitialAdUnitId;
#else
            return "unused";
#endif
        }
        
        /// <summary>
        /// Ölüm kaydedildiğinde çağrılacak method
        /// </summary>
        public void RegisterDeath()
        {
            if (!enableAds) return;
            
            deathCount++;
            Debug.Log($"Death registered for ads. Total deaths: {deathCount}");
            
            // Her X ölümde bir reklam göster
            if (deathCount >= deathsBeforeAd)
            {
                ShowInterstitialAd();
                deathCount = 0; // Death count'u sıfırla
            }
        }
        
        /// <summary>
        /// Geçiş reklamını göster
        /// </summary>
        public void ShowInterstitialAd()
        {
            if (!enableAds)
            {
                Debug.Log("Ads are disabled");
                return;
            }
            
            if (interstitialAd != null && interstitialAd.CanShowAd())
            {
                Debug.Log("Showing interstitial ad");
                interstitialAd.Show();
            }
            else
            {
                Debug.LogWarning("Interstitial ad is not ready yet");
                OnAdFailedToShow?.Invoke();
                
                // Reklam hazır değilse yeni bir tane yükle
                LoadInterstitialAd();
            }
        }
        
        /// <summary>
        /// Reklamları açık/kapalı yap
        /// </summary>
        public void SetAdsEnabled(bool enabled)
        {
            enableAds = enabled;
            Debug.Log($"Ads enabled: {enabled}");
            
            if (enabled && (interstitialAd == null || !interstitialAd.CanShowAd()))
            {
                LoadInterstitialAd();
            }
        }
        
        /// <summary>
        /// Death count'u sıfırla
        /// </summary>
        public void ResetDeathCount()
        {
            deathCount = 0;
            Debug.Log("Ad death count reset");
        }
        
        /// <summary>
        /// Test reklamı göster (debug için)
        /// </summary>
        [ContextMenu("Show Test Ad")]
        public void ShowTestAd()
        {
            ShowInterstitialAd();
        }
        
        // Public getters
        public int GetCurrentDeathCount() => deathCount;
        public int GetDeathsBeforeAd() => deathsBeforeAd;
        public bool IsAdReady() => interstitialAd != null && interstitialAd.CanShowAd();
        public bool AreAdsEnabled() => enableAds;
        
        private void OnApplicationPause(bool pauseStatus)
        {
            // Uygulama duraklatıldığında/devam ettirildiğinde
            if (!pauseStatus && enableAds)
            {
                // Uygulama geri açıldığında reklam yükle (eğer yoksa)
                if (interstitialAd == null || !interstitialAd.CanShowAd())
                {
                    LoadInterstitialAd();
                }
            }
        }
        
        private void OnDestroy()
        {
            if (interstitialAd != null)
            {
                interstitialAd.Destroy();
                interstitialAd = null;
            }
            
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
} 