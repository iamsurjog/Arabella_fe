using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[RequireComponent(typeof(CanvasRenderer))]
public class UIBezierConnector : MaskableGraphic
{
    public DraggableVertex vertexA;
    public DraggableVertex vertexB;
    public RectTransform graphContainer;

    [Range(0f, 0.5f)] public float curvature = 0.25f;
    [Range(2, 30)] public int segmentCount = 15;
    public float lineThickness = 3f;
    public Color lineColor = Color.black;

    private Vector2[] bezierPoints;
    private Vector2 lastA, lastB;

    public void Initialize(DraggableVertex a, DraggableVertex b, RectTransform container)
    {
        vertexA = a;
        vertexB = b;
        graphContainer = container;
        color = lineColor;
        raycastTarget = false;
    }

    public void UpdateLineSmooth()
    {
        if (vertexA == null || vertexB == null) return;

        Vector2 a = Vector2.Lerp(lastA, vertexA.Position, 0.15f);
        Vector2 b = Vector2.Lerp(lastB, vertexB.Position, 0.15f);

        lastA = a;
        lastB = b;

        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (vertexA == null || vertexB == null) return;

        Vector2 a = lastA;
        Vector2 b = lastB;
        Vector2 mid = (a + b) / 2;
        Vector2 dir = (b - a).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x);

        // Control points for the Bezier curve
        Vector2 controlA = Vector2.Lerp(a, mid, curvature) + normal * 50f * curvature;
        Vector2 controlB = Vector2.Lerp(b, mid, curvature) - normal * 50f * curvature;

        // Build Bezier curve points
        bezierPoints = new Vector2[segmentCount + 1];
        for (int i = 0; i <= segmentCount; i++)
        {
            float t = i / (float)segmentCount;
            bezierPoints[i] = CalculateBezierPoint(t, a, controlA, controlB, b);
        }

        // Draw line segments
        for (int i = 0; i < bezierPoints.Length - 1; i++)
        {
            Vector2 start = bezierPoints[i];
            Vector2 end = bezierPoints[i + 1];
            DrawLineSegment(vh, start, end, lineThickness);
        }
    }

    Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    {
        float u = 1 - t;
        return (u * u * u) * p0 +
               (3 * u * u * t) * p1 +
               (3 * u * t * t) * p2 +
               (t * t * t) * p3;
    }

    void DrawLineSegment(VertexHelper vh, Vector2 start, Vector2 end, float thickness)
    {
        Vector2 dir = (end - start).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x) * (thickness / 2f);

        UIVertex[] verts = new UIVertex[4];
        verts[0].position = start + normal;
        verts[1].position = start - normal;
        verts[2].position = end - normal;
        verts[3].position = end + normal;

        for (int i = 0; i < 4; i++) verts[i].color = lineColor;

        int startIndex = vh.currentVertCount;
        vh.AddVert(verts[0]);
        vh.AddVert(verts[1]);
        vh.AddVert(verts[2]);
        vh.AddVert(verts[3]);
        vh.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
        vh.AddTriangle(startIndex, startIndex + 2, startIndex + 3);
    }
}
