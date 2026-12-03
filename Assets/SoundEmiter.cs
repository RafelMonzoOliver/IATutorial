using System;
using Unity.VisualScripting;
using UnityEngine;

public class SoundEmiter : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject rock;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            GameObject newRock = Instantiate(rock, spawnPoint.position, spawnPoint.rotation);
        }
    }
    
}
