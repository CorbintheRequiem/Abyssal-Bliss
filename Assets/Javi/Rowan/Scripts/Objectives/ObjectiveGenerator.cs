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
    public bool generatedObjectives = false;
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
        stats.objectives = Mathf.Floor(stats.days / 5);
        if (stats.objectives > maxObj)
        {
            stats.objectives = maxObj;
        }
        else if (stats.days < 5)
        {
            stats.objectives = 2;
        }
        for (int i = 0; i < stats.objectives; i++)
        {
            int pipeNumber = Random.Range(0,ds.ZonePipes.Count-1);
            ds.pipeNumbers.Add(pipeNumber);
            for (int b = 0; b < ds.pipeNumbers.Count - 1; b++)
            {
                if (ds.pipeNumbers[^1] == ds.pipeNumbers[b])
                {
                    ds.pipeNumbers[^1]++;
                }
            }
            ds.ObjecivesList.Add(ds.ZonePipes[ds.pipeNumbers[^1]]);
            //hji
        }
        generatedObjectives = true;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
