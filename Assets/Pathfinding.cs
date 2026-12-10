using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using UnityEngine.InputSystem;

public class Pathfinding : MonoBehaviour
{
    [SerializeField] private bool RunDijkstra;
    
    [Header("Pathfinding")]
    // Map size
    public int Width = 20;
    public int Height = 20;

    // Start and end coords
    public Vector2Int StartCoord;
    public Vector2Int EndCoord;

    [Header("Tile")]
    public GameObject Tile;

    // Data for the "graph"
    private Node[,] MapGrid;

    // Tile grid for representation
    private GameObject[,] Tiles;

    // "Queue" of nodes
    private List<Node> Queue = new List<Node> ();

    private void SetCost(int i, int j, int c)
    {
        // Set the start coord cost to zero
        MapGrid[i, j].Cost = c;
        Tiles[i, j].GetComponentInChildren<TMP_Text>().text = c.ToString();
    }

    private void SetColor(int i, int j, Color color)
    {
        Tiles[i, j].GetComponentInChildren<SpriteRenderer>().color = color;
    }

    private int GetNeighbourDistance(Node a, Node b) //A & B have to be neighbors
    {
        if (a.Coord.x != b.Coord.x && a.Coord.y != b.Coord.y)
        {
            return 14;
        }
        else
        {
            return 10;
        }
    }

    private IEnumerator Dijkstra()
    {
        UpdateTiles();
        
        Queue.Clear();
        foreach (Node n in MapGrid)
        {
            if(!n.Blocked) Queue.Add(n);
        }

        while (Queue.Count > 0)
        {
            Node current = Queue.OrderBy(p => p.Cost).First();
            for (int i =  current.Coord.x -1 ; i <= current.Coord.x + 1; i++)
            {
                for (int j =  current.Coord.y -1 ; j <= current.Coord.y + 1; j++)
                {
                    if (i < 0 || j < 0 || i > Width-1 || j > Height-1 || (current.Coord.x == i && current.Coord.y == j)) continue;
                    Node neighbor = MapGrid[i, j];
                    if (neighbor.Blocked) continue;
                    int cost = current.Cost + GetNeighbourDistance(current, neighbor);
                    if (cost < neighbor.Cost)
                    {
                        neighbor.Cost = cost;
                        neighbor.PrevCoord = current.Coord;
                        if(neighbor.Coord.x != EndCoord.x || neighbor.Coord.y != EndCoord.y) SetColor(i, j, Color.lightGray);
                        SetCost(i, j, cost);
                    }
                }
            }
            Queue.Remove(current);
            yield return new WaitForSeconds(0.005f);
        }
        StartCoroutine(ColorShortestPath());
    }

    private IEnumerator ColorShortestPath()
    {
        Node current = MapGrid[EndCoord.x, EndCoord.y];
        while (current.PrevCoord.x != StartCoord.x || current.PrevCoord.y != StartCoord.y)
        {
            current = MapGrid[current.PrevCoord.x, current.PrevCoord.y];
            SetColor(current.Coord.x, current.Coord.y, Color.yellow);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private void UpdateTiles()
    {
        foreach (Node n in MapGrid)
        {
            n.Cost = int.MaxValue;
            n.PrevCoord = new Vector2Int(-1, -1);
            if (n.Blocked) continue;
            SetColor(n.Coord.x, n.Coord.y, Color.white);
        }

        SetCost(StartCoord.x, StartCoord.y, 0);
        SetColor(StartCoord.x, StartCoord.y, Color.green);
        SetColor(EndCoord.x, EndCoord.y, Color.red);
    }

    private void Awake()
    {
        MapGrid = new Node[Width, Height];
        Tiles = new GameObject[Width, Height];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                Tiles[i, j] = Instantiate(Tile, new Vector3(i, j, 0), Quaternion.identity, transform);
                Node node = Tiles[i, j].AddComponent<Node>();
                MapGrid[i, j] = node;
                node.Coord = new Vector2Int(i, j);
                node.Cost = int.MaxValue;
                node.PrevCoord = new Vector2Int(-1, -1);
            }
        }

        SetCost(StartCoord.x, StartCoord.y, 0);
        SetColor(StartCoord.x, StartCoord.y, Color.green);
        SetColor(EndCoord.x, EndCoord.y, Color.red);
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit))
            {
                if (hit.collider.gameObject.TryGetComponent<Node>(out Node target))
                {
                    if (target.Coord.x == StartCoord.x && target.Coord.y == StartCoord.y) return;
                    target.Blocked = !target.Blocked;
                    SetColor(target.Coord.x, target.Coord.y, target.Blocked ? Color.black : Color.white);
                }
            }
        }
        
        if (RunDijkstra)
        {
            StartCoroutine(Dijkstra());
            RunDijkstra = false;
        }
    }
}
