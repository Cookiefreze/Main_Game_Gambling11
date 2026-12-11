using System.IO.Compression;
using NUnit.Framework.Constraints;
using Unity.Collections;
using UnityEngine;

public class enemyScript : MonoBehaviour
{
    public Collider2D searchZone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    
    {
        GameObject[] allTargets = searchZone.
        foreach (var target in allTargets)
        {
            Debug.Log(target);
        }
    }
}
