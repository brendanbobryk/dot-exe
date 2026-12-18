using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace DotExe
{
    // Preserve button presses between ticks and track the aiming finger independently.
    internal sealed class RelayInput
    {
        private const int MouseId = -1;
        private const int NoPointer = -2;
        private int aimingId = NoPointer;
        private Vector2 anchor, direction, shot;
        private bool turn, jump, strike;

        public bool Confirm { get; private set; }
        public bool SwitchCourse { get; private set; }
        public bool Pause { get; private set; }
        public bool Restart { get; private set; }
        public Aim Aim => new Aim { Active = aimingId != NoPointer, X = direction.x, Y = -direction.y };

        public void Poll(SpriteDisplay screen, Phase phase)
        {
            Confirm = Pause = Restart = SwitchCourse = false;
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                jump |= keyboard.spaceKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame;
                turn |= keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame;
                strike |= keyboard.jKey.wasPressedThisFrame;
                Pause = keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame;
                SwitchCourse = phase != Phase.Running && keyboard.tabKey.wasPressedThisFrame;
                Restart = keyboard.rKey.wasPressedThisFrame;
                Confirm = keyboard.enterKey.wasPressedThisFrame || jump;
            }
            foreach (var touch in Touch.activeTouches)
            {
                var position = screen.ToGame(touch.screenPosition);
                if (touch.phase == TouchPhase.Began) Press(touch.touchId, position, screen.View, phase);
                if (touch.phase == TouchPhase.Canceled && touch.touchId == aimingId) aimingId = NoPointer;
                Drag(touch.touchId, position, touch.phase == TouchPhase.Ended);
            }
            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 position = screen.ToGame(mouse.position.ReadValue());
                if (mouse.leftButton.wasPressedThisFrame) Press(MouseId, position, screen.View, phase);
                Drag(MouseId, position, mouse.leftButton.wasReleasedThisFrame);
            }
        }

        private void Press(int id, Vector2 point, Layout view, Phase phase)
        {
            if (phase != Phase.Running &&
                Mathf.Abs(point.x - view.CourseButtonX(phase)) <= 67 &&
                Mathf.Abs(point.y - view.CourseButtonY(phase)) <= 14)
            {
                SwitchCourse = true;
                return;
            }
            if (phase == Phase.Paused)
            {
                if (Mathf.Abs(point.x - view.Center) <= 60 && Mathf.Abs(point.y - 207) < 18) Restart = true;
                else if (Mathf.Abs(point.x - view.Center) <= 76 && Mathf.Abs(point.y - 167) < 20) Confirm = true;
                return;
            }
            if (phase != Phase.Running)
            {
                Confirm = true;
                return;
            }
            if (point.y <= 48 && Mathf.Abs(point.x - view.PauseX) <= 24) Pause = true;
            else if (point.y >= view.ButtonY - 36)
            {
                if (Mathf.Abs(point.x - view.Turn) <= 39) turn = true;
                else if (point.x >= view.Jump - 31) jump = true;
                else if (point.x >= view.Attack - 34 && aimingId == NoPointer)
                {
                    aimingId = id;
                    anchor = point;
                    direction = Vector2.zero;
                }
            }
        }

        private void Drag(int id, Vector2 point, bool released)
        {
            if (aimingId != id) return;
            direction = point - anchor;
            if (direction.sqrMagnitude < 49) direction = Vector2.zero;
            if (!released) return;
            shot = direction;
            strike = true;
            aimingId = NoPointer;
        }

        public Controls Consume()
        {
            var result = new Controls(turn, jump, strike, shot.x, -shot.y);
            turn = jump = strike = false;
            shot = Vector2.zero;
            return result;
        }

        public void Clear()
        {
            aimingId = NoPointer;
            Consume();
        }
    }
}
