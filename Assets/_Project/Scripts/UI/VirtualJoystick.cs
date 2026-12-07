using UnityEngine;
using UnityEngine.EventSystems;

namespace LifeAsMahasiswa.UI
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform Background;
        public RectTransform Handle;
        public float HandleRange = 64f;

        public Vector2 Direction { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (Background == null) return;
            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(Background, eventData.position, eventData.pressEventCamera, out localPoint))
            {
                return;
            }

            Vector2 radius = Background.sizeDelta * 0.5f;
            float maxR = Mathf.Max(20f, Mathf.Min(radius.x, radius.y));
            Vector2 clamped = Vector2.ClampMagnitude(localPoint, maxR);
            Direction = clamped / maxR;

            if (Handle != null)
            {
                Handle.anchoredPosition = Direction * Mathf.Min(HandleRange, maxR);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Direction = Vector2.zero;
            if (Handle != null) Handle.anchoredPosition = Vector2.zero;
        }
    }
}
