using System;
using UnityEngine;

public class Node: MonoBehaviour
{
    public Vector2Int Coord;
    public int Cost;
    public int HeuristicCost; //Not used in Dijkstra
    public Vector2Int PrevCoord;
    public bool Blocked;

    public int TotalCost()
    {
        return Cost + HeuristicCost;
    }
}