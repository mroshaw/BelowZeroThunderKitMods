using System;
using UnityEngine;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The area around the retracted console that the player clicks to raise it
    /// </summary>
    public class HologramConsoleClickTarget : MonoBehaviour, IHandTarget
    {
        // The item's own name, which Nautilus registers under its class ID
        private const string HoverTextKey = "HoloDisplay";

        internal event Action Clicked;

        /// <summary>
        /// Shows the hand prompt while the player looks at the retracted console
        /// </summary>
        public void OnHandHover(GUIHand hand)
        {
            HandReticle.main.SetText(HandReticle.TextType.Hand, HoverTextKey, true, GameInput.Button.LeftHand);
            HandReticle.main.SetText(HandReticle.TextType.HandSubscript, string.Empty, false);
            HandReticle.main.SetIcon(HandReticle.IconType.Interact);
        }

        /// <summary>
        /// Asks for the console to be raised
        /// </summary>
        public void OnHandClick(GUIHand hand)
        {
            Clicked?.Invoke();
        }
    }
}
