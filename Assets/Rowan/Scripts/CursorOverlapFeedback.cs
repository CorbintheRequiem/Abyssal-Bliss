using UnityEngine;

public class CursorOverlapFeedback : MonoBehaviour
{
    public GameObject square;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   public void OnTriggerEnter2D(Collider2D collider)
    {
        collider.transform.parent.Find("Square (1)").GetComponent<SpriteRenderer>().enabled = false;
        square = collider.transform.parent.gameObject;
    }
}
