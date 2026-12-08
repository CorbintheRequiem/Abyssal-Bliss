using System.Collections.Generic;
using UnityEngine;

public class CursorOverlapFeedback : MonoBehaviour
{
    public List<GameObject> currentPipe = new(0);
    public GameObject square;
    private bool inthere = false;
    public bool drawing = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < currentPipe.Count; i++)
        {
            currentPipe[i].transform.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = false;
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
