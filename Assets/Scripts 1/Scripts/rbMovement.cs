using System;
using UnityEngine;
using Object = System.Object;

public class rbMovement : MonoBehaviour
{
    public Rigidbody rb;
    [SerializeField] private float speed;

    [SerializeField] private Vector3 InputKey;
    
    void Update()
    {
        InputKey = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        rb.AddForce(InputKey * speed * Time.deltaTime);

    }

    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("Collision Enter");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Enter");
    }
}
