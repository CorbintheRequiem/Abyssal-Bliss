using System.Collections.Generic;
using System.Dynamic;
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
        if (grid == null)
        {
            Destroy(this.gameObject);
        }

    }

    public void delete(int num)
    {
        int i = num - 1;
        if (i == 0)
        {
            for (int n = 0; n < gm.red.Count; n++)
            {
                gm.red[n].GetComponent<GridGame>().drawn = false;
                gm.red[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.red[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.red.Clear();
        }
        else if (i == 1)
        {
            for (int n = 0; n < gm.orange.Count; n++)
            {
                gm.orange[n].GetComponent<GridGame>().drawn = false;
                gm.orange[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.orange[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.orange.Clear();
        }
        else if (i == 2)
        {
            for (int n = 0; n < gm.yellow.Count; n++)
            {
                gm.yellow[n].GetComponent<GridGame>().drawn = false;
                gm.yellow[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.yellow[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.yellow.Clear();
        }
        else if (i == 4)
        {
            for (int n = 0; n < gm.lime.Count; n++)
            {
                gm.lime[n].GetComponent<GridGame>().drawn = false;
                gm.lime[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.lime[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.lime.Clear();
        }
        else if (i == 3)
        {
            for (int n = 0; n < gm.green.Count; n++)
            {
                gm.green[n].GetComponent<GridGame>().drawn = false;
                gm.green[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.green[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.green.Clear();
        }
        else if (i == 5)
        {
            for (int n = 0; n < gm.lBlue.Count; n++)
            {
                gm.lBlue[n].GetComponent<GridGame>().drawn = false;
                gm.lBlue[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.lBlue[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.lBlue.Clear();
        }
        else if (i == 6)
        {
            for (int n = 0; n < gm.blue.Count; n++)
            {
                gm.blue[n].GetComponent<GridGame>().drawn = false;
                gm.blue[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.blue[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.blue.Clear();
        }
        else if (i == 7)
        {
            for (int n = 0; n < gm.cyan.Count; n++)
            {
                gm.cyan[n].GetComponent<GridGame>().drawn = false;
                gm.cyan[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.cyan[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.cyan.Clear();
        }
        else if (i == 8)
        {
            for (int n = 0; n < gm.magenta.Count; n++)
            {
                gm.magenta[n].GetComponent<GridGame>().drawn = false;
                gm.magenta[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.magenta[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.magenta.Clear();
        }
        else if (i == 9)
        {
            for (int n = 0; n < gm.purple.Count; n++)
            {
                gm.purple[n].GetComponent<GridGame>().drawn = false;
                gm.purple[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = true;
                gm.purple[n].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.black;
            }
            gm.purple.Clear();
        }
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
                delete(1);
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
        if (ID == 1)
        {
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
                delete(2);
                co.drawing = true;
            }
            else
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
        if (ID == 2)
        {
            if (!gm.dragging3)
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
                gm.dragging3 = true;
                delete(3);
                co.drawing = true;
            }
            else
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
        if (ID == 3)
        {
            if (!gm.dragging4)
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
                gm.dragging4 = true;
                delete(4);
                co.drawing = true;
            }
            else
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
        if (ID == 4)
        {
            if (!gm.dragging5)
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
                gm.dragging5 = true;
                delete(5);
                co.drawing = true;
            }
            else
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
        if (ID == 5)
        {
            if (!gm.dragging6)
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
                gm.dragging6 = true;
                delete(6);
                co.drawing = true;
            }
            else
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
        if (ID == 6)
        {
            if (!gm.dragging7)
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
                gm.dragging7 = true;
                delete(7);
                co.drawing = true;
            }
            else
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
        if (ID == 7)
        {
            if (!gm.dragging8)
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
                gm.dragging8 = true;
                delete(8);
                co.drawing = true;
            }
            else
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
        if (ID == 8)
        {
            if (!gm.dragging9)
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
                gm.dragging9 = true;
                delete(9);
                co.drawing = true;
            }
            else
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
        if (ID == 9)
        {
            if (!gm.dragging10)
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
                gm.dragging10 = true;
                delete(10);
                co.drawing = true;
            }
            else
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
