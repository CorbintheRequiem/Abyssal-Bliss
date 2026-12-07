using NUnit.Framework;
using System.Collections.Generic;
using Unity.AI.Navigation.LowLevel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // Requirements
    private int mrp = 10;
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
    public List<GameObject> red;
    public List<GameObject> orange;
    public List<GameObject> yellow;
    public List<GameObject> lime;
    public List<GameObject> green;
    public List<GameObject> lBlue;
    public List<GameObject> blue;
    public List<GameObject> cyan;
    public List<GameObject> magenta;
    public List<GameObject> purple;
    public GameObject currentSquare;

    // Game Objects
    public GameObject mouseBox;
    public Camera camera;
    private GameObject cursor;
    private CursorOverlapFeedback co;
    private GameObject[] endArray;


    // Other
    private GenerateGrid gg;
    public List<GameObject> ends = new();

    // Done Pipe Arrays



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        cursor = GameObject.Find("CursorCircle");
        co = cursor.GetComponent<CursorOverlapFeedback>();
        camera = Camera.main;
        gg = gameObject.GetComponent<GenerateGrid>();
        endArray = gg.endPrefabs;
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
        rp = mrp;
        if (dragging1)
        {
            red = co.currentPipe;
        }
        for (int i = 0; i < 10; i++)
        {
            if (gg.allPipes.pipeArrays[i].pipes[0].GetComponent<GridGame>().drawn && gg.allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().drawn)
            {
             rp--;
         }

        }

        Vector2 mp = Mouse.current.position.ReadValue();
        Vector2 rmp = camera.ScreenToWorldPoint(mp);
        mouseBox.transform.position = rmp;
        //currentSquare = mouseBox.GetComponent<>
    }

    public void UpdateRequirements()
    {
        for (int i = 0; i < gg.allPipes.pipeArrays.Count; i++)
        {
            if (gg.allPipes.pipeArrays[i].pipes[0] == gg.allPipes.pipeArrays[i].pipes[^1] && gg.allPipes.pipeArrays[i].pipes[0] != null && gg.allPipes.pipeArrays[^1] != null)
            {
                // Pan Through and Set to Non-Taken
                for (int n = 0; n < gg.allPipes.pipeArrays[i].pipes.Count; i++)
                {
                    gg.allPipes.pipeArrays[i].pipes[n].GetComponent<GridGame>().taken = false;
                    gg.allPipes.pipeArrays[i].pipes.Clear();
                }
            } else
            {
                Instantiate(endArray[i], gg.allPipes.pipeArrays[i].pipes[0].transform.position + new Vector3(0,0,-0.01f), new Quaternion(0, 0, 0, 0));
                Instantiate(endArray[i], gg.allPipes.pipeArrays[i].pipes[^1].transform.position + new Vector3(0,0,-0.01f), new Quaternion(0, 0, 0, 0));
            }
        }
    }
}
