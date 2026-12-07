using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CSEND : MonoBehaviour
{
    private GenerateGrid gg;
    public GameObject grid;
    private GameManager gm;
    private GameObject[] ends;
    public float ID;
    private GameObject cursor;
    private bool[] dragging;
    private CursorOverlapFeedback co;
    private List<GameObject> red;
    private List<GameObject> orange;
    private List<GameObject> yellow;
    private List<GameObject> lime;
    private List<GameObject> green;
    private List<GameObject> lBlue;
    private List<GameObject> blue;
    private List<GameObject> cyan;
    private List<GameObject> magenta;
    private List<GameObject> purple;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        cursor = GameObject.Find("CursorCircle");
        grid = GameObject.Find("Grid");
        gm = grid.GetComponent<GameManager>();
        gg = grid.GetComponent<GenerateGrid>();
        ends = gg.endPrefabs;
        co = cursor.GetComponent<CursorOverlapFeedback>();
    }

    // Update is called once per frame
    void Update()
    {


    }

   

    public void OnMouseDown()
    {
        if (ID == 0)
        {            
            if (!gm.dragging1)
            {
                co.currentPipe.Clear();
                gm.dragging1 = false;
                gm.dragging2 = false;
                gm.dragging3 = false;
                gm.dragging4 = false;
                gm.dragging5 = false;
                gm.dragging6 = false;
                gm.dragging7 = false;
                gm.dragging8 = false;
                gm.dragging9 = false;
                gm.dragging10 = false;
                gm.dragging1 = true;
                gm.red.Clear();
                co.drawing = true;
            } else
            {
                gm.dragging1 = false;
                gm.dragging2 = false;
                gm.dragging3 = false;
                gm.dragging4 = false;
                gm.dragging5 = false;
                gm.dragging6 = false;
                gm.dragging7 = false;
                gm.dragging8 = false;
                gm.dragging9 = false;
                gm.dragging10 = false;
                co.drawing = false;
            }
            if (!gm.dragging2)
            {
                co.currentPipe.Clear();
                gm.dragging1 = false;
                gm.dragging2 = false;
                gm.dragging3 = false;
                gm.dragging4 = false;
                gm.dragging5 = false;
                gm.dragging6 = false;
                gm.dragging7 = false;
                gm.dragging8 = false;
                gm.dragging9 = false;
                gm.dragging10 = false;
                gm.dragging2 = true;
                gm.orange.Clear();
                co.drawing = true;
            } else
            {
                gm.dragging1 = false;
                gm.dragging2 = false;
                gm.dragging3 = false;
                gm.dragging4 = false;
                gm.dragging5 = false;
                gm.dragging6 = false;
                gm.dragging7 = false;
                gm.dragging8 = false;
                gm.dragging9 = false;
                gm.dragging10 = false;
                co.drawing = false;
            }

        }
    }

}
