using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectiveGenerator : MonoBehaviour
{
    public List<GameObject> pipes = new();
    public GameObject player;
    public PlayerStats stats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        stats = player.GetComponent<PlayerStats>();
    }

    public void Generate()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
