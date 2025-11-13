using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GraphManager : Singleton<GraphManager>
{
    [Header("UI References")]
    public RectTransform graphContainer;
    public RectTransform edgeContainer;
    public GameObject vertexPrefab;
    public Camera uiCamera;
    public Canvas canvas;
    public Transform sourceParent;
    public Source spref;
    [Header("Graph Data")]
    public List<string> vertexURLs;
    public List<Vector2Int> edges;

    [Header("Physics Settings")]
    public float springLength = 150f;
    public float springForce = 0.1f;
    public float repulsionForce = 200f;
    public float damping = 0.85f;

    private List<DraggableVertex> vertices = new List<DraggableVertex>();
    private List<Source> sources = new List<Source>();
    private List<UIBezierConnector> edgeLines = new List<UIBezierConnector>();
    private Vector2 graphBounds = new Vector2(1000, 800);
    private bool graphOpen = false;
    public AutoSizeToChildren resizer;

    public static bool dataFetched;
    private void Awake()
    {
        InitSingleton();
    }
    private void Update()
    {
        if (graphOpen) {
            UpdateEdgeLines();
        }
    }
    public void purge() {
        var va = sources.ToArray();
        foreach (var v in va)
        {
            sources.Remove(v);
            Destroy(v.gameObject);
        }

        var pa = vertices.ToArray();
        foreach (var v in pa)
        {
            vertices.Remove(v);
            Destroy(v.gameObject);
        }

        var ea = edgeLines.ToArray();
        foreach (var v in ea)
        {
            edgeLines.Remove(v);
            Destroy(v.gameObject);
        }

        dataFetched = false;
        HideGraph();
    }
    public void UpdateData(ArabellaGraphFormat response) { 
        if(response.node_count <= 0 ) return;

        vertexURLs.Clear();
        vertexURLs.AddRange(response.nodes);
        edges.Clear();
        edges.AddRange(GetUrlIndexPairs(vertexURLs.ToArray(),response.edges));
        var va = sources.ToArray();
        foreach (var v in va)
        {
            sources.Remove(v);
            Destroy(v.gameObject);
        }
        foreach (var url in vertexURLs)
        {
            var ob = Instantiate(spref, sourceParent);
            ob.init(url);
            sources.Add(ob);
        }
            dataFetched  = true;    
    }

    public static List<Vector2Int> GetUrlIndexPairs(string[] urls, string[][] urlGroups)
    {
        var result = new List<Vector2Int>();
        var urlToIndex = new Dictionary<string, int>();

        for (int i = 0; i < urls.Length; i++)
            urlToIndex[urls[i]] = i;
        foreach (var group in urlGroups)
        {
            if (group.Length < 2) continue; 

            if (urlToIndex.TryGetValue(group[0], out int x) &&
                urlToIndex.TryGetValue(group[1], out int y))
            {
                result.Add(new Vector2Int(x, y));
            }
        }

        return result;
    }
    public void ToggleGraph() {
        if (!dataFetched) {
            return;
        }
        graphOpen = !graphOpen;
        if (graphOpen)
        {
            //TODO: ake sure this uses the real data. 
            SpawnGraph();
        }
        else {
            HideGraph();
        }
    }
    public void HideGraph() {
        canvas.sortingOrder = -1;
    }
    public void SpawnGraph()
    {
        var va = vertices.ToArray();
        foreach (var v in va) { 
           vertices.Remove(v);
            Destroy(v.gameObject);
        }

        var ea = edgeLines.ToArray();
        foreach (var v in ea)
        {
            edgeLines.Remove(v);
            Destroy(v.gameObject);
        }

        foreach (var url in vertexURLs)
        {
            var vObj = Instantiate(vertexPrefab, graphContainer);
            var rect = vObj.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(
                Random.Range(-graphBounds.x / 2, graphBounds.x / 2),
                Random.Range(-graphBounds.y / 2, graphBounds.y / 2)
            );

            var vertex = vObj.GetComponent<DraggableVertex>();
            vertex.Initialize(url, uiCamera,graphContainer);
            vertices.Add(vertex);
        }

        foreach (var e in edges)
        {
            if (e.x < vertices.Count && e.y < vertices.Count)
            {
                var lineObj = new GameObject("EdgeLine", typeof(CanvasRenderer), typeof(UIBezierConnector));
                lineObj.transform.SetParent(edgeContainer, false);
                var line = lineObj.GetComponent<UIBezierConnector>();
                line.Initialize(vertices[e.x], vertices[e.y], graphContainer);
                edgeLines.Add(line);
            }
        }

        UpdateEdgeLines();
        canvas.sortingOrder = 1;
    }

    public void UpdateEdgeLines()
    {
        foreach (var line in edgeLines)
            line.UpdateLineSmooth();

        resizer.ResizeToFitChildren();
    }
}
