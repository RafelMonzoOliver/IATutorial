using System;
using System.Collections.Generic;
using UnityEngine;

public class Rock : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField]private Collider trigger;

    [SerializeField]private List<GameObject> enemies;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trigger.enabled = true;
        rb = GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * 5, ForceMode.Impulse);
        rb.AddForce(transform.up * 5, ForceMode.Impulse);
        Destroy(gameObject, 5);
    }

    // Update is called once per frame
    void Update()
    {
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.tag == "Floor")
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.tag);

        if (other.tag == "Enemie")
        {
            if (!enemies.Contains(other.gameObject))
            {
                enemies.Add(other.gameObject);
            }
        } 
    }

    private void OnDestroy()
    {
        foreach (GameObject gb  in enemies)
        {
            FieldOfViewSensor enemie = gb.GetComponent<FieldOfViewSensor>();
            enemie.GetSound(this.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Enemie")
        {
            if (enemies.Contains(other.gameObject))
            {
                enemies.Remove(other.gameObject);
            }
        }
    }
}
