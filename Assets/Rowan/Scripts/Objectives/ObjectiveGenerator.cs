using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectiveGenerator : MonoBehaviour
{
    public List<GameObject> pipes = new();
    public GameObject player;
    public PlayerStats stats;
    public DataSaver ds;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        player = GameObject.Find("Player");
        stats = player.GetComponent<PlayerStats>();
        ds = GameObject.Find("DataSaver").GetComponent<DataSaver>();
    }

    public void Generate()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        stats.objectives = Mathf.Floor(stats.days / 5);
        if (stats.objectives > ds.ZonePipes.Count)
        {
            stats.objectives = ds.ZonePipes.Count;
        }
    }
}
