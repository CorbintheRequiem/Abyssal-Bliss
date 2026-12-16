using UnityEngine;

public class PumpStationInteractable : MonoBehaviour
{
    public GameObject gamePrefab;
    public GameObject ogPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        SpawnGame();
    }

    public void SpawnGame() 
    {
        Instantiate(gamePrefab, ogPosition.transform);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
