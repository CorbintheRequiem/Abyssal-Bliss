using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[System.Serializable]
public class PipeArray2D
{
    public List<PipeArray> pipeArrays = new();

    public PipeArray2D(PipeArray[] pipes)
    {
        this.pipeArrays = new List<PipeArray>();

        for (int i = 0; i < pipes.Length; ++i)
        {
            this.pipeArrays.Add(pipes[i]);
        }
    }

    public PipeArray2D(GameObject[][] pipes)
    {
        this.pipeArrays = new List<PipeArray>();

        for (int i = 0; i < pipes.Length; ++i)
        {
            this.pipeArrays.Add(new PipeArray() { pipes = pipes[i].ToList() });
        }
    }
}

[System.Serializable]
public class PipeArray
{
    public List<GameObject> pipes = new();
}

public class GenerateGrid : MonoBehaviour
{
    public int pipes;
    private float pipeLength;
    // The Current Pipe Length of the Mid-Generation Pipe
    private float currentpl;
    private BorderChecker bc;
    private GridGame gg;
    private EntireGridTest egt;
    [SerializeField] private GameObject startingCorner;
    [SerializeField] private GameObject ss; // Starting Square
    public GameObject Grid1;
    public GameObject Grid2;
    public GameObject Grid3;
    public GameObject Grid4;
    public GameObject[] grids;
    private GameObject[] pipe1 = new GameObject[0];
    private GameObject[] pipe2 = new GameObject[0];
    private GameObject[] pipe3 = new GameObject[0];
    private GameObject[] pipe4 = new GameObject[0];
    private GameObject[] pipe5 = new GameObject[0];
    private GameObject[] pipe6 = new GameObject[0];
    private GameObject[] pipe7 = new GameObject[0];
    private GameObject[] pipe8 = new GameObject[0];
    private GameObject[] pipe9 = new GameObject[0];
    private GameObject[] pipe10 = new GameObject[0];
    public GameObject[] endPrefabs = new GameObject[10]; 
    public PipeArray2D allPipes;
    public bool generated = false;

    // Checking Variables
    private bool right = true;
    private bool left = true;
    private bool up = true;
    private bool down = true;
    private bool rerun = false;
    public bool showcolor = false;
    // Debugging Values
    public int DirectionForSnaking;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        showcolor = false;
        GameObject[] gridlist = { Grid1, Grid2, Grid3, Grid4 };
        GameObject[][] pipeList = { pipe1, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8, pipe9, pipe10 };
        allPipes = new(pipeList);
        grids = gridlist;



        var pos = Mouse.current.position.ReadValue();
        var worldPos = Camera.main.ScreenToWorldPoint(pos);
        var col = Physics2D.OverlapPoint(worldPos);

        if (col)
        {
            Debug.Log(col.transform.parent.name);
        }






        

        // USE THIS ONE allPipes.pipeArrays[0].pipes.Add(RandomStart());
    }
    void Start()
    {
        Generate();
    }
    // Update is called once per frame
    void Update()
    {
        if (showcolor)
        {
            // Color In Pipes
            // Red
            for (int i = 0; i < allPipes.pipeArrays[0].pipes.Count; i++)
            {
                allPipes.pipeArrays[0].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.red;
            }
            // Orange
            for (int i = 0; i < allPipes.pipeArrays[1].pipes.Count; i++)
            {
                allPipes.pipeArrays[1].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.orange;
            }
            // Yellow
            for (int i = 0; i < allPipes.pipeArrays[2].pipes.Count; i++)
            {
                allPipes.pipeArrays[2].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.yellow;
            }
            // Lime
            for (int i = 0; i < allPipes.pipeArrays[3].pipes.Count; i++)
            {
                allPipes.pipeArrays[3].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.limeGreen;
            }
            // Green
            for (int i = 0; i < allPipes.pipeArrays[4].pipes.Count; i++)
            {
                allPipes.pipeArrays[4].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.green;
            }
            // Light Blue
            for (int i = 0; i < allPipes.pipeArrays[5].pipes.Count; i++)
            {
                allPipes.pipeArrays[5].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.lightBlue;
            }
            // Blue
            for (int i = 0; i < allPipes.pipeArrays[6].pipes.Count; i++)
            {
                allPipes.pipeArrays[6].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.blue;
            }
            // Cyan
            for (int i = 0; i < allPipes.pipeArrays[7].pipes.Count; i++)
            {
                allPipes.pipeArrays[7].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.cyan;
            }
            // Magenta
            for (int i = 0; i < allPipes.pipeArrays[8].pipes.Count; i++)
            {
                allPipes.pipeArrays[8].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.magenta;
            }
            // Purple
            for (int i = 0; i < allPipes.pipeArrays[9].pipes.Count; i++)
            {
                allPipes.pipeArrays[9].pipes[i].transform.Find("Square").GetComponent<SpriteRenderer>().color = Color.purple;
            }
            if (generated)
            {

            }
        }

    }

    // Generates a random spawn point and begins the pipe
    public GameObject RandomStart()
    {
        startingCorner = grids[Random.Range(0, grids.Length)];

        if (startingCorner.TryGetComponent(out BorderChecker borderChecker))
        {
            ss = borderChecker.tilesList[Random.Range(0, borderChecker.tilesList.Length)];
        }
        if (ss.GetComponent<GridGame>().taken == true)
        {
            RandomStart();
        }
        return ss;
    }

    // General Generation Function
    public void Generate()
    {
        for (int i = 0; i < allPipes.pipeArrays.Count; i++)
        {
            if (!generated)
            {
                RandomStart();
                allPipes.pipeArrays[i].pipes.Add(RandomStart());
                allPipes.pipeArrays[i].pipes[0].GetComponent<GridGame>().taken = true;
            }
        }
        generated = true;
        // Begin Snaking the Places.
        for (int b = 0; b < 9; b++)
        {
            for (int i = 0; i < allPipes.pipeArrays.Count; i++)
            {
                left = true;
                right = true;
                down = true;
                up = true;
                Snake(i, 0);
            }
        }
        gameObject.GetComponent<GameManager>().ListEnds();
        gameObject.GetComponent<GameManager>().UpdateRequirements();

    }

    // Branch off
    public void Snake(int i, int amt)
    {
        // Generate Random Way
        int tries = amt;
        float dir = Random.Range(1, 5);
        rerun = false;
        // Reliable Reference
        if (allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder != null)
        {
            Debug.Log(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder.name);
        }


        // if to the right
        if (tries != 4 && dir == 1 && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder != null && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder.GetComponent<GridGame>().taken == false) {
            allPipes.pipeArrays[i].pipes.Add(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder);
            allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().taken = true;
        } else if (dir == 1)
        {
            // Re-Roll
            dir++;
            tries++;
        }

        // If left
        
        if (tries != 4 && dir == 2 && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().lBorder != null && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().lBorder.GetComponent<GridGame>().taken == false)
        {
            Debug.Log("Checking Left!");
            allPipes.pipeArrays[i].pipes.Add(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().lBorder);
            allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().taken = true;
        } 
        else if (dir == 2)
        {
            // Re-Roll
            dir++;
            tries++;
        }

        // If Up
        if (tries != 4 && dir == 3 && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().uBorder != null && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().uBorder.GetComponent<GridGame>().taken == false)
        {
            allPipes.pipeArrays[i].pipes.Add(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().uBorder);
            allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().taken = true;
        }
        else if (dir == 3)
        {
            // Re-Roll
            dir++;
            tries++;
        }

        // If Down
        if (tries != 4 && dir == 4 && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().dBorder != null && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().dBorder.GetComponent<GridGame>().taken == false)
        {
            allPipes.pipeArrays[i].pipes.Add(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().dBorder);
            allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().taken = true;
        }
        else if (dir == 4)
        {
            // Re-Roll
            tries++;
            dir = 1;
            rerun = true;
        }

        // Repeat
        if (rerun)
        {
            // if to the right
            if (tries != 4 && dir == 1 && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder != null && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder.GetComponent<GridGame>().taken == false)
            {
                allPipes.pipeArrays[i].pipes.Add(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().rBorder);
                allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().taken = true;
            }
            else if (dir == 1)
            {
                // Re-Roll
                dir++;
                tries++;
            }

            // If left

            if (tries != 4 && dir == 2 && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().lBorder != null && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().lBorder.GetComponent<GridGame>().taken == false)
            {
                Debug.Log("Checking Left!");
                allPipes.pipeArrays[i].pipes.Add(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().lBorder);
                allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().taken = true;
            }
            else if (dir == 2)
            {
                // Re-Roll
                dir++;
                tries++;
            }

            // If Up
            if (tries != 4 && dir == 3 && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().uBorder != null && allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().uBorder.GetComponent<GridGame>().taken == false)
            {
                allPipes.pipeArrays[i].pipes.Add(allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().uBorder);
                allPipes.pipeArrays[i].pipes[^1].GetComponent<GridGame>().taken = true;
            }
            else if (dir == 3)
            {
                // Re-Roll
                dir++;
                tries++;
            }

        }

    }


    // Expand in Direction

    // Check to See if Neighboring Square is Taken
    //public bool Check(string dir, int i, int seg)
    //{

    //}

    // Wait
    public IEnumerator wait(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Generate();
    }

    public void KillYourself(int i)
    {
        Debug.Log("It's slenderman");
        //allPipes.pipeArrays[i].pipes.Clear();
    }

}