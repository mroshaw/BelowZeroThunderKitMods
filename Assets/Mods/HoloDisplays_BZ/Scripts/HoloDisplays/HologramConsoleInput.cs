using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Gives the player a cursor at the hologram console, and releases it when they leave
    /// </summary>
    public class HologramConsoleInput : uGUI_InputGroup, uGUI_IButtonReceiver, IPointerHoverHandler
    {
        // The item's own name, which Nautilus registers under its class ID
        private const string HoverTextKey = "HoloDisplay";
        private const float MaxInteractionDistance = 3.0f;

        [BoxGroup("UI")] [Required] [SerializeField] private uGUI_NavigableControlGrid panel;

        /// <summary>
        /// Releases the cursor when the player moves out of range
        /// </summary>
        public override void Update()
        {
            base.Update();
            if (focused && (Player.main.transform.position - transform.position).sqrMagnitude >= MaxInteractionDistance * MaxInteractionDistance)
            {
                Deselect();
            }
        }

        /// <summary>
        /// Takes control of the cursor, and sends gamepad navigation to the console buttons
        /// </summary>
        public override void OnSelect(bool lockMovement)
        {
            base.OnSelect(lockMovement);
            GamepadInputModule.current.SetCurrentGrid(panel);
        }

        /// <summary>
        /// Shows the hand prompt while the player looks at the console
        /// </summary>
        public void OnPointerHover(PointerEventData eventData)
        {
            if (enabled && !selected)
            {
                HandReticle.main.SetText(HandReticle.TextType.Hand, HoverTextKey, true, GameInput.Button.LeftHand);
                HandReticle.main.SetText(HandReticle.TextType.HandSubscript, string.Empty, false);
                HandReticle.main.SetIcon(HandReticle.IconType.Interact);
            }
        }

        /// <summary>
        /// Releases the cursor when the player presses cancel
        /// </summary>
        public bool OnButtonDown(GameInput.Button button)
        {
            if (button == GameInput.Button.RightHand)
            {
                Deselect();
                return true;
            }
            return false;
        }
    }
}
