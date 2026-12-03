using UnityEngine;

public class CharacterMove : MonoBehaviour
{
    private CharacterController controller;
    public float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    { 
        float x =  Input.GetAxis("Horizontal");
        float z =  Input.GetAxis("Vertical");
        
        Vector3 movemente = transform.right * x + transform.forward * z;
        controller.Move(movemente * speed * Time.deltaTime);

    }
    
}
