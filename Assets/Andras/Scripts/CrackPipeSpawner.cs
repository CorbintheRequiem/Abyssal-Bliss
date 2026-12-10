using Unity.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CrackPipeSpawner : MonoBehaviour
{
    private Tilemap pipes;

    void Start()
    {
        pipes = GetComponent<Tilemap>();
        using var usedTiles = pipes.GetUsedTiles();
    }
}
