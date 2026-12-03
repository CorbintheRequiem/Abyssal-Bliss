using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // Requirements
    [SerializeField] private int rp = 10;

    // Booleans
    public bool dragging10;
    public bool dragging9;
    public bool dragging8;
    public bool dragging7;
    public bool dragging6;
    public bool dragging5;
    public bool dragging4;
    public bool dragging3;
    public bool dragging2;
    public bool dragging1;
    private bool start = true;
    public GameObject currentSquare;

    // Game Objects
    public GameObject mouseBox;
    public Camera camera;


    // Other
    private GenerateGrid gg;
    public List<GameObject> ends = new();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        camera = Camera.main;
        gg = gameObject.GetComponent<GenerateGrid>();
    }

    public void ListEnds()
    {
        for (int i = 0; i < gg.allPipes.pipeArrays.Count; i++)
        {
            ends.Add(gg.allPipes.pipeArrays[i].pipes[0]);
            ends.Add(gg.allPipes.pipeArrays[i].pipes[^1]);
        }
    }
    // Update is called once per frame
    void Update()
    {
        Vector2 mp = Mouse.current.position.ReadValue();
        Vector2 rmp = camera.ScreenToWorldPoint(mp);
        mouseBox.transform.position = rmp;
        //currentSquare = mouseBox.GetComponent<>
    }

    public void UpdateRequirements()
    {
        for (int i = 0; i < gg.allPipes.pipeArrays.Count; i++)
        {
            if (gg.allPipes.pipeArrays[i].pipes[0] == gg.allPipes.pipeArrays[i].pipes[^1])
            {
                // Pan Through and Set to Non-Taken
                for (int n = 0; n < gg.allPipes.pipeArrays[i].pipes.Count; i++)
                {
                    gg.allPipes.pipeArrays[i].pipes[n].GetComponent<GridGame>().taken = false;
                    gg.allPipes.pipeArrays[i].pipes.Clear();
                }
            }
        }
    }
}
