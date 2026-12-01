using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
    public PipeArray2D allPipes;
    public bool generated = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] gridlist = { Grid1, Grid2, Grid3, Grid4 };
        GameObject[][] pipeList = { pipe1, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8, pipe9, pipe10 };
        Debug.Log(pipeList);
        allPipes = new(pipeList);
        grids = gridlist;
        StartCoroutine(wait(0.05f));

        // USE THIS ONE allPipes.pipeArrays[0].pipes.Add(RandomStart());
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i > 10; i++)
        {
            allPipes.pipeArrays[i].pipes[0].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = false;
            Debug.Log("Working");
        }
    }

    // Generates a random spawn point and begins the pipe
    public GameObject RandomStart()
    {
        startingCorner = grids[Random.Range(0,4)];
        ss = startingCorner.GetComponent<BorderChecker>().tilesList[Random.Range(1, 17)];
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
    }

    // Branch off
    public void Snake(float pipe)
    {

    }

    // Check to See if All Neighboring Squares Have at Least One Open Neighbor
    public void Check(float pipe)
    {

    }

    // Wait
    public IEnumerator wait(float seconds)
    {
        Debug.Log("started");
        yield return new WaitForSeconds(seconds);
        Debug.Log("Ended");
        Generate();
    }

}
