using UnityEngine;
using UnityEngine.InputSystem;

public class UIZoomNewInput : MonoBehaviour
{
    [SerializeField] private RectTransform targetPanel;
    [SerializeField] private float zoomSpeed = 0.1f;
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 3f;

    private Vector3 initialScale;
    private Camera uiCamera;

    void Start()
    {
        if (targetPanel == null)
            targetPanel = GetComponent<RectTransform>();

        uiCamera = Camera.main;
        initialScale = targetPanel.localScale;
    }

    void Update()
    {
        HandleMouseZoom();
        HandleTouchZoom();
    }

    void HandleMouseZoom()
    {
        if (Mouse.current == null) return;

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            Vector3 scale = targetPanel.localScale;
            float factor = 1 + (scroll * zoomSpeed * Time.deltaTime * 10f);
            scale *= factor;
            scale = ClampScale(scale);
            targetPanel.localScale = scale;
        }
    }

    void HandleTouchZoom()
    {
        if (Touchscreen.current == null) return;
        var touches = Touchscreen.current.touches;

        if (touches.Count < 2) return;

        var t0 = touches[0];
        var t1 = touches[1];

        if (!t0.isInProgress || !t1.isInProgress) return;

        Vector2 prev0 = t0.startPosition.ReadValue();
        Vector2 prev1 = t1.startPosition.ReadValue();

        Vector2 curr0 = t0.position.ReadValue();
        Vector2 curr1 = t1.position.ReadValue();

        float prevDist = Vector2.Distance(prev0, prev1);
        float currDist = Vector2.Distance(curr0, curr1);
        float diff = currDist - prevDist;

        Vector3 scale = targetPanel.localScale;
        float factor = 1 + diff * zoomSpeed * 0.001f;
        scale *= factor;
        scale = ClampScale(scale);
        targetPanel.localScale = scale;
    }

    private Vector3 ClampScale(Vector3 scale)
    {
        float s = Mathf.Clamp(scale.x, minScale, maxScale);
        return new Vector3(s, s, s);
    }
}
