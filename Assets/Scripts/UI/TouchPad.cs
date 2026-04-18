using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unchikun.Core;

namespace Unchikun.UI
{
    /// <summary>
    /// Simple on-screen D-pad + jump button that feeds InputReader.
    /// Only visible on touch-capable devices.
    /// </summary>
    public class TouchPad : MonoBehaviour
    {
        private void Awake()
        {
            if (!Application.isMobilePlatform) return;

            var canvas = UIFactory.CreateCanvas("TouchPadCanvas", transform, sortOrder: 20);

            Button left = UIFactory.CreateButton(canvas.transform, "◀", new Vector2(140, 140),
                new Vector2(0f, 0f), new Vector2(120, 120), new Color(0, 0, 0, 0.25f), Color.white, null);
            Button right = UIFactory.CreateButton(canvas.transform, "▶", new Vector2(140, 140),
                new Vector2(0f, 0f), new Vector2(280, 120), new Color(0, 0, 0, 0.25f), Color.white, null);
            Button jump = UIFactory.CreateButton(canvas.transform, "A", new Vector2(180, 180),
                new Vector2(1f, 0f), new Vector2(-140, 140), ColorPalette.AccentYellow, Color.white, null);

            AttachHold(left.gameObject, v => InputReader.Instance.TouchHorizontal = v, -1f);
            AttachHold(right.gameObject, v => InputReader.Instance.TouchHorizontal = v, 1f);
            AttachHoldJump(jump.gameObject);
        }

        private void AttachHold(GameObject go, System.Action<float> setter, float down)
        {
            var trigger = go.AddComponent<EventTrigger>();
            AddEvent(trigger, EventTriggerType.PointerDown, _ => setter(down));
            AddEvent(trigger, EventTriggerType.PointerUp, _ => setter(0f));
            AddEvent(trigger, EventTriggerType.PointerExit, _ => setter(0f));
        }

        private void AttachHoldJump(GameObject go)
        {
            var trigger = go.AddComponent<EventTrigger>();
            AddEvent(trigger, EventTriggerType.PointerDown, _ =>
            {
                InputReader.Instance.TouchJumpHeld = true;
                InputReader.Instance.TouchJumpPressed = true;
            });
            AddEvent(trigger, EventTriggerType.PointerUp, _ => InputReader.Instance.TouchJumpHeld = false);
            AddEvent(trigger, EventTriggerType.PointerExit, _ => InputReader.Instance.TouchJumpHeld = false);
        }

        private void AddEvent(EventTrigger trigger, EventTriggerType type, System.Action<BaseEventData> action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(e => action(e));
            trigger.triggers.Add(entry);
        }
    }
}
