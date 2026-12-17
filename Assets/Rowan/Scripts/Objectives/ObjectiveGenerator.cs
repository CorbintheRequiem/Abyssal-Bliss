using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectiveGenerator : MonoBehaviour
{
    public List<GameObject> pipes = new();
    public GameObject player;
    public PlayerStats stats;
    public DataSaver ds;
    public float maxObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        maxObj = 10;
        player = GameObject.Find("Player");
        stats = player.GetComponent<PlayerStats>();
        ds = GameObject.Find("DataSaver").GetComponent<DataSaver>();
    }

    public void Generate()
    {
       for (int i = 0; i < stats.objectives; i++)
        {
            int pipeNumber = Random.Range(0,ds.ZonePipes.Count);
            ds.ObjecivesList.Add(ds.ZonePipes[pipeNumber]);
        } 
    }

    // Update is called once per frame
    void Update()
    {
        stats.objectives = Mathf.Floor(stats.days / 5);
        if (stats.objectives > maxObj)
        {
            stats.objectives = maxObj;
        }
    }
}
