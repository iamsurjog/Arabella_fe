using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableVertex : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string URL { get; private set; }
    public bool IsDragging { get; private set; }
    public Vector2 Velocity { get; set; }
    public Vector2 Position => rectTransform.anchoredPosition;

    private RectTransform rectTransform;
    private Canvas canvas;
    private Camera uiCamera;
    private RectTransform graphContainer;    // IMPORTANT: the scaled parent/container
    private Vector2 pointerOffset;           // keep offset so node doesn't jump

    /// <summary>
    /// Initialize with the URL, the UI Camera, and the graph container (RectTransform that may be scaled for zoom).
    /// </summary>
    public void Initialize(string url, Camera camera, RectTransform container)
    {
        URL = url;
        uiCamera = camera;
        graphContainer = container;
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        var text = GetComponentInChildren<TMP_Text>();
        if (text != null) text.text = url;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        IsDragging = true;

        // Compute pointer offset relative to the container so node doesn't jump
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            graphContainer,
            eventData.position,
            uiCamera,
            out localPoint
        );

        // pointerOffset = pointerLocalPoint - currentAnchoredPosition
        pointerOffset = localPoint - rectTransform.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Convert mouse/touch screen position into local point inside the graph container
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            graphContainer,
            eventData.position,
            uiCamera,
            out localPoint))
        {
            // Apply pointer offset so the node follows the pointer naturally
            rectTransform.anchoredPosition = localPoint - pointerOffset;
        }
        else
        {
            // fallback: small delta-based movement that respects canvas scale
            // Useful if ScreenPointToLocalPointInRectangle ever fails for some render modes
            float scale = (canvas != null) ? canvas.scaleFactor : 1f;
            rectTransform.anchoredPosition += eventData.delta / Mathf.Max(0.0001f, scale);
        }
        GraphManager.instance.UpdateEdgeLines();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        IsDragging = false;
        GraphManager.instance.UpdateEdgeLines();
    }

    public void SetPosition(Vector2 newPos)
    {
        rectTransform.anchoredPosition = newPos;

        GraphManager.instance.UpdateEdgeLines();
    }
}
