using UnityEngine;

namespace PaddleGame
{
    public class CharacterController : MonoBehaviour
    {
        [Header("Character References")]
        [SerializeField] private Animator leftCharacterAnimator;
        [SerializeField] private Animator rightCharacterAnimator;
        
        [Header("Animation Parameters")]
        [SerializeField] private string idleParameter = "IsIdle";
        [SerializeField] private string paddleTrigger = "Paddle";
        [SerializeField] private string fallTrigger = "Fall";
        [SerializeField] private string panicTrigger = "Panic";
        
        [Header("Animation Settings")]
        [SerializeField] private float animationTransitionTime = 0.1f;
        [SerializeField] private float panicDuration = 2f;
        
        private bool leftCharacterPaddling = false;
        private bool rightCharacterPaddling = false;
        private bool isPanicking = false;
        private bool isFalling = false;
        private float panicTimer = 0f;
        
        private void Start()
        {
            SetupAnimators();
            SubscribeToBoatEvents();
        }
        
        private void Update()
        {
            UpdatePanicTimer();
        }
        
        private void SetupAnimators()
        {
            // Set initial idle state
            if (leftCharacterAnimator != null)
            {
                leftCharacterAnimator.SetBool(idleParameter, true);
            }
            
            if (rightCharacterAnimator != null)
            {
                rightCharacterAnimator.SetBool(idleParameter, true);
            }
        }
        
        private void SubscribeToBoatEvents()
        {
            BoatController boatController = FindObjectOfType<BoatController>();
            if (boatController != null)
            {
                boatController.OnLeftPaddleActivated += OnLeftPaddleActivated;
                boatController.OnRightPaddleActivated += OnRightPaddleActivated;
                boatController.OnWaterStateChanged += OnWaterStateChanged;
            }
        }
        
        private void OnLeftPaddleActivated(bool isActive)
        {
            leftCharacterPaddling = isActive;
            UpdateLeftCharacterAnimation();
        }
        
        private void OnRightPaddleActivated(bool isActive)
        {
            rightCharacterPaddling = isActive;
            UpdateRightCharacterAnimation();
        }
        
        private void OnBoatCapsized()
        {
            TriggerFallAnimation();
        }
        
        private void OnBoatCollision()
        {
            TriggerPanicAnimation();
        }
        
        private void OnWaterStateChanged(bool isOnWater)
        {
            // Update falling state based on water state
            isFalling = !isOnWater;
            
            // Update both character animations
            UpdateLeftCharacterAnimation();
            UpdateRightCharacterAnimation();
            
            if (isFalling)
            {
                Debug.Log("Characters are falling - boat is flying!");
            }
            else
            {
                Debug.Log("Characters landed safely on water");
            }
        }
        
        private void UpdateLeftCharacterAnimation()
        {
            if (leftCharacterAnimator == null) return;
            
            if (isPanicking)
            {
                SetCharacterAnimation(leftCharacterAnimator, panicTrigger, true);
                SetCharacterAnimation(leftCharacterAnimator, idleParameter, false);
            }
            else if (isFalling)
            {
                SetCharacterAnimation(leftCharacterAnimator, fallTrigger, true);
                SetCharacterAnimation(leftCharacterAnimator, idleParameter, false);
            }
            else if (leftCharacterPaddling)
            {
                SetCharacterAnimation(leftCharacterAnimator, paddleTrigger, true);
                SetCharacterAnimation(leftCharacterAnimator, idleParameter, false);
            }
            else
            {
                SetCharacterAnimation(leftCharacterAnimator, idleParameter, true);
            }
        }
        
        private void UpdateRightCharacterAnimation()
        {
            if (rightCharacterAnimator == null) return;
            
            if (isPanicking)
            {
                SetCharacterAnimation(rightCharacterAnimator, panicTrigger, true);
                SetCharacterAnimation(rightCharacterAnimator, idleParameter, false);
            }
            else if (isFalling)
            {
                SetCharacterAnimation(rightCharacterAnimator, fallTrigger, true);
                SetCharacterAnimation(rightCharacterAnimator, idleParameter, false);
            }
            else if (rightCharacterPaddling)
            {
                SetCharacterAnimation(rightCharacterAnimator, paddleTrigger, true);
                SetCharacterAnimation(rightCharacterAnimator, idleParameter, false);
            }
            else
            {
                SetCharacterAnimation(rightCharacterAnimator, idleParameter, true);
            }
        }
        
        private void SetCharacterAnimation(Animator animator, string parameter, bool value)
        {
            if (animator != null && !string.IsNullOrEmpty(parameter))
            {
                if (parameter == paddleTrigger || parameter == fallTrigger || parameter == panicTrigger)
                {
                    // For trigger parameters, only set when true
                    if (value)
                    {
                        animator.SetTrigger(parameter);
                    }
                }
                else
                {
                    // For bool parameters (like idle)
                    animator.SetBool(parameter, value);
                }
            }
        }
        
        private void TriggerFallAnimation()
        {
            isFalling = true;
            
            if (leftCharacterAnimator != null)
            {
                leftCharacterAnimator.SetTrigger(fallTrigger);
                leftCharacterAnimator.SetBool(idleParameter, false);
            }
            
            if (rightCharacterAnimator != null)
            {
                rightCharacterAnimator.SetTrigger(fallTrigger);
                rightCharacterAnimator.SetBool(idleParameter, false);
            }
        }
        
        private void TriggerPanicAnimation()
        {
            isPanicking = true;
            panicTimer = panicDuration;
            
            if (leftCharacterAnimator != null)
            {
                leftCharacterAnimator.SetTrigger(panicTrigger);
                leftCharacterAnimator.SetBool(idleParameter, false);
            }
            
            if (rightCharacterAnimator != null)
            {
                rightCharacterAnimator.SetTrigger(panicTrigger);
                rightCharacterAnimator.SetBool(idleParameter, false);
            }
        }
        
        private void UpdatePanicTimer()
        {
            if (isPanicking)
            {
                panicTimer -= Time.deltaTime;
                if (panicTimer <= 0)
                {
                    isPanicking = false;
                    UpdateLeftCharacterAnimation();
                    UpdateRightCharacterAnimation();
                }
            }
        }
        
        public bool IsLeftCharacterPaddling() => leftCharacterPaddling;
        public bool IsRightCharacterPaddling() => rightCharacterPaddling;
        public bool IsPanicking() => isPanicking;
        public bool IsFalling() => isFalling;
    }
} 