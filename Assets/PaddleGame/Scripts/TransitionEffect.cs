using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace PaddleGame
{
    public class TransitionEffect : MonoBehaviour
    {
        [Header("Transition Settings")]
        [SerializeField] private float transitionDuration = 1f;
        [SerializeField] private AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        
        [Header("Visual Settings")]
        [SerializeField] private Color transitionColor = Color.black;
        [SerializeField] private float maxRadius = 2000f; // Maximum radius to cover entire screen
        
        private Image transitionImage;
        private Material transitionMaterial;
        private Canvas transitionCanvas;
        private bool isTransitioning = false;
        
        // Shader property IDs for performance
        private static readonly int RadiusProperty = Shader.PropertyToID("_Radius");
        private static readonly int CenterProperty = Shader.PropertyToID("_Center");
        private static readonly int ColorProperty = Shader.PropertyToID("_Color");
        
        private void Awake()
        {
            CreateTransitionUI();
        }
        
        private void CreateTransitionUI()
        {
            // Create Canvas
            GameObject canvasObj = new GameObject("TransitionCanvas");
            canvasObj.transform.SetParent(transform);
            transitionCanvas = canvasObj.AddComponent<Canvas>();
            transitionCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            transitionCanvas.sortingOrder = 1000; // High sorting order to be on top
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Create Image for transition
            GameObject imageObj = new GameObject("TransitionImage");
            imageObj.transform.SetParent(canvasObj.transform, false);
            
            transitionImage = imageObj.AddComponent<Image>();
            
            // Setup RectTransform to cover entire screen
            RectTransform rectTransform = transitionImage.GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            
            // Create shader material
            CreateTransitionMaterial();
            
            // Initially hide the transition
            transitionCanvas.gameObject.SetActive(false);
        }
        
        private void CreateTransitionMaterial()
        {
            // Try to use custom shader first, fallback to UI/Default
            Shader circularShader = Shader.Find("Custom/CircularTransition");
            if (circularShader != null)
            {
                transitionMaterial = new Material(circularShader);
                transitionMaterial.SetColor("_Color", transitionColor);
                transitionMaterial.SetVector("_Center", new Vector4(0.5f, 0.5f, 0, 0));
                transitionMaterial.SetFloat("_Radius", 0f);
                transitionMaterial.SetFloat("_Softness", 0.1f);
                transitionMaterial.SetFloat("_Invert", 0f);
            }
            else
            {
                // Fallback to simple UI shader
                transitionMaterial = new Material(Shader.Find("UI/Default"));
            }
            
            transitionImage.material = transitionMaterial;
            transitionImage.color = transitionColor;
        }
        
        /// <summary>
        /// Performs a complete transition: fade to black, wait, then fade back
        /// </summary>
        /// <param name="onMiddleCallback">Called when screen is fully black</param>
        /// <param name="onCompleteCallback">Called when transition is complete</param>
        public void DoTransition(System.Action onMiddleCallback = null, System.Action onCompleteCallback = null)
        {
            if (isTransitioning) return;
            
            StartCoroutine(TransitionCoroutine(onMiddleCallback, onCompleteCallback));
        }
        
        /// <summary>
        /// Fades to black (closes the circle)
        /// </summary>
        public void FadeToBlack(System.Action onComplete = null)
        {
            if (isTransitioning) return;
            
            StartCoroutine(FadeCoroutine(true, onComplete));
        }
        
        /// <summary>
        /// Fades from black (opens the circle)
        /// </summary>
        public void FadeFromBlack(System.Action onComplete = null)
        {
            if (isTransitioning) return;
            
            StartCoroutine(FadeCoroutine(false, onComplete));
        }
        
        private IEnumerator TransitionCoroutine(System.Action onMiddleCallback, System.Action onCompleteCallback)
        {
            isTransitioning = true;
            
            // Fade to black
            yield return FadeCoroutine(true, null);
            
            // Call middle callback (respawn boat)
            onMiddleCallback?.Invoke();
            
            // Small delay at full black
            yield return new WaitForSeconds(0.1f);
            
            // Fade from black
            yield return FadeCoroutine(false, null);
            
            isTransitioning = false;
            onCompleteCallback?.Invoke();
        }
        
        private IEnumerator FadeCoroutine(bool fadeToBlack, System.Action onComplete)
        {
            transitionCanvas.gameObject.SetActive(true);
            
            // Check if we're using the circular shader
            bool usingCircularShader = transitionMaterial != null && transitionMaterial.shader.name == "Custom/CircularTransition";
            
            float elapsedTime = 0f;
            
            while (elapsedTime < transitionDuration)
            {
                elapsedTime += Time.unscaledDeltaTime; // Use unscaled time to work during pause
                float progress = elapsedTime / transitionDuration;
                
                // Apply animation curve
                float curveValue = transitionCurve.Evaluate(progress);
                
                if (usingCircularShader)
                {
                    if (fadeToBlack)
                    {
                        // Fade to black: Circle shrinks from outside to center (radius goes from 1.2 to 0)
                        float currentRadius = Mathf.Lerp(1.2f, 0f, curveValue);
                        transitionMaterial.SetFloat("_Radius", currentRadius);
                        transitionMaterial.SetFloat("_Invert", 1f); // Hide inside circle
                    }
                    else
                    {
                        // Fade from black: REVERSE of fade to black - Circle shrinks from outside to center (radius goes from 1.2 to 0)
                        // This creates the reverse effect where the black area shrinks from outside
                        float currentRadius = Mathf.Lerp(1.2f, 0f, curveValue);
                        transitionMaterial.SetFloat("_Radius", currentRadius);
                        transitionMaterial.SetFloat("_Invert", 0f); // Show inside circle (opposite of fade to black)
                    }
                    
                    // Keep image fully opaque for shader effect
                    transitionImage.color = transitionColor;
                }
                else
                {
                    // Fallback to alpha fade
                    float startAlpha = fadeToBlack ? 0f : 1f;
                    float endAlpha = fadeToBlack ? 1f : 0f;
                    float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, curveValue);
                    Color currentColor = transitionColor;
                    currentColor.a = currentAlpha;
                    transitionImage.color = currentColor;
                }
                
                yield return null;
            }
            
            // Ensure final values
            if (usingCircularShader)
            {
                if (fadeToBlack)
                {
                    transitionMaterial.SetFloat("_Radius", 0f);
                    transitionMaterial.SetFloat("_Invert", 1f);
                }
                else
                {
                    transitionMaterial.SetFloat("_Radius", 0f);
                    transitionMaterial.SetFloat("_Invert", 0f);
                }
                transitionImage.color = transitionColor;
            }
            else
            {
                Color finalColor = transitionColor;
                finalColor.a = fadeToBlack ? 1f : 0f;
                transitionImage.color = finalColor;
            }
            
            // Hide canvas if fade from black is complete
            if (!fadeToBlack)
            {
                transitionCanvas.gameObject.SetActive(false);
            }
            
            onComplete?.Invoke();
        }
        
        /// <summary>
        /// Instantly sets the transition to black or transparent
        /// </summary>
        public void SetTransitionState(bool isBlack)
        {
            if (isTransitioning) return;
            
            transitionCanvas.gameObject.SetActive(isBlack);
            
            Color color = transitionColor;
            color.a = isBlack ? 1f : 0f;
            transitionImage.color = color;
        }
        
        /// <summary>
        /// Checks if transition is currently running
        /// </summary>
        public bool IsTransitioning => isTransitioning;
        
        /// <summary>
        /// Sets transition duration
        /// </summary>
        public void SetTransitionDuration(float duration)
        {
            transitionDuration = Mathf.Max(0.1f, duration);
        }
        
        /// <summary>
        /// Sets transition color
        /// </summary>
        public void SetTransitionColor(Color color)
        {
            transitionColor = color;
        }
    }
} 