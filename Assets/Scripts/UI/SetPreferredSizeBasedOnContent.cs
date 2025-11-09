using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class SetPreferredSizeBasedOnContent : MonoBehaviour
{
    [Header("Size Fitting")]
    public bool fitWidth = true;
    public bool fitHeight = true;
    public Vector2 padding = Vector2.zero;

    [Header("Width Constraints")]
    public bool useMinWidth = false;
    public float minWidth = 0f;
    public bool useMaxWidth = false;
    public float maxWidth = 0f;

    [Header("Height Constraints")]
    public bool useMinHeight = false;
    public float minHeight = 0f;
    public bool useMaxHeight = false;
    public float maxHeight = 0f;

    [Header("Update Options")]
    public bool continuousUpdate = false;

    private RectTransform rectTransform;
    private LayoutElement layoutElement;
    private bool isUpdating = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        layoutElement = GetComponent<LayoutElement>();

        // Create LayoutElement if it doesn't exist
        if (layoutElement == null)
        {
            layoutElement = gameObject.AddComponent<LayoutElement>();
        }

        
    }
    void Update()
    {
        if (continuousUpdate && !isUpdating)
        {
            UpdateSizeBasedOnContent();
        }
    }

    [ContextMenu("Update Size Based On Content")]
    public void UpdateSizeBasedOnContent()
    {
        if (rectTransform == null || layoutElement == null || isUpdating)
            return;

        isUpdating = true;

        try
        {
            // Temporarily disable layout element to break feedback loop
            layoutElement.enabled = false;

            float preferredWidth = 0f;
            float preferredHeight = 0f;

            // Calculate required size based on children (without padding)
            CalculateChildrenBoundsSimple(out preferredWidth, out preferredHeight);

            // Apply padding
            preferredWidth += padding.x * 2f;
            preferredHeight += padding.y * 2f;

            // Apply width constraints
            if (useMinWidth)
            {
                preferredWidth = Mathf.Max(preferredWidth, minWidth);
            }

            if (useMaxWidth)
            {
                preferredWidth = Mathf.Min(preferredWidth, maxWidth);
            }

            // Apply height constraints
            if (useMinHeight)
            {
                preferredHeight = Mathf.Max(preferredHeight, minHeight);
            }

            if (useMaxHeight)
            {
                preferredHeight = Mathf.Min(preferredHeight, maxHeight);
            }

            // Set preferred values
            if (fitWidth)
            {
                layoutElement.preferredWidth = preferredWidth;
            }

            if (fitHeight)
            {
                layoutElement.preferredHeight = preferredHeight;
            }

            // Re-enable layout element
            layoutElement.enabled = true;
        }
        finally
        {
            isUpdating = false;
        }
    }

    // More reliable method that calculates bounds without being affected by parent size
    private void CalculateChildrenBoundsIndependent(out float width, out float height)
    {
        width = 0f;
        height = 0f;

        if (rectTransform.childCount == 0)
            return;

        // Store original parent and disable layout temporarily
        Transform originalParent = transform.parent;
        Vector3 originalPosition = rectTransform.position;
        Vector2 originalSize = rectTransform.sizeDelta;

        try
        {
            // Create a temporary parent to calculate bounds independently
            GameObject tempParent = new GameObject("TempLayoutParent");
            RectTransform tempParentRT = tempParent.AddComponent<RectTransform>();
            tempParentRT.position = originalPosition;
            tempParentRT.sizeDelta = new Vector2(10000, 10000); // Large enough to not constrain

            // Reparent children temporarily
            for (int i = 0; i < rectTransform.childCount; i++)
            {
                RectTransform child = rectTransform.GetChild(i) as RectTransform;
                if (child != null && child.gameObject.activeInHierarchy)
                {
                    child.SetParent(tempParentRT, true);
                }
            }

            // Calculate bounds in the temporary parent
            CalculateChildrenBoundsSimple(out width, out height);

            // Reparent children back
            for (int i = 0; i < tempParentRT.childCount; i++)
            {
                RectTransform child = tempParentRT.GetChild(i) as RectTransform;
                if (child != null)
                {
                    child.SetParent(rectTransform, true);
                }
            }

            DestroyImmediate(tempParent);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Error in independent bounds calculation: " + e.Message);
            // Fallback to simple calculation
            CalculateChildrenBoundsSimple(out width, out height);
        }
    }

    // Simple and reliable method using RectTransform utilities
    private void CalculateChildrenBoundsSimple(out float width, out float height)
    {
        width = 0f;
        height = 0f;

        if (rectTransform.childCount == 0)
            return;

        // Calculate bounds in local space without being affected by current layout size
        Rect totalRect = new Rect();

        bool firstChild = true;
        for (int i = 0; i < rectTransform.childCount; i++)
        {
            RectTransform child = rectTransform.GetChild(i) as RectTransform;
            if (child == null || !child.gameObject.activeInHierarchy)
                continue;

            // Get the child's rect in local space
            Vector3[] corners = new Vector3[4];
            child.GetLocalCorners(corners);

            Rect childRect = new Rect();
            childRect.xMin = Mathf.Min(corners[0].x, corners[1].x, corners[2].x, corners[3].x);
            childRect.xMax = Mathf.Max(corners[0].x, corners[1].x, corners[2].x, corners[3].x);
            childRect.yMin = Mathf.Min(corners[0].y, corners[1].y, corners[2].y, corners[3].y);
            childRect.yMax = Mathf.Max(corners[0].y, corners[1].y, corners[2].y, corners[3].y);

            if (firstChild)
            {
                totalRect = childRect;
                firstChild = false;
            }
            else
            {
                totalRect.xMin = Mathf.Min(totalRect.xMin, childRect.xMin);
                totalRect.xMax = Mathf.Max(totalRect.xMax, childRect.xMax);
                totalRect.yMin = Mathf.Min(totalRect.yMin, childRect.yMin);
                totalRect.yMax = Mathf.Max(totalRect.yMax, childRect.yMax);
            }
        }

        if (!firstChild)
        {
            width = totalRect.width;
            height = totalRect.height;
        }
    }

    // Alternative method that's more resistant to feedback loops
    private void CalculateChildrenBounds(out float width, out float height)
    {
        CalculateChildrenBoundsSimple(out width, out height);
    }

    // Public method to force update from other scripts
    public void RefreshSize()
    {
        UpdateSizeBasedOnContent();
    }

    // Helper methods to quickly enable/disable constraints
    public void SetMinWidthConstraint(bool enabled, float value = 0f)
    {
        useMinWidth = enabled;
        if (enabled) minWidth = value;
        if (!isUpdating) UpdateSizeBasedOnContent();
    }

    public void SetMaxWidthConstraint(bool enabled, float value = 0f)
    {
        useMaxWidth = enabled;
        if (enabled) maxWidth = value;
        if (!isUpdating) UpdateSizeBasedOnContent();
    }

    public void SetMinHeightConstraint(bool enabled, float value = 0f)
    {
        useMinHeight = enabled;
        if (enabled) minHeight = value;
        if (!isUpdating) UpdateSizeBasedOnContent();
    }

    public void SetMaxHeightConstraint(bool enabled, float value = 0f)
    {
        useMaxHeight = enabled;
        if (enabled) maxHeight = value;
        if (!isUpdating) UpdateSizeBasedOnContent();
    }

    // Method to set all constraints at once
    public void SetConstraints(bool useMinW, float minW, bool useMaxW, float maxW,
                              bool useMinH, float minH, bool useMaxH, float maxH)
    {
        useMinWidth = useMinW;
        minWidth = minW;
        useMaxWidth = useMaxW;
        maxWidth = maxW;
        useMinHeight = useMinH;
        minHeight = minH;
        useMaxHeight = useMaxH;
        maxHeight = maxH;
        if (!isUpdating) UpdateSizeBasedOnContent();
    }
}