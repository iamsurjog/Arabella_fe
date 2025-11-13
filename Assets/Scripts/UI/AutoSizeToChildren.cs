using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class AutoSizeToChildren : MonoBehaviour
{
    public Vector2 padding = new Vector2(10f, 10f);
    public bool updateEveryFrame = true;

    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ResizeToFitChildren();
    }

    void LateUpdate()
    {
        if (updateEveryFrame)
            ResizeToFitChildren();
    }

    public void ResizeToFitChildren()
    {
        if (rectTransform.childCount == 0)
            return;

        bool first = true;
        Vector2 min = Vector2.zero;
        Vector2 max = Vector2.zero;

        foreach (RectTransform child in rectTransform)
        {
            if (!child.gameObject.activeInHierarchy)
                continue;

            Vector3[] corners = new Vector3[4];
            child.GetLocalCorners(corners);

            for (int i = 0; i < 4; i++)
                corners[i] = rectTransform.InverseTransformPoint(child.TransformPoint(corners[i]));

            Vector2 childMin = new Vector2(corners[0].x, corners[0].y);
            Vector2 childMax = new Vector2(corners[2].x, corners[2].y);

            if (first)
            {
                min = childMin;
                max = childMax;
                first = false;
            }
            else
            {
                min = Vector2.Min(min, childMin);
                max = Vector2.Max(max, childMax);
            }
        }

        Vector2 newSize = (max - min) + padding;
        rectTransform.offsetMin = -newSize * rectTransform.pivot;
        rectTransform.offsetMax = newSize * (Vector2.one - rectTransform.pivot);
        rectTransform.sizeDelta = newSize;
    }
}
