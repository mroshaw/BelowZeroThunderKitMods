using Sirenix.OdinInspector;
using UnityEngine;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Raises the console when the player clicks it, and retracts it when it is not in use
    /// </summary>
    public class HologramConsoleLift : MonoBehaviour
    {
        // A little more than the gap that the game keeps between the player and a wall, in metres
        private const float PlayerClearance = 0.1f;

        [BoxGroup("Components")] [Tooltip("The lower part of the console, which slides into the base")]
        [Required] [SerializeField] private Transform stand;
        [BoxGroup("Components")] [Tooltip("The upper part of the console, with the screen")]
        [Required] [SerializeField] private Transform head;
        [BoxGroup("Components")] [Tooltip("The screen's name and buttons, which move with the head")]
        [Required] [SerializeField] private Transform screen;
        [BoxGroup("Components")] [Tooltip("Turned off while the console moves, and until the player is clear, so that they can't push the player")]
        [SerializeField] private MeshCollider[] movingColliders;
        [BoxGroup("Components")] [Required] [SerializeField] private HologramConsole console;
        [BoxGroup("Components")] [Required] [SerializeField] private HologramConsoleInput consoleInput;
        [BoxGroup("Components")] [Required] [SerializeField] private HologramConsoleClickTarget clickTarget;

        // The raised pose is the one in the model. These are relative to it, along the axes of the model's root.
        [BoxGroup("Retracted Pose")] [Tooltip("How far the stand moves, in metres. Zero keeps it still.")]
        [SerializeField] private Vector3 standOffset = new Vector3(0.1416f, -0.4f, 0f);
        [BoxGroup("Retracted Pose")] [Tooltip("How far the head moves, in metres")]
        [SerializeField] private Vector3 headOffset = new Vector3(0f, -0.42f, 0f);
        [BoxGroup("Retracted Pose")] [Tooltip("How far the head tilts around the Z axis, in degrees. Negative tilts it back.")]
        [SerializeField] private float headTilt = -45f;

        [BoxGroup("Timing")] [Tooltip("Seconds taken to raise or retract")] [MinValue(0.01f)]
        [SerializeField] private float moveDuration = 0.5f;
        [BoxGroup("Timing")] [Tooltip("Seconds that the console stays raised after the player leaves the screen")] [MinValue(0f)]
        [SerializeField] private float retractDelay = 3f;

        // Serialized so that a copy made from a retracted console keeps the original raised pose
        [HideInInspector] [SerializeField] private bool hasRaisedPose;
        [HideInInspector] [SerializeField] private Vector3 standRaisedPosition;
        [HideInInspector] [SerializeField] private Vector3 headRaisedPosition;
        [HideInInspector] [SerializeField] private Quaternion headRaisedRotation;
        [HideInInspector] [SerializeField] private Vector3 screenPositionOnHead;
        [HideInInspector] [SerializeField] private Quaternion screenRotationOnHead;

        private bool isPowered;
        private bool isRaiseRequested;
        private bool areCollidersWaiting;
        private float raisedAmount;
        private float idleTime;

        private void Awake()
        {
            StoreRaisedPose();
            Retract();
        }

        private void OnEnable()
        {
            clickTarget.Clicked += Raise;
        }

        // The game disables this component while the display is not fully built
        private void OnDisable()
        {
            clickTarget.Clicked -= Raise;
            Retract();
        }

        private void Update()
        {
            float targetAmount = isRaiseRequested ? 1f : 0f;
            if (raisedAmount != targetAmount)
            {
                Move(targetAmount);
            }
            else if (isRaiseRequested)
            {
                UpdateIdleTime();
            }

            if (areCollidersWaiting)
            {
                EnableClearColliders();
            }
        }

        /// <summary>
        /// Lets the console be raised, or retracts it if the power has gone
        /// </summary>
        internal void SetPowered(bool powered)
        {
            isPowered = powered;
            SetRaiseRequested(isRaiseRequested && powered);
        }

        private void Raise()
        {
            SetRaiseRequested(isPowered);
        }

        private void SetRaiseRequested(bool isRequested)
        {
            isRaiseRequested = isRequested;
            idleTime = 0f;
            clickTarget.gameObject.SetActive(isPowered && !isRequested);
        }

        private void Move(float targetAmount)
        {
            // The buttons are only there while fully raised, so they can't be used on the way up or down
            console.SetButtonsActive(false);
            raisedAmount = Mathf.MoveTowards(raisedAmount, targetAmount, Time.deltaTime / moveDuration);
            ApplyPose();
            SetCollidersEnabled(false);
            areCollidersWaiting = raisedAmount == targetAmount;

            if (raisedAmount == 1f)
            {
                OnRaised();
            }
        }

        private void OnRaised()
        {
            console.SetButtonsActive(true);

            // Leave the cursor alone if the player opened something else, such as the PDA, on the way up
            if (AvatarInputHandler.main.IsEnabled())
            {
                consoleInput.Select();
            }
        }

        private void UpdateIdleTime()
        {
            idleTime = consoleInput.selected ? 0f : idleTime + Time.deltaTime;
            if (idleTime >= retractDelay)
            {
                SetRaiseRequested(false);
            }
        }

        /// <summary>
        /// Puts the console straight into its retracted state, without moving it there
        /// </summary>
        private void Retract()
        {
            isPowered = false;
            SetRaiseRequested(false);
            raisedAmount = 0f;
            console.SetButtonsActive(false);
            SetCollidersEnabled(true);
            areCollidersWaiting = false;
            ApplyPose();
        }

        private void StoreRaisedPose()
        {
            if (hasRaisedPose)
            {
                return;
            }

            hasRaisedPose = true;
            standRaisedPosition = stand.localPosition;
            headRaisedPosition = head.localPosition;
            headRaisedRotation = head.localRotation;
            screenPositionOnHead = head.InverseTransformPoint(screen.position);
            screenRotationOnHead = Quaternion.Inverse(head.rotation) * screen.rotation;
        }

        private void ApplyPose()
        {
            float retractedAmount = 1f - Mathf.SmoothStep(0f, 1f, raisedAmount);
            stand.localPosition = standRaisedPosition + standOffset * retractedAmount;
            head.localPosition = headRaisedPosition + headOffset * retractedAmount;
            head.localRotation = Quaternion.AngleAxis(headTilt * retractedAmount, Vector3.forward) * headRaisedRotation;

            // The screen can't be a child of the head, because it would then appear in the build ghost
            screen.SetPositionAndRotation(head.TransformPoint(screenPositionOnHead), head.rotation * screenRotationOnHead);
        }

        /// <summary>
        /// Turns on each collider that the player isn't touching. The game pushes the player out of any that they are inside.
        /// </summary>
        private void EnableClearColliders()
        {
            areCollidersWaiting = false;
            foreach (MeshCollider movingCollider in movingColliders)
            {
                if (movingCollider.enabled)
                {
                    continue;
                }

                movingCollider.enabled = !IsPlayerTouching(movingCollider);
                areCollidersWaiting |= !movingCollider.enabled;
            }
        }

        private static bool IsPlayerTouching(MeshCollider movingCollider)
        {
            // A collider that is off has no bounds of its own, so use its mesh's
            Transform colliderTransform = movingCollider.transform;
            Bounds bounds = movingCollider.sharedMesh.bounds;
            Vector3 halfSize = Vector3.Scale(bounds.extents, colliderTransform.lossyScale) + Vector3.one * PlayerClearance;
            return Physics.CheckBox(colliderTransform.TransformPoint(bounds.center), halfSize, colliderTransform.rotation,
                1 << LayerID.Player, QueryTriggerInteraction.Ignore);
        }

        private void SetCollidersEnabled(bool isEnabled)
        {
            foreach (Collider movingCollider in movingColliders)
            {
                movingCollider.enabled = isEnabled;
            }
        }
    }
}
