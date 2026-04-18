using UnityEngine;
using UnityEngine.InputSystem;

namespace Unchikun.Core
{
    /// <summary>
    /// Unified input facade so gameplay code does not need to worry about
    /// keyboard / gamepad / touch sources individually. New Input System based.
    /// </summary>
    public class InputReader : MonoBehaviour
    {
        public static InputReader Instance { get; private set; }

        public float Horizontal { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpReleased { get; private set; }
        public bool ConfirmPressed { get; private set; }

        public float TouchHorizontal;
        public bool TouchJumpHeld;
        public bool TouchJumpPressed;

        private bool _prevJumpHeld;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            float h = 0f;
            bool jumpHeld = false;
            bool confirmPressed = false;

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) h -= 1f;
                if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) h += 1f;
                if (kb.spaceKey.isPressed || kb.upArrowKey.isPressed ||
                    kb.wKey.isPressed || kb.zKey.isPressed) jumpHeld = true;
                if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
                    confirmPressed = true;
            }

            var gp = Gamepad.current;
            if (gp != null)
            {
                var stick = gp.leftStick.ReadValue();
                if (Mathf.Abs(stick.x) > 0.2f) h += Mathf.Sign(stick.x);
                if (gp.dpad.left.isPressed) h -= 1f;
                if (gp.dpad.right.isPressed) h += 1f;
                if (gp.buttonSouth.isPressed) jumpHeld = true;
                if (gp.buttonSouth.wasPressedThisFrame || gp.startButton.wasPressedThisFrame)
                    confirmPressed = true;
            }

            h = Mathf.Clamp(h + TouchHorizontal, -1f, 1f);
            jumpHeld = jumpHeld || TouchJumpHeld;

            Horizontal = h;
            JumpPressed = (!_prevJumpHeld && jumpHeld) || TouchJumpPressed;
            JumpReleased = _prevJumpHeld && !jumpHeld;
            JumpHeld = jumpHeld;
            ConfirmPressed = confirmPressed;

            TouchJumpPressed = false;
            _prevJumpHeld = jumpHeld;
        }
    }
}
