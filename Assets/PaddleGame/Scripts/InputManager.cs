using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PaddleGame
{
    public class InputManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button leftPaddleButton;
        [SerializeField] private Button rightPaddleButton;

        [Header("Input Settings")]
        [SerializeField] private float touchThreshold = 0.1f;
        [SerializeField] private bool enableKeyboardInput = true;
        [SerializeField] private bool inverseDirection = false;


        private BoatController boatController;
        private bool leftPaddlePressed = false;
        private bool rightPaddlePressed = false;

        private void Start()
        {
            //SetupInputButtons();
            FindBoatController();
        }

        private void Update()
        {
            if (enableKeyboardInput)
            {
                HandleKeyboardInput();
            }
        }

        private void SetupInputButtons()
        {
            if (leftPaddleButton != null)
            {
                leftPaddleButton.onClick.AddListener(OnLeftPaddlePressed);

                // Add touch event handlers
                EventTrigger leftTrigger = leftPaddleButton.gameObject.GetComponent<EventTrigger>();
                if (leftTrigger == null)
                    leftTrigger = leftPaddleButton.gameObject.AddComponent<EventTrigger>();

                AddEventTrigger(leftTrigger, EventTriggerType.PointerDown, OnLeftPaddleDown);
                AddEventTrigger(leftTrigger, EventTriggerType.PointerUp, OnLeftPaddleUp);
            }

            if (rightPaddleButton != null)
            {
                rightPaddleButton.onClick.AddListener(OnRightPaddlePressed);

                // Add touch event handlers
                EventTrigger rightTrigger = rightPaddleButton.gameObject.GetComponent<EventTrigger>();
                if (rightTrigger == null)
                    rightTrigger = rightPaddleButton.gameObject.AddComponent<EventTrigger>();

                AddEventTrigger(rightTrigger, EventTriggerType.PointerDown, OnRightPaddleDown);
                AddEventTrigger(rightTrigger, EventTriggerType.PointerUp, OnRightPaddleUp);
            }
        }

        private void AddEventTrigger(EventTrigger trigger, EventTriggerType eventType, UnityEngine.Events.UnityAction<BaseEventData> action)
        {
            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = eventType;
            entry.callback.AddListener((data) => { action(data); });
            trigger.triggers.Add(entry);
        }

        private void FindBoatController()
        {
            boatController = FindObjectOfType<BoatController>();
            if (boatController == null)
            {
                Debug.LogWarning("BoatController not found in scene!");
            }
        }

        private void HandleKeyboardInput()
        {
            // Keyboard input for testing
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                OnLeftPaddlePressed();
            }

            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                OnRightPaddlePressed();
            }

            // Spacebar for both paddles (straight forward)
            if (Input.GetKeyDown(KeyCode.Space))
            {
                OnLeftPaddlePressed();
                OnRightPaddlePressed();
            }
        }

        private void OnLeftPaddleDown(BaseEventData data)
        {
            leftPaddlePressed = true;
            if (!inverseDirection)
            {
                ActivateLeftPaddle();
            }
            else
            {
                ActivateRightPaddle();
            }
        }

        private void OnLeftPaddleUp(BaseEventData data)
        {
            leftPaddlePressed = false;
        }

        private void OnRightPaddleDown(BaseEventData data)
        {
            rightPaddlePressed = true;
            if (!inverseDirection)
            {
                ActivateRightPaddle();
            }
            else
            {
                ActivateLeftPaddle(); ;
            }
        }

        private void OnRightPaddleUp(BaseEventData data)
        {
            rightPaddlePressed = false;
        }

        public void OnLeftPaddlePressed()
        {
            if (!inverseDirection)
            {
                ActivateLeftPaddle();
            }
            else
            {
                ActivateRightPaddle();
            }
        }

        public void OnRightPaddlePressed()
        {
            if (!inverseDirection)
            {
                ActivateRightPaddle();
            }
            else
            {
                ActivateLeftPaddle(); ;
            }
        }

        private void ActivateLeftPaddle()
        {
            if (boatController != null)
            {
                boatController.ActivateLeftPaddle();
            }
        }

        private void ActivateRightPaddle()
        {
            if (boatController != null)
            {
                boatController.ActivateRightPaddle();
            }
        }

        public bool IsLeftPaddlePressed() => leftPaddlePressed;
        public bool IsRightPaddlePressed() => rightPaddlePressed;

        public void SetLeftPaddleButton(Button button)
        {
            leftPaddleButton = button;
            SetupInputButtons();
        }

        public void SetRightPaddleButton(Button button)
        {
            rightPaddleButton = button;
            SetupInputButtons();
        }

        public void SetInverseDirection(bool inverse) => inverseDirection = inverse;
    }
}