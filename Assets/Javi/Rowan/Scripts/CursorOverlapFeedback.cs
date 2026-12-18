using System.Collections.Generic;
using UnityEngine;

public class CursorOverlapFeedback : MonoBehaviour
{
    public List<GameObject> currentPipe = new(0);
    public GameObject square;
    private bool inthere = false;
    public bool drawing = false;
    private GameManager gm;
    private GameObject grid;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        grid = GameObject.Find("Grid");
        gm = grid.GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 1; i < currentPipe.Count; i++)
        {
            if (currentPipe.Count > 0)
            {
                if (currentPipe[i - 1] != null)
                {
                    if (currentPipe[i] == currentPipe[i - 1].GetComponent<GridGame>().lBorder ||
                        currentPipe[i] == currentPipe[i - 1].GetComponent<GridGame>().rBorder ||
                        currentPipe[i] == currentPipe[i - 1].GetComponent<GridGame>().uBorder ||
                        currentPipe[i] == currentPipe[i - 1].GetComponent<GridGame>().dBorder)
                    {

                    }
                    else
                    {
                        currentPipe[i].GetComponent<GridGame>().drawn = false;
                        currentPipe.Remove(currentPipe[i]);
                        i--;
                    }
                }
            }
        }
        for (int i = 0; i < gm.red.Count; i++)
        {
            gm.red[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.red;
        }

        for (int i = 0; i < gm.orange.Count; i++)
        {
            gm.orange[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.orange;
        }

        for (int i = 0; i < gm.yellow.Count; i++)
        {
            gm.yellow[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.yellow;
        }

        for (int i = 0; i < gm.lime.Count; i++)
        {
            gm.lime[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.green;
        }

        for (int i = 0; i < gm.green.Count; i++)
        {
            gm.green[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.limeGreen;
        }

        for (int i = 0; i < gm.lBlue.Count; i++)
        {
            gm.lBlue[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.lightBlue;
        }

        for (int i = 0; i < gm.blue.Count; i++)
        {
            gm.blue[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.blue;
        }

        for (int i = 0; i < gm.cyan.Count; i++)
        {
            gm.cyan[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.cyan;
        }

        for (int i = 0; i < gm.magenta.Count; i++)
        {
            gm.magenta[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.magenta;
        }

        for (int i = 0; i < gm.purple.Count; i++)
        {
            gm.purple[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().color = Color.purple;
        }
    }
   public void OnTriggerEnter2D(Collider2D collider)
    {
        inthere = false;
        for (int i = 0; i < currentPipe.Count; i++)
        {
            if (collider.gameObject == currentPipe[i])
            {
                inthere = true;
            }
        }
        if (!inthere)
        {
            if (drawing && collider.transform.parent.gameObject.GetComponent<GridGame>().drawn == false)
            {
                currentPipe.Add(collider.transform.parent.gameObject);
                currentPipe[^1].GetComponent<GridGame>().drawn = true;
            }
        }
    }
    public void OnTriggerStay2D(Collider2D collider)
    {
        inthere = false;
        for (int i = 0; i < currentPipe.Count; i++)
        {
            if (collider.gameObject == currentPipe[i])
            {
                inthere = true;
            }
        }
        if (!inthere)
        {
            if (drawing && collider.transform.parent.gameObject.GetComponent<GridGame>().drawn == false)
            {
                currentPipe.Add(collider.transform.parent.gameObject);
                currentPipe[^1].GetComponent<GridGame>().drawn = true;
            }
        }
    }
}
