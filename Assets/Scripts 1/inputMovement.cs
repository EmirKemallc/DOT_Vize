using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;

public class BallManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.5f;

    private void FixedUpdate()
    {
        hareket();
    }

    private void hareket()
    {
        float horizontal =  Input.GetAxis("Horizontal");
        float vertical =  Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        transform.Translate(direction * moveSpeed * Time.deltaTime , Space.World);
    }
}